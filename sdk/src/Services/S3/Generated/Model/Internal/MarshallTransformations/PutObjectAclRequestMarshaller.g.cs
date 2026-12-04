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

/*
 * Do not modify this file. This file is generated from the smithy.json service model.
 */
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

using Amazon.S3.Model;
#pragma warning disable CS0612,CS0618

namespace Amazon.S3.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PutObjectAcl Request Marshaller
    /// </summary>
    public partial class PutObjectAclRequestMarshaller : IMarshaller<IRequest, PutObjectAclRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutObjectAclRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutObjectAclRequest publicRequest)
        {
            var request = new DefaultRequest(publicRequest, "Amazon.S3");
            PreMarshallCustomization(request, publicRequest);
            request.HttpMethod = "PUT";

            if (publicRequest.IsSetACL())
            {
                request.Headers["x-amz-acl"] = publicRequest.ACL;
            }

            if (publicRequest.IsSetChecksumAlgorithm())
            {
                request.Headers["x-amz-sdk-checksum-algorithm"] = publicRequest.ChecksumAlgorithm;
            }

            if (publicRequest.IsSetContentMD5())
            {
                request.Headers["Content-MD5"] = publicRequest.ContentMD5;
            }

            if (publicRequest.IsSetExpectedBucketOwner())
            {
                request.Headers["x-amz-expected-bucket-owner"] = publicRequest.ExpectedBucketOwner;
            }

            if (publicRequest.IsSetGrantFullControl())
            {
                request.Headers["x-amz-grant-full-control"] = publicRequest.GrantFullControl;
            }

            if (publicRequest.IsSetGrantRead())
            {
                request.Headers["x-amz-grant-read"] = publicRequest.GrantRead;
            }

            if (publicRequest.IsSetGrantReadACP())
            {
                request.Headers["x-amz-grant-read-acp"] = publicRequest.GrantReadACP;
            }

            if (publicRequest.IsSetGrantWrite())
            {
                request.Headers["x-amz-grant-write"] = publicRequest.GrantWrite;
            }

            if (publicRequest.IsSetGrantWriteACP())
            {
                request.Headers["x-amz-grant-write-acp"] = publicRequest.GrantWriteACP;
            }

            if (publicRequest.IsSetRequestPayer())
            {
                request.Headers["x-amz-request-payer"] = publicRequest.RequestPayer;
            }

            if (!publicRequest.IsSetBucketName())
            {
                throw new AmazonS3Exception("Request object does not have required field BucketName set");
            }
            if (!publicRequest.IsSetKey())
            {
                throw new AmazonS3Exception("Request object does not have required field Key set");
            }
            request.AddPathResource("{Key+}", StringUtils.FromString(publicRequest.Key));

            request.AddSubResource("acl");
            request.ResourcePath = "/{Key+}";

            if (publicRequest.IsSetVersionId())
            {
                request.Parameters.Add("versionId", StringUtils.FromString(publicRequest.VersionId));
            }

#if !NETFRAMEWORK
            request.ContentStream = new PooledContentStream();
            var bufferTextWriter = new XMLEncodedBufferTextWriter(((PooledContentStream)request.ContentStream).BufferWriter);
            using (var xmlWriter = XmlWriter.Create(bufferTextWriter, new XmlWriterSettings() { Encoding = System.Text.Encoding.UTF8, OmitXmlDeclaration = true, NewLineHandling = NewLineHandling.Entitize }))
            {
#else
            var stringWriter = new XMLEncodedStringWriter(CultureInfo.InvariantCulture);
            using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings() { Encoding = System.Text.Encoding.UTF8, OmitXmlDeclaration = true, NewLineHandling = NewLineHandling.Entitize }))
            {
#endif
                var context = new XmlMarshallerContext(request, xmlWriter);
                if (publicRequest.IsSetAccessControlPolicy())
                {
                    context.Writer.WriteStartElement("AccessControlPolicy", "http://s3.amazonaws.com/doc/2006-03-01/");
                    S3AccessControlListMarshaller.Instance.Marshall(publicRequest.AccessControlPolicy, context);
                    context.Writer.WriteEndElement();
                }
            }
            try
            {
#if NETFRAMEWORK
                string content = stringWriter.ToString();
                request.Content = System.Text.Encoding.UTF8.GetBytes(content);
#endif
                request.Headers["Content-Type"] = "application/xml";
                request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2006-03-01";
            }
            catch (EncoderFallbackException e)
            {
                throw new AmazonServiceException("Unable to marshall request to XML", e);
            }

            PostMarshallCustomization(request, publicRequest);

            ChecksumUtils.SetChecksumData(
                request,
                publicRequest.ChecksumAlgorithm,
                fallbackToMD5: false,
                isRequestChecksumRequired: true,
                headerName: "x-amz-sdk-checksum-algorithm"
            );
            request.UseQueryString = true;

            return request;
        }

        private static readonly PutObjectAclRequestMarshaller _instance = new();

        internal static PutObjectAclRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutObjectAclRequestMarshaller Instance => _instance;

        partial void PostMarshallCustomization(DefaultRequest defaultRequest, PutObjectAclRequest publicRequest);
        partial void PreMarshallCustomization(DefaultRequest defaultRequest, PutObjectAclRequest publicRequest);
    }
}
