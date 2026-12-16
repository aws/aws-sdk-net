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

using Amazon.Resiliencehubv2.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.Resiliencehubv2.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// TestTemplateActionInput Marshaller
    /// </summary>
    public partial class TestTemplateActionInputMarshaller : IRequestMarshaller<TestTemplateActionInput, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(TestTemplateActionInput requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetActionId())
            {
                context.Writer.WritePropertyName("actionId");
                context.Writer.WriteStringValue(requestObject.ActionId);
            }

            if (requestObject.IsSetActionName())
            {
                context.Writer.WritePropertyName("actionName");
                context.Writer.WriteStringValue(requestObject.ActionName);
            }

            if (requestObject.IsSetParameters())
            {
                context.Writer.WritePropertyName("parameters");
                context.Writer.WriteStartObject();
                foreach (var requestObjectParametersKvp in requestObject.Parameters)
                {
                    context.Writer.WritePropertyName(requestObjectParametersKvp.Key);
                    var requestObjectParametersValue = requestObjectParametersKvp.Value;
                    context.Writer.WriteStringValue(requestObjectParametersValue);
                }
                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetStartAfter())
            {
                context.Writer.WritePropertyName("startAfter");
                context.Writer.WriteStartArray();
                foreach (var requestObjectStartAfterListValue in requestObject.StartAfter)
                {
                    context.Writer.WriteStringValue(requestObjectStartAfterListValue);
                }
                context.Writer.WriteEndArray();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static TestTemplateActionInputMarshaller Instance = new TestTemplateActionInputMarshaller();
    }
}
