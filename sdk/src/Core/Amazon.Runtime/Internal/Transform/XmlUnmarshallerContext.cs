using Amazon.Runtime.Internal.Util;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Amazon.Runtime.Internal.Transform
{
    /// <summary>
    /// Wrap an <c>XmltextReader</c> for simulating an event stream.
    /// 
    /// Each <c>Read()</c> operation goes either to the next element or next attribute within
    /// the current element. <c>TestExpression()</c> is used to match the current event
    /// to an xpath expression. The general pattern looks like this:
    /// <code>
    /// UnmarshallerContext context = new UnmarshallerContext(...);
    /// while (context.Read())
    /// {
    ///     if (context.TestExpresion("path/to/element"))
    ///     {
    ///         myObject.stringMember = stringUnmarshaller.GetInstance().Unmarshall(context);
    ///         continue;
    ///     }
    ///     if (context.TestExpression("path/to/@attribute"))
    ///         myObject.MyComplexTypeMember = MyComplexTypeUnmarshaller.GetInstance().Unmarshall(context);
    /// }
    /// </code>
    /// </summary>
    public class XmlUnmarshallerContext : UnmarshallerContext
    {
        #region Private members

        private static bool ShouldSkipNode(XmlNodeType type)
        {
            switch (type)
            {
                case XmlNodeType.None:
                case XmlNodeType.XmlDeclaration:
                case XmlNodeType.Comment:
                case XmlNodeType.DocumentType:
                case XmlNodeType.CDATA:
                case XmlNodeType.Whitespace:
                    return true;
                default:
                    return false;
            }
        }

        private Stream _baseStream;
        private StreamReader streamReader;
        private XmlTextReader _xmlTextReader;
        private Utf8XmlStreamReader _utf8Reader;
        private XmlPathBuffer pathBuffer;
        private string currentAttributeName;
        private string currentAttributeValue;
        // Inline slot for the common single-attribute case (e.g. root xmlns="..."), avoiding
        // Dictionary/List/enumerator allocations on every AWS XML response.
        private string _attr0Name;
        private string _attr0Value;
        private List<KeyValuePair<string, string>> _extraAttributes;
        private int _attributeCount;
        private int _attributeIndex = -1;
        private XmlNodeType nodeType;
        private string nodeContent = String.Empty;
        private bool disposed = false;
        private bool currentlyProcessingEmptyElement;

        public Stream Stream
        {
            get
            {
                return _baseStream;
            }
        }

        /// <remarks>
        /// Fallback reader for non-UTF-8 encodings. Despite Microsoft's recommendation to use XmlReader
        /// for .NET Framework 2.0 or greater, this intentionally uses XmlTextReader to handle S3 object key
        /// character constraints (https://docs.aws.amazon.com/AmazonS3/latest/userguide/object-keys.html).
        /// </remarks>
        private XmlTextReader ActivateFallbackXmlReader(Stream fallbackStream)
        {
            streamReader = new StreamReader(fallbackStream);
            _xmlTextReader = new XmlTextReader(streamReader);
            _xmlTextReader.WhitespaceHandling = WhitespaceHandling.All;
            _xmlTextReader.DtdProcessing = DtdProcessing.Ignore;
            return _xmlTextReader;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Wrap an XmlTextReader with state for event-based parsing of an XML stream.
        /// </summary>
        /// <param name="responseStream"><c>Stream</c> with the XML from a service response.</param>
        /// <param name="maintainResponseBody"> If set to true, maintains a copy of the complete response body constraint to log response size as the stream is being read.</param>
        /// <param name="responseData">Response data coming back from the request</param>
        /// <param name="isException">If set to true, maintains a copy of the complete response body as the stream is being read.</param>
        public XmlUnmarshallerContext(Stream responseStream, bool maintainResponseBody, IWebResponseData responseData, bool isException = false)
            : this(responseStream, maintainResponseBody, responseData, isException, null)
        {
        }

        /// <summary>
        /// Wrap an XmlTextReader with state for event-based parsing of an XML stream.
        /// </summary>
        /// <param name="responseStream"><c>Stream</c> with the XML from a service response.</param>
        /// <param name="maintainResponseBody"> If set to true, maintains a copy of the complete response body constraint to log response size as the stream is being read.</param>
        /// <param name="responseData">Response data coming back from the request</param>
        /// <param name="isException">If set to true, maintains a copy of the complete response body as the stream is being read.</param>
        /// <param name="requestContext">Context for the request that produced this response</param>
        public XmlUnmarshallerContext(Stream responseStream, bool maintainResponseBody, IWebResponseData responseData, bool isException, IRequestContext requestContext)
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
            // If the unmarshaller context is being called internally without there being a http response then the response data would be null
            if (responseData != null)
            {
                long contentLength;
                bool parsedContentLengthHeader = long.TryParse(responseData.GetHeaderValue("Content-Length"), out contentLength);

                if (parsedContentLengthHeader && contentLength == 0)
                {
                    IsEmptyResponse = true;
                }
                // Validate flexible checksums if we know the content length and the behavior was opted in to on the request
                if (parsedContentLengthHeader && responseData.ContentLength == contentLength &&
                        string.IsNullOrEmpty(responseData.GetHeaderValue("Content-Encoding")) &&
                        requestContext?.OriginalRequest?.CoreChecksumMode == CoreChecksumResponseBehavior.ENABLED)
                {
                    SetupFlexibleChecksumStream(responseData, responseStream, contentLength, requestContext);
                }
            }

            _baseStream = this.FlexibleChecksumStream ?? responseStream;

            this.WebResponseData = responseData;
            this.MaintainResponseBody = maintainResponseBody;
            this.IsException = isException;
        }

        #endregion

        #region Overrides

        /// <summary>
        /// The current XML path that is being unmarshalled.
        /// </summary>
        public override string CurrentPath
        {
            get
            {
                return this.currentAttributeName == null
                    ? this.pathBuffer.CurrentPath
                    : this.pathBuffer.BuildAttributePath(this.currentAttributeName);
            }
        }

        /// <summary>
        ///     Returns the element depth of the parser's current position in the XML
        ///     document being parsed.
        /// </summary>
        public override int CurrentDepth
        {
            get { return pathBuffer.Count; }
        }

        /// <summary>
        /// The local name of the element the parser is currently positioned on (the last path
        /// segment), or an empty string at the document root.
        /// </summary>
        public string CurrentElementName
        {
            get { return this.pathBuffer.TopSegment; }
        }

        /// <summary>
        /// True if <c>NodeType</c> is <c>Element</c>.
        /// </summary>
        public override bool IsStartElement
        {
            get { return this.nodeType == XmlNodeType.Element; }
        }

        /// <summary>
        /// True if <c>NodeType</c> is <c>EndElement</c>.
        /// </summary>
        public override bool IsEndElement
        {
            get { return this.nodeType == XmlNodeType.EndElement; }
        }

        /// <summary>
        /// True if the context is at the start of the document.
        /// </summary>
        public override bool IsStartOfDocument
        {
            get
            {
                if (_xmlTextReader != null)
                    return _xmlTextReader.ReadState == ReadState.Initial;
                if (_utf8Reader != null)
                    return _utf8Reader.ReadState == ReadState.Initial;
                return !disposed;
            }
        }

        /// <summary>
        /// Matches an expression against the current path suffix without materializing the path string.
        /// Result-identical to the base string-based <see cref="UnmarshallerContext.TestExpression(string)"/>.
        /// </summary>
        public override bool TestExpression(string expression)
        {
            if (expression.Equals("."))
                return true;

            // Build the comparison span. For an attribute node the effective path is
            // "{elementPath}/@{attr}", which we never materialize on the element buffer; fall back
            // to the string path in that (rare) case to keep behavior identical.
            if (currentAttributeName != null)
                return CurrentPath.EndsWith(expression, StringComparison.OrdinalIgnoreCase);

            return (pathBuffer.PathSpan.Length == 0 ? "/".AsSpan() : pathBuffer.PathSpan)
                 .EndsWith(expression.AsSpan(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Matches an expression at a given starting stack depth without materializing the path string.
        /// Result-identical to the base string-based <see cref="UnmarshallerContext.TestExpression(string, int)"/>.
        /// </summary>
        public override bool TestExpression(string expression, int startingStackDepth)
        {
            if (expression.Equals("."))
                return true;

            // Count '/' separators to derive the required depth, matching the base algorithm exactly.
            int requiredDepth = startingStackDepth;
            for (int i = expression.IndexOf('/'); i > -1; i = expression.IndexOf('/', i + 1))
            {
                // Don't consider attributes a new depth level
                if (expression[0] != '@')
                    requiredDepth++;
            }

            if (requiredDepth != CurrentDepth)
                return false;

            var path = pathBuffer.PathSpan;
            if (currentAttributeName != null)
            {
                path = CurrentPath.AsSpan();
            }

            return path.Length > expression.Length
                && path[path.Length - expression.Length - 1] == '/'
                && path.EndsWith(expression.AsSpan(), StringComparison.OrdinalIgnoreCase);
        }

        #endregion

        #region Public methods

        /// <summary>
        ///     Returns the text contents of the current element being parsed.
        /// </summary>
        /// <returns>
        ///     The text contents of the current element being parsed.
        /// </returns>
        public string ReadText()
        {
            if (this.nodeType == XmlNodeType.Attribute)
            {
                return currentAttributeValue;
            }
            else
            {
                return nodeContent;
            }
        }

        /// <summary>
        /// Reads the next token at depth greater than or equal to target depth.
        /// </summary>
        /// <param name="targetDepth">Tokens are read at depth greater than or equal to target depth.</param>
        /// <returns>True if a token was read and current depth is greater than or equal to target depth.</returns>
        public bool ReadAtDepth(int targetDepth)
        {
            return Read() && this.CurrentDepth >= targetDepth;
        }

        /// <summary>
        /// Reads to the next node in the XML document, and updates the context accordingly.
        /// </summary>
        /// <returns>
        /// True if a node was read, false if there are no more elements to read./
        /// </returns>
        public virtual bool Read()
        {
            if (_attributeIndex >= 0 && _attributeIndex < _attributeCount)
            {
                this.nodeType = XmlNodeType.Attribute;
                // Positioned on an attribute: the element path is unchanged; CurrentPath/matching
                // append "/@{name}" on demand via currentAttributeName.
                if (_attributeIndex == 0)
                {
                    this.currentAttributeName = _attr0Name;
                    this.currentAttributeValue = _attr0Value;
                }
                else
                {
                    var pair = _extraAttributes[_attributeIndex - 1];
                    this.currentAttributeName = pair.Key;
                    this.currentAttributeValue = pair.Value;
                }
                _attributeIndex++;
                return GetMoreDataAvailable();
            }

            this.currentAttributeName = null;
            this.currentAttributeValue = null;

            if (_xmlTextReader != null)
            {
                return ReadFromXmlTextReader();
            }

            if (_utf8Reader == null)
            {
                _utf8Reader = new Utf8XmlStreamReader(_baseStream);
            }

            var reader = _utf8Reader;

            // Skip some nodes
            if (ShouldSkipNode(reader.NodeType))
            {
                reader.Read();
                if (reader.NeedsFallback)
                {
                    var fallbackStream = reader.DetachToFallbackStream();
                    reader.Dispose();
                    _utf8Reader = null;
                    ActivateFallbackXmlReader(fallbackStream);
                    return ReadFromXmlTextReader();
                }
            }

            if (currentlyProcessingEmptyElement)
            {
                nodeType = XmlNodeType.EndElement;
                pathBuffer.Pop();
                reader.Read();
                currentlyProcessingEmptyElement = false;
            }
            else if (reader.IsEmptyElement)
            {
                //This is a shorthand form of an empty element <element /> and we want to allow it
                nodeType = XmlNodeType.Element;
                pathBuffer.Push(reader.LocalNameSpan);
                currentlyProcessingEmptyElement = true;
                nodeContent = String.Empty;

                //Defer reading so that on next pass we can treat this same element as the end element.
            }
            else
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.EndElement:
                        this.nodeType = XmlNodeType.EndElement;
                        pathBuffer.Pop();
                        reader.Read();
                        break;
                    case XmlNodeType.Element:
                        nodeType = XmlNodeType.Element;
                        pathBuffer.Push(reader.LocalNameSpan);
                        this.ReadElementUtf8(reader);
                        break;
                    default:
                        // Advance past any unhandled node types (e.g. Text nodes between sibling
                        // elements in malformed/HTML responses) to prevent an infinite loop.
                        reader.Read();

                        // Ensure the context state does not continue to reflect the previous node
                        // after advancing the underlying reader past an unhandled node type.
                        nodeType = XmlNodeType.None;
                        nodeContent = string.Empty;
                        break;
                }
            }

            return GetMoreDataAvailable();
        }

        private bool GetMoreDataAvailable()
        {
            ReadState state = _xmlTextReader != null
                ? _xmlTextReader.ReadState
                : _utf8Reader.ReadState;

            return state != ReadState.EndOfFile &&
                   state != ReadState.Error &&
                   state != ReadState.Closed;
        }

        private bool ReadFromXmlTextReader()
        {
            var xmlReader = _xmlTextReader;

            // Skip some nodes
            if (ShouldSkipNode(xmlReader.NodeType))
                xmlReader.Read();

            if (currentlyProcessingEmptyElement)
            {
                nodeType = XmlNodeType.EndElement;
                pathBuffer.Pop();
                xmlReader.Read();
                currentlyProcessingEmptyElement = false;
            }
            else if (xmlReader.IsEmptyElement)
            {
                nodeType = XmlNodeType.Element;
                pathBuffer.Push(xmlReader.LocalName.AsSpan());
                currentlyProcessingEmptyElement = true;
                nodeContent = String.Empty;
            }
            else
            {
                switch (xmlReader.NodeType)
                {
                    case XmlNodeType.EndElement:
                        this.nodeType = XmlNodeType.EndElement;
                        pathBuffer.Pop();
                        xmlReader.Read();
                        break;
                    case XmlNodeType.Element:
                        nodeType = XmlNodeType.Element;
                        pathBuffer.Push(xmlReader.LocalName.AsSpan());
                        this.ReadElementFallback(xmlReader);
                        break;
                    default:
                        xmlReader.Read();
                        nodeType = XmlNodeType.None;
                        nodeContent = string.Empty;
                        break;
                }
            }

            return GetMoreDataAvailable();
        }
        /// <summary>
        /// True if <c>NodeType</c> is <c>Attribute</c>.
        /// </summary>
        public bool IsAttribute
        {
            get { return this.nodeType == XmlNodeType.Attribute; }
        }

        #endregion

        #region Private Methods

        private void ReadElementUtf8(Utf8XmlStreamReader reader)
        {
            int count = reader.AttributeCount;
            if (count > 0)
            {
                reader.GetAttribute(0, out _attr0Name, out _attr0Value);
                if (count > 1)
                {
                    if (_extraAttributes == null)
                        _extraAttributes = new List<KeyValuePair<string, string>>(count - 1);
                    else
                        _extraAttributes.Clear();

                    for (int i = 1; i < count; i++)
                    {
                        reader.GetAttribute(i, out var name, out var val);
                        _extraAttributes.Add(new KeyValuePair<string, string>(name, val));
                    }
                }
                _attributeCount = count;
                _attributeIndex = 0;
            }
            else
            {
                _attributeCount = 0;
                _attributeIndex = -1;
            }

            reader.Read();

            if (reader.NodeType == XmlNodeType.Text || reader.NodeType == XmlNodeType.Whitespace)
                nodeContent = reader.ReadContentAsString();
            else
                nodeContent = String.Empty;
        }

        private void ReadElementFallback(XmlTextReader xmlReader)
        {
            if (xmlReader.HasAttributes)
            {
                _attributeCount = 0;
                _extraAttributes?.Clear();
                while (xmlReader.MoveToNextAttribute())
                {
                    if (_attributeCount == 0)
                    {
                        _attr0Name = xmlReader.LocalName;
                        _attr0Value = xmlReader.Value;
                    }
                    else
                    {
                        if (_extraAttributes == null)
                            _extraAttributes = new List<KeyValuePair<string, string>>(4);
                        _extraAttributes.Add(new KeyValuePair<string, string>(xmlReader.LocalName, xmlReader.Value));
                    }
                    _attributeCount++;
                }
                _attributeIndex = 0;
            }
            else
            {
                _attributeCount = 0;
                _attributeIndex = -1;
            }

            xmlReader.MoveToElement();
            xmlReader.Read();

            if (xmlReader.NodeType == XmlNodeType.Text || xmlReader.NodeType == XmlNodeType.Whitespace)
                nodeContent = xmlReader.ReadContentAsString();
            else
                nodeContent = String.Empty;
        }

        #endregion

        protected override void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    if (_utf8Reader != null)
                    {
                        _utf8Reader.Dispose();
                        _utf8Reader = null;
                        _baseStream = null;
                    }
                    if (streamReader != null)
                    {
                        streamReader.Dispose();
                        streamReader = null;
                        _baseStream = null;
                    }
                    if (_xmlTextReader != null)
                    {
#if NETSTANDARD
                        _xmlTextReader.Dispose();
#else
                        _xmlTextReader.Close();
#endif
                        _xmlTextReader = null;
                    }
                    if (_baseStream != null)
                    {
                        _baseStream.Dispose();
                        _baseStream = null;
                    }
                    pathBuffer.Dispose();
                }
                disposed = true;
            }
            base.Dispose(disposing);
        }

        private struct XmlPathBuffer : IDisposable
        {
            // The current path as chars, e.g. "/Root/Child/member". Segments are appended on Push and
            // trimmed (by moving pathLength back) on Pop. Both arrays are rented lazily and reused for the whole document.
            private char[] pathChars;
            private int pathLength;
            // Length (including the leading '/') of each pushed segment, enabling O(1) Pop without Stack<int> allocation.
            private int[] segmentLengths;
            private int segmentCount;
            private string cached;

            /// <summary>Number of element segments on the path (the current depth).</summary>
            public int Count
            {
                get { return segmentCount; }
            }

            /// <summary>
            /// The full path string, e.g. "/Root/Child". An empty stack yields "/" to match the
            /// historical StackToPath behavior. Materialized lazily and cached until the next mutation.
            /// </summary>
            public string CurrentPath
            {
                get
                {
                    return this.cached ??= pathLength == 0 || pathChars == null ? "/" : new string(pathChars, 0, pathLength);
                }
            }

            /// <summary>The path chars without the trailing string allocation, for span matching.</summary>
            public ReadOnlySpan<char> PathSpan
            {
                get { return pathChars == null ? ReadOnlySpan<char>.Empty : pathChars.AsSpan(0, pathLength); }
            }

            public string TopSegment
            {
                get
                {
                    if (segmentCount == 0 || pathChars == null)
                        return string.Empty;

                    int seg = segmentLengths[segmentCount - 1];
                    return new string(pathChars, pathLength - seg + 1, seg - 1);
                }
            }

            /// <summary>
            /// Builds the transient attribute path "{CurrentPath}/@{name}" without mutating the buffer.
            /// </summary>
            public string BuildAttributePath(string attributeName)
            {
                return string.Concat(CurrentPath, "/@", attributeName);
            }

            public void Push(ReadOnlySpan<char> localName)
            {
                int seg = localName.Length + 1; // leading '/'
                EnsureCapacity(seg);
                pathChars[pathLength++] = '/';
                localName.CopyTo(pathChars.AsSpan(pathLength));
                pathLength += localName.Length;

                EnsureSegmentCapacity();
                segmentLengths[segmentCount++] = seg;
                cached = null;
            }

            public void Pop()
            {
                if (segmentCount == 0)
                    return;

                pathLength -= segmentLengths[--segmentCount];
                cached = null;
            }

            private void EnsureCapacity(int additionalChars)
            {
                if (pathChars == null)
                {
                    pathChars = ArrayPool<char>.Shared.Rent(Math.Max(256, additionalChars));
                    return;
                }

                if (pathLength + additionalChars <= pathChars.Length)
                    return;

                int newSize = Math.Max(pathChars.Length * 2, pathLength + additionalChars);
                char[] newBuffer = ArrayPool<char>.Shared.Rent(newSize);
                Array.Copy(pathChars, 0, newBuffer, 0, pathLength);
                ArrayPool<char>.Shared.Return(pathChars);
                pathChars = newBuffer;
            }

            private void EnsureSegmentCapacity()
            {
                if (segmentLengths == null)
                {
                    segmentLengths = ArrayPool<int>.Shared.Rent(16);
                    return;
                }

                if (segmentCount < segmentLengths.Length)
                    return;

                int[] newSegments = ArrayPool<int>.Shared.Rent(segmentLengths.Length * 2);
                Array.Copy(segmentLengths, 0, newSegments, 0, segmentCount);
                ArrayPool<int>.Shared.Return(segmentLengths);
                segmentLengths = newSegments;
            }

            public void Dispose()
            {
                if (pathChars != null)
                {
                    // Materialize the path string before returning the buffer so that a post-dispose
                    // CurrentPath read (e.g. AmazonUnmarshallingException diagnostics in an error path)
                    // returns the last known path instead of dereferencing the returned buffer.
                    cached ??= pathLength == 0 ? "/" : new string(pathChars, 0, pathLength);
                    ArrayPool<char>.Shared.Return(pathChars);
                    pathChars = null;
                }
                if (segmentLengths != null)
                {
                    ArrayPool<int>.Shared.Return(segmentLengths);
                    segmentLengths = null;
                }
            }
        }
    }

    public class EC2UnmarshallerContext : XmlUnmarshallerContext
    {
        /// <summary>
        /// Wrap an XmlTextReader with state for event-based parsing of an XML stream.
        /// </summary>
        /// <param name="responseStream"><c>Stream</c> with the XML from a service response.</param>
        /// <param name="maintainResponseBody"> If set to true, maintains a copy of the complete response body constraint to log response size as the stream is being read.</param>
        /// <param name="responseData">Response data coming back from the request</param>
        /// <param name="isException">If set to true, maintains a copy of the complete response body as the stream is being read.</param>
        public EC2UnmarshallerContext(Stream responseStream, bool maintainResponseBody, IWebResponseData responseData, bool isException = false)
            : base(responseStream, maintainResponseBody, responseData, isException)
        {
        }

        /// <summary>
        /// Wrap an XmlTextReader with state for event-based parsing of an XML stream.
        /// </summary>
        /// <param name="responseStream"><c>Stream</c> with the XML from a service response.</param>
        /// <param name="maintainResponseBody"> If set to true, maintains a copy of the complete response body constraint to log response size as the stream is being read.</param>
        /// <param name="responseData">Response data coming back from the request</param>
        /// <param name="isException">If set to true, maintains a copy of the complete response body as the stream is being read.</param>
        /// <param name="requestContext">Context for the request that produced this response</param>
        public EC2UnmarshallerContext(Stream responseStream, bool maintainResponseBody, IWebResponseData responseData, bool isException, IRequestContext requestContext)
            : base(responseStream, maintainResponseBody, responseData, isException, requestContext)
        {
        }

        /// <summary>
        /// RequestId value, if found in response
        /// </summary>
        public string RequestId { get; private set; }

        /// <summary>
        /// Reads to the next node in the XML document, and updates the context accordingly.
        /// If node is RequestId, reads the contents and stores in RequestId property.
        /// </summary>
        /// <returns>
        /// True if a node was read, false if there are no more elements to read./
        /// </returns>
        public override bool Read()
        {
            bool result = base.Read();
            if (RequestId == null)
            {
                if (IsStartElement && TestExpression("RequestId", 2))
                {
                    RequestId = StringUnmarshaller.GetInstance().Unmarshall(this);
                }
            }
            return result;
        }
    }
}
