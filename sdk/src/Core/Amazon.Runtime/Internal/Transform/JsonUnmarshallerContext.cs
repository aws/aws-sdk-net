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
using Amazon.Runtime.Internal.Util;
using System.Text.Json;

namespace Amazon.Runtime.Internal.Transform
{
    /// <summary>
    /// Wraps a json string for unmarshalling.
    /// 
    /// Each <c>Read()</c> operation gets the next token.
    /// <c>TestExpression()</c> is used to match the current key-chain
    /// to an xpath expression. The general pattern looks like this:
    /// <code>
    /// JsonUnmarshallerContext context = new JsonUnmarshallerContext(jsonString);
    /// while (context.Read())
    /// {
    ///     if (context.IsKey)
    ///     {
    ///         if (context.TestExpresion("path/to/element"))
    ///         {
    ///             myObject.stringMember = stringUnmarshaller.GetInstance().Unmarshall(context);
    ///             continue;
    ///         }
    ///     }
    /// }
    /// </code>
    /// </summary>
    public class JsonUnmarshallerContext : UnmarshallerContext
    {
        #region Private members

        private Stream baseStream;
        // Created lazily on first Peek() call.
        private StreamReader streamReader = null;
        private JsonPathStack stack;
        private JsonTokenType? currentToken = null;
        private bool disposed = false;
        private bool wasPeeked = false;
        // a default value of 256 is used here (from the ClientConfig)
        // https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsonreaderoptions.maxdepth?view=net-8.0#system-text-json-jsonreaderoptions-maxdepth
        private int _jsonMaxDepth;
        #endregion

        #region Constructors

        /// <summary>
        /// Wrap the jsonstring for unmarshalling.
        /// </summary>
        /// <param name="responseStream">Stream that contains the JSON for unmarshalling</param>
        /// <param name="maintainResponseBody"> If set to true, maintains a copy of the complete response body constraint to log response size as the stream is being read.</param>
        /// <param name="responseData">Response data coming back from the request</param>
        /// <param name="isException">If set to true, maintains a copy of the complete response body as the stream is being read.</param>
        public JsonUnmarshallerContext(
            Stream responseStream,
            bool maintainResponseBody,
            IWebResponseData responseData,
            bool isException = false)
            : this(responseStream, maintainResponseBody, responseData, isException, null)
        { }

        /// <summary>
        /// Wrap the jsonstring for unmarshalling.
        /// </summary>
        /// <param name="responseStream">Stream that contains the JSON for unmarshalling</param>
        /// <param name="maintainResponseBody"> If set to true, maintains a copy of the complete response body constraint to log response size as the stream is being read.</param>
        /// <param name="responseData">Response data coming back from the request</param>
        /// <param name="isException">If set to true, maintains a copy of the complete response body as the stream is being read.</param>
        /// <param name="requestContext">Context for the request that produced this response</param>
        public JsonUnmarshallerContext(
            Stream responseStream,
            bool maintainResponseBody,
            IWebResponseData responseData,
            bool isException,
            IRequestContext requestContext)
        {
            if (isException)
            {
                this.WrappingStream = new CachingWrapperStream(responseStream);
            }
            else if (maintainResponseBody)
            {
                this.WrappingStream = new CachingWrapperStream(responseStream, AWSConfigs.LoggingConfig.LogResponsesSizeLimit);
            }

            if (isException || maintainResponseBody)
            {
                responseStream = this.WrappingStream;
            }

            this.WebResponseData = responseData;
            this.MaintainResponseBody = maintainResponseBody;
            this.IsException = isException;

            //if the json unmarshaller context is being called internally without there being a http response then the response data would be null
            if(responseData != null)
            {
                long contentLength;
                bool parsedContentLengthHeader = long.TryParse(responseData.GetHeaderValue("Content-Length"), out contentLength);

                if (parsedContentLengthHeader && contentLength == 0)
                {
                    IsEmptyResponse = true;
                }

                // Temporary work around checking Content-Encoding for an issue with NetStandard on Linux returning Content-Length for a gzipped response.
                // Causing the SDK to attempt a CRC check over the gzipped response data with a CRC value for the uncompressed value. 
                // The Content-Encoding check can be removed with the following github issue is shipped.
                // https://github.com/dotnet/corefx/issues/6796

                if (parsedContentLengthHeader && responseData.ContentLength.Equals(contentLength) &&
                    string.IsNullOrEmpty(responseData.GetHeaderValue("Content-Encoding")))
                {
                    base.SetupCRCStream(responseData, responseStream, contentLength);
                    base.SetupFlexibleChecksumStream(responseData, CrcStream ?? responseStream, contentLength, requestContext);
                }
            }
            
            if (this.FlexibleChecksumStream != null) // either just flexible checksum, or flexible checksum wrapping the older CRC stream
                baseStream = this.FlexibleChecksumStream;
            else if (this.CrcStream != null)
                baseStream = this.CrcStream;
            else
                baseStream = responseStream;

            _jsonMaxDepth = requestContext?.ClientConfig?.JsonMaxDepth ?? JsonConstants.JsonMaxDepth;
        }

