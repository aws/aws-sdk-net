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

using Amazon.Assurance.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Formats.Cbor;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.Assurance.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for EvidenceSummary Object
    /// </summary>
    public partial class EvidenceSummaryUnmarshaller : ICborUnmarshaller<EvidenceSummary, CborUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public EvidenceSummary Unmarshall(CborUnmarshallerContext context)
        {
            var unmarshalledObject = new EvidenceSummary();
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
                    case "connectionType":
                        context.AddPathSegment("ConnectionType");
                        unmarshalledObject.ConnectionType = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "createdAt":
                        context.AddPathSegment("CreatedAt");
                        unmarshalledObject.CreatedAt = CborNullableDateTimeUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "evidenceId":
                        context.AddPathSegment("EvidenceId");
                        unmarshalledObject.EvidenceId = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "lastAutoAnalysisStartedAt":
                        context.AddPathSegment("LastAutoAnalysisStartedAt");
                        unmarshalledObject.LastAutoAnalysisStartedAt = CborNullableDateTimeUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "linkMode":
                        context.AddPathSegment("LinkMode");
                        unmarshalledObject.LinkMode = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "linkedControls":
                        context.AddPathSegment("LinkedControls");
                        unmarshalledObject.LinkedControls = new CborListUnmarshaller<ControlReferenceDetail, ControlReferenceDetailUnmarshaller>(ControlReferenceDetailUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "project":
                        context.AddPathSegment("Project");
                        unmarshalledObject.Project = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "purpose":
                        context.AddPathSegment("Purpose");
                        unmarshalledObject.Purpose = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "status":
                        context.AddPathSegment("Status");
                        unmarshalledObject.Status = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "title":
                        context.AddPathSegment("Title");
                        unmarshalledObject.Title = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "updatedAt":
                        context.AddPathSegment("UpdatedAt");
                        unmarshalledObject.UpdatedAt = CborNullableDateTimeUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "uploadedBy":
                        context.AddPathSegment("UploadedBy");
                        unmarshalledObject.UploadedBy = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "version":
                        context.AddPathSegment("Version");
                        unmarshalledObject.Version = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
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

        private static EvidenceSummaryUnmarshaller _instance = new EvidenceSummaryUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static EvidenceSummaryUnmarshaller Instance => _instance;
    }
}
