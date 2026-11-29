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
    /// Response Unmarshaller for VerdictCheck Object
    /// </summary>
    public partial class VerdictCheckUnmarshaller : ICborUnmarshaller<VerdictCheck, CborUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public VerdictCheck Unmarshall(CborUnmarshallerContext context)
        {
            var unmarshalledObject = new VerdictCheck();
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
                    case "bound":
                        context.AddPathSegment("Bound");
                        unmarshalledObject.Bound = GateBoundUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "controlObserved":
                        context.AddPathSegment("ControlObserved");
                        unmarshalledObject.ControlObserved = CborNullableDoubleUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "decisive":
                        context.AddPathSegment("Decisive");
                        unmarshalledObject.Decisive = CborNullableBoolUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "delta":
                        context.AddPathSegment("Delta");
                        unmarshalledObject.Delta = CborNullableDoubleUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "metric":
                        context.AddPathSegment("Metric");
                        unmarshalledObject.Metric = RunMetricUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "observed":
                        context.AddPathSegment("Observed");
                        unmarshalledObject.Observed = CborNullableDoubleUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "observedByEvaluator":
                        context.AddPathSegment("ObservedByEvaluator");
                        unmarshalledObject.ObservedByEvaluator = new CborListUnmarshaller<EvaluatorCount, EvaluatorCountUnmarshaller>(EvaluatorCountUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "passed":
                        context.AddPathSegment("Passed");
                        unmarshalledObject.Passed = CborNullableBoolUnmarshaller.Instance.Unmarshall(context);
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

        private static VerdictCheckUnmarshaller _instance = new VerdictCheckUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static VerdictCheckUnmarshaller Instance => _instance;
    }
}
