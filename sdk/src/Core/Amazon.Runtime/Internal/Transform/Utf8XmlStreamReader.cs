/*
 * Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License").
 * You may not use this file except in compliance with the License.
 * A copy of the License is located at
 *
 *  http://aws.amazon.com/apache2.0
 *
 * or in the "license" file accompanying this file. This file is distributed
 * on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
 * express or implied. See the License for the specific language governing
 * permissions and limitations under the License.
 */

using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;

namespace Amazon.Runtime.Internal.Transform
{
    /// <summary>
    /// Low-allocation streaming UTF-8 XML pull reader backed by pooled buffers,
    /// implementing the subset of <see cref="XmlTextReader"/> behavior required by
    /// <see cref="XmlUnmarshallerContext"/> (including S3 control-character numeric
    /// references and <see cref="WhitespaceHandling.All"/> / <see cref="DtdProcessing.Ignore"/>).
    /// Non-UTF-8 encodings signal <see cref="NeedsFallback"/> before any node is emitted
    /// so <see cref="XmlUnmarshallerContext"/> can fall back to <see cref="XmlTextReader"/>.
    /// </summary>
    internal sealed class Utf8XmlStreamReader : IDisposable
    {
        private const int DefaultByteBufferSize = 4096;
        private const int DefaultCharBufferSize = 256;

        private Stream _stream;
        private byte[] _buffer;
        private int _pos;
        private int _len;
        private bool _eof;

        private char[] _charBuffer;
        private int _charLen;
        private int _localNameOffset;
        private int _localNameLength;

        // Inline first attribute avoids List/Dictionary allocation for the common
        // single-attribute root element (<...Response xmlns="...">).
        private string _attr0Name;
        private string _attr0Value;
        private List<KeyValuePair<string, string>> _extraAttributes;
        private int _attributeCount;

        private int _depth;
        private bool _disposed;

        // Qualified names of the open elements, so end tags are checked as XmlTextReader does.
        private char[] _openNames;
        private int _openNamesLength;
        private int[] _openNameLengths;

        public Utf8XmlStreamReader(Stream stream)
        {
            _stream = stream;
        }

        public ReadState ReadState { get; private set; } = ReadState.Initial;
        public XmlNodeType NodeType { get; private set; } = XmlNodeType.None;
        public bool IsEmptyElement { get; private set; }
        public bool NeedsFallback { get; private set; }
        public int AttributeCount => _attributeCount;

        public ReadOnlySpan<char> LocalNameSpan =>
            _localNameLength > 0 && _charBuffer != null
                ? _charBuffer.AsSpan(_localNameOffset, _localNameLength)
                : ReadOnlySpan<char>.Empty;

        public void GetAttribute(int index, out string localName, out string value)
        {
            if (index == 0)
            {
                localName = _attr0Name;
                value = _attr0Value;
                return;
            }

            var pair = _extraAttributes[index - 1];
            localName = pair.Key;
            value = pair.Value;
        }

        /// <summary>
        /// Detaches the initially buffered bytes into a <see cref="Stream"/> that replays them
        /// ahead of the underlying stream, for falling back to <see cref="XmlTextReader"/>.
        /// </summary>
        public Stream DetachToFallbackStream()
        {
            var buf = _buffer;
            var count = _len;
            var stream = _stream;
            _buffer = null;
            _pos = 0;
            _len = 0;
            _stream = null;
            return new PrefixedStream(buf, count, stream);
        }

        public bool Read()
        {
            if (ReadState == ReadState.EndOfFile || ReadState == ReadState.Error || ReadState == ReadState.Closed)
            {
                return false;
            }

            try
            {
                if (ReadState == ReadState.Initial)
                {
                    if (!Initialize())
                    {
                        return false;
                    }
                    ReadState = ReadState.Interactive;
                }

                return ReadNextNode();
            }
            catch (XmlException)
            {
                ReadState = ReadState.Error;
                NodeType = XmlNodeType.None;
                throw;
            }
        }

        /// <summary>
        /// Reads contiguous text/whitespace/CDATA content (skipping comments and processing
        /// instructions) until the next element, end element, or EOF, matching
        /// <see cref="XmlReader.ReadContentAsString"/>.
        /// </summary>
        public string ReadContentAsString()
        {
            if (NodeType != XmlNodeType.Text && NodeType != XmlNodeType.Whitespace && NodeType != XmlNodeType.CDATA)
            {
                return string.Empty;
            }

            string first = _charLen == 0 ? string.Empty : new string(_charBuffer, 0, _charLen);

            if (!Read())
            {
                return first;
            }

            // Common case: text immediately followed by </Element> or <Child>.
            if (NodeType == XmlNodeType.EndElement || NodeType == XmlNodeType.Element || NodeType == XmlNodeType.None)
            {
                return first;
            }

            var sb = new StringBuilder(first.Length + 64);
            sb.Append(first);

            while (true)
            {
                if (NodeType == XmlNodeType.Text || NodeType == XmlNodeType.Whitespace || NodeType == XmlNodeType.CDATA)
                {
                    if (_charLen > 0)
                    {
                        sb.Append(_charBuffer, 0, _charLen);
                    }
                }
                else if (NodeType != XmlNodeType.Comment && NodeType != XmlNodeType.ProcessingInstruction)
                {
                    break;
                }

                if (!Read())
                {
                    break;
                }
            }

            return sb.ToString();
        }

