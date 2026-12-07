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
    /// OAuthVendorConfigurationInput Marshaller
    /// </summary>
    public partial class OAuthVendorConfigurationInputMarshaller : IRequestMarshaller<OAuthVendorConfigurationInput, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(OAuthVendorConfigurationInput requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAtlassianConfiguration())
            {
                context.Writer.WritePropertyName("atlassianConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = AtlassianOAuthConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.AtlassianConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetCognitoConfiguration())
            {
                context.Writer.WritePropertyName("cognitoConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = CognitoOAuthConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.CognitoConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetCustomConfiguration())
            {
                context.Writer.WritePropertyName("customConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = CustomOAuthConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.CustomConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetGithubConfiguration())
            {
                context.Writer.WritePropertyName("githubConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = GithubOAuthConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.GithubConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetGoogleConfiguration())
            {
                context.Writer.WritePropertyName("googleConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = GoogleOAuthConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.GoogleConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetLinkedinConfiguration())
            {
                context.Writer.WritePropertyName("linkedinConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = LinkedinOAuthConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.LinkedinConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetMicrosoftConfiguration())
            {
                context.Writer.WritePropertyName("microsoftConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = MicrosoftOAuthConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.MicrosoftConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetOktaConfiguration())
            {
                context.Writer.WritePropertyName("oktaConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = OktaOAuthConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.OktaConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetSalesforceConfiguration())
            {
                context.Writer.WritePropertyName("salesforceConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = SalesforceOAuthConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.SalesforceConfiguration, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetSlackConfiguration())
            {
                context.Writer.WritePropertyName("slackConfiguration");
                context.Writer.WriteStartObject();

                var marshaller = SlackOAuthConfigurationInputMarshaller.Instance;
                marshaller.Marshall(requestObject.SlackConfiguration, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static OAuthVendorConfigurationInputMarshaller Instance = new OAuthVendorConfigurationInputMarshaller();
    }
}
