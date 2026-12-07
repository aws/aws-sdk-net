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
    /// ExperimentCaseResult Marshaller
    /// </summary>
    public partial class ExperimentCaseResultMarshaller : IRequestMarshaller<ExperimentCaseResult, CborMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ExperimentCaseResult requestObject, CborMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetCaseId())
            {
                context.Writer.WriteTextString("caseId");
                context.Writer.WriteTextString(requestObject.CaseId);
            }

            if (requestObject.IsSetEvaluators())
            {
                context.Writer.WriteTextString("evaluators");
                context.Writer.WriteStartArray(requestObject.Evaluators.Count);
                foreach (var requestObjectEvaluatorsListValue in requestObject.Evaluators)
                {
                    context.Writer.WriteStartMap(null);

                    var marshaller = CaseEvaluatorResultMarshaller.Instance;
                    marshaller.Marshall(requestObjectEvaluatorsListValue, context);

                    context.Writer.WriteEndMap();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetExecutionStatus())
            {
                context.Writer.WriteTextString("executionStatus");
                context.Writer.WriteTextString(requestObject.ExecutionStatus);
            }

            if (requestObject.IsSetSessionId())
            {
                context.Writer.WriteTextString("sessionId");
                context.Writer.WriteTextString(requestObject.SessionId);
            }

            if (requestObject.IsSetStatusReason())
            {
                context.Writer.WriteTextString("statusReason");
                context.Writer.WriteTextString(requestObject.StatusReason);
            }

            if (requestObject.IsSetTurns())
            {
                context.Writer.WriteTextString("turns");
                context.Writer.WriteStartArray(requestObject.Turns.Count);
                foreach (var requestObjectTurnsListValue in requestObject.Turns)
                {
                    context.Writer.WriteStartMap(null);

                    var marshaller = CaseTurnMarshaller.Instance;
                    marshaller.Marshall(requestObjectTurnsListValue, context);

                    context.Writer.WriteEndMap();
                }
                context.Writer.WriteEndArray();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ExperimentCaseResultMarshaller Instance = new ExperimentCaseResultMarshaller();
    }
}