        private bool Initialize()
        {
            _buffer = ArrayPool<byte>.Shared.Rent(DefaultByteBufferSize);
            _pos = 0;
            _len = 0;
            _eof = false;

            // Read enough initial bytes to inspect BOM and an optional <?xml ...?> encoding declaration.
            while (_len < 256 && !_eof)
            {
                int read = _stream.Read(_buffer, _len, _buffer.Length - _len);
                if (read == 0)
                {
                    _eof = true;
                    break;
                }
                _len += read;
                // Stop reading eagerly once we have seen '>' or enough bytes to know there is no <?xml decl.
                if (_len >= 4)
                {
                    int start = (_buffer[0] == 0xEF && _buffer[1] == 0xBB && _buffer[2] == 0xBF) ? 3 : 0;
                    if (_len > start + 5)
                    {
                        if (!StartsWithAscii(_buffer, start, _len, "<?xml"))
                        {
                            break;
                        }
                        // Have <?xml; stop once we see "?>".
                        if (IndexOfQuestionGt(_buffer, start + 5, _len) >= 0)
                        {
                            break;
                        }
                    }
                }
            }

            if (_len == 0)
            {
                ReadState = ReadState.EndOfFile;
                NodeType = XmlNodeType.None;
                return false;
            }

            // Check BOM / non-UTF-8 byte patterns.
            if (_len >= 3 && _buffer[0] == 0xEF && _buffer[1] == 0xBB && _buffer[2] == 0xBF)
            {
                _pos = 3;
            }
            else if ((_len >= 2 && ((_buffer[0] == 0xFF && _buffer[1] == 0xFE) || (_buffer[0] == 0xFE && _buffer[1] == 0xFF))) ||
                     (_len >= 4 && ((_buffer[0] == 0x00 && _buffer[1] == 0x00 && _buffer[2] == 0xFE && _buffer[3] == 0xFF) ||
                                    (_buffer[0] == 0x00 && _buffer[1] == 0x3C) ||
                                    (_buffer[0] == 0x3C && _buffer[1] == 0x00))))
            {
                NeedsFallback = true;
                return false;
            }

            // If an XML declaration specifies a non-UTF-8 encoding, fall back to XmlTextReader.
            if (_len - _pos >= 6 && StartsWithAscii(_buffer, _pos, _len, "<?xml") && IsXmlWhitespace(_buffer[_pos + 5]))
            {
                int end = IndexOfQuestionGt(_buffer, _pos + 5, _len);
                if (end < 0 || HasNonUtf8Encoding(_buffer, _pos + 5, end))
                {
                    NeedsFallback = true;
                    return false;
                }
            }

            return true;
        }

        private bool ReadNextNode()
        {
            IsEmptyElement = false;
            _attributeCount = 0;
            _localNameOffset = 0;
            _localNameLength = 0;
            _charLen = 0;

            if (!EnsureAvailable(1))
            {
                if (_depth > 0)
                {
                    throw new XmlException("Unexpected end of file has occurred.");
                }
                ReadState = ReadState.EndOfFile;
                NodeType = XmlNodeType.None;
                return false;
            }

            byte b = _buffer[_pos];
            if (b == (byte)'<')
            {
                _pos++;
                if (!EnsureAvailable(1))
                {
                    throw new XmlException("Unexpected end of file while parsing tag.");
                }

                byte next = _buffer[_pos];
                if (next == (byte)'/')
                {
                    _pos++;
                    ReadEndElement();
                    return true;
                }
                if (next == (byte)'!')
                {
                    _pos++;
                    ReadBangNode();
                    return true;
                }
                if (next == (byte)'?')
                {
                    _pos++;
                    ReadProcessingInstructionOrXmlDecl();
                    return true;
                }

                ReadStartElement();
                return true;
            }

            ReadTextOrWhitespace();
            return true;
        }

