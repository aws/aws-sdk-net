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

using Amazon.BedrockAgentCoreControl.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.BedrockAgentCoreControl.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// AmazonPayConfigurationInput Marshaller
    /// </summary>
    public partial class AmazonPayConfigurationInputMarshaller : IRequestMarshaller<AmazonPayConfigurationInput, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(AmazonPayConfigurationInput requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAmazonPayRegion())
            {
                context.Writer.WritePropertyName("amazonPayRegion");
                context.Writer.WriteStringValue(requestObject.AmazonPayRegion);
            }

            if (requestObject.IsSetAuthorizationToken())
            {
                context.Writer.WritePropertyName("authorizationToken");
                context.Writer.WriteStringValue(requestObject.AuthorizationToken);
            }

            if (requestObject.IsSetAuthorizationTokenConfig())
            {
                context.Writer.WritePropertyName("authorizationTokenConfig");
                context.Writer.WriteStartObject();

                var marshaller = SecretReferenceMarshaller.Instance;
                marshaller.Marshall(requestObject.AuthorizationTokenConfig, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetAuthorizationTokenSource())
            {
                context.Writer.WritePropertyName("authorizationTokenSource");
                context.Writer.WriteStringValue(requestObject.AuthorizationTokenSource);
            }

            if (requestObject.IsSetEnvironment())
            {
                context.Writer.WritePropertyName("environment");
                context.Writer.WriteStringValue(requestObject.Environment);
            }

            if (requestObject.IsSetMerchantId())
            {
                context.Writer.WritePropertyName("merchantId");
                context.Writer.WriteStringValue(requestObject.MerchantId);
            }

            if (requestObject.IsSetStoreId())
            {
                context.Writer.WritePropertyName("storeId");
                context.Writer.WriteStringValue(requestObject.StoreId);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static AmazonPayConfigurationInputMarshaller Instance = new AmazonPayConfigurationInputMarshaller();
    }
}
