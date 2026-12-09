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
    /// Response Unmarshaller for Image Object
    /// </summary>
    public partial class ImageUnmarshaller : IXmlUnmarshaller<Image, XmlUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public Image Unmarshall(XmlUnmarshallerContext context)
        {
            Image unmarshalledObject = new Image();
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
                    if (context.TestExpression("architecture", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.Architecture = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("blockDeviceMapping/item", targetDepth))
                    {
                        if (unmarshalledObject.BlockDeviceMappings == null)
                        {
                            unmarshalledObject.BlockDeviceMappings = new List<BlockDeviceMapping>();
                        }
                        var unmarshaller = BlockDeviceMappingUnmarshaller.Instance;
                        unmarshalledObject.BlockDeviceMappings.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("bootMode", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.BootMode = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("creationDate", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.CreationDate = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("deprecationTime", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.DeprecationTime = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("deregistrationProtection", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.DeregistrationProtection = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("description", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.Description = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("enaSupport", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.EnaSupport = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("freeTierEligible", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.FreeTierEligible = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("hypervisor", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.Hypervisor = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("imageAllowed", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.ImageAllowed = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("imageId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ImageId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("imageLocation", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ImageLocation = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("imageOwnerAlias", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ImageOwnerAlias = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("imageType", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ImageType = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("imageWatermarkSet/item", targetDepth))
                    {
                        if (unmarshalledObject.ImageWatermarks == null)
                        {
                            unmarshalledObject.ImageWatermarks = new List<ImageWatermark>();
                        }
                        var unmarshaller = ImageWatermarkUnmarshaller.Instance;
                        unmarshalledObject.ImageWatermarks.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("imdsSupport", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.ImdsSupport = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("instanceTypeSpecification", targetDepth))
                    {
                        var unmarshaller = InstanceTypeSpecificationUnmarshaller.Instance;
                        unmarshalledObject.InstanceTypeSpecification = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("kernelId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.KernelId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("lastLaunchedTime", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.LastLaunchedTime = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("name", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.Name = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("imageOwnerId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.OwnerId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ownerOrganizationPathSet/item", targetDepth))
                    {
                        if (unmarshalledObject.OwnerOrganizationPaths == null)
                        {
                            unmarshalledObject.OwnerOrganizationPaths = new List<OwnerOrganizationPath>();
                        }
                        var unmarshaller = OwnerOrganizationPathUnmarshaller.Instance;
                        unmarshalledObject.OwnerOrganizationPaths.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("platform", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.Platform = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("platformDetails", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.PlatformDetails = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("productCodes/item", targetDepth))
                    {
                        if (unmarshalledObject.ProductCodes == null)
                        {
                            unmarshalledObject.ProductCodes = new List<ProductCode>();
                        }
                        var unmarshaller = ProductCodeUnmarshaller.Instance;
                        unmarshalledObject.ProductCodes.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("isPublic", targetDepth))
                    {
                        var unmarshaller = NullableBoolUnmarshaller.Instance;
                        unmarshalledObject.Public = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("publicSsmParameterName", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.PublicSsmParameterName = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("ramdiskId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.RamdiskId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("rootDeviceName", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.RootDeviceName = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("rootDeviceType", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.RootDeviceType = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("scanResults", targetDepth))
                    {
                        var unmarshaller = ScanResultsUnmarshaller.Instance;
                        unmarshalledObject.ScanResults = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("sourceImageId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.SourceImageId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("sourceImageRegion", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.SourceImageRegion = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("sourceInstanceId", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.SourceInstanceId = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("sriovNetSupport", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.SriovNetSupport = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("imageState", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.State = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("stateReason", targetDepth))
                    {
                        var unmarshaller = StateReasonUnmarshaller.Instance;
                        unmarshalledObject.StateReason = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("tagSet/item", targetDepth))
                    {
                        if (unmarshalledObject.Tags == null)
                        {
                            unmarshalledObject.Tags = new List<Tag>();
                        }
                        var unmarshaller = TagUnmarshaller.Instance;
                        unmarshalledObject.Tags.Add(unmarshaller.Unmarshall(context));
                        continue;
                    }

                    if (context.TestExpression("tpmSupport", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.TpmSupport = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("usageOperation", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.UsageOperation = unmarshaller.Unmarshall(context);
                        continue;
                    }

                    if (context.TestExpression("virtualizationType", targetDepth))
                    {
                        var unmarshaller = StringUnmarshaller.Instance;
                        unmarshalledObject.VirtualizationType = unmarshaller.Unmarshall(context);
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

        private static ImageUnmarshaller _instance = new ImageUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ImageUnmarshaller Instance => _instance;
    }
}
