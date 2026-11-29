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

using Amazon.CertificateManager.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.CertificateManager.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// InventoryAggregateRequest Marshaller
    /// </summary>
    public partial class InventoryAggregateRequestMarshaller : IRequestMarshaller<InventoryAggregateRequest, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(InventoryAggregateRequest requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetExpiryWindow())
            {
                context.Writer.WritePropertyName("ExpiryWindow");
                context.Writer.WriteStartObject();

                var marshaller = InventoryExpiryWindowOptionsMarshaller.Instance;
                marshaller.Marshall(requestObject.ExpiryWindow, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetHighestFindingSeverity())
            {
                context.Writer.WritePropertyName("HighestFindingSeverity");
                context.Writer.WriteStartObject();

                var marshaller = InventoryHighestFindingSeverityOptionsMarshaller.Instance;
                marshaller.Marshall(requestObject.HighestFindingSeverity, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetInUse())
            {
                context.Writer.WritePropertyName("InUse");
                context.Writer.WriteStartObject();

                var marshaller = InventoryInUseOptionsMarshaller.Instance;
                marshaller.Marshall(requestObject.InUse, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetIssuanceType())
            {
                context.Writer.WritePropertyName("IssuanceType");
                context.Writer.WriteStartObject();

                var marshaller = InventoryIssuanceTypeOptionsMarshaller.Instance;
                marshaller.Marshall(requestObject.IssuanceType, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetKeyAlgorithm())
            {
                context.Writer.WritePropertyName("KeyAlgorithm");
                context.Writer.WriteStartObject();

                var marshaller = InventoryKeyAlgorithmOptionsMarshaller.Instance;
                marshaller.Marshall(requestObject.KeyAlgorithm, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetRegion())
            {
                context.Writer.WritePropertyName("Region");
                context.Writer.WriteStartObject();

                var marshaller = InventoryRegionOptionsMarshaller.Instance;
                marshaller.Marshall(requestObject.Region, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static InventoryAggregateRequestMarshaller Instance = new InventoryAggregateRequestMarshaller();
    }
}
