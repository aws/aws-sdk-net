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

using Amazon.MediaTailor.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.MediaTailor.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for Function Object
    /// </summary>
    public partial class FunctionUnmarshaller : IJsonUnmarshaller<Function, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public Function Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new Function();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("Arn", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.Arn = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("AwsServiceRequestConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = AwsServiceRequestConfigurationUnmarshaller.Instance;
                    unmarshalledObject.AwsServiceRequestConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("ConcurrentExecutorConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = ConcurrentExecutorConfigurationUnmarshaller.Instance;
                    unmarshalledObject.ConcurrentExecutorConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("CustomOutputConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = CustomOutputConfigurationUnmarshaller.Instance;
                    unmarshalledObject.CustomOutputConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("DashNodeProcessorConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = DashNodeProcessorConfigurationUnmarshaller.Instance;
                    unmarshalledObject.DashNodeProcessorConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("Description", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.Description = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("FunctionId", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.FunctionId = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("FunctionType", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.FunctionType = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("HlsTagProcessorConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = HlsTagProcessorConfigurationUnmarshaller.Instance;
                    unmarshalledObject.HlsTagProcessorConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("HttpRequestConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = HttpRequestConfigurationUnmarshaller.Instance;
                    unmarshalledObject.HttpRequestConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("SequentialExecutorConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = SequentialExecutorConfigurationUnmarshaller.Instance;
                    unmarshalledObject.SequentialExecutorConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("tags", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonDictionaryUnmarshaller<string, string, StringUnmarshaller, StringUnmarshaller>(StringUnmarshaller.Instance, StringUnmarshaller.Instance);
                    unmarshalledObject.Tags = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("VastRequestConfiguration", targetDepth, ref reader))
                {
                    var unmarshaller = VastRequestConfigurationUnmarshaller.Instance;
                    unmarshalledObject.VastRequestConfiguration = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static FunctionUnmarshaller _instance = new FunctionUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static FunctionUnmarshaller Instance => _instance;
    }
}
