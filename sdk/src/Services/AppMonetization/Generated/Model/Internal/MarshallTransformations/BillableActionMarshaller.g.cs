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
    /// BillableAction Marshaller
    /// </summary>
    public partial class BillableActionMarshaller : IRequestMarshaller<BillableAction, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(BillableAction requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetMinutesSaved())
            {
                context.Writer.WritePropertyName("minutesSaved");
                if (StringUtils.IsSpecialDoubleValue(requestObject.MinutesSaved.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.MinutesSaved.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.MinutesSaved.Value);
                }
            }

            if (requestObject.IsSetMoneySaved())
            {
                context.Writer.WritePropertyName("moneySaved");
                if (StringUtils.IsSpecialDoubleValue(requestObject.MoneySaved.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.MoneySaved.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.MoneySaved.Value);
                }
            }

            if (requestObject.IsSetName())
            {
                context.Writer.WritePropertyName("name");
                context.Writer.WriteStringValue(requestObject.Name);
            }

            if (requestObject.IsSetTypicalMonthlyUsage())
            {
                context.Writer.WritePropertyName("typicalMonthlyUsage");
                if (StringUtils.IsSpecialDoubleValue(requestObject.TypicalMonthlyUsage.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.TypicalMonthlyUsage.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.TypicalMonthlyUsage.Value);
                }
            }

            if (requestObject.IsSetUnit())
            {
                context.Writer.WritePropertyName("unit");
                context.Writer.WriteStringValue(requestObject.Unit);
            }

            if (requestObject.IsSetUnitCost())
            {
                context.Writer.WritePropertyName("unitCost");
                if (StringUtils.IsSpecialDoubleValue(requestObject.UnitCost.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.UnitCost.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.UnitCost.Value);
                }
            }

            if (requestObject.IsSetValuePerUse())
            {
                context.Writer.WritePropertyName("valuePerUse");
                if (StringUtils.IsSpecialDoubleValue(requestObject.ValuePerUse.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.ValuePerUse.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.ValuePerUse.Value);
                }
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static BillableActionMarshaller Instance = new BillableActionMarshaller();
    }
}
