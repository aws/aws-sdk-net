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
    /// Response Unmarshaller for Anomaly Object
    /// </summary>
    public partial class AnomalyUnmarshaller : ICborUnmarshaller<Anomaly, CborUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public Anomaly Unmarshall(CborUnmarshallerContext context)
        {
            var unmarshalledObject = new Anomaly();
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
                    case "anomalyId":
                        context.AddPathSegment("AnomalyId");
                        unmarshalledObject.AnomalyId = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "anomalyType":
                        context.AddPathSegment("AnomalyType");
                        unmarshalledObject.AnomalyType = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "cloudProvider":
                        context.AddPathSegment("CloudProvider");
                        unmarshalledObject.CloudProvider = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "description":
                        context.AddPathSegment("Description");
                        unmarshalledObject.Description = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "details":
                        context.AddPathSegment("Details");
                        unmarshalledObject.Details = new CborDictionaryUnmarshaller<string, string, CborStringUnmarshaller, CborStringUnmarshaller>(CborStringUnmarshaller.Instance, CborStringUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "evidenceSamples":
                        context.AddPathSegment("EvidenceSamples");
                        unmarshalledObject.EvidenceSamples = new CborListUnmarshaller<Evidence, EvidenceUnmarshaller>(EvidenceUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "firstSeenAt":
                        context.AddPathSegment("FirstSeenAt");
                        unmarshalledObject.FirstSeenAt = CborNullableDateTimeUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "lastSeenAt":
                        context.AddPathSegment("LastSeenAt");
                        unmarshalledObject.LastSeenAt = CborNullableDateTimeUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "nodeId":
                        context.AddPathSegment("NodeId");
                        unmarshalledObject.NodeId = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "nodeType":
                        context.AddPathSegment("NodeType");
                        unmarshalledObject.NodeType = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "occurrenceCount":
                        context.AddPathSegment("OccurrenceCount");
                        unmarshalledObject.OccurrenceCount = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "service":
                        context.AddPathSegment("Service");
                        unmarshalledObject.Service = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "severity":
                        context.AddPathSegment("Severity");
                        unmarshalledObject.Severity = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "signalType":
                        context.AddPathSegment("SignalType");
                        unmarshalledObject.SignalType = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "sourceAccountId":
                        context.AddPathSegment("SourceAccountId");
                        unmarshalledObject.SourceAccountId = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "sourceRegion":
                        context.AddPathSegment("SourceRegion");
                        unmarshalledObject.SourceRegion = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "title":
                        context.AddPathSegment("Title");
                        unmarshalledObject.Title = CborStringUnmarshaller.Instance.Unmarshall(context);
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

        private static AnomalyUnmarshaller _instance = new AnomalyUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static AnomalyUnmarshaller Instance => _instance;
    }
}
