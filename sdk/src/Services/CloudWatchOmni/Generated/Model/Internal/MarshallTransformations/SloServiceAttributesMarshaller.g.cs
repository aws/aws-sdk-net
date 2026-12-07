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

using Amazon.CloudWatchOmni.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Extensions.CborProtocol;
using Amazon.Extensions.CborProtocol.Internal;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.CloudWatchOmni.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// SloServiceAttributes Marshaller
    /// </summary>
    public partial class SloServiceAttributesMarshaller : IRequestMarshaller<SloServiceAttributes, CborMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(SloServiceAttributes requestObject, CborMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetCloudAccountId())
            {
                context.Writer.WriteTextString("cloudAccountId");
                context.Writer.WriteTextString(requestObject.CloudAccountId);
            }

            if (requestObject.IsSetCloudProvider())
            {
                context.Writer.WriteTextString("cloudProvider");
                context.Writer.WriteTextString(requestObject.CloudProvider);
            }

            if (requestObject.IsSetCloudRegion())
            {
                context.Writer.WriteTextString("cloudRegion");
                context.Writer.WriteTextString(requestObject.CloudRegion);
            }

            if (requestObject.IsSetDeploymentEnvironmentName())
            {
                context.Writer.WriteTextString("deploymentEnvironmentName");
                context.Writer.WriteTextString(requestObject.DeploymentEnvironmentName);
            }

            if (requestObject.IsSetServiceName())
            {
                context.Writer.WriteTextString("serviceName");
                context.Writer.WriteTextString(requestObject.ServiceName);
            }

            if (requestObject.IsSetServiceNamespace())
            {
                context.Writer.WriteTextString("serviceNamespace");
                context.Writer.WriteTextString(requestObject.ServiceNamespace);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static SloServiceAttributesMarshaller Instance = new SloServiceAttributesMarshaller();
    }
}
