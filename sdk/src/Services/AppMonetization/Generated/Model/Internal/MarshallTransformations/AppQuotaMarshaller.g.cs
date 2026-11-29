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
    /// AppQuota Marshaller
    /// </summary>
    public partial class AppQuotaMarshaller : IRequestMarshaller<AppQuota, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(AppQuota requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetIncludedQuantity())
            {
                context.Writer.WritePropertyName("includedQuantity");
                context.Writer.WriteNumberValue(requestObject.IncludedQuantity.Value);
            }

            if (requestObject.IsSetMaxQuantity())
            {
                context.Writer.WritePropertyName("maxQuantity");
                context.Writer.WriteNumberValue(requestObject.MaxQuantity.Value);
            }

            if (requestObject.IsSetOveragePolicy())
            {
                context.Writer.WritePropertyName("overagePolicy");
                context.Writer.WriteStringValue(requestObject.OveragePolicy);
            }

            if (requestObject.IsSetOveragePrice())
            {
                context.Writer.WritePropertyName("overagePrice");
                context.Writer.WriteStartObject();

                var marshaller = PriceMarshaller.Instance;
                marshaller.Marshall(requestObject.OveragePrice, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetTieredOverage())
            {
                context.Writer.WritePropertyName("tieredOverage");
                context.Writer.WriteStartObject();

                var marshaller = TieredOverageMarshaller.Instance;
                marshaller.Marshall(requestObject.TieredOverage, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static AppQuotaMarshaller Instance = new AppQuotaMarshaller();
    }
}
