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

using Amazon.RpcCborDataPlane.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Formats.Cbor;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.RpcCborDataPlane.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for AttributeValue Object
    /// </summary>
    public partial class AttributeValueUnmarshaller : ICborUnmarshaller<AttributeValue, CborUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public AttributeValue Unmarshall(CborUnmarshallerContext context)
        {
            var unmarshalledObject = new AttributeValue();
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
                    case "B":
                        context.AddPathSegment("B");
                        unmarshalledObject.B = CborMemoryStreamUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "BOOL":
                        context.AddPathSegment("BOOL");
                        unmarshalledObject.BOOL = CborNullableBoolUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "BS":
                        context.AddPathSegment("BS");
                        unmarshalledObject.BS = new CborListUnmarshaller<MemoryStream, CborMemoryStreamUnmarshaller>(CborMemoryStreamUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "L":
                        context.AddPathSegment("L");
                        unmarshalledObject.L = new CborListUnmarshaller<AttributeValue, AttributeValueUnmarshaller>(AttributeValueUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "M":
                        context.AddPathSegment("M");
                        unmarshalledObject.M = new CborDictionaryUnmarshaller<string, AttributeValue, CborStringUnmarshaller, AttributeValueUnmarshaller>(CborStringUnmarshaller.Instance, AttributeValueUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "N":
                        context.AddPathSegment("N");
                        unmarshalledObject.N = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "NS":
                        context.AddPathSegment("NS");
                        unmarshalledObject.NS = new CborListUnmarshaller<string, CborStringUnmarshaller>(CborStringUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "NULL":
                        context.AddPathSegment("NULL");
                        unmarshalledObject.NULL = CborNullableBoolUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "S":
                        context.AddPathSegment("S");
                        unmarshalledObject.S = CborStringUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "SS":
                        context.AddPathSegment("SS");
                        unmarshalledObject.SS = new CborListUnmarshaller<string, CborStringUnmarshaller>(CborStringUnmarshaller.Instance).Unmarshall(context);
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

        private static AttributeValueUnmarshaller _instance = new AttributeValueUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static AttributeValueUnmarshaller Instance => _instance;
    }
}
