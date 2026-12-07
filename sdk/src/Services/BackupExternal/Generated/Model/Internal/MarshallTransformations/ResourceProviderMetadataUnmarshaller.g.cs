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
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.BackupExternal.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for ResourceProviderMetadata Object
    /// </summary>
    public partial class ResourceProviderMetadataUnmarshaller : IJsonUnmarshaller<ResourceProviderMetadata, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public ResourceProviderMetadata Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new ResourceProviderMetadata();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("MssqlServer", targetDepth, ref reader))
                {
                    var unmarshaller = ResourceProviderMetadataForMssqlServerUnmarshaller.Instance;
                    unmarshalledObject.MssqlServer = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("NasShare", targetDepth, ref reader))
                {
                    var unmarshaller = ResourceProviderMetadataForNasShareUnmarshaller.Instance;
                    unmarshalledObject.NasShare = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("OracledbCluster", targetDepth, ref reader))
                {
                    var unmarshaller = ResourceProviderMetadataForOracledbClusterUnmarshaller.Instance;
                    unmarshalledObject.OracledbCluster = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("OracledbServer", targetDepth, ref reader))
                {
                    var unmarshaller = ResourceProviderMetadataForOracledbServerUnmarshaller.Instance;
                    unmarshalledObject.OracledbServer = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("ServerHost", targetDepth, ref reader))
                {
                    var unmarshaller = ResourceProviderMetadataForServerHostUnmarshaller.Instance;
                    unmarshalledObject.ServerHost = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("VmwareEsxi", targetDepth, ref reader))
                {
                    var unmarshaller = ResourceProviderMetadataForVmwareEsxiUnmarshaller.Instance;
                    unmarshalledObject.VmwareEsxi = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("VmwareVcenter", targetDepth, ref reader))
                {
                    var unmarshaller = ResourceProviderMetadataForVmwareVcenterUnmarshaller.Instance;
                    unmarshalledObject.VmwareVcenter = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static ResourceProviderMetadataUnmarshaller _instance = new ResourceProviderMetadataUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ResourceProviderMetadataUnmarshaller Instance => _instance;
    }
}
