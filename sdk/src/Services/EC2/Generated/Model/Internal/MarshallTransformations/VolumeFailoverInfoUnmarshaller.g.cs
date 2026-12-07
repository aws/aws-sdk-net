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
    /// Response Unmarshaller for VolumeFailoverInfo Object
    /// </summary>
    public partial class VolumeFailoverInfoUnmarshaller : IXmlUnmarshaller<VolumeFailoverInfo, XmlUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public VolumeFailoverInfo Unmarshall(XmlUnmarshallerContext context)
        {
            VolumeFailoverInfo unmarshalledObject = new VolumeFailoverInfo();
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
                    if (context.TestExpression("sourceActiveAvailabilityZone", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.SourceActiveAvailabilityZone = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("sourceActiveAvailabilityZoneId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.SourceActiveAvailabilityZoneId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("sourceStandbyAvailabilityZoneSet/item", targetDepth))
                    {
                        if (unmarshalledObject.SourceStandbyAvailabilityZones == null)
                        {
                            unmarshalledObject.SourceStandbyAvailabilityZones = new List<FailoverAvailabilityZone>();
                        }
                        var unmarshaller = FailoverAvailabilityZoneUnmarshaller.Instance;
                        unmarshalledObject.SourceStandbyAvailabilityZones.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("targetActiveAvailabilityZone", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.TargetActiveAvailabilityZone = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("targetActiveAvailabilityZoneId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.TargetActiveAvailabilityZoneId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("targetStandbyAvailabilityZoneSet/item", targetDepth))
                    {
                        if (unmarshalledObject.TargetStandbyAvailabilityZones == null)
                        {
                            unmarshalledObject.TargetStandbyAvailabilityZones = new List<FailoverAvailabilityZone>();
                        }
                        var unmarshaller = FailoverAvailabilityZoneUnmarshaller.Instance;
                        unmarshalledObject.TargetStandbyAvailabilityZones.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("volumeId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.VolumeId = unmarshaller.Unmarshall(context);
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

        private static VolumeFailoverInfoUnmarshaller _instance = new VolumeFailoverInfoUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static VolumeFailoverInfoUnmarshaller Instance => _instance;
    }
}
