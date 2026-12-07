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
    /// ResourceTargetConfigurations Marshaller
    /// </summary>
    public partial class ResourceTargetConfigurationsMarshaller : IRequestMarshaller<ResourceTargetConfigurations, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ResourceTargetConfigurations requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetMssqlDatabase())
            {
                context.Writer.WritePropertyName("MssqlDatabase");
                context.Writer.WriteStartObject();

                var marshaller = ResourceTargetConfigurationForMssqlDatabaseMarshaller.Instance;
                marshaller.Marshall(requestObject.MssqlDatabase, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetNasFilesystem())
            {
                context.Writer.WritePropertyName("NasFilesystem");
                context.Writer.WriteStartObject();

                var marshaller = ResourceTargetConfigurationForNasFilesystemMarshaller.Instance;
                marshaller.Marshall(requestObject.NasFilesystem, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetOracledbDatabase())
            {
                context.Writer.WritePropertyName("OracledbDatabase");
                context.Writer.WriteStartObject();

                var marshaller = ResourceTargetConfigurationForOracledbDatabaseMarshaller.Instance;
                marshaller.Marshall(requestObject.OracledbDatabase, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetServerFilesystem())
            {
                context.Writer.WritePropertyName("ServerFilesystem");
                context.Writer.WriteStartObject();

                var marshaller = ResourceTargetConfigurationForServerFilesystemMarshaller.Instance;
                marshaller.Marshall(requestObject.ServerFilesystem, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetVmwareVm())
            {
                context.Writer.WritePropertyName("VmwareVm");
                context.Writer.WriteStartObject();

                var marshaller = ResourceTargetConfigurationForVmwareVmMarshaller.Instance;
                marshaller.Marshall(requestObject.VmwareVm, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ResourceTargetConfigurationsMarshaller Instance = new ResourceTargetConfigurationsMarshaller();
    }
}