        private void ReadStartElement()
        {
            ReadNameIntoCharBuffer(out _localNameOffset, out _localNameLength);
            if (_localNameLength == 0)
            {
                throw new XmlException("Expected element name.");
            }
            int qualifiedNameLength = _charLen;

            while (true)
            {
                bool hadWhitespace = SkipWhitespace();

                if (!EnsureAvailable(1))
                {
                    throw new XmlException("Unexpected end of file while parsing start element.");
                }

                byte b = _buffer[_pos];
                if (b == (byte)'>')
                {
                    _pos++;
                    NodeType = XmlNodeType.Element;
                    IsEmptyElement = false;
                    PushOpenName(qualifiedNameLength);
                    _depth++;
                    return;
                }

                if (b == (byte)'/')
                {
                    _pos++;
                    if (!EnsureAvailable(1) || _buffer[_pos] != (byte)'>')
                    {
                        throw new XmlException("Expected '>' after '/' in empty element.");
                    }
                    _pos++;
                    NodeType = XmlNodeType.Element;
                    IsEmptyElement = true;
                    return;
                }

                if (!hadWhitespace)
                {
                    throw new XmlException("Expected whitespace before attribute name.");
                }

                ReadAttribute();
            }
        }

        private void ReadEndElement()
        {
            if (_depth == 0)
            {
                throw new XmlException("Unexpected end tag at root level.");
            }

            ReadNameIntoCharBuffer(out _localNameOffset, out _localNameLength);
            if (_localNameLength == 0)
            {
                throw new XmlException("Expected end element name.");
            }

            SkipWhitespace();

            if (!EnsureAvailable(1) || _buffer[_pos] != (byte)'>')
            {
                throw new XmlException("Expected '>' at end of closing tag.");
            }

            int openLength = _openNameLengths[_depth - 1];
            int openStart = _openNamesLength - openLength;
            if (!_openNames.AsSpan(openStart, openLength).SequenceEqual(_charBuffer.AsSpan(0, _charLen)))
            {
                throw new XmlException("The '" + new string(_openNames, openStart, openLength) +
                    "' start tag does not match the end tag of '" + new string(_charBuffer, 0, _charLen) + "'.");
            }
            _openNamesLength = openStart;

            _pos++;
            _depth--;
            NodeType = XmlNodeType.EndElement;
        }

        private void PushOpenName(int length)
        {
            if (_openNameLengths == null)
            {
                _openNameLengths = ArrayPool<int>.Shared.Rent(16);
                _openNames = ArrayPool<char>.Shared.Rent(Math.Max(DefaultCharBufferSize, length));
            }

            if (_depth == _openNameLengths.Length)
            {
                int[] lengths = ArrayPool<int>.Shared.Rent(_openNameLengths.Length * 2);
                Array.Copy(_openNameLengths, lengths, _depth);
                ArrayPool<int>.Shared.Return(_openNameLengths);
                _openNameLengths = lengths;
            }

            if (_openNamesLength + length > _openNames.Length)
            {
                char[] names = ArrayPool<char>.Shared.Rent(Math.Max(_openNames.Length * 2, _openNamesLength + length));
                Array.Copy(_openNames, names, _openNamesLength);
                ArrayPool<char>.Shared.Return(_openNames);
                _openNames = names;
            }

            Array.Copy(_charBuffer, 0, _openNames, _openNamesLength, length);
            _openNamesLength += length;
            _openNameLengths[_depth] = length;
        }

        private void ReadAttribute()
        {
            int attrNameStart = _charLen;
            int localOffset;
            int localLen;
            ReadNameAt(attrNameStart, out localOffset, out localLen);
            if (localLen == 0)
            {
                throw new XmlException("Expected attribute name.");
            }

            string attrLocalName;
            if (localLen == 5 &&
                _charBuffer[localOffset] == 'x' &&
                _charBuffer[localOffset + 1] == 'm' &&
                _charBuffer[localOffset + 2] == 'l' &&
                _charBuffer[localOffset + 3] == 'n' &&
                _charBuffer[localOffset + 4] == 's')
            {
                attrLocalName = "xmlns";
            }
            else
            {
                attrLocalName = new string(_charBuffer, localOffset, localLen);
            }

            // Reclaim scratch space after element name so element LocalNameSpan stays intact.
            _charLen = attrNameStart;

            SkipWhitespace();
            if (!EnsureAvailable(1) || _buffer[_pos] != (byte)'=')
            {
                throw new XmlException("Expected '=' after attribute name.");
            }
            _pos++;
            SkipWhitespace();

            if (!EnsureAvailable(1))
            {
                throw new XmlException("Unexpected end of file while reading attribute value.");
            }

            byte quote = _buffer[_pos];
            if (quote != (byte)'"' && quote != (byte)'\'')
            {
                throw new XmlException("Expected quote at start of attribute value.");
            }
            _pos++;

            int valStart = _charLen;
            ReadAttributeValue(quote);
            string attrValue = _charLen == valStart
                ? string.Empty
                : new string(_charBuffer, valStart, _charLen - valStart);
            _charLen = valStart;

            if (_attributeCount == 0)
            {
                _attr0Name = attrLocalName;
                _attr0Value = attrValue;
            }
            else
            {
                if (_extraAttributes == null)
                {
                    _extraAttributes = new List<KeyValuePair<string, string>>(4);
                }
                int extraIdx = _attributeCount - 1;
                if (extraIdx < _extraAttributes.Count)
                {
                    _extraAttributes[extraIdx] = new KeyValuePair<string, string>(attrLocalName, attrValue);
                }
                else
                {
                    _extraAttributes.Add(new KeyValuePair<string, string>(attrLocalName, attrValue));
                }
            }
            _attributeCount++;
        }

