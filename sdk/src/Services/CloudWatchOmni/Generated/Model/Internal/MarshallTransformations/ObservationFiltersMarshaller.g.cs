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
    /// ObservationFilters Marshaller
    /// </summary>
    public partial class ObservationFiltersMarshaller : IRequestMarshaller<ObservationFilters, CborMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(ObservationFilters requestObject, CborMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetServices())
            {
                context.Writer.WriteTextString("services");
                context.Writer.WriteStartArray(requestObject.Services.Count);
                foreach (var requestObjectServicesListValue in requestObject.Services)
                {
                    context.Writer.WriteTextString(requestObjectServicesListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetSeverity())
            {
                context.Writer.WriteTextString("severity");
                context.Writer.WriteStartArray(requestObject.Severity.Count);
                foreach (var requestObjectSeverityListValue in requestObject.Severity)
                {
                    context.Writer.WriteTextString(requestObjectSeverityListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetStatus())
            {
                context.Writer.WriteTextString("status");
                context.Writer.WriteStartArray(requestObject.Status.Count);
                foreach (var requestObjectStatusListValue in requestObject.Status)
                {
                    context.Writer.WriteTextString(requestObjectStatusListValue);
                }
                context.Writer.WriteEndArray();
            }

            if (requestObject.IsSetTimeRange())
            {
                context.Writer.WriteTextString("timeRange");
                context.Writer.WriteStartMap(null);

                var marshaller = IntelligenceTimeRangeMarshaller.Instance;
                marshaller.Marshall(requestObject.TimeRange, context);

                context.Writer.WriteEndMap();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static ObservationFiltersMarshaller Instance = new ObservationFiltersMarshaller();
    }
}
