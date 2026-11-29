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
    /// Response Unmarshaller for VirtualEdgeNetworkGatewayRouteRibEntry Object
    /// </summary>
    public partial class VirtualEdgeNetworkGatewayRouteRibEntryUnmarshaller : IXmlUnmarshaller<VirtualEdgeNetworkGatewayRouteRibEntry, XmlUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public VirtualEdgeNetworkGatewayRouteRibEntry Unmarshall(XmlUnmarshallerContext context)
        {
            VirtualEdgeNetworkGatewayRouteRibEntry unmarshalledObject = new VirtualEdgeNetworkGatewayRouteRibEntry();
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
                    if (context.TestExpression("announcementTarget", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.AnnouncementTarget = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("asPathLength", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.AsPathLength = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("borderScope", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.BorderScope = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("filtered", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.Filtered = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("filteredReason", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.FilteredReason = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("internetScope", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.InternetScope = unmarshaller.Unmarshall(context);
                        continue;
                    }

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

                    if (context.TestExpression("localPref", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.LocalPref = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("med", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.Med = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("mtu", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.Mtu = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("origin", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.Origin = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("prependCount", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.PrependCount = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("routePreference", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.RoutePreference = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("status", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.Status = unmarshaller.Unmarshall(context);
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
                }
                else if (context.IsEndElement && context.CurrentDepth < originalDepth)
                {
                    return unmarshalledObject;
                }
            }

            return unmarshalledObject;
        }

        private static VirtualEdgeNetworkGatewayRouteRibEntryUnmarshaller _instance = new VirtualEdgeNetworkGatewayRouteRibEntryUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static VirtualEdgeNetworkGatewayRouteRibEntryUnmarshaller Instance => _instance;
    }
}
