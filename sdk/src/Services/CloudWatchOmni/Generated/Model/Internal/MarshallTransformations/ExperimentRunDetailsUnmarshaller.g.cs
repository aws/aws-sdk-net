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
using System.Formats.Cbor;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.CloudWatchOmni.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for ExperimentRunDetails Object
    /// </summary>
    public partial class ExperimentRunDetailsUnmarshaller : ICborUnmarshaller<ExperimentRunDetails, CborUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public ExperimentRunDetails Unmarshall(CborUnmarshallerContext context)
        {
            var unmarshalledObject = new ExperimentRunDetails();
            if (context.IsEmptyResponse) return null;

            var reader = context.Reader;
            if (reader.PeekState() == CborReaderState.Null)
            {
                reader.ReadNull();
                return null;
            }

            reader.ReadStartMap();
            while (reader.PeekState() != CborReaderState.EndMap)
            {
                var propertyName = reader.ReadTextString();
                switch (propertyName)
                {
                    case "batchEvaluation":
                        context.AddPathSegment("BatchEvaluation");
                        unmarshalledObject.BatchEvaluation = BatchEvaluationProgressUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "caseRecordsWritten":
                        context.AddPathSegment("CaseRecordsWritten");
                        unmarshalledObject.CaseRecordsWritten = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "checks":
                        context.AddPathSegment("Checks");
                        unmarshalledObject.Checks = new CborListUnmarshaller<VerdictCheck, VerdictCheckUnmarshaller>(VerdictCheckUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "completedAt":
                        context.AddPathSegment("CompletedAt");
                        unmarshalledObject.CompletedAt = CborNullableDateTimeUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "control":
                        context.AddPathSegment("Control");
                        unmarshalledObject.Control = ControlSourceUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "controlRunId":
                        context.AddPathSegment("ControlRunId");
                        unmarshalledObject.ControlRunId = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "createdAt":
                        context.AddPathSegment("CreatedAt");
                        unmarshalledObject.CreatedAt = CborNullableDateTimeUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "dataset":
                        context.AddPathSegment("Dataset");
                        unmarshalledObject.Dataset = ExperimentRunDatasetUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "description":
                        context.AddPathSegment("Description");
                        unmarshalledObject.Description = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "evaluators":
                        context.AddPathSegment("Evaluators");
                        unmarshalledObject.Evaluators = new CborListUnmarshaller<ExperimentEvaluator, ExperimentEvaluatorUnmarshaller>(ExperimentEvaluatorUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "experimentId":
                        context.AddPathSegment("ExperimentId");
                        unmarshalledObject.ExperimentId = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "metadata":
                        context.AddPathSegment("Metadata");
                        unmarshalledObject.Metadata = new CborDictionaryUnmarshaller<string, string, CborStringUnmarshaller, CborStringUnmarshaller>(CborStringUnmarshaller.Instance, CborStringUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "metrics":
                        context.AddPathSegment("Metrics");
                        unmarshalledObject.Metrics = new CborListUnmarshaller<EvaluatorMetric, EvaluatorMetricUnmarshaller>(EvaluatorMetricUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "producer":
                        context.AddPathSegment("Producer");
                        unmarshalledObject.Producer = ExperimentProducerUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "producerPrincipal":
                        context.AddPathSegment("ProducerPrincipal");
                        unmarshalledObject.ProducerPrincipal = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "role":
                        context.AddPathSegment("Role");
                        unmarshalledObject.Role = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "rule":
                        context.AddPathSegment("Rule");
                        unmarshalledObject.Rule = ExperimentRuleUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "runId":
                        context.AddPathSegment("RunId");
                        unmarshalledObject.RunId = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "source":
                        context.AddPathSegment("Source");
                        unmarshalledObject.Source = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "startedAt":
                        context.AddPathSegment("StartedAt");
                        unmarshalledObject.StartedAt = CborNullableDateTimeUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "status":
                        context.AddPathSegment("Status");
                        unmarshalledObject.Status = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "statusDetail":
                        context.AddPathSegment("StatusDetail");
                        unmarshalledObject.StatusDetail = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "statusReason":
                        context.AddPathSegment("StatusReason");
                        unmarshalledObject.StatusReason = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "summary":
                        context.AddPathSegment("Summary");
                        unmarshalledObject.Summary = ExperimentCaseSummaryUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "target":
                        context.AddPathSegment("Target");
                        unmarshalledObject.Target = TargetConfigUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "targetRunId":
                        context.AddPathSegment("TargetRunId");
                        unmarshalledObject.TargetRunId = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "traceStats":
                        context.AddPathSegment("TraceStats");
                        unmarshalledObject.TraceStats = RunTraceStatsUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "updatedAt":
                        context.AddPathSegment("UpdatedAt");
                        unmarshalledObject.UpdatedAt = CborNullableDateTimeUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "verdict":
                        context.AddPathSegment("Verdict");
                        unmarshalledObject.Verdict = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "verdictReason":
                        context.AddPathSegment("VerdictReason");
                        unmarshalledObject.VerdictReason = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "verdictReasonCode":
                        context.AddPathSegment("VerdictReasonCode");
                        unmarshalledObject.VerdictReasonCode = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    default:
                        reader.SkipValue();
                        break;
                }
            }
            reader.ReadEndMap();
            return unmarshalledObject;
        }

        private static ExperimentRunDetailsUnmarshaller _instance = new ExperimentRunDetailsUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ExperimentRunDetailsUnmarshaller Instance => _instance;
    }
}
