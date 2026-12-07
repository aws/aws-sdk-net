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
    /// RestoreObject Request Marshaller
    /// </summary>
    public partial class RestoreObjectRequestMarshaller : IMarshaller<IRequest, RestoreObjectRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((RestoreObjectRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(RestoreObjectRequest publicRequest)
        {
            var request = new DefaultRequest(publicRequest, "Amazon.S3");
            PreMarshallCustomization(request, publicRequest);
            request.HttpMethod = "POST";

            if (publicRequest.IsSetChecksumAlgorithm())
            {
                request.Headers["x-amz-sdk-checksum-algorithm"] = publicRequest.ChecksumAlgorithm;
            }

            if (publicRequest.IsSetExpectedBucketOwner())
            {
                request.Headers["x-amz-expected-bucket-owner"] = publicRequest.ExpectedBucketOwner;
            }

            if (publicRequest.IsSetRequestPayer())
            {
                request.Headers["x-amz-request-payer"] = publicRequest.RequestPayer;
            }

            if (string.IsNullOrEmpty(publicRequest.BucketName))
            {
                throw new System.ArgumentException("BucketName is a required property and must be set before making this call.", "RestoreObjectRequest.BucketName");
            }
            if (string.IsNullOrEmpty(publicRequest.Key))
            {
                throw new System.ArgumentException("Key is a required property and must be set before making this call.", "RestoreObjectRequest.Key");
            }
            request.AddPathResource("{Key+}", StringUtils.FromString(publicRequest.Key));

            request.AddSubResource("restore");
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
                context.Writer.WriteStartElement("RestoreRequest", "http://s3.amazonaws.com/doc/2006-03-01/");
                if (publicRequest.IsSetDays())
                {
                    context.Writer.WriteElementString("Days", StringUtils.FromInt(publicRequest.Days.Value));
                }
                if (publicRequest.IsSetDescription())
                {
                    context.Writer.WriteElementString("Description", StringUtils.FromString(publicRequest.Description));
                }
                if (publicRequest.IsSetOutputLocation())
                {
                    context.Writer.WriteStartElement("OutputLocation");
                    OutputLocationMarshaller.Instance.Marshall(publicRequest.OutputLocation, context);
                    context.Writer.WriteEndElement();
                }
                if (publicRequest.IsSetRestoreRequestType())
                {
                    context.Writer.WriteElementString("Type", StringUtils.FromString(publicRequest.RestoreRequestType));
                }
                if (publicRequest.IsSetRetrievalTier())
                {
                    context.Writer.WriteElementString("Tier", StringUtils.FromString(publicRequest.RetrievalTier));
                }
                if (publicRequest.IsSetSelectParameters())
                {
                    context.Writer.WriteStartElement("SelectParameters");
                    SelectParametersMarshaller.Instance.Marshall(publicRequest.SelectParameters, context);
                    context.Writer.WriteEndElement();
                }
                TierCustomMarshall(xmlWriter, publicRequest);
                context.Writer.WriteEndElement();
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
                isRequestChecksumRequired: false,
                headerName: "x-amz-sdk-checksum-algorithm"
            );
            request.UseQueryString = true;

            return request;
        }

        private static readonly RestoreObjectRequestMarshaller _instance = new();

        internal static RestoreObjectRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static RestoreObjectRequestMarshaller Instance => _instance;

        partial void PostMarshallCustomization(DefaultRequest defaultRequest, RestoreObjectRequest publicRequest);
        partial void PreMarshallCustomization(DefaultRequest defaultRequest, RestoreObjectRequest publicRequest);
    }
}
