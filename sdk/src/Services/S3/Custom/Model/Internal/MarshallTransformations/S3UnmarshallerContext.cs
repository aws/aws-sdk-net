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
using Amazon.Runtime;
using Amazon.Runtime.Internal.Transform;
using Amazon.Util;
using System;
using System.IO;
using System.Net;
using System.Xml;

#pragma warning disable 1591

namespace Amazon.S3.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Specialized S3 unmarshaller context.
    /// </summary>
    public class S3UnmarshallerContext : XmlUnmarshallerContext
    {
        bool _checkedForErrorResponse;
        readonly bool _requireResponseBody;

        /// <summary>
        /// Wrap an XmlTextReader with state for event-based parsing of an XML stream.
        /// </summary>
        /// <param name="responseStream"><c>Stream</c> with the XML from a service response.</param>
        /// <param name="maintainResponseBody"> If set to true, maintains a copy of the complete response body as the stream is being read.</param>
        /// <param name="responseData">Response data coming back from the request</param>
        /// <param name="isException">If set to is true, configure unmarshaller with exception specifics.</param>
        public S3UnmarshallerContext(Stream responseStream, bool maintainResponseBody, IWebResponseData responseData, bool isException)
            : this(responseStream, maintainResponseBody, responseData, isException, null, true)
        {
        }

        /// <summary>
        /// Wrap an XmlTextReader with state for event-based parsing of an XML stream.
        /// </summary>
        /// <param name="responseStream"><c>Stream</c> with the XML from a service response.</param>
        /// <param name="maintainResponseBody"> If set to true, maintains a copy of the complete response body as the stream is being read.</param>
        /// <param name="responseData">Response data coming back from the request</param>
        /// <param name="isException">If set to is true, configure unmarshaller with exception specifics.</param>
        /// <param name="requestContext">Context for the request that produced this response</param>
        public S3UnmarshallerContext(Stream responseStream, bool maintainResponseBody, IWebResponseData responseData, bool isException, IRequestContext requestContext)
            : this(responseStream, maintainResponseBody, responseData, isException, requestContext, true)
        {
        }

        /// <summary>
        /// Wrap an XmlTextReader with state for event-based parsing of an XML stream.
        /// </summary>
        /// <param name="responseStream"><c>Stream</c> with the XML from a service response.</param>
        /// <param name="maintainResponseBody"> If set to true, maintains a copy of the complete response body as the stream is being read.</param>
        /// <param name="responseData">Response data coming back from the request</param>
        /// <param name="isException">If set to is true, configure unmarshaller with exception specifics.</param>
        /// <param name="requestContext">Context for the request that produced this response</param>
        /// <param name="requireResponseBody">
        /// If set to true, an HTTP 200 response whose body has no root XML element is reported as an
        /// <see cref="AmazonS3Exception"/> instead of an empty successful response.
        /// </param>
        internal S3UnmarshallerContext(Stream responseStream, bool maintainResponseBody, IWebResponseData responseData, bool isException, IRequestContext requestContext, bool requireResponseBody)
            : base(responseStream, maintainResponseBody, responseData, isException, requestContext)
        {
            _requireResponseBody = requireResponseBody;

            // A body with Content-Length 0 is normally skipped without being parsed. When the body is
            // required, clear the flag so the unmarshaller reads it and Read() can report the missing
            // root element instead of silently returning an empty 200 OK response.
            if (requireResponseBody && IsEmptyResponse && responseData != null && responseData.StatusCode == HttpStatusCode.OK)
            {
                IsEmptyResponse = false;
            }
        }

        /// <summary>
        /// True if this is an HTTP 200 response whose root element has not been read yet.
        /// </summary>
        private bool IsOkResponseWithoutRootElement =>
            _requireResponseBody &&
            !_checkedForErrorResponse &&
            this.ResponseData != null &&
            this.ResponseData.StatusCode == HttpStatusCode.OK;

        /// <summary>
        /// Reads to the next node in the XML document, and updates the context accordingly.
        /// If node is RequestId, reads the contents and stores in RequestId property.
        /// </summary>
        /// <returns>
        /// True if a node was read, false if there are no more elements to read./
        /// </returns>
        public override bool Read()
        {
            bool result;
            try
            {
                result = base.Read();
            }
            catch (XmlException e) when (IsOkResponseWithoutRootElement)
            {
                // The reader throws "Root element is missing." when the body is empty or contains
                // only an XML declaration. S3 can report an error in the body of a 200 OK response,
                // so a body without a root element cannot be treated as a successful response.
                throw CreateMissingRootElementException(e);
            }

            if (this.ResponseData.StatusCode == HttpStatusCode.OK &&
                !_checkedForErrorResponse)
            {
                // Check for top level XML element "Error".
                // Few S3 operations like CopyObject, CopyPart and CompleteMultipartUpload
                // can return an HTTP 200 response with an error element.
                if (this.IsStartElement)
                {
                    if (this.TestExpression("Error", 1))
                    {
                        var errorResponse = new Amazon.S3.Model.Internal.MarshallTransformations.S3ErrorResponseUnmarshaller().Unmarshall(this);

                        var s3Exception = new Amazon.S3.AmazonS3Exception(
                            errorResponse.Message, null, errorResponse.Type, errorResponse.Code,
                            errorResponse.RequestId, this.ResponseData.StatusCode, errorResponse.Id2, errorResponse.AmzCfId);
                        s3Exception.Region = errorResponse.Region;

                        throw s3Exception;
                    }
                    _checkedForErrorResponse = true;
                }
                else if (!result && IsOkResponseWithoutRootElement)
                {
                    // The document ended before any element was read.
                    throw CreateMissingRootElementException(null);
                }
            }
            return result;
        }

        private AmazonS3Exception CreateMissingRootElementException(Exception innerException)
        {
            var responseData = this.ResponseData;
            return new AmazonS3Exception(
                "S3 returned an HTTP 200 OK response whose body does not contain a root XML element. " +
                "S3 can report an error in the body of a 200 OK response, so this response cannot be treated as successful.",
                innerException,
                ErrorType.Unknown,
                "EmptyResponse",
                responseData.GetHeaderValue(HeaderKeys.XAmzRequestIdHeader),
                responseData.StatusCode,
                responseData.GetHeaderValue(HeaderKeys.XAmzId2Header),
                responseData.GetHeaderValue(HeaderKeys.XAmzCloudFrontIdHeader));
        }
    }
}
