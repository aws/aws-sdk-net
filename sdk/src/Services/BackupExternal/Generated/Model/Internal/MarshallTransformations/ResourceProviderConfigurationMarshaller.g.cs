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
    /// ResourceProviderConfiguration Marshaller
    /// </summary>
    public partial class ResourceProviderConfigurationMarshaller : IRequestMarshaller<ResourceProviderConfiguration, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ResourceProviderConfiguration requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetMssqlServer())
            {
                context.Writer.WritePropertyName("MssqlServer");
                context.Writer.WriteStartObject();

                var marshaller = ResourceProviderConfigurationForMssqlServerMarshaller.Instance;
                marshaller.Marshall(requestObject.MssqlServer, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetNasShare())
            {
                context.Writer.WritePropertyName("NasShare");
                context.Writer.WriteStartObject();

                var marshaller = ResourceProviderConfigurationForNasShareMarshaller.Instance;
                marshaller.Marshall(requestObject.NasShare, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetOracledbCluster())
            {
                context.Writer.WritePropertyName("OracledbCluster");
                context.Writer.WriteStartObject();

                var marshaller = ResourceProviderConfigurationForOracledbClusterMarshaller.Instance;
                marshaller.Marshall(requestObject.OracledbCluster, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetOracledbServer())
            {
                context.Writer.WritePropertyName("OracledbServer");
                context.Writer.WriteStartObject();

                var marshaller = ResourceProviderConfigurationForOracledbServerMarshaller.Instance;
                marshaller.Marshall(requestObject.OracledbServer, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetServerHost())
            {
                context.Writer.WritePropertyName("ServerHost");
                context.Writer.WriteStartObject();

                var marshaller = ResourceProviderConfigurationForServerHostMarshaller.Instance;
                marshaller.Marshall(requestObject.ServerHost, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetVmwareEsxi())
            {
                context.Writer.WritePropertyName("VmwareEsxi");
                context.Writer.WriteStartObject();

                var marshaller = ResourceProviderConfigurationForVmwareEsxiMarshaller.Instance;
                marshaller.Marshall(requestObject.VmwareEsxi, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetVmwareVcenter())
            {
                context.Writer.WritePropertyName("VmwareVcenter");
                context.Writer.WriteStartObject();

                var marshaller = ResourceProviderConfigurationForVmwareVcenterMarshaller.Instance;
                marshaller.Marshall(requestObject.VmwareVcenter, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ResourceProviderConfigurationMarshaller Instance = new ResourceProviderConfigurationMarshaller();
    }
}