        private void ReadAttributeValue(byte quote)
        {
            while (true)
            {
                if (!EnsureAvailable(1))
                {
                    throw new XmlException("Unexpected end of file in attribute value.");
                }

                int start = _pos;
                int limit = _len;
                bool asciiOnly = true;

                while (_pos < limit)
                {
                    byte b = _buffer[_pos];
                    if (b == quote || b == (byte)'&' || b == (byte)'<')
                    {
                        break;
                    }
                    if (b >= 0x80)
                    {
                        asciiOnly = false;
                    }
                    _pos++;
                }

                if (_pos > start)
                {
                    if (asciiOnly)
                    {
                        AppendAscii(_buffer, start, _pos - start);
                    }
                    else
                    {
                        AppendUtf8Chunk(start, ref _pos, isAtDelimiter: _pos < limit);
                    }
                }

                if (_pos >= _len)
                {
                    continue;
                }

                byte stop = _buffer[_pos];
                if (stop == quote)
                {
                    _pos++;
                    return;
                }
                if (stop == (byte)'<')
                {
                    throw new XmlException("'<' is not allowed in attribute value.");
                }
                if (stop == (byte)'&')
                {
                    _pos++;
                    ReadEntityReference();
                }
            }
        }

        private void ReadTextOrWhitespace()
        {
            bool allWhitespace = true;
            _charLen = 0;

            while (true)
            {
                if (!EnsureAvailable(1))
                {
                    break;
                }

                int start = _pos;
                int limit = _len;
                bool asciiOnly = true;

                while (_pos < limit)
                {
                    byte b = _buffer[_pos];
                    if (b == (byte)'<' || b == (byte)'&')
                    {
                        break;
                    }
                    if (allWhitespace && !IsXmlWhitespace(b))
                    {
                        allWhitespace = false;
                    }
                    if (b >= 0x80)
                    {
                        asciiOnly = false;
                    }
                    _pos++;
                }

                if (_pos > start)
                {
                    if (asciiOnly)
                    {
                        AppendAscii(_buffer, start, _pos - start);
                    }
                    else
                    {
                        AppendUtf8Chunk(start, ref _pos, isAtDelimiter: _pos < limit);
                    }
                }

                if (_pos >= _len)
                {
                    continue;
                }

                byte stop = _buffer[_pos];
                if (stop == (byte)'<')
                {
                    break;
                }
                if (stop == (byte)'&')
                {
                    allWhitespace = false;
                    _pos++;
                    ReadEntityReference();
                }
            }

            if (_depth == 0 && !allWhitespace)
            {
                throw new XmlException("Data at the root level is invalid.");
            }

            NodeType = allWhitespace ? XmlNodeType.Whitespace : XmlNodeType.Text;
        }

        private void ReadBangNode()
        {
            if (!EnsureAvailable(2))
            {
                throw new XmlException("Unexpected end of file after '<!'.");
            }

            // Comment: <!-- ... -->
            if (_buffer[_pos] == (byte)'-' && _buffer[_pos + 1] == (byte)'-')
            {
                _pos += 2;
                SkipComment();
                NodeType = XmlNodeType.Comment;
                return;
            }

            // CDATA: <![CDATA[ ... ]]>
            if (EnsureAvailable(7) && StartsWithAscii(_buffer, _pos, _len, "[CDATA["))
            {
                _pos += 7;
                ReadCData();
                NodeType = XmlNodeType.CDATA;
                return;
            }

            // DOCTYPE: <!DOCTYPE ... > (ignored per DtdProcessing.Ignore)
            if (EnsureAvailable(7) && StartsWithAscii(_buffer, _pos, _len, "DOCTYPE"))
            {
                _pos += 7;
                SkipDocType();
                NodeType = XmlNodeType.DocumentType;
                return;
            }

            throw new XmlException("Invalid XML declaration or markup after '<!'.");
        }

