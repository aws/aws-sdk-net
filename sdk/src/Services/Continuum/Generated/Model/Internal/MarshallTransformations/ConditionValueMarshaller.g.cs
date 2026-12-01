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
    /// ConditionValue Marshaller
    /// </summary>
    public partial class ConditionValueMarshaller : IRequestMarshaller<ConditionValue, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ConditionValue requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetPackageIdentity())
            {
                context.Writer.WritePropertyName("packageIdentity");
                context.Writer.WriteStartObject();

                var marshaller = PackageIdentityMarshaller.Instance;
                marshaller.Marshall(requestObject.PackageIdentity, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetSeverity())
            {
                context.Writer.WritePropertyName("severity");
                context.Writer.WriteStringValue(requestObject.Severity);
            }

            if (requestObject.IsSetStringSet())
            {
                context.Writer.WritePropertyName("stringSet");
                context.Writer.WriteStartArray();
                foreach (var requestObjectStringSetListValue in requestObject.StringSet)
                {
                    context.Writer.WriteStringValue(requestObjectStringSetListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetStringValue())
            {
                context.Writer.WritePropertyName("stringValue");
                context.Writer.WriteStringValue(requestObject.StringValue);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ConditionValueMarshaller Instance = new ConditionValueMarshaller();
    }
}
