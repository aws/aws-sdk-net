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

using Amazon.RestXmlDataPlane.Model;
#pragma warning disable CS0612,CS0618

namespace Amazon.RestXmlDataPlane.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PutMetricData Request Marshaller
    /// </summary>
    public partial class PutMetricDataRequestMarshaller : IMarshaller<IRequest, PutMetricDataRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutMetricDataRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutMetricDataRequest publicRequest)
        {
            var request = new DefaultRequest(publicRequest, "Amazon.RestXmlDataPlane");
            PreMarshallCustomization(request, publicRequest);
            request.HttpMethod = "POST";

            request.ResourcePath = "/PutMetricData";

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
                context.Writer.WriteStartElement("PutMetricDataInput", "https://awsrestxmldataplane.amazonaws.com");
                if (publicRequest.IsSetEntityMetricData())
                {
                    var publicRequestEntityMetricData = publicRequest.EntityMetricData;
                    context.Writer.WriteStartElement("EntityMetricData");
                    foreach (var publicRequestEntityMetricDataValue in publicRequestEntityMetricData)
                    {
                        if (publicRequestEntityMetricDataValue != null)
                        {
                            context.Writer.WriteStartElement("member");
                            EntityMetricDatumMarshaller.Instance.Marshall(publicRequestEntityMetricDataValue, context);
                            context.Writer.WriteEndElement();
                        }
                    }
                    context.Writer.WriteEndElement();
                }
                if (publicRequest.IsSetMetricData())
                {
                    var publicRequestMetricData = publicRequest.MetricData;
                    context.Writer.WriteStartElement("MetricData");
                    foreach (var publicRequestMetricDataValue in publicRequestMetricData)
                    {
                        if (publicRequestMetricDataValue != null)
                        {
                            context.Writer.WriteStartElement("member");
                            MetricDatumMarshaller.Instance.Marshall(publicRequestMetricDataValue, context);
                            context.Writer.WriteEndElement();
                        }
                    }
                    context.Writer.WriteEndElement();
                }
                if (publicRequest.IsSetNamespace())
                {
                    context.Writer.WriteElementString("Namespace", StringUtils.FromString(publicRequest.Namespace));
                }
                if (publicRequest.IsSetStrictEntityValidation())
                {
                    context.Writer.WriteElementString("StrictEntityValidation", StringUtils.FromBool(publicRequest.StrictEntityValidation.Value));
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
                request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "1999-12-31";
            }
            catch (EncoderFallbackException e)
            {
                throw new AmazonServiceException("Unable to marshall request to XML", e);
            }

            PostMarshallCustomization(request, publicRequest);
            return request;
        }

        private static readonly PutMetricDataRequestMarshaller _instance = new();

        internal static PutMetricDataRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutMetricDataRequestMarshaller Instance => _instance;

        partial void PostMarshallCustomization(DefaultRequest defaultRequest, PutMetricDataRequest publicRequest);
        partial void PreMarshallCustomization(DefaultRequest defaultRequest, PutMetricDataRequest publicRequest);
    }
}
