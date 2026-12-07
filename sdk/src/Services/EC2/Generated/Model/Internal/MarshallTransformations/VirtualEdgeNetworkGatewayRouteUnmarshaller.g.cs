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

using Amazon.EC2.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
#pragma warning disable CS0612,CS0618

namespace Amazon.EC2.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for VirtualEdgeNetworkGatewayRoute Object
    /// </summary>
    public partial class VirtualEdgeNetworkGatewayRouteUnmarshaller : IXmlUnmarshaller<VirtualEdgeNetworkGatewayRoute, XmlUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public VirtualEdgeNetworkGatewayRoute Unmarshall(XmlUnmarshallerContext context)
        {
            VirtualEdgeNetworkGatewayRoute unmarshalledObject = new VirtualEdgeNetworkGatewayRoute();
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
                    if (context.TestExpression("ipv4DestinationCidrBlock", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.Ipv4DestinationCidrBlock = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ipv6DestinationCidrBlock", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.Ipv6DestinationCidrBlock = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("mtu", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.Mtu = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ownerId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.OwnerId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("reachabilityScopeSet/item", targetDepth))
                    {
                        if (unmarshalledObject.ReachabilityScopes == null)
                        {
                            unmarshalledObject.ReachabilityScopes = new List<string>();
                        }
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ReachabilityScopes.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("routePreference", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.RoutePreference = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("targetType", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.TargetType = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("targetSet/item", targetDepth))
                    {
                        if (unmarshalledObject.Targets == null)
                        {
                            unmarshalledObject.Targets = new List<VirtualEdgeNetworkGatewayRouteTarget>();
                        }
                        var unmarshaller = VirtualEdgeNetworkGatewayRouteTargetUnmarshaller.Instance;
                        unmarshalledObject.Targets.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("virtualEdgeNetworkGatewayRouteTableId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.VirtualEdgeNetworkGatewayRouteTableId = unmarshaller.Unmarshall(context);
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

        private static VirtualEdgeNetworkGatewayRouteUnmarshaller _instance = new VirtualEdgeNetworkGatewayRouteUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static VirtualEdgeNetworkGatewayRouteUnmarshaller Instance => _instance;
    }
}
