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
    /// TraversalStrategy Marshaller
    /// </summary>
    public partial class TraversalStrategyMarshaller : IRequestMarshaller<TraversalStrategy, CborMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(TraversalStrategy requestObject, CborMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetDirection())
            {
                context.Writer.WriteTextString("direction");
                context.Writer.WriteTextString(requestObject.Direction);
            }

            if (requestObject.IsSetEdgeTypes())
            {
                context.Writer.WriteTextString("edgeTypes");
                context.Writer.WriteStartArray(requestObject.EdgeTypes.Count);
                foreach (var requestObjectEdgeTypesListValue in requestObject.EdgeTypes)
                {
                    context.Writer.WriteTextString(requestObjectEdgeTypesListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetMaxDepth())
            {
                context.Writer.WriteTextString("maxDepth");
                context.Writer.WriteInt32(requestObject.MaxDepth.Value);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static TraversalStrategyMarshaller Instance = new TraversalStrategyMarshaller();
    }
}