        private void SkipComment()
        {
            int dashes = 0;
            while (true)
            {
                if (!EnsureAvailable(1))
                {
                    throw new XmlException("Unexpected end of file in comment.");
                }

                byte b = _buffer[_pos++];
                if (b == (byte)'-')
                {
                    dashes++;
                }
                else if (b == (byte)'>' && dashes >= 2)
                {
                    return;
                }
                else
                {
                    dashes = 0;
                }
            }
        }

        private void ReadCData()
        {
            _charLen = 0;
            while (true)
            {
                if (!EnsureAvailable(1))
                {
                    throw new XmlException("Unexpected end of file in CDATA section.");
                }

                int start = _pos;
                int limit = _len;
                bool asciiOnly = true;

                while (_pos < limit)
                {
                    byte b = _buffer[_pos];
                    if (b == (byte)']')
                    {
                        break;
                    }
                    if (b >= 0x80)
                    {
                        asciiOnly = false;
                    }
                    _pos++;
                }

                if (_pos > start)
                {
                    if (asciiOnly)
                    {
                        AppendAscii(_buffer, start, _pos - start);
                    }
                    else
                    {
                        AppendUtf8Chunk(start, ref _pos, isAtDelimiter: _pos < limit);
                    }
                }

                if (_pos >= _len)
                {
                    continue;
                }

                byte stop = _buffer[_pos];
                if (stop == (byte)']')
                {
                    if (EnsureAvailable(3) && _buffer[_pos + 1] == (byte)']' && _buffer[_pos + 2] == (byte)'>')
                    {
                        _pos += 3;
                        return;
                    }
                    _pos++;
                    AppendChar(']');
                }
            }
        }

        private void SkipDocType()
        {
            int bracketDepth = 0;
            byte quote = 0;
            while (true)
            {
                if (!EnsureAvailable(1))
                {
                    throw new XmlException("Unexpected end of file in DOCTYPE.");
                }

                byte b = _buffer[_pos++];
                if (quote != 0)
                {
                    if (b == quote)
                    {
                        quote = 0;
                    }
                }
                else if (b == (byte)'"' || b == (byte)'\'')
                {
                    quote = b;
                }
                else if (b == (byte)'[')
                {
                    bracketDepth++;
                }
                else if (b == (byte)']')
                {
                    if (bracketDepth > 0)
                    {
                        bracketDepth--;
                    }
                }
                else if (b == (byte)'>' && bracketDepth == 0)
                {
                    return;
                }
            }
        }

        private void ReadProcessingInstructionOrXmlDecl()
        {
            ReadNameIntoCharBuffer(out int nameOffset, out int nameLen);
            if (nameLen == 0)
            {
                throw new XmlException("Expected processing instruction target.");
            }

            bool isXmlDecl = nameLen == 3 &&
                (_charBuffer[nameOffset] == 'x' || _charBuffer[nameOffset] == 'X') &&
                (_charBuffer[nameOffset + 1] == 'm' || _charBuffer[nameOffset + 1] == 'M') &&
                (_charBuffer[nameOffset + 2] == 'l' || _charBuffer[nameOffset + 2] == 'L');

            while (true)
            {
                if (!EnsureAvailable(1))
                {
                    throw new XmlException("Unexpected end of file in processing instruction.");
                }

                byte b = _buffer[_pos++];
                if (b == (byte)'?')
                {
                    if (EnsureAvailable(1) && _buffer[_pos] == (byte)'>')
                    {
                        _pos++;
                        NodeType = isXmlDecl ? XmlNodeType.XmlDeclaration : XmlNodeType.ProcessingInstruction;
                        return;
                    }
                }
            }
        }

        private void ReadEntityReference()
        {
            Span<byte> entity = stackalloc byte[16];
            int count = 0;

            while (true)
            {
                if (!EnsureAvailable(1))
                {
                    throw new XmlException("Unexpected end of file in entity reference.");
                }

                byte b = _buffer[_pos++];
                if (b == (byte)';')
                {
                    break;
                }

                if (count >= entity.Length)
                {
                    throw new XmlException("Unknown or malformed entity reference.");
                }

                entity[count++] = b;
            }

            if (count == 0)
            {
                throw new XmlException("Empty entity reference.");
            }

            if (entity[0] == (byte)'#')
            {
                int codePoint = ParseNumericCharRef(entity.Slice(1, count - 1));
                if (codePoint <= 0xFFFF)
                {
                    AppendChar((char)codePoint);
                }
                else if (codePoint <= 0x10FFFF)
                {
                    codePoint -= 0x10000;
                    AppendChar((char)(0xD800 + (codePoint >> 10)));
                    AppendChar((char)(0xDC00 + (codePoint & 0x3FF)));
                }
                else
                {
                    throw new XmlException("Invalid numeric character reference.");
                }
                return;
            }

            if (count == 2)
            {
                if (entity[0] == (byte)'l' && entity[1] == (byte)'t') { AppendChar('<'); return; }
                if (entity[0] == (byte)'g' && entity[1] == (byte)'t') { AppendChar('>'); return; }
            }
            else if (count == 3)
            {
                if (entity[0] == (byte)'a' && entity[1] == (byte)'m' && entity[2] == (byte)'p') { AppendChar('&'); return; }
            }
            else if (count == 4)
            {
                if (entity[0] == (byte)'q' && entity[1] == (byte)'u' && entity[2] == (byte)'o' && entity[3] == (byte)'t') { AppendChar('"'); return; }
                if (entity[0] == (byte)'a' && entity[1] == (byte)'p' && entity[2] == (byte)'o' && entity[3] == (byte)'s') { AppendChar('\''); return; }
            }

            throw new XmlException("Reference to undeclared entity.");
        }

