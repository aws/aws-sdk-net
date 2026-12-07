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
    /// Response Unmarshaller for LaunchTemplateInstanceSecondaryInterfaceSpecification Object
    /// </summary>
    public partial class LaunchTemplateInstanceSecondaryInterfaceSpecificationUnmarshaller : IXmlUnmarshaller<LaunchTemplateInstanceSecondaryInterfaceSpecification, XmlUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public LaunchTemplateInstanceSecondaryInterfaceSpecification Unmarshall(XmlUnmarshallerContext context)
        {
            LaunchTemplateInstanceSecondaryInterfaceSpecification unmarshalledObject = new LaunchTemplateInstanceSecondaryInterfaceSpecification();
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
                    if (context.TestExpression("deleteOnTermination", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.DeleteOnTermination = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("deviceIndex", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.DeviceIndex = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("enaQueueCount", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.EnaQueueCount = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("interfaceType", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.InterfaceType = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ipv6AddressCount", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.Ipv6AddressCount = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ipv6AddressSet/item", targetDepth))
                    {
                        if (unmarshalledObject.Ipv6Addresses == null)
                        {
                            unmarshalledObject.Ipv6Addresses = new List<LaunchTemplateSecondaryInterfaceIpv6Address>();
                        }
                        var unmarshaller = LaunchTemplateSecondaryInterfaceIpv6AddressUnmarshaller.Instance;
                        unmarshalledObject.Ipv6Addresses.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("networkCardIndex", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.NetworkCardIndex = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("privateIpAddressCount", targetDepth))
                    {
                        var unmarshaller = NullableIntUnmarshaller.Instance;
                        unmarshalledObject.PrivateIpAddressCount = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("privateIpAddressesSet/item", targetDepth))
                    {
                        if (unmarshalledObject.PrivateIpAddresses == null)
                        {
                            unmarshalledObject.PrivateIpAddresses = new List<SecondaryInterfacePrivateIpAddressSpecification>();
                        }
                        var unmarshaller = SecondaryInterfacePrivateIpAddressSpecificationUnmarshaller.Instance;
                        unmarshalledObject.PrivateIpAddresses.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("secondarySubnetId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.SecondarySubnetId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("vlanMode", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.VlanMode = unmarshaller.Unmarshall(context);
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

        private static LaunchTemplateInstanceSecondaryInterfaceSpecificationUnmarshaller _instance = new LaunchTemplateInstanceSecondaryInterfaceSpecificationUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static LaunchTemplateInstanceSecondaryInterfaceSpecificationUnmarshaller Instance => _instance;
    }
}
