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
    /// CustomCharge Marshaller
    /// </summary>
    public partial class CustomChargeMarshaller : IRequestMarshaller<CustomCharge, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(CustomCharge requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAmount())
            {
                context.Writer.WritePropertyName("amount");
                context.Writer.WriteStringValue(requestObject.Amount);
            }

            if (requestObject.IsSetChargeId())
            {
                context.Writer.WritePropertyName("chargeId");
                context.Writer.WriteStringValue(requestObject.ChargeId);
            }

            if (requestObject.IsSetCurrency())
            {
                context.Writer.WritePropertyName("currency");
                context.Writer.WriteStringValue(requestObject.Currency);
            }

            if (requestObject.IsSetDescription())
            {
                context.Writer.WritePropertyName("description");
                context.Writer.WriteStringValue(requestObject.Description);
            }

            if (requestObject.IsSetMetricId())
            {
                context.Writer.WritePropertyName("metricId");
                context.Writer.WriteStringValue(requestObject.MetricId);
            }

            if (requestObject.IsSetTaxCode())
            {
                context.Writer.WritePropertyName("taxCode");
                context.Writer.WriteStringValue(requestObject.TaxCode);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static CustomChargeMarshaller Instance = new CustomChargeMarshaller();
    }
}
