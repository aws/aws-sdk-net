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

using Amazon.MarketplaceDiscovery.Model;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
#pragma warning disable CS0612,CS0618

namespace Amazon.MarketplaceDiscovery.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// Response Unmarshaller for GetOfferResult Object
    /// </summary>
    public partial class GetOfferResultUnmarshaller : IJsonUnmarshaller<GetOfferResult, JsonUnmarshallerContext>
    {
        /// <summary>
        /// Unmarshall the response from the service to the response class.
        /// </summary>
        /// <returns>The unmarshalled object</returns>
        public GetOfferResult Unmarshall(JsonUnmarshallerContext context, ref StreamingUtf8JsonReader reader)
        {
            var unmarshalledObject = new GetOfferResult();
            if (context.IsEmptyResponse) return null;

            context.Read(ref reader);
            if (context.CurrentTokenType == JsonTokenType.Null) return null;

            int targetDepth = context.CurrentDepth;
            while (context.ReadAtDepth(targetDepth, ref reader))
            {
                if (context.TestExpression("agreementProposalId", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.AgreementProposalId = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("amendmentAgreementId", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.AmendmentAgreementId = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("associatedEntities", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<OfferAssociatedEntity, OfferAssociatedEntityUnmarshaller>(OfferAssociatedEntityUnmarshaller.Instance);
                    unmarshalledObject.AssociatedEntities = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("availableFromTime", targetDepth, ref reader))
                {
                    var unmarshaller = NullableDateTimeUnmarshaller.Instance;
                    unmarshalledObject.AvailableFromTime = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("badges", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonListUnmarshaller<PurchaseOptionBadge, PurchaseOptionBadgeUnmarshaller>(PurchaseOptionBadgeUnmarshaller.Instance);
                    unmarshalledObject.Badges = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("catalog", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.Catalog = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("expirationTime", targetDepth, ref reader))
                {
                    var unmarshaller = NullableDateTimeUnmarshaller.Instance;
                    unmarshalledObject.ExpirationTime = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("locale", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.Locale = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("offerId", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.OfferId = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("offerName", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.OfferName = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("pricingModel", targetDepth, ref reader))
                {
                    var unmarshaller = PricingModelUnmarshaller.Instance;
                    unmarshalledObject.PricingModel = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("replacementAgreementId", targetDepth, ref reader))
                {
                    var unmarshaller = StringUnmarshaller.Instance;
                    unmarshalledObject.ReplacementAgreementId = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("sellerComplianceDocuments", targetDepth, ref reader))
                {
                    var unmarshaller = new JsonDictionaryUnmarshaller<string, List<SellerComplianceDocument>, StringUnmarshaller, JsonListUnmarshaller<SellerComplianceDocument, SellerComplianceDocumentUnmarshaller>>(StringUnmarshaller.Instance, new JsonListUnmarshaller<SellerComplianceDocument, SellerComplianceDocumentUnmarshaller>(SellerComplianceDocumentUnmarshaller.Instance));
                    unmarshalledObject.SellerComplianceDocuments = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }

                if (context.TestExpression("sellerOfRecord", targetDepth, ref reader))
                {
                    var unmarshaller = SellerInformationUnmarshaller.Instance;
                    unmarshalledObject.SellerOfRecord = unmarshaller.Unmarshall(context, ref reader);
                    continue;
                }
            }
            return unmarshalledObject;
        }

        private static GetOfferResultUnmarshaller _instance = new GetOfferResultUnmarshaller();

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static GetOfferResultUnmarshaller Instance => _instance;
    }
}
