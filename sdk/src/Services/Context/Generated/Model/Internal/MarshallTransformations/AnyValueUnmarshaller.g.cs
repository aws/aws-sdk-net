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
    /// Response Unmarshaller for AnyValue Object
    /// </summary>
    public partial class AnyValueUnmarshaller : ICborUnmarshaller<AnyValue, CborUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public AnyValue Unmarshall(CborUnmarshallerContext context)
        {
            var unmarshalledObject = new AnyValue();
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
                    case "boolListValue":
                        context.AddPathSegment("BoolListValue");
                        unmarshalledObject.BoolListValue = new CborListUnmarshaller<bool, CborBoolUnmarshaller>(CborBoolUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "boolValue":
                        context.AddPathSegment("BoolValue");
                        unmarshalledObject.BoolValue = CborNullableBoolUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "doubleListValue":
                        context.AddPathSegment("DoubleListValue");
                        unmarshalledObject.DoubleListValue = new CborListUnmarshaller<double, CborDoubleUnmarshaller>(CborDoubleUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "doubleValue":
                        context.AddPathSegment("DoubleValue");
                        unmarshalledObject.DoubleValue = CborNullableDoubleUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "floatListValue":
                        context.AddPathSegment("FloatListValue");
                        unmarshalledObject.FloatListValue = new CborListUnmarshaller<float, CborFloatUnmarshaller>(CborFloatUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "floatValue":
                        context.AddPathSegment("FloatValue");
                        unmarshalledObject.FloatValue = CborNullableFloatUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "intListValue":
                        context.AddPathSegment("IntListValue");
                        unmarshalledObject.IntListValue = new CborListUnmarshaller<int, CborIntUnmarshaller>(CborIntUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "intValue":
                        context.AddPathSegment("IntValue");
                        unmarshalledObject.IntValue = CborNullableIntUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "longListValue":
                        context.AddPathSegment("LongListValue");
                        unmarshalledObject.LongListValue = new CborListUnmarshaller<long, CborLongUnmarshaller>(CborLongUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "longValue":
                        context.AddPathSegment("LongValue");
                        unmarshalledObject.LongValue = CborNullableLongUnmarshaller.Instance.Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "stringListValue":
                        context.AddPathSegment("StringListValue");
                        unmarshalledObject.StringListValue = new CborListUnmarshaller<string, CborStringUnmarshaller>(CborStringUnmarshaller.Instance).Unmarshall(context);
                        context.PopPathSegment();
                        break;

                    case "stringValue":
                        context.AddPathSegment("StringValue");
                        unmarshalledObject.StringValue = CborStringUnmarshaller.Instance.Unmarshall(context);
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

        private static AnyValueUnmarshaller _instance = new AnyValueUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static AnyValueUnmarshaller Instance => _instance;
    }
}
