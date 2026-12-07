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
    /// Response Unmarshaller for EvidenceMeasurement Object
    /// </summary>
    public partial class EvidenceMeasurementUnmarshaller : ICborUnmarshaller<EvidenceMeasurement, CborUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public EvidenceMeasurement Unmarshall(CborUnmarshallerContext context)
        {
            var unmarshalledObject = new EvidenceMeasurement();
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
                    case "baselineIsNew":
                        context.AddPathSegment("BaselineIsNew");
                        unmarshalledObject.BaselineIsNew = CborNullableBoolUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "currentValue":
                        context.AddPathSegment("CurrentValue");
                        unmarshalledObject.CurrentValue = CborNullableDoubleUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "expectedLower":
                        context.AddPathSegment("ExpectedLower");
                        unmarshalledObject.ExpectedLower = CborNullableDoubleUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "expectedUpper":
                        context.AddPathSegment("ExpectedUpper");
                        unmarshalledObject.ExpectedUpper = CborNullableDoubleUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "expectedValue":
                        context.AddPathSegment("ExpectedValue");
                        unmarshalledObject.ExpectedValue = CborNullableDoubleUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "periodMinutes":
                        context.AddPathSegment("PeriodMinutes");
                        unmarshalledObject.PeriodMinutes = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "quantity":
                        context.AddPathSegment("Quantity");
                        unmarshalledObject.Quantity = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "sampleCount":
                        context.AddPathSegment("SampleCount");
                        unmarshalledObject.SampleCount = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "statistic":
                        context.AddPathSegment("Statistic");
                        unmarshalledObject.Statistic = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "threshold":
                        context.AddPathSegment("Threshold");
                        unmarshalledObject.Threshold = CborNullableDoubleUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "transform":
                        context.AddPathSegment("Transform");
                        unmarshalledObject.Transform = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "unit":
                        context.AddPathSegment("Unit");
                        unmarshalledObject.Unit = CborStringUnmarshaller.Instance.Unmarshall(context);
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

        private static EvidenceMeasurementUnmarshaller _instance = new EvidenceMeasurementUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static EvidenceMeasurementUnmarshaller Instance => _instance;
    }
}
