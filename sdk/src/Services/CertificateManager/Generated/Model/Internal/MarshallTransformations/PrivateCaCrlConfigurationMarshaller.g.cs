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
using System.Xml.Serialization;
using System.Text;
using System.IO;
using System.Net;
using Amazon.Runtime;
using Amazon.Runtime.Internal;

using Amazon.CertificateManager.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.CertificateManager.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PrivateCaCrlConfiguration Marshaller
    /// </summary>
    public partial class PrivateCaCrlConfigurationMarshaller : IRequestMarshaller<PrivateCaCrlConfiguration, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(PrivateCaCrlConfiguration requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetCrlDistributionPointExtensionConfiguration())
            {
                context.Writer.WritePropertyName("CrlDistributionPointExtensionConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = PrivateCaCrlDistributionPointExtensionConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.CrlDistributionPointExtensionConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetCrlType())
            {
                context.Writer.WritePropertyName("CrlType");
                context.Writer.WriteStringValue(requestObject.CrlType);
            }

            if (requestObject.IsSetCustomCname())
            {
                context.Writer.WritePropertyName("CustomCname");
                context.Writer.WriteStringValue(requestObject.CustomCname);
            }

            if (requestObject.IsSetCustomPath())
            {
                context.Writer.WritePropertyName("CustomPath");
                context.Writer.WriteStringValue(requestObject.CustomPath);
            }

            if (requestObject.IsSetEnabled())
            {
                context.Writer.WritePropertyName("Enabled");
                context.Writer.WriteBooleanValue(requestObject.Enabled.Value);
            }

            if (requestObject.IsSetExpirationInDays())
            {
                context.Writer.WritePropertyName("ExpirationInDays");
                context.Writer.WriteNumberValue(requestObject.ExpirationInDays.Value);
            }

            if (requestObject.IsSetS3ObjectAcl())
            {
                context.Writer.WritePropertyName("S3ObjectAcl");
                context.Writer.WriteStringValue(requestObject.S3ObjectAcl);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static PrivateCaCrlConfigurationMarshaller Instance = new PrivateCaCrlConfigurationMarshaller();
    }
}
