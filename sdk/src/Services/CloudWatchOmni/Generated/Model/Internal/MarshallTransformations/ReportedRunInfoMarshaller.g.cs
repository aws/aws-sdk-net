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
    /// ReportedRunInfo Marshaller
    /// </summary>
    public partial class ReportedRunInfoMarshaller : IRequestMarshaller<ReportedRunInfo, CborMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ReportedRunInfo requestObject, CborMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetControl())
            {
                context.Writer.WriteTextString("control");
                context.Writer.WriteStartMap(null);

                var marshaller = ControlSourceMarshaller.Instance;
                marshaller.Marshall(requestObject.Control, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetDataset())
            {
                context.Writer.WriteTextString("dataset");
                context.Writer.WriteStartMap(null);

                var marshaller = ExperimentRunDatasetMarshaller.Instance;
                marshaller.Marshall(requestObject.Dataset, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetDescription())
            {
                context.Writer.WriteTextString("description");
                context.Writer.WriteTextString(requestObject.Description);
            }

            if (requestObject.IsSetEvaluators())
            {
                context.Writer.WriteTextString("evaluators");
                context.Writer.WriteStartArray(requestObject.Evaluators.Count);
                foreach (var requestObjectEvaluatorsListValue in requestObject.Evaluators)
                {
                    context.Writer.WriteStartMap(null);

                    var marshaller = ExperimentEvaluatorMarshaller.Instance;
                    marshaller.Marshall(requestObjectEvaluatorsListValue, context);

                    context.Writer.WriteEndMap();
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetMetadata())
            {
                context.Writer.WriteTextString("metadata");
                context.Writer.WriteStartMap(null);
                foreach (var requestObjectMetadataKvp in requestObject.Metadata)
                {
                    context.Writer.WriteTextString(requestObjectMetadataKvp.Key);
                    var requestObjectMetadataValue = requestObjectMetadataKvp.Value;
                    context.Writer.WriteTextString(requestObjectMetadataValue);
                }
                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetProducer())
            {
                context.Writer.WriteTextString("producer");
                context.Writer.WriteStartMap(null);

                var marshaller = ExperimentProducerMarshaller.Instance;
                marshaller.Marshall(requestObject.Producer, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetRule())
            {
                context.Writer.WriteTextString("rule");
                context.Writer.WriteStartMap(null);

                var marshaller = ExperimentRuleMarshaller.Instance;
                marshaller.Marshall(requestObject.Rule, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetStartedAt())
            {
                context.Writer.WriteTextString("startedAt");
                context.Writer.WriteDateTime(requestObject.StartedAt.Value);
            }

            if (requestObject.IsSetTarget())
            {
                context.Writer.WriteTextString("target");
                context.Writer.WriteStartMap(null);

                var marshaller = TargetConfigMarshaller.Instance;
                marshaller.Marshall(requestObject.Target, context);

                context.Writer.WriteEndMap();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ReportedRunInfoMarshaller Instance = new ReportedRunInfoMarshaller();
    }
}
