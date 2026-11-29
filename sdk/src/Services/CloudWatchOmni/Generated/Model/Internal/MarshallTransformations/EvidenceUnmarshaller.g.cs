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
    /// Response Unmarshaller for Evidence Object
    /// </summary>
    public partial class EvidenceUnmarshaller : ICborUnmarshaller<Evidence, CborUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public Evidence Unmarshall(CborUnmarshallerContext context)
        {
            var unmarshalledObject = new Evidence();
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
                    case "detector":
                        context.AddPathSegment("Detector");
                        unmarshalledObject.Detector = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "endedAt":
                        context.AddPathSegment("EndedAt");
                        unmarshalledObject.EndedAt = CborNullableDateTimeUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "measurement":
                        context.AddPathSegment("Measurement");
                        unmarshalledObject.Measurement = EvidenceMeasurementUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "omittedContributors":
                        context.AddPathSegment("OmittedContributors");
                        unmarshalledObject.OmittedContributors = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "sampledFraction":
                        context.AddPathSegment("SampledFraction");
                        unmarshalledObject.SampledFraction = CborNullableDoubleUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "signalDetails":
                        context.AddPathSegment("SignalDetails");
                        unmarshalledObject.SignalDetails = EvidenceDetailsUnmarshaller.Instance.Unmarshall(context);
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

                    case "telemetrySamples":
                        context.AddPathSegment("TelemetrySamples");
                        unmarshalledObject.TelemetrySamples = new CborListUnmarshaller<TelemetrySample, TelemetrySampleUnmarshaller>(TelemetrySampleUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "topContributors":
                        context.AddPathSegment("TopContributors");
                        unmarshalledObject.TopContributors = new CborListUnmarshaller<TopContributor, TopContributorUnmarshaller>(TopContributorUnmarshaller.Instance).Unmarshall(context);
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

        private static EvidenceUnmarshaller _instance = new EvidenceUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static EvidenceUnmarshaller Instance => _instance;
    }
}
