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

using Amazon.KiroAdmin.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Extensions.CborProtocol;
using Amazon.Extensions.CborProtocol.Internal;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.KiroAdmin.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ExternalIdentitySource Marshaller
    /// </summary>
    public partial class ExternalIdentitySourceMarshaller : IRequestMarshaller<ExternalIdentitySource, CborMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ExternalIdentitySource requestObject, CborMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetClientId())
            {
                context.Writer.WriteTextString("clientId");
                context.Writer.WriteTextString(requestObject.ClientId);
            }

            if (requestObject.IsSetIssuerUrl())
            {
                context.Writer.WriteTextString("issuerUrl");
                context.Writer.WriteTextString(requestObject.IssuerUrl);
            }

            if (requestObject.IsSetJitSubscriptionRoleArn())
            {
                context.Writer.WriteTextString("jitSubscriptionRoleArn");
                context.Writer.WriteTextString(requestObject.JitSubscriptionRoleArn);
            }

            if (requestObject.IsSetOidcClaimKeys())
            {
                context.Writer.WriteTextString("oidcClaimKeys");
                context.Writer.WriteStartMap(null);

                var marshaller = OIDCClaimKeysMarshaller.Instance;
                marshaller.Marshall(requestObject.OidcClaimKeys, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetSubscriptionStartType())
            {
                context.Writer.WriteTextString("subscriptionStartType");
                context.Writer.WriteTextString(requestObject.SubscriptionStartType);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ExternalIdentitySourceMarshaller Instance = new ExternalIdentitySourceMarshaller();
    }
}