        private static int ParseNumericCharRef(ReadOnlySpan<byte> span)
        {
            if (span.Length == 0)
            {
                throw new XmlException("Invalid numeric character reference.");
            }

            int value = 0;
            if (span[0] == (byte)'x' || span[0] == (byte)'X')
            {
                if (span.Length == 1)
                {
                    throw new XmlException("Invalid hexadecimal character reference.");
                }
                for (int i = 1; i < span.Length; i++)
                {
                    byte b = span[i];
                    int digit;
                    if (b >= (byte)'0' && b <= (byte)'9') digit = b - (byte)'0';
                    else if (b >= (byte)'a' && b <= (byte)'f') digit = b - (byte)'a' + 10;
                    else if (b >= (byte)'A' && b <= (byte)'F') digit = b - (byte)'A' + 10;
                    else throw new XmlException("Invalid hexadecimal character reference.");

                    if (value > 0x10FFFF)
                    {
                        throw new XmlException("Numeric character reference overflow.");
                    }
                    value = (value << 4) | digit;
                }
            }
            else
            {
                for (int i = 0; i < span.Length; i++)
                {
                    byte b = span[i];
                    if (b < (byte)'0' || b > (byte)'9')
                    {
                        throw new XmlException("Invalid decimal character reference.");
                    }
                    if (value > 0x10FFFF)
                    {
                        throw new XmlException("Numeric character reference overflow.");
                    }
                    value = value * 10 + (b - (byte)'0');
                }
            }

            return value;
        }

        private void ReadNameIntoCharBuffer(out int localNameOffset, out int localNameLength)
        {
            _charLen = 0;
            ReadNameAt(0, out localNameOffset, out localNameLength);
        }

        private void ReadNameAt(int startCharOffset, out int localNameOffset, out int localNameLength)
        {
            int lastColon = -1;
            _charLen = startCharOffset;

            while (true)
            {
                if (!EnsureAvailable(1))
                {
                    break;
                }

                int start = _pos;
                int limit = _len;
                bool asciiOnly = true;

                while (_pos < limit)
                {
                    byte b = _buffer[_pos];
                    if (IsNameDelimiter(b))
                    {
                        break;
                    }
                    if (b >= 0x80)
                    {
                        asciiOnly = false;
                    }
                    _pos++;
                }

                if (_pos > start)
                {
                    int beforeAppend = _charLen;
                    if (asciiOnly)
                    {
                        AppendAscii(_buffer, start, _pos - start);
                    }
                    else
                    {
                        AppendUtf8Chunk(start, ref _pos, isAtDelimiter: _pos < limit);
                    }

                    for (int i = beforeAppend; i < _charLen; i++)
                    {
                        if (_charBuffer[i] == ':')
                        {
                            lastColon = i;
                        }
                    }
                }

                if (_pos < _len && IsNameDelimiter(_buffer[_pos]))
                {
                    break;
                }
            }

            if (lastColon >= 0)
            {
                localNameOffset = lastColon + 1;
                localNameLength = _charLen - localNameOffset;
            }
            else
            {
                localNameOffset = startCharOffset;
                localNameLength = _charLen - startCharOffset;
            }
        }

        private static bool IsNameDelimiter(byte b)
        {
            return b == (byte)' ' || b == (byte)'\t' || b == (byte)'\r' || b == (byte)'\n' ||
                   b == (byte)'>' || b == (byte)'/' || b == (byte)'=' || b == (byte)'?' ||
                   b == (byte)'<' || b == (byte)'"' || b == (byte)'\'' || b == (byte)'[' ||
                   b == (byte)']';
        }

