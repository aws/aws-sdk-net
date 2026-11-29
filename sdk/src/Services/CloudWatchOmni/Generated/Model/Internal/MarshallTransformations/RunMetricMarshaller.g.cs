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
    /// RunMetric Marshaller
    /// </summary>
    public partial class RunMetricMarshaller : IRequestMarshaller<RunMetric, CborMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(RunMetric requestObject, CborMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetEvaluatorAverage())
            {
                context.Writer.WriteTextString("evaluatorAverage");
                context.Writer.WriteStartMap(null);

                var marshaller = EvaluatorRefMarshaller.Instance;
                marshaller.Marshall(requestObject.EvaluatorAverage, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetFixedCases())
            {
                context.Writer.WriteTextString("fixedCases");
                context.Writer.WriteStartMap(null);

                var marshaller = UnitMarshaller.Instance;
                marshaller.Marshall(requestObject.FixedCases, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetNotScoredRate())
            {
                context.Writer.WriteTextString("notScoredRate");
                context.Writer.WriteStartMap(null);

                var marshaller = UnitMarshaller.Instance;
                marshaller.Marshall(requestObject.NotScoredRate, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetPassRate())
            {
                context.Writer.WriteTextString("passRate");
                context.Writer.WriteStartMap(null);

                var marshaller = UnitMarshaller.Instance;
                marshaller.Marshall(requestObject.PassRate, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetRegressedCases())
            {
                context.Writer.WriteTextString("regressedCases");
                context.Writer.WriteStartMap(null);

                var marshaller = UnitMarshaller.Instance;
                marshaller.Marshall(requestObject.RegressedCases, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetRegressedScores())
            {
                context.Writer.WriteTextString("regressedScores");
                context.Writer.WriteStartMap(null);

                var marshaller = UnitMarshaller.Instance;
                marshaller.Marshall(requestObject.RegressedScores, context);

                context.Writer.WriteEndMap();
            }

            if (requestObject.IsSetUnpairedCaseRate())
            {
                context.Writer.WriteTextString("unpairedCaseRate");
                context.Writer.WriteStartMap(null);

                var marshaller = UnitMarshaller.Instance;
                marshaller.Marshall(requestObject.UnpairedCaseRate, context);

                context.Writer.WriteEndMap();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static RunMetricMarshaller Instance = new RunMetricMarshaller();
    }
}