        #endregion
        #region Public Methods

        /// <summary>
        /// Reads the next token at depth greater than or equal to target depth.
        /// </summary>
        /// <param name="targetDepth">Tokens are read at depth greater than or equal to target depth.</param>
        /// <param name="reader">The Utf8JsonReader used to read the document</param>
        /// <returns>True if a token was read and current depth is greater than or equal to target depth.</returns>
        public bool ReadAtDepth(int targetDepth, ref StreamingUtf8JsonReader reader)
        {
            return Read(ref reader) && this.CurrentDepth >= targetDepth;
        }

        /// <summary>
        ///     Tests whether the current token is a property name matching <paramref name="expression"/>
        ///     at the given depth, comparing directly against the reader without allocating a path string.
        ///     The match is restricted to property-name tokens so a scalar value at the same depth is never
        ///     mistaken for a key. The comparison is ordinal (case-sensitive).
        /// </summary>
        /// <param name="expression">The property name to match.</param>
        /// <param name="targetDepth">The depth at which the property must appear.</param>
        /// <param name="reader">The reader positioned on the current token.</param>
        /// <returns>True if the current property name matches at the target depth.</returns>
        public bool TestExpression(string expression, int targetDepth, ref StreamingUtf8JsonReader reader)
        {
            return CurrentTokenType == JsonTokenType.PropertyName && CurrentDepth == targetDepth && reader.ValueTextEquals(expression);
        }
        #endregion

        #region Overrides

        /// <summary>
        /// Are we at the start of the json document.
        /// </summary>
        public override bool IsStartOfDocument
        {
            get
            {
                EnsureStreamReader();
                return (CurrentTokenType == JsonTokenType.None) && (!streamReader.EndOfStream);
            }
        }

        /// <summary>
        /// Is the current token the end of an object
        /// </summary>    
        public override bool IsEndElement
        {
            get { return CurrentTokenType == JsonTokenType.EndObject; }
        }

        /// <summary>
        /// Is the current token the start of an object
        /// </summary>
        public override bool IsStartElement
        {
            get { return CurrentTokenType == JsonTokenType.StartObject; }
        }

        /// <summary>
        ///     Returns the element depth of the parser's current position in the json
        ///     document being parsed.
        /// </summary>
        public override int CurrentDepth
        {
            get
            {
                return this.stack.CurrentDepth;
            }
        }

        /// <summary>
        /// The current Json path that is being unmarshalled.
        /// </summary>
        /// <remarks>
        /// The path stack tracks both depth delimiters and property names. The string is only
        /// materialized when this property is read — typically on exception for diagnostics,
        /// or by the legacy path-based TestExpression overload.
        /// </remarks>
        public override string CurrentPath
        {
            get
            {
                return this.stack.CurrentPath;
            }
        }

        /// <summary>
        ///     Reads to the next token in the json document, and updates the context
        ///     accordingly.
        /// </summary>
        /// <returns>
        ///     True if a token was read, false if there are no more tokens to read.
        /// </returns>
        public bool Read(ref StreamingUtf8JsonReader reader)
        {
            if (wasPeeked)
            {
                wasPeeked = false;
                return currentToken == null;
            }
            
            bool result = reader.Read();
            if (result)
            {
                currentToken = reader.TokenType;
                UpdateContext(ref reader);
            }
            else
            {
                currentToken = null;
            }
            wasPeeked = false;
            return result;
        }

        /// <summary>
        /// Peeks at the next token. This peek implementation
        /// reads the next token and makes the subsequent Read() return the same data.
        /// If Peek is called successively, it will return the same data.
        /// Only the first one calls Read(), subsequent calls 
        /// will return the same data until a Read() call is made.
        /// </summary>
        /// <param name="token">Token to peek.</param>
        /// <param name="reader">The Utf8JsonReader</param>
        /// <returns>Returns true if the peeked token matches given token.</returns>
        public bool Peek(JsonTokenType token, ref StreamingUtf8JsonReader reader)
        {
            if (wasPeeked)
                return currentToken != null && currentToken == token;

            if (Read(ref reader))
            {
                wasPeeked = true;
                return currentToken == token;
            }
            return false;
        }

