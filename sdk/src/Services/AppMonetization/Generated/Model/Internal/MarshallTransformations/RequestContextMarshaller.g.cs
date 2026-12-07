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
    /// RequestContext Marshaller
    /// </summary>
    public partial class RequestContextMarshaller : IRequestMarshaller<RequestContext, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(RequestContext requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetCustomerTypeDescriptions())
            {
                context.Writer.WritePropertyName("customerTypeDescriptions");
                context.Writer.WriteStartObject();
                foreach (var requestObjectCustomerTypeDescriptionsKvp in requestObject.CustomerTypeDescriptions)
                {
                    context.Writer.WritePropertyName(requestObjectCustomerTypeDescriptionsKvp.Key);
                    var requestObjectCustomerTypeDescriptionsValue = requestObjectCustomerTypeDescriptionsKvp.Value;
                    context.Writer.WriteStringValue(requestObjectCustomerTypeDescriptionsValue);
                }
                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetExpectedUsersBasis())
            {
                context.Writer.WritePropertyName("expectedUsersBasis");
                context.Writer.WriteStringValue(requestObject.ExpectedUsersBasis);
            }

            if (requestObject.IsSetNonAwsCostsNote())
            {
                context.Writer.WritePropertyName("nonAwsCostsNote");
                context.Writer.WriteStringValue(requestObject.NonAwsCostsNote);
            }

            if (requestObject.IsSetUsageSources())
            {
                context.Writer.WritePropertyName("usageSources");
                context.Writer.WriteStartObject();
                foreach (var requestObjectUsageSourcesKvp in requestObject.UsageSources)
                {
                    context.Writer.WritePropertyName(requestObjectUsageSourcesKvp.Key);
                    var requestObjectUsageSourcesValue = requestObjectUsageSourcesKvp.Value;
                    context.Writer.WriteStringValue(requestObjectUsageSourcesValue);
                }
                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetValueBasis())
            {
                context.Writer.WritePropertyName("valueBasis");
                context.Writer.WriteStringValue(requestObject.ValueBasis);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static RequestContextMarshaller Instance = new RequestContextMarshaller();
    }
}
