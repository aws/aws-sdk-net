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
    /// PutBucketNotification Request Marshaller
    /// </summary>
    public partial class PutBucketNotificationRequestMarshaller : IMarshaller<IRequest, PutBucketNotificationRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutBucketNotificationRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutBucketNotificationRequest publicRequest)
        {
            var request = new DefaultRequest(publicRequest, "Amazon.S3");
            PreMarshallCustomization(request, publicRequest);
            request.HttpMethod = "PUT";

            if (publicRequest.IsSetExpectedBucketOwner())
            {
                request.Headers["x-amz-expected-bucket-owner"] = publicRequest.ExpectedBucketOwner;
            }

            if (publicRequest.IsSetSkipDestinationValidation())
            {
                request.Headers["x-amz-skip-destination-validation"] = StringUtils.FromBool(publicRequest.SkipDestinationValidation.Value);
            }

            if (string.IsNullOrEmpty(publicRequest.BucketName))
            {
                throw new System.ArgumentException("BucketName is a required property and must be set before making this call.", "PutBucketNotificationRequest.BucketName");
            }
            request.AddSubResource("notification");
            request.ResourcePath = "/";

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
                context.Writer.WriteStartElement("NotificationConfiguration", "http://s3.amazonaws.com/doc/2006-03-01/");
                if (publicRequest.IsSetEventBridgeConfiguration())
                {
                    context.Writer.WriteStartElement("EventBridgeConfiguration");
                    EventBridgeConfigurationMarshaller.Instance.Marshall(publicRequest.EventBridgeConfiguration, context);
                    context.Writer.WriteEndElement();
                }
                if (publicRequest.IsSetLambdaFunctionConfigurations())
                {
                    var publicRequestLambdaFunctionConfigurations = publicRequest.LambdaFunctionConfigurations;
                    foreach (var publicRequestLambdaFunctionConfigurationsValue in publicRequestLambdaFunctionConfigurations)
                    {
                        if (publicRequestLambdaFunctionConfigurationsValue != null)
                        {
                            context.Writer.WriteStartElement("CloudFunctionConfiguration");
                            LambdaFunctionConfigurationMarshaller.Instance.Marshall(publicRequestLambdaFunctionConfigurationsValue, context);
                            context.Writer.WriteEndElement();
                        }
                    }
                }
                if (publicRequest.IsSetQueueConfigurations())
                {
                    var publicRequestQueueConfigurations = publicRequest.QueueConfigurations;
                    foreach (var publicRequestQueueConfigurationsValue in publicRequestQueueConfigurations)
                    {
                        if (publicRequestQueueConfigurationsValue != null)
                        {
                            context.Writer.WriteStartElement("QueueConfiguration");
                            QueueConfigurationMarshaller.Instance.Marshall(publicRequestQueueConfigurationsValue, context);
                            context.Writer.WriteEndElement();
                        }
                    }
                }
                if (publicRequest.IsSetTopicConfigurations())
                {
                    var publicRequestTopicConfigurations = publicRequest.TopicConfigurations;
                    foreach (var publicRequestTopicConfigurationsValue in publicRequestTopicConfigurations)
                    {
                        if (publicRequestTopicConfigurationsValue != null)
                        {
                            context.Writer.WriteStartElement("TopicConfiguration");
                            TopicConfigurationMarshaller.Instance.Marshall(publicRequestTopicConfigurationsValue, context);
                            context.Writer.WriteEndElement();
                        }
                    }
                }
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
            return request;
        }

        private static readonly PutBucketNotificationRequestMarshaller _instance = new();

        internal static PutBucketNotificationRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutBucketNotificationRequestMarshaller Instance => _instance;

        partial void PostMarshallCustomization(DefaultRequest defaultRequest, PutBucketNotificationRequest publicRequest);
        partial void PreMarshallCustomization(DefaultRequest defaultRequest, PutBucketNotificationRequest publicRequest);
    }
}
