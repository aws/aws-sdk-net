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

#pragma warning disable CS0612,CS0618,CS1570

namespace Amazon.AppMonetization.Model
{
    /// <summary>
    /// An app's seller payment and tax registration, including onboarding status and the
    /// seller's legal, tax, and contact details. The seller profile fields are personally
    /// identifiable information.
    /// </summary>
    public partial class AppPaymentRegistration
    {
        /// <summary>
        /// Gets and sets the property AdditionalAppEligibility. Whether a further app may bind
        /// to the app's payment registration, and if not, why. Present exactly when paymentRegistrationId
        /// is.
        /// </summary>
        public AdditionalAppEligibility AdditionalAppEligibility { get; set; }

        /// <summary>
        /// Checks to see if the AdditionalAppEligibility property is set.
        /// </summary>
        internal bool IsSetAdditionalAppEligibility() => this.AdditionalAppEligibility != null;

        /// <summary>
        /// Gets and sets the property AppId. The ID of the app this registration belongs to.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string AppId { get; set; }

        /// <summary>
        /// Checks to see if the AppId property is set.
        /// </summary>
        internal bool IsSetAppId() => this.AppId != null;

        /// <summary>
        /// Gets and sets the property BusinessType. Whether the seller registered as an individual
        /// or a registered business.
        /// </summary>
        public BusinessType BusinessType { get; set; }

        /// <summary>
        /// Checks to see if the BusinessType property is set.
        /// </summary>
        internal bool IsSetBusinessType() => this.BusinessType != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. The time the payment registration was created.
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property DeveloperAddress. The seller's postal address.
        /// </summary>
        public DeveloperAddress DeveloperAddress { get; set; }

        /// <summary>
        /// Checks to see if the DeveloperAddress property is set.
        /// </summary>
        internal bool IsSetDeveloperAddress() => this.DeveloperAddress != null;

        /// <summary>
        /// Gets and sets the property DisplayName. Customer-facing name (doing-business-as) shown
        /// to buyers on invoices, read from the seller profile.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 255)]
        public string DisplayName { get; set; }

        /// <summary>
        /// Checks to see if the DisplayName property is set.
        /// </summary>
        internal bool IsSetDisplayName() => this.DisplayName != null;

        /// <summary>
        /// Gets and sets the property Email. The seller's primary contact email, read from the
        /// seller profile.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 254)]
        public string Email { get; set; }

        /// <summary>
        /// Checks to see if the Email property is set.
        /// </summary>
        internal bool IsSetEmail() => this.Email != null;

        /// <summary>
        /// Gets and sets the property LegalName. The seller's registered legal name.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 255)]
        public string LegalName { get; set; }

        /// <summary>
        /// Checks to see if the LegalName property is set.
        /// </summary>
        internal bool IsSetLegalName() => this.LegalName != null;

        /// <summary>
        /// Gets and sets the property PaymentRegistrationId. The payment registration the app
        /// is bound to. Pass it to UpdateAppPaymentRegistration on another app to bind that app
        /// to the same registration. Absent if the app uses a payment registration created before
        /// registrations could be shared.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string PaymentRegistrationId { get; set; }

        /// <summary>
        /// Checks to see if the PaymentRegistrationId property is set.
        /// </summary>
        internal bool IsSetPaymentRegistrationId() => this.PaymentRegistrationId != null;

        /// <summary>
        /// Gets and sets the property PaymentRegistrationStatus. The onboarding status of this
        /// app's payment registration. It has the same value as `status`. Present exactly when
        /// `paymentRegistrationId` is.
        /// </summary>
        public PaymentRegistrationStatus PaymentRegistrationStatus { get; set; }

        /// <summary>
        /// Checks to see if the PaymentRegistrationStatus property is set.
        /// </summary>
        internal bool IsSetPaymentRegistrationStatus() => this.PaymentRegistrationStatus != null;

        /// <summary>
        /// Gets and sets the property Status. The onboarding status of the payment registration
        /// for this app (ACTIVE, PENDING, or FAILED).
        /// </summary>
        [AWSProperty(Required = true)]
        public AppPaymentRegistrationStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property SupportEmail. The seller's support email address, displayed
        /// in the invoice footer.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 254)]
        public string SupportEmail { get; set; }

        /// <summary>
        /// Checks to see if the SupportEmail property is set.
        /// </summary>
        internal bool IsSetSupportEmail() => this.SupportEmail != null;

        /// <summary>
        /// Gets and sets the property SupportPhone. Customer-facing support phone number, read
        /// from the seller profile.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 32)]
        public string SupportPhone { get; set; }

        /// <summary>
        /// Checks to see if the SupportPhone property is set.
        /// </summary>
        internal bool IsSetSupportPhone() => this.SupportPhone != null;

        /// <summary>
        /// Gets and sets the property TaxRegistrationNumber. The seller's tax registration number
        /// (for example, VAT, GST, or EIN).
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 64)]
        public string TaxRegistrationNumber { get; set; }

        /// <summary>
        /// Checks to see if the TaxRegistrationNumber property is set.
        /// </summary>
        internal bool IsSetTaxRegistrationNumber() => this.TaxRegistrationNumber != null;

        /// <summary>
        /// Gets and sets the property TaxRegistrations. The jurisdictions where the seller is
        /// registered to collect tax.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<TaxRegistration> TaxRegistrations { get; set; } = AWSConfigs.InitializeCollections ? new List<TaxRegistration>() : null;

        /// <summary>
        /// Checks to see if the TaxRegistrations property is set.
        /// </summary>
        internal bool IsSetTaxRegistrations() => this.TaxRegistrations != null && (this.TaxRegistrations.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property UpdatedAt. The time the payment registration was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
