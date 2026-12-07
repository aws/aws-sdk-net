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
    /// CORSRule Marshaller
    /// </summary>
    public partial class CORSRuleMarshaller : IRequestMarshaller<CORSRule, XmlMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(CORSRule requestObject, XmlMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAllowedHeaders())
            {
                var requestObjectAllowedHeaders = requestObject.AllowedHeaders;
                foreach (var requestObjectAllowedHeadersValue in requestObjectAllowedHeaders)
                {
                    context.Writer.WriteStartElement("AllowedHeader");
                    context.Writer.WriteValue(requestObjectAllowedHeadersValue);
                    context.Writer.WriteEndElement();
                }
            }
            if (requestObject.IsSetAllowedMethods())
            {
                var requestObjectAllowedMethods = requestObject.AllowedMethods;
                foreach (var requestObjectAllowedMethodsValue in requestObjectAllowedMethods)
                {
                    context.Writer.WriteStartElement("AllowedMethod");
                    context.Writer.WriteValue(requestObjectAllowedMethodsValue);
                    context.Writer.WriteEndElement();
                }
            }
            if (requestObject.IsSetAllowedOrigins())
            {
                var requestObjectAllowedOrigins = requestObject.AllowedOrigins;
                foreach (var requestObjectAllowedOriginsValue in requestObjectAllowedOrigins)
                {
                    context.Writer.WriteStartElement("AllowedOrigin");
                    context.Writer.WriteValue(requestObjectAllowedOriginsValue);
                    context.Writer.WriteEndElement();
                }
            }
            if (requestObject.IsSetExposeHeaders())
            {
                var requestObjectExposeHeaders = requestObject.ExposeHeaders;
                foreach (var requestObjectExposeHeadersValue in requestObjectExposeHeaders)
                {
                    context.Writer.WriteStartElement("ExposeHeader");
                    context.Writer.WriteValue(requestObjectExposeHeadersValue);
                    context.Writer.WriteEndElement();
                }
            }
            if (requestObject.IsSetId())
            {
                context.Writer.WriteElementString("ID", StringUtils.FromString(requestObject.Id));
            }
            if (requestObject.IsSetMaxAgeSeconds())
            {
                context.Writer.WriteElementString("MaxAgeSeconds", StringUtils.FromInt(requestObject.MaxAgeSeconds.Value));
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static CORSRuleMarshaller Instance = new CORSRuleMarshaller();
    }
}
