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

using Amazon.Continuum.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.Continuum.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// SupplyChainPolicyException Marshaller
    /// </summary>
    public partial class SupplyChainPolicyExceptionMarshaller : IRequestMarshaller<SupplyChainPolicyException, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(SupplyChainPolicyException requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetExpiresAt())
            {
                context.Writer.WritePropertyName("expiresAt");
                context.Writer.WriteStringValue(StringUtils.FromDateTimeToISO8601WithOptionalMs(requestObject.ExpiresAt));
            }

            if (requestObject.IsSetJustification())
            {
                context.Writer.WritePropertyName("justification");
                context.Writer.WriteStringValue(requestObject.Justification);
            }

            if (requestObject.IsSetName())
            {
                context.Writer.WritePropertyName("name");
                context.Writer.WriteStringValue(requestObject.Name);
            }

            if (requestObject.IsSetPackage())
            {
                context.Writer.WritePropertyName("package");
                context.Writer.WriteStartObject();

                var marshaller = PackageIdentityMarshaller.Instance;
                marshaller.Marshall(requestObject.Package, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetPolicyArn())
            {
                context.Writer.WritePropertyName("policyArn");
                context.Writer.WriteStringValue(requestObject.PolicyArn);
            }

            if (requestObject.IsSetRuleIds())
            {
                context.Writer.WritePropertyName("ruleIds");
                context.Writer.WriteStartArray();
                foreach (var requestObjectRuleIdsListValue in requestObject.RuleIds)
                {
                    context.Writer.WriteStringValue(requestObjectRuleIdsListValue);
                }
                context.Writer.WriteEndArray();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static SupplyChainPolicyExceptionMarshaller Instance = new SupplyChainPolicyExceptionMarshaller();
    }
}
