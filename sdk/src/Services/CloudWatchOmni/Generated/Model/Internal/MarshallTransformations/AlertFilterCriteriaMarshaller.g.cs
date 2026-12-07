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

using Amazon.CloudWatchOmni.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using Amazon.Extensions.CborProtocol;
using Amazon.Extensions.CborProtocol.Internal;
using Amazon.Extensions.CborProtocol.Internal.Transform;

#pragma warning disable CS0612,CS0618

namespace Amazon.CloudWatchOmni.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// AlertFilterCriteria Marshaller
    /// </summary>
    public partial class AlertFilterCriteriaMarshaller : IRequestMarshaller<AlertFilterCriteria, CborMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(AlertFilterCriteria requestObject, CborMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetIds())
            {
                context.Writer.WriteTextString("ids");
                context.Writer.WriteStartArray(requestObject.Ids.Count);
                foreach (var requestObjectIdsListValue in requestObject.Ids)
                {
                    context.Writer.WriteTextString(requestObjectIdsListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetNamePrefix())
            {
                context.Writer.WriteTextString("namePrefix");
                context.Writer.WriteTextString(requestObject.NamePrefix);
            }

            if (requestObject.IsSetNames())
            {
                context.Writer.WriteTextString("names");
                context.Writer.WriteStartArray(requestObject.Names.Count);
                foreach (var requestObjectNamesListValue in requestObject.Names)
                {
                    context.Writer.WriteTextString(requestObjectNamesListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetNotificationsEnabled())
            {
                context.Writer.WriteTextString("notificationsEnabled");
                context.Writer.WriteBoolean(requestObject.NotificationsEnabled.Value);
            }

            if (requestObject.IsSetSloIds())
            {
                context.Writer.WriteTextString("sloIds");
                context.Writer.WriteStartArray(requestObject.SloIds.Count);
                foreach (var requestObjectSloIdsListValue in requestObject.SloIds)
                {
                    context.Writer.WriteTextString(requestObjectSloIdsListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetStateValue())
            {
                context.Writer.WriteTextString("stateValue");
                context.Writer.WriteStartArray(requestObject.StateValue.Count);
                foreach (var requestObjectStateValueListValue in requestObject.StateValue)
                {
                    context.Writer.WriteTextString(requestObjectStateValueListValue);
                }
                context.Writer.WriteEndArray();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static AlertFilterCriteriaMarshaller Instance = new AlertFilterCriteriaMarshaller();
    }
}
