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

using Amazon.IdentityManagement.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
#pragma warning disable CS0612,CS0618

namespace Amazon.IdentityManagement.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for WorkloadIdentityOutboundSigners Object
    /// </summary>
    public partial class WorkloadIdentityOutboundSignersUnmarshaller : IXmlUnmarshaller<WorkloadIdentityOutboundSigners, XmlUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public WorkloadIdentityOutboundSigners Unmarshall(XmlUnmarshallerContext context)
        {
            WorkloadIdentityOutboundSigners unmarshalledObject = new WorkloadIdentityOutboundSigners();
            int originalDepth = context.CurrentDepth;
            int targetDepth = originalDepth + 1;
            if (context.IsStartOfDocument)
            {
                targetDepth += 2;
            }

            while (context.Read())
            {
                if (context.IsStartElement || context.IsAttribute)
                {
                    if (context.TestExpression("BundleEndpointUrl", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.BundleEndpointUrl = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("Jwt/member", targetDepth))
                    {
                        if (unmarshalledObject.Jwt == null)
                        {
                            unmarshalledObject.Jwt = new List<WorkloadIdentityJwtOutboundSignerDetail>();
                        }
                        var unmarshaller = WorkloadIdentityJwtOutboundSignerDetailUnmarshaller.Instance;
                        unmarshalledObject.Jwt.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("OidcIssuerUri", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.OidcIssuerUri = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("X509/member", targetDepth))
                    {
                        if (unmarshalledObject.X509 == null)
                        {
                            unmarshalledObject.X509 = new List<WorkloadIdentityX509OutboundSignerDetail>();
                        }
                        var unmarshaller = WorkloadIdentityX509OutboundSignerDetailUnmarshaller.Instance;
                        unmarshalledObject.X509.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }
                }
                else if (context.IsEndElement && context.CurrentDepth < originalDepth)
                {
                    return unmarshalledObject;
                }
            }

            return unmarshalledObject;
        }

        private static WorkloadIdentityOutboundSignersUnmarshaller _instance = new WorkloadIdentityOutboundSignersUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static WorkloadIdentityOutboundSignersUnmarshaller Instance => _instance;
    }
}
