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
    /// Response Unmarshaller for WorkloadIdentityOutboundSignerSummary Object
    /// </summary>
    public partial class WorkloadIdentityOutboundSignerSummaryUnmarshaller : IXmlUnmarshaller<WorkloadIdentityOutboundSignerSummary, XmlUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public WorkloadIdentityOutboundSignerSummary Unmarshall(XmlUnmarshallerContext context)
        {
            WorkloadIdentityOutboundSignerSummary unmarshalledObject = new WorkloadIdentityOutboundSignerSummary();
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
                    if (context.TestExpression("Configuration", targetDepth))
                    {
                        var unmarshaller = WorkloadIdentityOutboundSignerDetailConfigurationUnmarshaller.Instance;
                        unmarshalledObject.Configuration = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("DiscoveryExpirationTime", targetDepth))
                    {
                        var unmarshaller = NullableDateTimeUnmarshaller.Instance;
                        unmarshalledObject.DiscoveryExpirationTime = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("EndSigningTime", targetDepth))
                    {
                        var unmarshaller = NullableDateTimeUnmarshaller.Instance;
                        unmarshalledObject.EndSigningTime = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("SignerType", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.SignerType = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("SigningAlgorithm", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.SigningAlgorithm = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("StartSigningTime", targetDepth))
                    {
                        var unmarshaller = NullableDateTimeUnmarshaller.Instance;
                        unmarshalledObject.StartSigningTime = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("Status", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.Status = unmarshaller.Unmarshall(context);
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

        private static WorkloadIdentityOutboundSignerSummaryUnmarshaller _instance = new WorkloadIdentityOutboundSignerSummaryUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static WorkloadIdentityOutboundSignerSummaryUnmarshaller Instance => _instance;
    }
}
