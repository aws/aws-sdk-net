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
using Amazon.Extensions.CborProtocol;
using Amazon.Extensions.CborProtocol.Internal;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.Context.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// AnyValue Marshaller
    /// </summary>
    public partial class AnyValueMarshaller : IRequestMarshaller<AnyValue, CborMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(AnyValue requestObject, CborMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetBoolListValue())
            {
                context.Writer.WriteTextString("boolListValue");
                context.Writer.WriteStartArray(requestObject.BoolListValue.Count);
                foreach (var requestObjectBoolListValueListValue in requestObject.BoolListValue)
                {
                    context.Writer.WriteBoolean(requestObjectBoolListValueListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetBoolValue())
            {
                context.Writer.WriteTextString("boolValue");
                context.Writer.WriteBoolean(requestObject.BoolValue.Value);
            }

            if (requestObject.IsSetDoubleListValue())
            {
                context.Writer.WriteTextString("doubleListValue");
                context.Writer.WriteStartArray(requestObject.DoubleListValue.Count);
                foreach (var requestObjectDoubleListValueListValue in requestObject.DoubleListValue)
                {
                    context.Writer.WriteOptimizedNumber(requestObjectDoubleListValueListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetDoubleValue())
            {
                context.Writer.WriteTextString("doubleValue");
                context.Writer.WriteOptimizedNumber(requestObject.DoubleValue.Value);
            }

            if (requestObject.IsSetFloatListValue())
            {
                context.Writer.WriteTextString("floatListValue");
                context.Writer.WriteStartArray(requestObject.FloatListValue.Count);
                foreach (var requestObjectFloatListValueListValue in requestObject.FloatListValue)
                {
                    context.Writer.WriteOptimizedNumber(requestObjectFloatListValueListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetFloatValue())
            {
                context.Writer.WriteTextString("floatValue");
                context.Writer.WriteOptimizedNumber(requestObject.FloatValue.Value);
            }

            if (requestObject.IsSetIntListValue())
            {
                context.Writer.WriteTextString("intListValue");
                context.Writer.WriteStartArray(requestObject.IntListValue.Count);
                foreach (var requestObjectIntListValueListValue in requestObject.IntListValue)
                {
                    context.Writer.WriteInt32(requestObjectIntListValueListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetIntValue())
            {
                context.Writer.WriteTextString("intValue");
                context.Writer.WriteInt32(requestObject.IntValue.Value);
            }

            if (requestObject.IsSetLongListValue())
            {
                context.Writer.WriteTextString("longListValue");
                context.Writer.WriteStartArray(requestObject.LongListValue.Count);
                foreach (var requestObjectLongListValueListValue in requestObject.LongListValue)
                {
                    context.Writer.WriteInt64(requestObjectLongListValueListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetLongValue())
            {
                context.Writer.WriteTextString("longValue");
                context.Writer.WriteInt64(requestObject.LongValue.Value);
            }

            if (requestObject.IsSetStringListValue())
            {
                context.Writer.WriteTextString("stringListValue");
                context.Writer.WriteStartArray(requestObject.StringListValue.Count);
                foreach (var requestObjectStringListValueListValue in requestObject.StringListValue)
                {
                    context.Writer.WriteTextString(requestObjectStringListValueListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetStringValue())
            {
                context.Writer.WriteTextString("stringValue");
                context.Writer.WriteTextString(requestObject.StringValue);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static AnyValueMarshaller Instance = new AnyValueMarshaller();
    }
}
