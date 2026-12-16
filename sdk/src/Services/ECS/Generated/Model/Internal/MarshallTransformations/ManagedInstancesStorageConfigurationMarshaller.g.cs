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

using Amazon.ECS.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.ECS.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ManagedInstancesStorageConfiguration Marshaller
    /// </summary>
    public partial class ManagedInstancesStorageConfigurationMarshaller : IRequestMarshaller<ManagedInstancesStorageConfiguration, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ManagedInstancesStorageConfiguration requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetIops())
            {
                context.Writer.WritePropertyName("iops");
                context.Writer.WriteNumberValue(requestObject.Iops.Value);
            }

            if (requestObject.IsSetStorageSizeGiB())
            {
                context.Writer.WritePropertyName("storageSizeGiB");
                context.Writer.WriteNumberValue(requestObject.StorageSizeGiB.Value);
            }

            if (requestObject.IsSetThroughputMiBps())
            {
                context.Writer.WritePropertyName("throughputMiBps");
                context.Writer.WriteNumberValue(requestObject.ThroughputMiBps.Value);
            }

            if (requestObject.IsSetVolumeType())
            {
                context.Writer.WritePropertyName("volumeType");
                context.Writer.WriteStringValue(requestObject.VolumeType);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ManagedInstancesStorageConfigurationMarshaller Instance = new ManagedInstancesStorageConfigurationMarshaller();
    }
}
