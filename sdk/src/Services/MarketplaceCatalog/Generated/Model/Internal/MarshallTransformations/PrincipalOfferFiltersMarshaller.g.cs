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

using Amazon.MarketplaceCatalog.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

#pragma warning disable CS0612,CS0618

namespace Amazon.MarketplaceCatalog.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PrincipalOfferFilters Marshaller
    /// </summary>
    public partial class PrincipalOfferFiltersMarshaller : IRequestMarshaller<PrincipalOfferFilters, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(PrincipalOfferFilters requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAcceptanceStrategy())
            {
                context.Writer.WritePropertyName("AcceptanceStrategy");
                context.Writer.WriteStartObject();

                var marshaller = PrincipalOfferAcceptanceStrategyFilterMarshaller.Instance;
                marshaller.Marshall(requestObject.AcceptanceStrategy, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetAvailabilityEndDate())
            {
                context.Writer.WritePropertyName("AvailabilityEndDate");
                context.Writer.WriteStartObject();

                var marshaller = PrincipalOfferAvailabilityEndDateFilterMarshaller.Instance;
                marshaller.Marshall(requestObject.AvailabilityEndDate, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetBuyerAccounts())
            {
                context.Writer.WritePropertyName("BuyerAccounts");
                context.Writer.WriteStartObject();

                var marshaller = PrincipalOfferBuyerAccountsFilterMarshaller.Instance;
                marshaller.Marshall(requestObject.BuyerAccounts, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetEntityId())
            {
                context.Writer.WritePropertyName("EntityId");
                context.Writer.WriteStartObject();

                var marshaller = PrincipalOfferEntityIdFilterMarshaller.Instance;
                marshaller.Marshall(requestObject.EntityId, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetLastModifiedDate())
            {
                context.Writer.WritePropertyName("LastModifiedDate");
                context.Writer.WriteStartObject();

                var marshaller = PrincipalOfferLastModifiedDateFilterMarshaller.Instance;
                marshaller.Marshall(requestObject.LastModifiedDate, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetName())
            {
                context.Writer.WritePropertyName("Name");
                context.Writer.WriteStartObject();

                var marshaller = PrincipalOfferNameFilterMarshaller.Instance;
                marshaller.Marshall(requestObject.Name, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetReleaseDate())
            {
                context.Writer.WritePropertyName("ReleaseDate");
                context.Writer.WriteStartObject();

                var marshaller = PrincipalOfferReleaseDateFilterMarshaller.Instance;
                marshaller.Marshall(requestObject.ReleaseDate, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetState())
            {
                context.Writer.WritePropertyName("State");
                context.Writer.WriteStartObject();

                var marshaller = PrincipalOfferStateFilterMarshaller.Instance;
                marshaller.Marshall(requestObject.State, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetTargetAgreementId())
            {
                context.Writer.WritePropertyName("TargetAgreementId");
                context.Writer.WriteStartObject();

                var marshaller = PrincipalOfferTargetAgreementIdFilterMarshaller.Instance;
                marshaller.Marshall(requestObject.TargetAgreementId, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetTargetAgreementIntent())
            {
                context.Writer.WritePropertyName("TargetAgreementIntent");
                context.Writer.WriteStartObject();

                var marshaller = PrincipalOfferTargetAgreementIntentFilterMarshaller.Instance;
                marshaller.Marshall(requestObject.TargetAgreementIntent, context);

                context.Writer.WriteEndObject();
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static PrincipalOfferFiltersMarshaller Instance = new PrincipalOfferFiltersMarshaller();
    }
}
