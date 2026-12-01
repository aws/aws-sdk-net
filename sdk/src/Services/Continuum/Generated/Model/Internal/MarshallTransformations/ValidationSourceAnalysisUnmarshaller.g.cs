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

using Amazon.Continuum.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.Continuum.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for ValidationSourceAnalysis Object
    /// </summary>
    public partial class ValidationSourceAnalysisUnmarshaller : IJsonUnmarshaller<ValidationSourceAnalysis, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public ValidationSourceAnalysis Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new ValidationSourceAnalysis();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("diagram", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.Diagram = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("inferredEffect", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.InferredEffect = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("references", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<ValidationSourceReference, ValidationSourceReferenceUnmarshaller>(ValidationSourceReferenceUnmarshaller.Instance);
                    unmarshalledObject.References = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("summary", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.Summary = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static ValidationSourceAnalysisUnmarshaller _instance = new ValidationSourceAnalysisUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ValidationSourceAnalysisUnmarshaller Instance => _instance;
    }
}
