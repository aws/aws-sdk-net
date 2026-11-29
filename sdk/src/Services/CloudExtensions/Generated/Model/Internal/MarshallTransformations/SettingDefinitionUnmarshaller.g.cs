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

using Amazon.CloudExtensions.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.CloudExtensions.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for SettingDefinition Object
    /// </summary>
    public partial class SettingDefinitionUnmarshaller : IJsonUnmarshaller<SettingDefinition, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public SettingDefinition Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new SettingDefinition();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("array", targetDepth, ref reader))
                {
                    var unmarshaller = ArraySettingUnmarshaller.Instance;
                    unmarshalledObject.Array = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("boolean", targetDepth, ref reader))
                {
                    var unmarshaller = BooleanSettingUnmarshaller.Instance;
                    unmarshalledObject.Boolean = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("float", targetDepth, ref reader))
                {
                    var unmarshaller = FloatSettingUnmarshaller.Instance;
                    unmarshalledObject.Float = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("group", targetDepth, ref reader))
                {
                    var unmarshaller = GroupSettingUnmarshaller.Instance;
                    unmarshalledObject.Group = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("integer", targetDepth, ref reader))
                {
                    var unmarshaller = IntegerSettingUnmarshaller.Instance;
                    unmarshalledObject.Integer = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("string", targetDepth, ref reader))
                {
                    var unmarshaller = StringSettingUnmarshaller.Instance;
                    unmarshalledObject.String = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static SettingDefinitionUnmarshaller _instance = new SettingDefinitionUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static SettingDefinitionUnmarshaller Instance => _instance;
    }
}
