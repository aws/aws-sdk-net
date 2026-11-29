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
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.CredentialBrokerControl.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for OAuthVendorConfigurationOutput Object
    /// </summary>
    public partial class OAuthVendorConfigurationOutputUnmarshaller : IJsonUnmarshaller<OAuthVendorConfigurationOutput, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public OAuthVendorConfigurationOutput Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new OAuthVendorConfigurationOutput();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("atlassianConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = AtlassianOAuthConfigurationOutputUnmarshaller.Instance;
                    unmarshalledObject.AtlassianConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("cognitoConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = CognitoOAuthConfigurationOutputUnmarshaller.Instance;
                    unmarshalledObject.CognitoConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("customConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = CustomOAuthConfigurationOutputUnmarshaller.Instance;
                    unmarshalledObject.CustomConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("githubConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = GithubOAuthConfigurationOutputUnmarshaller.Instance;
                    unmarshalledObject.GithubConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("googleConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = GoogleOAuthConfigurationOutputUnmarshaller.Instance;
                    unmarshalledObject.GoogleConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("linkedinConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = LinkedinOAuthConfigurationOutputUnmarshaller.Instance;
                    unmarshalledObject.LinkedinConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("microsoftConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = MicrosoftOAuthConfigurationOutputUnmarshaller.Instance;
                    unmarshalledObject.MicrosoftConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("oktaConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = OktaOAuthConfigurationOutputUnmarshaller.Instance;
                    unmarshalledObject.OktaConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("salesforceConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = SalesforceOAuthConfigurationOutputUnmarshaller.Instance;
                    unmarshalledObject.SalesforceConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("slackConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = SlackOAuthConfigurationOutputUnmarshaller.Instance;
                    unmarshalledObject.SlackConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static OAuthVendorConfigurationOutputUnmarshaller _instance = new OAuthVendorConfigurationOutputUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static OAuthVendorConfigurationOutputUnmarshaller Instance => _instance;
    }
}
