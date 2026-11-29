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
    /// Comparable Marshaller
    /// </summary>
    public partial class ComparableMarshaller : IRequestMarshaller<Comparable, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(Comparable requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetCap())
            {
                context.Writer.WritePropertyName("cap");
                if (StringUtils.IsSpecialDoubleValue(requestObject.Cap.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.Cap.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.Cap.Value);
                }
            }

            if (requestObject.IsSetFeatures())
            {
                context.Writer.WritePropertyName("features");
                context.Writer.WriteStartObject();
                foreach (var requestObjectFeaturesKvp in requestObject.Features)
                {
                    context.Writer.WritePropertyName(requestObjectFeaturesKvp.Key);
                    var requestObjectFeaturesValue = requestObjectFeaturesKvp.Value;
                    context.Writer.WriteNumberValue(requestObjectFeaturesValue);
                }
                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetIncludedUnits())
            {
                context.Writer.WritePropertyName("includedUnits");
                if (StringUtils.IsSpecialDoubleValue(requestObject.IncludedUnits.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.IncludedUnits.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.IncludedUnits.Value);
                }
            }

            if (requestObject.IsSetMechanism())
            {
                context.Writer.WritePropertyName("mechanism");
                context.Writer.WriteStringValue(requestObject.Mechanism);
            }

            if (requestObject.IsSetName())
            {
                context.Writer.WritePropertyName("name");
                context.Writer.WriteStringValue(requestObject.Name);
            }

            if (requestObject.IsSetOverageRate())
            {
                context.Writer.WritePropertyName("overageRate");
                if (StringUtils.IsSpecialDoubleValue(requestObject.OverageRate.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.OverageRate.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.OverageRate.Value);
                }
            }

            if (requestObject.IsSetPrice())
            {
                context.Writer.WritePropertyName("price");
                context.Writer.WriteStartObject();

                var marshaller = PriceMarshaller.Instance;
                marshaller.Marshall(requestObject.Price, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetQuality())
            {
                context.Writer.WritePropertyName("quality");
                if (StringUtils.IsSpecialDoubleValue(requestObject.Quality.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.Quality.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.Quality.Value);
                }
            }

            if (requestObject.IsSetUrl())
            {
                context.Writer.WritePropertyName("url");
                context.Writer.WriteStringValue(requestObject.Url);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ComparableMarshaller Instance = new ComparableMarshaller();
    }
}
