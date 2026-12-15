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

using Amazon.Glue.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.Glue.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// DistributionData Marshaller
    /// </summary>
    public partial class DistributionDataMarshaller : IRequestMarshaller<DistributionData, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(DistributionData requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetBinEdges())
            {
                context.Writer.WritePropertyName("BinEdges");
                context.Writer.WriteStartArray();
                foreach (var requestObjectBinEdgesListValue in requestObject.BinEdges)
                {
                    context.Writer.WriteStringValue(requestObjectBinEdgesListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetCount())
            {
                context.Writer.WritePropertyName("Count");
                context.Writer.WriteStartArray();
                foreach (var requestObjectCountListValue in requestObject.Count)
                {
                    context.Writer.WriteNumberValue(requestObjectCountListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetDataType())
            {
                context.Writer.WritePropertyName("DataType");
                context.Writer.WriteStringValue(requestObject.DataType);
            }

            if (requestObject.IsSetNullCount())
            {
                context.Writer.WritePropertyName("NullCount");
                context.Writer.WriteNumberValue(requestObject.NullCount.Value);
            }

            if (requestObject.IsSetTailCount())
            {
                context.Writer.WritePropertyName("TailCount");
                context.Writer.WriteNumberValue(requestObject.TailCount.Value);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static DistributionDataMarshaller Instance = new DistributionDataMarshaller();
    }
}
