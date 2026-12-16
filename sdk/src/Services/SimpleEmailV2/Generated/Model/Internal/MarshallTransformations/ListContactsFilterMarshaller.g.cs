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

using Amazon.SimpleEmailV2.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.SimpleEmailV2.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ListContactsFilter Marshaller
    /// </summary>
    public partial class ListContactsFilterMarshaller : IRequestMarshaller<ListContactsFilter, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ListContactsFilter requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAttributeFilter())
            {
                context.Writer.WritePropertyName("AttributeFilter");
                context.Writer.WriteStartObject();

                var marshaller = ContactAttributeFilterMarshaller.Instance;
                marshaller.Marshall(requestObject.AttributeFilter, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetFilteredStatus())
            {
                context.Writer.WritePropertyName("FilteredStatus");
                context.Writer.WriteStringValue(requestObject.FilteredStatus);
            }

            if (requestObject.IsSetTopicFilter())
            {
                context.Writer.WritePropertyName("TopicFilter");
                context.Writer.WriteStartObject();

                var marshaller = TopicFilterMarshaller.Instance;
                marshaller.Marshall(requestObject.TopicFilter, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ListContactsFilterMarshaller Instance = new ListContactsFilterMarshaller();
    }
}
