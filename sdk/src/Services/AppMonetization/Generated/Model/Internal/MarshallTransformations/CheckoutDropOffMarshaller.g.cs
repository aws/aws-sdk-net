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
    /// CheckoutDropOff Marshaller
    /// </summary>
    public partial class CheckoutDropOffMarshaller : IRequestMarshaller<CheckoutDropOff, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(CheckoutDropOff requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetFlat())
            {
                context.Writer.WritePropertyName("flat");
                if (StringUtils.IsSpecialDoubleValue(requestObject.Flat.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.Flat.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.Flat.Value);
                }
            }

            if (requestObject.IsSetFreePlan())
            {
                context.Writer.WritePropertyName("freePlan");
                if (StringUtils.IsSpecialDoubleValue(requestObject.FreePlan.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.FreePlan.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.FreePlan.Value);
                }
            }

            if (requestObject.IsSetPerUse())
            {
                context.Writer.WritePropertyName("perUse");
                if (StringUtils.IsSpecialDoubleValue(requestObject.PerUse.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.PerUse.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.PerUse.Value);
                }
            }

            if (requestObject.IsSetTiered())
            {
                context.Writer.WritePropertyName("tiered");
                if (StringUtils.IsSpecialDoubleValue(requestObject.Tiered.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.Tiered.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.Tiered.Value);
                }
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static CheckoutDropOffMarshaller Instance = new CheckoutDropOffMarshaller();
    }
}
