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

using Amazon.ConnectCampaignsV2.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.ConnectCampaignsV2.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// TaskChannelSubtypeParameters Marshaller
    /// </summary>
    public partial class TaskChannelSubtypeParametersMarshaller : IRequestMarshaller<TaskChannelSubtypeParameters, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(TaskChannelSubtypeParameters requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAttributes())
            {
                context.Writer.WritePropertyName("attributes");
                context.Writer.WriteStartObject();
                foreach (var requestObjectAttributesKvp in requestObject.Attributes)
                {
                    context.Writer.WritePropertyName(requestObjectAttributesKvp.Key);
                    var requestObjectAttributesValue = requestObjectAttributesKvp.Value;
                    context.Writer.WriteStringValue(requestObjectAttributesValue);
                }
                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetContactFlowId())
            {
                context.Writer.WritePropertyName("contactFlowId");
                context.Writer.WriteStringValue(requestObject.ContactFlowId);
            }

            if (requestObject.IsSetPreviousContactId())
            {
                context.Writer.WritePropertyName("previousContactId");
                context.Writer.WriteStringValue(requestObject.PreviousContactId);
            }

            if (requestObject.IsSetQuickConnectId())
            {
                context.Writer.WritePropertyName("quickConnectId");
                context.Writer.WriteStringValue(requestObject.QuickConnectId);
            }

            if (requestObject.IsSetReferences())
            {
                context.Writer.WritePropertyName("references");
                context.Writer.WriteStartObject();
                foreach (var requestObjectReferencesKvp in requestObject.References)
                {
                    context.Writer.WritePropertyName(requestObjectReferencesKvp.Key);
                    var requestObjectReferencesValue = requestObjectReferencesKvp.Value;
                    context.Writer.WriteStartObject();

                    var marshaller = TaskReferenceMarshaller.Instance;
                    marshaller.Marshall(requestObjectReferencesValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetRelatedContactId())
            {
                context.Writer.WritePropertyName("relatedContactId");
                context.Writer.WriteStringValue(requestObject.RelatedContactId);
            }

            if (requestObject.IsSetScheduledTime())
            {
                context.Writer.WritePropertyName("scheduledTime");
                context.Writer.WriteStringValue(StringUtils.FromDateTimeToISO8601WithOptionalMs(requestObject.ScheduledTime));
            }

            if (requestObject.IsSetSegmentAttributes())
            {
                context.Writer.WritePropertyName("segmentAttributes");
                context.Writer.WriteStartObject();
                foreach (var requestObjectSegmentAttributesKvp in requestObject.SegmentAttributes)
                {
                    context.Writer.WritePropertyName(requestObjectSegmentAttributesKvp.Key);
                    var requestObjectSegmentAttributesValue = requestObjectSegmentAttributesKvp.Value;
                    context.Writer.WriteStartObject();

                    var marshaller = SegmentAttributeValueMarshaller.Instance;
                    marshaller.Marshall(requestObjectSegmentAttributesValue, context);

                    context.Writer.WriteEndObject();
                }
                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetTaskDescription())
            {
                context.Writer.WritePropertyName("taskDescription");
                context.Writer.WriteStringValue(requestObject.TaskDescription);
            }

            if (requestObject.IsSetTaskName())
            {
                context.Writer.WritePropertyName("taskName");
                context.Writer.WriteStringValue(requestObject.TaskName);
            }

            if (requestObject.IsSetTaskTemplateId())
            {
                context.Writer.WritePropertyName("taskTemplateId");
                context.Writer.WriteStringValue(requestObject.TaskTemplateId);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static TaskChannelSubtypeParametersMarshaller Instance = new TaskChannelSubtypeParametersMarshaller();
    }
}
