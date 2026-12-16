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
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.BedrockAgentCoreControl.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for CustomOauth2ProviderConfigOutput Object
    /// </summary>
    public partial class CustomOauth2ProviderConfigOutputUnmarshaller : IJsonUnmarshaller<CustomOauth2ProviderConfigOutput, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public CustomOauth2ProviderConfigOutput Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new CustomOauth2ProviderConfigOutput();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("certificateConfigurations", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<CertificateConfiguration, CertificateConfigurationUnmarshaller>(CertificateConfigurationUnmarshaller.Instance);
                    unmarshalledObject.CertificateConfigurations = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("clientAuthenticationMethod", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.ClientAuthenticationMethod = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("clientId", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.ClientId = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("oauthDiscovery", targetDepth, ref reader))
                {
                    var unmarshaller = Oauth2DiscoveryUnmarshaller.Instance;
                    unmarshalledObject.OauthDiscovery = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("onBehalfOfTokenExchangeConfig", targetDepth, ref reader))
                {
                    var unmarshaller = OnBehalfOfTokenExchangeConfigTypeUnmarshaller.Instance;
                    unmarshalledObject.OnBehalfOfTokenExchangeConfig = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("privateEndpoint", targetDepth, ref reader))
                {
                    var unmarshaller = PrivateEndpointUnmarshaller.Instance;
                    unmarshalledObject.PrivateEndpoint = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("privateEndpointOverrides", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<PrivateEndpointOverride, PrivateEndpointOverrideUnmarshaller>(PrivateEndpointOverrideUnmarshaller.Instance);
                    unmarshalledObject.PrivateEndpointOverrides = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("privateKeyJwtConfig", targetDepth, ref reader))
                {
                    var unmarshaller = PrivateKeyJwtConfigUnmarshaller.Instance;
                    unmarshalledObject.PrivateKeyJwtConfig = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("tokenRefreshConfig", targetDepth, ref reader))
                {
                    var unmarshaller = TokenRefreshConfigTypeUnmarshaller.Instance;
                    unmarshalledObject.TokenRefreshConfig = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static CustomOauth2ProviderConfigOutputUnmarshaller _instance = new CustomOauth2ProviderConfigOutputUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CustomOauth2ProviderConfigOutputUnmarshaller Instance => _instance;
    }
}