        public string ReadText(ref StreamingUtf8JsonReader reader)
        {
            string text = string.Empty;
            switch (currentToken)
            {
                case JsonTokenType.Null:
                    text = null;
                    break;
                case JsonTokenType.True:
                case JsonTokenType.False:
                    text = reader.GetBoolean().ToString();
                    break;
                case JsonTokenType.PropertyName:
                case JsonTokenType.String:
                    text = reader.GetString();
                    break;
                 // For numbers we grab the raw value b/ c we don't want to lose precision.
                case JsonTokenType.Number:
#if NETSTANDARD2_0 || NETFRAMEWORK
                    // overload which accepts a ReadOnlySpan<byte> is only available in netstandard2.1 and netcore2.1+
                    text = Encoding.UTF8.GetString(reader.ValueSpan.ToArray());
#else
                    text = Encoding.UTF8.GetString(reader.ValueSpan);
#endif
                    break;
                default:
                    throw new AmazonClientException($"Unexpected token: {currentToken}");
            }
            return text;
        }

        #endregion

        #region Public properties

        /// <summary>
        /// The type of the current token
        /// </summary>
        public JsonTokenType? CurrentTokenType
        {
            get { return currentToken; }
        }

        #endregion

        #region Internal methods/properties

        /// <summary>
        /// Get the base stream of the jsonStream.
        /// </summary>
        public Stream Stream
        {
            get { return baseStream; }
        }

        /// <summary>
        /// Gets the maximum depth allowed when reading JSON responses.
        /// The default is 256.
        /// </summary>
        public int JsonMaxDepth
        {
            get { return _jsonMaxDepth; }
        }

        /// <summary>
        /// Peeks at the next (non-whitespace) character in the jsonStream.
        /// </summary>
        /// <returns>The next (non-whitespace) character in the jsonStream, or -1 if at the end.</returns>
        public int Peek()
        {
            EnsureStreamReader();
            // Per MSDN documentation on StreamReader.Peek(), it's perfectly acceptable to cast
            // int returned by Peek() to char.
            unchecked
            {
                while (Char.IsWhiteSpace((char) StreamPeek()))
                {
                    streamReader.Read();
                }
            }
            return StreamPeek();

        }

        private void EnsureStreamReader()
        {
            if (streamReader == null)
                streamReader = new StreamReader(baseStream);
        }

        #endregion

        #region Private methods

        /// <summary>
        /// Peeks at the next character in the stream.
        /// If the data isn't buffered into the StreamReader (Peek() returns -1),
        /// we flush the buffered data and try one more time.
        /// </summary>
        /// <returns></returns>
        private int StreamPeek()
        {
            int peek = streamReader.Peek();
            if (peek == -1)
            {
                streamReader.DiscardBufferedData();
                peek = streamReader.Peek();
            }
            return peek;
        }

        private void UpdateContext(ref StreamingUtf8JsonReader reader)
        {
            if (!currentToken.HasValue) return;

            if (currentToken.Value == JsonTokenType.StartObject || currentToken.Value == JsonTokenType.StartArray)
            {
                // Push '/' for object start and array start.
                stack.PushDelimiter();
            }
            else if (currentToken.Value == JsonTokenType.EndObject || currentToken.Value == JsonTokenType.EndArray)
            {
                if (stack.Peek().SegmentType == PathSegmentType.Delimiter)
                {
                    // Pop '/' associated with corresponding object start and array start.
                    stack.Pop();
                    if (stack.Count > 0 && stack.Peek().SegmentType != PathSegmentType.Delimiter)
                    {
                        // Pop the property name segment sitting beneath the closed scope.
                        stack.Pop();
                    }
                }
            }
            else if (currentToken.Value == JsonTokenType.PropertyName)
            {
                ReadOnlySpan<byte> name = reader.ValueSpan;
                if (name.IndexOf((byte)'\\') >= 0)
                {
                    // The name contains JSON escape sequences; decode it so the path shows the unescaped name.
                    stack.PushPropertyName(reader.GetString());
                }
                else
                {
                    stack.PushPropertyName(name);
                }
            }
            else if (stack.Count == 0 && currentToken == JsonTokenType.String)
            {
                // if the stack is empty and the token type is a string, then the document is a raw string with no opening or
                // closing delimiter. Per smithy spec https://smithy.io/2.0/spec/simple-types.html#document this is allowed
                // so we should just push the value so that it can be retrieved later.
                string t = ReadText(ref reader);
                stack.PushPropertyName(t);
            }
            else if (currentToken.Value != JsonTokenType.None && stack.Peek().SegmentType != PathSegmentType.Delimiter)
            {
                // Pop the property name segment when its value (scalar/null) follows it.
                stack.Pop();
            }

        }

        #endregion
        protected override void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    if (streamReader != null)
                    {
                        streamReader.Dispose();
                        streamReader = null;
                        baseStream = null;
                    }
                    else if (baseStream != null)
                    {
                        baseStream.Dispose();
                        baseStream = null;
                    }

