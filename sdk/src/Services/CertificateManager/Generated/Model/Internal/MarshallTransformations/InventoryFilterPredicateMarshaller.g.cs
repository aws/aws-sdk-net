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
    /// InventoryFilterPredicate Marshaller
    /// </summary>
    public partial class InventoryFilterPredicateMarshaller : IRequestMarshaller<InventoryFilterPredicate, JsonMarshallerContext>
    {
        /// <summary>
        /// Marshall the structure from the request object to the service
        /// </summary>
        public void Marshall(InventoryFilterPredicate requestObject, JsonMarshallerContext context)
        {
            if (requestObject == null) return;

            if (requestObject.IsSetAccountId())
            {
                context.Writer.WritePropertyName("AccountId");
                context.Writer.WriteStringValue(requestObject.AccountId);
            }

            if (requestObject.IsSetAcmCertificateArn())
            {
                context.Writer.WritePropertyName("AcmCertificateArn");
                context.Writer.WriteStartObject();

                var marshaller = AcmCertificateArnPredicateMarshaller.Instance;
                marshaller.Marshall(requestObject.AcmCertificateArn, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetDomain())
            {
                context.Writer.WritePropertyName("Domain");
                context.Writer.WriteStartObject();

                var marshaller = DomainPredicateMarshaller.Instance;
                marshaller.Marshall(requestObject.Domain, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetHighestFindingSeverity())
            {
                context.Writer.WritePropertyName("HighestFindingSeverity");
                context.Writer.WriteStringValue(requestObject.HighestFindingSeverity);
            }

            if (requestObject.IsSetIdentifier())
            {
                context.Writer.WritePropertyName("Identifier");
                context.Writer.WriteStringValue(requestObject.Identifier);
            }

            if (requestObject.IsSetIssuanceType())
            {
                context.Writer.WritePropertyName("IssuanceType");
                context.Writer.WriteStringValue(requestObject.IssuanceType);
            }

            if (requestObject.IsSetIssuer())
            {
                context.Writer.WritePropertyName("Issuer");
                context.Writer.WriteStringValue(requestObject.Issuer);
            }

            if (requestObject.IsSetIssuerWords())
            {
                context.Writer.WritePropertyName("IssuerWords");
                context.Writer.WriteStringValue(requestObject.IssuerWords);
            }

            if (requestObject.IsSetKeyAlgorithm())
            {
                context.Writer.WritePropertyName("KeyAlgorithm");
                context.Writer.WriteStringValue(requestObject.KeyAlgorithm);
            }

            if (requestObject.IsSetMaterialType())
            {
                context.Writer.WritePropertyName("MaterialType");
                context.Writer.WriteStringValue(requestObject.MaterialType);
            }

            if (requestObject.IsSetNotAfter())
            {
                context.Writer.WritePropertyName("NotAfter");
                context.Writer.WriteStartObject();

                var marshaller = InventoryTimeRangeMarshaller.Instance;
                marshaller.Marshall(requestObject.NotAfter, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetPcaCertificateArn())
            {
                context.Writer.WritePropertyName("PcaCertificateArn");
                context.Writer.WriteStringValue(requestObject.PcaCertificateArn);
            }

            if (requestObject.IsSetPcaCertificateAuthorityArn())
            {
                context.Writer.WritePropertyName("PcaCertificateAuthorityArn");
                context.Writer.WriteStartObject();

                var marshaller = PrivateCaCertificateAuthorityArnPredicateMarshaller.Instance;
                marshaller.Marshall(requestObject.PcaCertificateAuthorityArn, context);

                context.Writer.WriteEndObject();
            }

            if (requestObject.IsSetRegion())
            {
                context.Writer.WritePropertyName("Region");
                context.Writer.WriteStringValue(requestObject.Region);
            }

            if (requestObject.IsSetRelatedResourceType())
            {
                context.Writer.WritePropertyName("RelatedResourceType");
                context.Writer.WriteStringValue(requestObject.RelatedResourceType);
            }

            if (requestObject.IsSetSignatureAlgorithm())
            {
                context.Writer.WritePropertyName("SignatureAlgorithm");
                context.Writer.WriteStringValue(requestObject.SignatureAlgorithm);
            }

            if (requestObject.IsSetUsageStatus())
            {
                context.Writer.WritePropertyName("UsageStatus");
                context.Writer.WriteStringValue(requestObject.UsageStatus);
            }
        }

        /// <summary>
        /// Singleton Marshaller
        /// </summary>
        public readonly static InventoryFilterPredicateMarshaller Instance = new InventoryFilterPredicateMarshaller();
    }
}
