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
    /// Container for the parameters to the CreateAppPaymentRegistration operation. Creates
    /// a hosted URL that an app owner uses to register payment and tax details.
    /// </summary>
    public partial class CreateAppPaymentRegistrationRequest : AmazonAppMonetizationRequest
    {
        /// <summary>
        /// Gets and sets the property AppId. The ID of the app being registered for payment.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string AppId { get; set; }

        /// <summary>
        /// Checks to see if the AppId property is set.
        /// </summary>
        internal bool IsSetAppId() => this.AppId != null;

        /// <summary>
        /// Gets and sets the property BusinessType. Whether the seller is an individual or a
        /// registered business.
        /// </summary>
        public BusinessType BusinessType { get; set; }

        /// <summary>
        /// Checks to see if the BusinessType property is set.
        /// </summary>
        internal bool IsSetBusinessType() => this.BusinessType != null;

        /// <summary>
        /// Gets and sets the property ClientToken. A unique, case-sensitive identifier to ensure
        /// that the operation completes no more than one time.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property DeveloperAddress. Your business address.
        /// </summary>
        public DeveloperAddress DeveloperAddress { get; set; }

        /// <summary>
        /// Checks to see if the DeveloperAddress property is set.
        /// </summary>
        internal bool IsSetDeveloperAddress() => this.DeveloperAddress != null;

        /// <summary>
        /// Gets and sets the property DisplayName. Customer-facing name (doing-business-as) shown
        /// to buyers on invoices, distinct from legalName.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 255)]
        public string DisplayName { get; set; }

        /// <summary>
        /// Checks to see if the DisplayName property is set.
        /// </summary>
        internal bool IsSetDisplayName() => this.DisplayName != null;

        /// <summary>
        /// Gets and sets the property Email. Your primary contact email for this registration,
        /// distinct from supportEmail (the address shown to customers). If you omit it, AWS App
        /// Monetization uses supportEmail.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 254)]
        public string Email { get; set; }

        /// <summary>
        /// Checks to see if the Email property is set.
        /// </summary>
        internal bool IsSetEmail() => this.Email != null;

        /// <summary>
        /// Gets and sets the property InvoiceLogo. Logo printed on the seller's invoices: raw
        /// PNG or JPEG bytes, up to 100 KiB. The image type is detected from the bytes. Write-only:
        /// the logo is not returned by GetAppPaymentRegistration.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 102400)]
        public MemoryStream InvoiceLogo { get; set; }

        /// <summary>
        /// Checks to see if the InvoiceLogo property is set.
        /// </summary>
        internal bool IsSetInvoiceLogo() => this.InvoiceLogo != null;

        /// <summary>
        /// Gets and sets the property LegalName. Your registered legal name.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 255)]
        public string LegalName { get; set; }

        /// <summary>
        /// Checks to see if the LegalName property is set.
        /// </summary>
        internal bool IsSetLegalName() => this.LegalName != null;

        /// <summary>
        /// Gets and sets the property RefreshUrl. The URL the seller's browser is redirected
        /// to if the hosted registration session expires.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string RefreshUrl { get; set; }

        /// <summary>
        /// Checks to see if the RefreshUrl property is set.
        /// </summary>
        internal bool IsSetRefreshUrl() => this.RefreshUrl != null;

        /// <summary>
        /// Gets and sets the property ReturnUrl. The URL the seller's browser is redirected to
        /// after completing hosted registration.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string ReturnUrl { get; set; }

        /// <summary>
        /// Checks to see if the ReturnUrl property is set.
        /// </summary>
        internal bool IsSetReturnUrl() => this.ReturnUrl != null;

        /// <summary>
        /// Gets and sets the property Scope. Required. The environment: live or sandbox.
        /// </summary>
        [AWSProperty(Required = true)]
        public RequestScope Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;

        /// <summary>
        /// Gets and sets the property SupportEmail. Your support email address, displayed in
        /// the invoice footer.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 254)]
        public string SupportEmail { get; set; }

        /// <summary>
        /// Checks to see if the SupportEmail property is set.
        /// </summary>
        internal bool IsSetSupportEmail() => this.SupportEmail != null;

        /// <summary>
        /// Gets and sets the property SupportPhone. Customer-facing support phone number shown
        /// to buyers on invoices.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 32)]
        public string SupportPhone { get; set; }

        /// <summary>
        /// Checks to see if the SupportPhone property is set.
        /// </summary>
        internal bool IsSetSupportPhone() => this.SupportPhone != null;

        /// <summary>
        /// Gets and sets the property TaxRegistrationNumber. Your tax registration number (for
        /// example, VAT, GST, or EIN).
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
    }
}
