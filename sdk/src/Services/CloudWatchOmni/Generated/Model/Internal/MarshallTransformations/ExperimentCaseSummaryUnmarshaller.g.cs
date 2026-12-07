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
    /// Response Unmarshaller for ExperimentCaseSummary Object
    /// </summary>
    public partial class ExperimentCaseSummaryUnmarshaller : ICborUnmarshaller<ExperimentCaseSummary, CborUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public ExperimentCaseSummary Unmarshall(CborUnmarshallerContext context)
        {
            var unmarshalledObject = new ExperimentCaseSummary();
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
                    case "casesDone":
                        context.AddPathSegment("CasesDone");
                        unmarshalledObject.CasesDone = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "casesReported":
                        context.AddPathSegment("CasesReported");
                        unmarshalledObject.CasesReported = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "casesTotal":
                        context.AddPathSegment("CasesTotal");
                        unmarshalledObject.CasesTotal = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "completed":
                        context.AddPathSegment("Completed");
                        unmarshalledObject.Completed = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "failed":
                        context.AddPathSegment("Failed");
                        unmarshalledObject.Failed = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "notRun":
                        context.AddPathSegment("NotRun");
                        unmarshalledObject.NotRun = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "notScored":
                        context.AddPathSegment("NotScored");
                        unmarshalledObject.NotScored = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "notScoredRate":
                        context.AddPathSegment("NotScoredRate");
                        unmarshalledObject.NotScoredRate = CborNullableDoubleUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "passRate":
                        context.AddPathSegment("PassRate");
                        unmarshalledObject.PassRate = CborNullableDoubleUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "passed":
                        context.AddPathSegment("Passed");
                        unmarshalledObject.Passed = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "targetError":
                        context.AddPathSegment("TargetError");
                        unmarshalledObject.TargetError = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "timedOut":
                        context.AddPathSegment("TimedOut");
                        unmarshalledObject.TimedOut = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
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

        private static ExperimentCaseSummaryUnmarshaller _instance = new ExperimentCaseSummaryUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ExperimentCaseSummaryUnmarshaller Instance => _instance;
    }
}
