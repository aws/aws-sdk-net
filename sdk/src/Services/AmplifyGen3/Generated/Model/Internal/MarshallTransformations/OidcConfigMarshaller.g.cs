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

using Amazon.AmplifyGen3.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.AmplifyGen3.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// OidcConfig Marshaller
    /// </summary>
    public partial class OidcConfigMarshaller : IRequestMarshaller<OidcConfig, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(OidcConfig requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAuthorizationEndpoint())
            {
                context.Writer.WritePropertyName("AuthorizationEndpoint");
                context.Writer.WriteStringValue(requestObject.AuthorizationEndpoint);
            }

            if (requestObject.IsSetAuthorizeRequestParams())
            {
                context.Writer.WritePropertyName("AuthorizeRequestParams");
                context.Writer.WriteStartObject();
                foreach (var requestObjectAuthorizeRequestParamsKvp in requestObject.AuthorizeRequestParams)
                {
                    context.Writer.WritePropertyName(requestObjectAuthorizeRequestParamsKvp.Key);
                    var requestObjectAuthorizeRequestParamsValue = requestObjectAuthorizeRequestParamsKvp.Value;
                    context.Writer.WriteStringValue(requestObjectAuthorizeRequestParamsValue);
                }
                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetClientId())
            {
                context.Writer.WritePropertyName("ClientId");
                context.Writer.WriteStringValue(requestObject.ClientId);
            }

            if (requestObject.IsSetClientSecret())
            {
                context.Writer.WritePropertyName("ClientSecret");
                context.Writer.WriteStringValue(requestObject.ClientSecret);
            }

            if (requestObject.IsSetGrantType())
            {
                context.Writer.WritePropertyName("GrantType");
                context.Writer.WriteStringValue(requestObject.GrantType);
            }

            if (requestObject.IsSetIssuerUrl())
            {
                context.Writer.WritePropertyName("IssuerUrl");
                context.Writer.WriteStringValue(requestObject.IssuerUrl);
            }

            if (requestObject.IsSetRefreshTokenStrategy())
            {
                context.Writer.WritePropertyName("RefreshTokenStrategy");
                context.Writer.WriteStringValue(requestObject.RefreshTokenStrategy);
            }

            if (requestObject.IsSetTokenEndpoint())
            {
                context.Writer.WritePropertyName("TokenEndpoint");
                context.Writer.WriteStringValue(requestObject.TokenEndpoint);
            }

            if (requestObject.IsSetTokenRequestParams())
            {
                context.Writer.WritePropertyName("TokenRequestParams");
                context.Writer.WriteStartObject();
                foreach (var requestObjectTokenRequestParamsKvp in requestObject.TokenRequestParams)
                {
                    context.Writer.WritePropertyName(requestObjectTokenRequestParamsKvp.Key);
                    var requestObjectTokenRequestParamsValue = requestObjectTokenRequestParamsKvp.Value;
                    context.Writer.WriteStringValue(requestObjectTokenRequestParamsValue);
                }
                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetTokenType())
            {
                context.Writer.WritePropertyName("TokenType");
                context.Writer.WriteStringValue(requestObject.TokenType);
            }

            if (requestObject.IsSetTokenValidations())
            {
                context.Writer.WritePropertyName("TokenValidations");
                context.Writer.WriteStartArray();
                foreach (var requestObjectTokenValidationsListValue in requestObject.TokenValidations)
                {
                    context.Writer.WriteStringValue(requestObjectTokenValidationsListValue);
                }
                context.Writer.WriteEndArray();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static OidcConfigMarshaller Instance = new OidcConfigMarshaller();
    }
}
