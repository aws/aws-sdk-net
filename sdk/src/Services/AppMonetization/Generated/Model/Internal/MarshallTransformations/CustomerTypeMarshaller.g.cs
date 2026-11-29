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
    /// CustomerType Marshaller
    /// </summary>
    public partial class CustomerTypeMarshaller : IRequestMarshaller<CustomerType, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(CustomerType requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetFeatureWeights())
            {
                context.Writer.WritePropertyName("featureWeights");
                context.Writer.WriteStartObject();
                foreach (var requestObjectFeatureWeightsKvp in requestObject.FeatureWeights)
                {
                    context.Writer.WritePropertyName(requestObjectFeatureWeightsKvp.Key);
                    var requestObjectFeatureWeightsValue = requestObjectFeatureWeightsKvp.Value;
                    context.Writer.WriteNumberValue(requestObjectFeatureWeightsValue);
                }
                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetName())
            {
                context.Writer.WritePropertyName("name");
                context.Writer.WriteStringValue(requestObject.Name);
            }

            if (requestObject.IsSetShare())
            {
                context.Writer.WritePropertyName("share");
                if (StringUtils.IsSpecialDoubleValue(requestObject.Share.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.Share.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.Share.Value);
                }
            }

            if (requestObject.IsSetUsageMultiplier())
            {
                context.Writer.WritePropertyName("usageMultiplier");
                if (StringUtils.IsSpecialDoubleValue(requestObject.UsageMultiplier.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.UsageMultiplier.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.UsageMultiplier.Value);
                }
            }

            if (requestObject.IsSetUsageSpread())
            {
                context.Writer.WritePropertyName("usageSpread");
                context.Writer.WriteStringValue(requestObject.UsageSpread);
            }

            if (requestObject.IsSetValuePerUseMultiplier())
            {
                context.Writer.WritePropertyName("valuePerUseMultiplier");
                if (StringUtils.IsSpecialDoubleValue(requestObject.ValuePerUseMultiplier.Value))
                {
                    context.Writer.WriteStringValue(StringUtils.FromSpecialDoubleValue(requestObject.ValuePerUseMultiplier.Value));
                }
                else
                {
                    context.Writer.WriteNumberValue(requestObject.ValuePerUseMultiplier.Value);
                }
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static CustomerTypeMarshaller Instance = new CustomerTypeMarshaller();
    }
}
