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

using Amazon.CredentialBrokerControl.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.CredentialBrokerControl.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// OAuthCredentialProviderConfigurationInput Marshaller
    /// </summary>
    public partial class OAuthCredentialProviderConfigurationInputMarshaller : IRequestMarshaller<OAuthCredentialProviderConfigurationInput, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(OAuthCredentialProviderConfigurationInput requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAllowedGrantTypes())
            {
                context.Writer.WritePropertyName("allowedGrantTypes");
                context.Writer.WriteStartArray();
                foreach (var requestObjectAllowedGrantTypesListValue in requestObject.AllowedGrantTypes)
                {
                    context.Writer.WriteStringValue(requestObjectAllowedGrantTypesListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetAllowedSessionBindingUrls())
            {
                context.Writer.WritePropertyName("allowedSessionBindingUrls");
                context.Writer.WriteStartArray();
                foreach (var requestObjectAllowedSessionBindingUrlsListValue in requestObject.AllowedSessionBindingUrls)
                {
                    context.Writer.WriteStringValue(requestObjectAllowedSessionBindingUrlsListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetProviderEncryptionConfiguration())
            {
                context.Writer.WritePropertyName("providerEncryptionConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = ProviderEncryptionConfigurationMarshaller.Instance;
                marshaller.Marshall(requestObject.ProviderEncryptionConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetVendorConfigurationInput())
            {
                context.Writer.WritePropertyName("vendorConfigurationInput");
                context.Writer.WriteStartObject();

                var marshaller = OAuthVendorConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.VendorConfigurationInput, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static OAuthCredentialProviderConfigurationInputMarshaller Instance = new OAuthCredentialProviderConfigurationInputMarshaller();
    }
}