                    stack.Dispose();
                }
                disposed = true;
            }

            base.Dispose(disposing);
        }

        private enum PathSegmentType
        {
            Value,
            Delimiter
        }

        private struct PathSegment
        {
            internal PathSegmentType SegmentType { get; set; }
            internal int Length { get; set; }
        }

        private struct JsonPathStack : IDisposable
        {
            // Packed entries: bit 0 = 1 for Delimiter, 0 for Value; upper bits = UTF-8 byte length.
            private int[] segments;
            private int segmentCount;
            int currentDepth;
            // The current path as UTF-8 bytes. Delimiters and property names are appended as they
            // are read and trimmed back off (by adjusting pathLength) as their scopes close. The
            // path string is only materialized when CurrentPath is read — typically on exception
            // for diagnostics, or by the legacy path-based TestExpression(string, int) overload
            // used by service packages generated before reader-based matching existed.
            private byte[] pathBytes;
            private int pathLength;
            private string stackString;

            public int CurrentDepth
            {
                get { return this.currentDepth; }
            }

            public string CurrentPath
            {
                get
                {
                    if (this.stackString == null)
                    {
                        this.stackString = pathLength == 0 || pathBytes == null
                            ? string.Empty
                            : Encoding.UTF8.GetString(pathBytes, 0, pathLength);
                    }

                    return this.stackString;
                }
            }

            internal void PushDelimiter()
            {
                currentDepth++;
                EnsureCapacity(1);
                pathBytes[pathLength++] = (byte)'/';
                stackString = null;
                PushSegment(1, isDelimiter: true);
            }

            internal void PushPropertyName(ReadOnlySpan<byte> utf8Name)
            {
                EnsureCapacity(utf8Name.Length);
                utf8Name.CopyTo(pathBytes.AsSpan(pathLength));
                pathLength += utf8Name.Length;
                stackString = null;
                PushSegment(utf8Name.Length, isDelimiter: false);
            }

            internal void PushPropertyName(string name)
            {
                var byteCount = Encoding.UTF8.GetByteCount(name);
                EnsureCapacity(byteCount);
                Encoding.UTF8.GetBytes(name, 0, name.Length, pathBytes, pathLength);
                pathLength += byteCount;
                stackString = null;
                PushSegment(byteCount, isDelimiter: false);
            }

            internal PathSegment Pop()
            {
                int packed = this.segments[--segmentCount];
                var segment = Unpack(packed);
                if (segment.SegmentType == PathSegmentType.Delimiter)
                {
                    currentDepth--;
                }

                pathLength -= segment.Length;
                stackString = null;
                return segment;
            }

            private void PushSegment(int length, bool isDelimiter)
            {
                if (segments == null)
                {
                    segments = ArrayPool<int>.Shared.Rent(16);
                }
                else if (segmentCount == segments.Length)
                {
                    var next = ArrayPool<int>.Shared.Rent(segments.Length * 2);
                    Array.Copy(segments, 0, next, 0, segmentCount);
                    ArrayPool<int>.Shared.Return(segments);
                    segments = next;
                }

                segments[segmentCount++] = (length << 1) | (isDelimiter ? 1 : 0);
            }

            private static PathSegment Unpack(int packed)
            {
                return new PathSegment
                {
                    SegmentType = (packed & 1) != 0 ? PathSegmentType.Delimiter : PathSegmentType.Value,
                    Length = packed >> 1
                };
            }

            /// <summary>
            /// Grows <see cref="pathBytes"/> if needed to fit <paramref name="additionalBytes"/> more bytes.
            /// The old buffer is returned to the pool and a new one rented. Pop only moves
            /// <see cref="pathLength"/> back, so the buffer is reused for the remainder of the document.
            /// </summary>
            private void EnsureCapacity(int additionalBytes)
            {
                if (pathBytes == null)
                {
                    pathBytes = ArrayPool<byte>.Shared.Rent(Math.Max(256, additionalBytes));
                    return;
                }

                if (pathLength + additionalBytes <= pathBytes.Length)
                {
                    return;
                }

                var newSize = Math.Max(pathBytes.Length * 2, pathLength + additionalBytes);
                var newBuffer = ArrayPool<byte>.Shared.Rent(newSize);
                Buffer.BlockCopy(pathBytes, 0, newBuffer, 0, pathLength);
                ArrayPool<byte>.Shared.Return(pathBytes);
                pathBytes = newBuffer;
            }

            public void Dispose()
            {
                if (pathBytes != null)
                {
                    ArrayPool<byte>.Shared.Return(pathBytes);
                    pathBytes = null;
                }
                if (segments != null)
                {
                    ArrayPool<int>.Shared.Return(segments);
                    segments = null;
                }
            }

            internal PathSegment Peek()
            {
                return Unpack(this.segments[segmentCount - 1]);
            }

            public int Count
            {
                get { return this.segmentCount; }
            }
        }
    }
}