        private bool SkipWhitespace()
        {
            bool skipped = false;
            while (true)
            {
                while (_pos < _len && IsXmlWhitespace(_buffer[_pos]))
                {
                    _pos++;
                    skipped = true;
                }
                if (_pos < _len || !EnsureAvailable(1))
                {
                    return skipped;
                }
            }
        }

        private static bool IsXmlWhitespace(byte b)
        {
            return b == (byte)' ' || b == (byte)'\t' || b == (byte)'\r' || b == (byte)'\n';
        }

        private bool EnsureAvailable(int count)
        {
            if (_len - _pos >= count)
            {
                return true;
            }

            if (_eof)
            {
                return false;
            }

            int remaining = _len - _pos;
            if (remaining > 0 && _pos > 0)
            {
                Buffer.BlockCopy(_buffer, _pos, _buffer, 0, remaining);
            }
            _pos = 0;
            _len = remaining;

            while (_len < count)
            {
                int space = _buffer.Length - _len;
                if (space == 0)
                {
                    // Grow buffer if a single lookahead requires more than current size.
                    var bigger = ArrayPool<byte>.Shared.Rent(_buffer.Length * 2);
                    Buffer.BlockCopy(_buffer, 0, bigger, 0, _len);
                    ArrayPool<byte>.Shared.Return(_buffer);
                    _buffer = bigger;
                    space = _buffer.Length - _len;
                }

                int read = _stream.Read(_buffer, _len, space);
                if (read == 0)
                {
                    _eof = true;
                    return _len >= count;
                }
                _len += read;
            }

            return true;
        }

        private void AppendChar(char c)
        {
            EnsureCharCapacity(1);
            _charBuffer[_charLen++] = c;
        }

        private void AppendAscii(byte[] source, int offset, int count)
        {
            EnsureCharCapacity(count);
            char[] dest = _charBuffer;
            int destPos = _charLen;
            for (int i = 0; i < count; i++)
            {
                dest[destPos + i] = (char)source[offset + i];
            }
            _charLen = destPos + count;
        }

        private void AppendUtf8Chunk(int start, ref int end, bool isAtDelimiter)
        {
            int byteCount = end - start;
            if (!isAtDelimiter && !_eof)
            {
                // Trim an incomplete trailing multi-byte UTF-8 sequence so it stays in _buffer for the next refill.
                int trim = GetIncompleteUtf8TailLength(_buffer, start, byteCount, out int expectedSeqLen);
                if (trim > 0)
                {
                    if (trim == byteCount)
                    {
                        // Buffer ended mid-character right at start; pull remaining bytes of this character.
                        _pos = start;
                        EnsureAvailable(expectedSeqLen);
                        start = _pos;
                        // Take only continuation bytes: in invalid UTF-8 the next byte may be markup.
                        byteCount = 1;
                        while (byteCount < expectedSeqLen && start + byteCount < _len && (_buffer[start + byteCount] & 0xC0) == 0x80)
                        {
                            byteCount++;
                        }
                        end = start + byteCount;
                    }
                    else
                    {
                        byteCount -= trim;
                        end -= trim;
                    }
                }
            }

            int maxChars = Encoding.UTF8.GetMaxCharCount(byteCount);
            EnsureCharCapacity(maxChars);
            int written = Encoding.UTF8.GetChars(_buffer, start, byteCount, _charBuffer, _charLen);
            _charLen += written;
        }

        private static int GetIncompleteUtf8TailLength(byte[] buf, int start, int length, out int expectedSeqLen)
        {
            expectedSeqLen = 1;
            int check = Math.Min(3, length);
            for (int back = 1; back <= check; back++)
            {
                byte b = buf[start + length - back];
                if ((b & 0x80) == 0)
                {
                    return 0; // ASCII byte ends any sequence cleanly.
                }
                if ((b & 0xC0) != 0x80)
                {
                    // Found a UTF-8 lead byte; determine expected sequence length.
                    expectedSeqLen =
                        (b & 0xE0) == 0xC0 ? 2 :
                        (b & 0xF0) == 0xE0 ? 3 :
                        (b & 0xF8) == 0xF0 ? 4 : 1;
                    return back < expectedSeqLen ? back : 0;
                }
            }
            return 0;
        }

        private void EnsureCharCapacity(int additionalChars)
        {
            if (_charBuffer == null)
            {
                _charBuffer = ArrayPool<char>.Shared.Rent(Math.Max(DefaultCharBufferSize, additionalChars));
                return;
            }

            if (_charLen + additionalChars <= _charBuffer.Length)
            {
                return;
            }

            int newSize = Math.Max(_charBuffer.Length * 2, _charLen + additionalChars);
            char[] next = ArrayPool<char>.Shared.Rent(newSize);
            Array.Copy(_charBuffer, 0, next, 0, _charLen);
            ArrayPool<char>.Shared.Return(_charBuffer);
            _charBuffer = next;
        }

