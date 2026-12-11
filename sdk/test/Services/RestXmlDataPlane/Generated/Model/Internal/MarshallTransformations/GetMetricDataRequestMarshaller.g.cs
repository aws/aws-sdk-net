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
    /// GetMetricData Request Marshaller
    /// </summary>
    public partial class GetMetricDataRequestMarshaller : IMarshaller<IRequest, GetMetricDataRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((GetMetricDataRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(GetMetricDataRequest publicRequest)
        {
            var request = new DefaultRequest(publicRequest, "Amazon.RestXmlDataPlane");
            PreMarshallCustomization(request, publicRequest);
            request.HttpMethod = "POST";

            request.ResourcePath = "/GetMetricData";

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
                context.Writer.WriteStartElement("GetMetricDataInput", "https://awsrestxmldataplane.amazonaws.com");
                if (publicRequest.IsSetEndTime())
                {
                    context.Writer.WriteElementString("EndTime", StringUtils.FromDateTimeToISO8601WithOptionalMs(publicRequest.EndTime.Value));
                }
                if (publicRequest.IsSetLabelOptions())
                {
                    context.Writer.WriteStartElement("LabelOptions");
                    LabelOptionsMarshaller.Instance.Marshall(publicRequest.LabelOptions, context);
                    context.Writer.WriteEndElement();
                }
                if (publicRequest.IsSetMaxDatapoints())
                {
                    context.Writer.WriteElementString("MaxDatapoints", StringUtils.FromInt(publicRequest.MaxDatapoints.Value));
                }
                if (publicRequest.IsSetMetricDataQueries())
                {
                    var publicRequestMetricDataQueries = publicRequest.MetricDataQueries;
                    context.Writer.WriteStartElement("MetricDataQueries");
                    foreach (var publicRequestMetricDataQueriesValue in publicRequestMetricDataQueries)
                    {
                        if (publicRequestMetricDataQueriesValue != null)
                        {
                            context.Writer.WriteStartElement("member");
                            MetricDataQueryMarshaller.Instance.Marshall(publicRequestMetricDataQueriesValue, context);
                            context.Writer.WriteEndElement();
                        }
                    }
                    context.Writer.WriteEndElement();
                }
                if (publicRequest.IsSetNextToken())
                {
                    context.Writer.WriteElementString("NextToken", StringUtils.FromString(publicRequest.NextToken));
                }
                if (publicRequest.IsSetScanBy())
                {
                    context.Writer.WriteElementString("ScanBy", StringUtils.FromString(publicRequest.ScanBy));
                }
                if (publicRequest.IsSetStartTime())
                {
                    context.Writer.WriteElementString("StartTime", StringUtils.FromDateTimeToISO8601WithOptionalMs(publicRequest.StartTime.Value));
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

        private static readonly GetMetricDataRequestMarshaller _instance = new();

        internal static GetMetricDataRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static GetMetricDataRequestMarshaller Instance => _instance;

        partial void PostMarshallCustomization(DefaultRequest defaultRequest, GetMetricDataRequest publicRequest);
        partial void PreMarshallCustomization(DefaultRequest defaultRequest, GetMetricDataRequest publicRequest);
    }
}
