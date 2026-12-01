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

using Amazon.Context.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Formats.Cbor;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.Context.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for NeighborNode Object
    /// </summary>
    public partial class NeighborNodeUnmarshaller : ICborUnmarshaller<NeighborNode, CborUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public NeighborNode Unmarshall(CborUnmarshallerContext context)
        {
            var unmarshalledObject = new NeighborNode();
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
                    case "depth":
                        context.AddPathSegment("Depth");
                        unmarshalledObject.Depth = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "nodeId":
                        context.AddPathSegment("NodeId");
                        unmarshalledObject.NodeId = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "pathEdges":
                        context.AddPathSegment("PathEdges");
                        unmarshalledObject.PathEdges = new CborListUnmarshaller<PathEdge, PathEdgeUnmarshaller>(PathEdgeUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "properties":
                        context.AddPathSegment("Properties");
                        unmarshalledObject.Properties = new CborDictionaryUnmarshaller<string, AnyValue, CborStringUnmarshaller, AnyValueUnmarshaller>(CborStringUnmarshaller.Instance, AnyValueUnmarshaller.Instance).Unmarshall(context);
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

        private static NeighborNodeUnmarshaller _instance = new NeighborNodeUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static NeighborNodeUnmarshaller Instance => _instance;
    }
}
