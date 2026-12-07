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
    /// CostInputs Marshaller
    /// </summary>
    public partial class CostInputsMarshaller : IRequestMarshaller<CostInputs, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(CostInputs requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetFixedMonthlyCost())
            {
                context.Writer.WritePropertyName("fixedMonthlyCost");
                if (StringUtils.IsSpecialDoubleValue(requestObject.FixedMonthlyCost.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.FixedMonthlyCost.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.FixedMonthlyCost.Value);
                }
            }

            if (requestObject.IsSetMargins())
            {
                context.Writer.WritePropertyName("margins");
                context.Writer.WriteStartArray();
                foreach (var requestObjectMarginsListValue in requestObject.Margins)
                {
                    context.Writer.WriteNumberValue(requestObjectMarginsListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetSource())
            {
                context.Writer.WritePropertyName("source");
                context.Writer.WriteStringValue(requestObject.Source);
            }

            if (requestObject.IsSetUnknown())
            {
                context.Writer.WritePropertyName("unknown");
                context.Writer.WriteStartArray();
                foreach (var requestObjectUnknownListValue in requestObject.Unknown)
                {
                    context.Writer.WriteStringValue(requestObjectUnknownListValue);
                }
                context.Writer.WriteEndArray();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static CostInputsMarshaller Instance = new CostInputsMarshaller();
    }
}
