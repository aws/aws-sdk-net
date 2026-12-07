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

using Amazon.AppMonetization.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.AppMonetization.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// TieredOverage Marshaller
    /// </summary>
    public partial class TieredOverageMarshaller : IRequestMarshaller<TieredOverage, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(TieredOverage requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetSemantics())
            {
                context.Writer.WritePropertyName("semantics");
                context.Writer.WriteStringValue(requestObject.Semantics);
            }

            if (requestObject.IsSetTiers())
            {
                context.Writer.WritePropertyName("tiers");
                context.Writer.WriteStartArray();
                foreach (var requestObjectTiersListValue in requestObject.Tiers)
                {
                    context.Writer.WriteStartObject();

                    var marshaller = TierBandMarshaller.Instance;
                    marshaller.Marshall(requestObjectTiersListValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndArray();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static TieredOverageMarshaller Instance = new TieredOverageMarshaller();
    }
}
