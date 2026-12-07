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

using Amazon.BackupExternal.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.BackupExternal.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ResourceProviderConfigurationForVmwareVcenter Marshaller
    /// </summary>
    public partial class ResourceProviderConfigurationForVmwareVcenterMarshaller : IRequestMarshaller<ResourceProviderConfigurationForVmwareVcenter, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ResourceProviderConfigurationForVmwareVcenter requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetEndpoint())
            {
                context.Writer.WritePropertyName("Endpoint");
                context.Writer.WriteStringValue(requestObject.Endpoint);
            }

            if (requestObject.IsSetMaxConcurrentStreamsPerDatastore())
            {
                context.Writer.WritePropertyName("MaxConcurrentStreamsPerDatastore");
                context.Writer.WriteNumberValue(requestObject.MaxConcurrentStreamsPerDatastore.Value);
            }

            if (requestObject.IsSetMaxConcurrentVmBackups())
            {
                context.Writer.WritePropertyName("MaxConcurrentVmBackups");
                context.Writer.WriteNumberValue(requestObject.MaxConcurrentVmBackups.Value);
            }

            if (requestObject.IsSetMinFreeDatastoreSpaceForBackupGB())
            {
                context.Writer.WritePropertyName("MinFreeDatastoreSpaceForBackupGB");
                if (StringUtils.IsSpecialDoubleValue(requestObject.MinFreeDatastoreSpaceForBackupGB.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.MinFreeDatastoreSpaceForBackupGB.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.MinFreeDatastoreSpaceForBackupGB.Value);
                }
            }

            if (requestObject.IsSetMinFreeDatastoreSpaceForBackupPercentage())
            {
                context.Writer.WritePropertyName("MinFreeDatastoreSpaceForBackupPercentage");
                if (StringUtils.IsSpecialDoubleValue(requestObject.MinFreeDatastoreSpaceForBackupPercentage.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.MinFreeDatastoreSpaceForBackupPercentage.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.MinFreeDatastoreSpaceForBackupPercentage.Value);
                }
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ResourceProviderConfigurationForVmwareVcenterMarshaller Instance = new ResourceProviderConfigurationForVmwareVcenterMarshaller();
    }
}