        private static bool StartsWithAscii(byte[] buf, int offset, int len, string ascii)
        {
            if (len - offset < ascii.Length)
            {
                return false;
            }
            for (int i = 0; i < ascii.Length; i++)
            {
                if (buf[offset + i] != (byte)ascii[i])
                {
                    return false;
                }
            }
            return true;
        }

        private static int IndexOfQuestionGt(byte[] buf, int start, int len)
        {
            for (int i = start; i < len - 1; i++)
            {
                if (buf[i] == (byte)'?' && buf[i + 1] == (byte)'>')
                {
                    return i;
                }
            }
            return -1;
        }

        private static bool HasNonUtf8Encoding(byte[] buf, int start, int end)
        {
            // Look for "encoding" inside <?xml ... ?>.
            const string encodingKeyword = "encoding";
            for (int i = start; i <= end - encodingKeyword.Length; i++)
            {
                if (StartsWithAscii(buf, i, end, encodingKeyword))
                {
                    int j = i + encodingKeyword.Length;
                    while (j < end && IsXmlWhitespace(buf[j])) j++;
                    if (j >= end || buf[j] != (byte)'=') continue;
                    j++;
                    while (j < end && IsXmlWhitespace(buf[j])) j++;
                    if (j >= end) return true;
                    byte q = buf[j++];
                    if (q != (byte)'"' && q != (byte)'\'') return true;
                    int valStart = j;
                    while (j < end && buf[j] != q) j++;
                    if (j >= end) return true;
                    int valLen = j - valStart;

                    return !(EqualsAsciiIgnoreCase(buf, valStart, valLen, "utf-8") ||
                             EqualsAsciiIgnoreCase(buf, valStart, valLen, "utf8") ||
                             EqualsAsciiIgnoreCase(buf, valStart, valLen, "us-ascii") ||
                             EqualsAsciiIgnoreCase(buf, valStart, valLen, "ascii"));
                }
            }
            return false;
        }

        private static bool EqualsAsciiIgnoreCase(byte[] buf, int offset, int len, string ascii)
        {
            if (len != ascii.Length) return false;
            for (int i = 0; i < len; i++)
            {
                byte b = buf[offset + i];
                if (b >= (byte)'A' && b <= (byte)'Z') b = (byte)(b + 32);
                if (b != (byte)ascii[i]) return false;
            }
            return true;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            ReadState = ReadState.Closed;

            if (_buffer != null)
            {
                ArrayPool<byte>.Shared.Return(_buffer);
                _buffer = null;
            }
            if (_charBuffer != null)
            {
                ArrayPool<char>.Shared.Return(_charBuffer);
                _charBuffer = null;
            }
            if (_openNames != null)
            {
                ArrayPool<char>.Shared.Return(_openNames);
                ArrayPool<int>.Shared.Return(_openNameLengths);
                _openNames = null;
                _openNameLengths = null;
            }
            if (_stream != null)
            {
                _stream.Dispose();
                _stream = null;
            }
        }

        /// <summary>
        /// Replays already-read prefix bytes ahead of an underlying stream when falling back
        /// to <see cref="XmlTextReader"/> for non-UTF-8 encodings.
        /// </summary>
        private sealed class PrefixedStream : Stream
        {
            private byte[] _prefix;
            private int _prefixPos;
            private readonly int _prefixLen;
            private readonly Stream _inner;

            public PrefixedStream(byte[] prefix, int prefixLen, Stream inner)
            {
                _prefix = prefix;
                _prefixLen = prefixLen;
                _inner = inner;
            }

            public override bool CanRead => true;
            public override bool CanSeek => false;
            public override bool CanWrite => false;
            public override long Length => throw new NotSupportedException();
            public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
            public override void Flush() => _inner.Flush();
            public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
            public override void SetLength(long value) => throw new NotSupportedException();
            public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

            public override int Read(byte[] buffer, int offset, int count)
            {
                if (_prefix != null && _prefixPos < _prefixLen)
                {
                    int toCopy = Math.Min(count, _prefixLen - _prefixPos);
                    Buffer.BlockCopy(_prefix, _prefixPos, buffer, offset, toCopy);
                    _prefixPos += toCopy;
                    if (_prefixPos == _prefixLen)
                    {
                        ArrayPool<byte>.Shared.Return(_prefix);
                        _prefix = null;
                    }
                    return toCopy;
                }
                return _inner.Read(buffer, offset, count);
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    if (_prefix != null)
                    {
                        ArrayPool<byte>.Shared.Return(_prefix);
                        _prefix = null;
                    }
                    _inner?.Dispose();
                }
                base.Dispose(disposing);
            }
        }
    }
}
