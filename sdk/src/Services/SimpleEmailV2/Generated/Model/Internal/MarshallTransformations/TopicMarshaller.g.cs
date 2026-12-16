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
    /// Topic Marshaller
    /// </summary>
    public partial class TopicMarshaller : IRequestMarshaller<Topic, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(Topic requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetDefaultSubscriptionStatus())
            {
                context.Writer.WritePropertyName("DefaultSubscriptionStatus");
                context.Writer.WriteStringValue(requestObject.DefaultSubscriptionStatus);
            }

            if (requestObject.IsSetDescription())
            {
                context.Writer.WritePropertyName("Description");
                context.Writer.WriteStringValue(requestObject.Description);
            }

            if (requestObject.IsSetDisplayName())
            {
                context.Writer.WritePropertyName("DisplayName");
                context.Writer.WriteStringValue(requestObject.DisplayName);
            }

            if (requestObject.IsSetSubscriptionManagement())
            {
                context.Writer.WritePropertyName("SubscriptionManagement");
                context.Writer.WriteStringValue(requestObject.SubscriptionManagement);
            }

            if (requestObject.IsSetTopicName())
            {
                context.Writer.WritePropertyName("TopicName");
                context.Writer.WriteStringValue(requestObject.TopicName);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static TopicMarshaller Instance = new TopicMarshaller();
    }
}
