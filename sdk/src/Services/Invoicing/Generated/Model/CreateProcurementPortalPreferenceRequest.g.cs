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

namespace Amazon.Invoicing.Model
{
    /// <summary>
    /// Container for the parameters to the CreateProcurementPortalPreference operation. <i>
    /// <b>This feature API is subject to changing at any time. For more information, see
    /// the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service Terms</a>
    /// (Betas and Previews).</b> </i> <para> Creates a procurement portal preference configuration
    /// for e-invoice delivery and purchase order retrieval. This preference defines how invoices
    /// are delivered to a procurement portal and how purchase orders are retrieved. </para>
    /// <para> A <c>CUSTOM</c> preference doesn't connect to a procurement portal. When Amazon
    /// Web Services issues an e-invoice that matches the preference, Amazon Web Services
    /// sends an <c>Einvoice Issued</c> event to the default Amazon EventBridge event bus
    /// in your account in the US East (N. Virginia) Region. A <c>CUSTOM</c> preference supports
    /// e-invoice delivery only. Some required members don't apply to <c>CUSTOM</c> and take
    /// placeholder values, as described for each member. A <c>CUSTOM</c> preference doesn't
    /// support Marketplace PunchOut. If you set <c>MarketplacePunchOutEnabled</c> to <c>true</c>
    /// or specify <c>MarketplacePunchOutPreference</c>, the request fails with a <c>ValidationException</c>.
    /// </para>
    /// </summary>
    public partial class CreateProcurementPortalPreferenceRequest : AmazonInvoicingRequest
    {
        /// <summary>
        /// Gets and sets the property BuyerDomain. 
        /// <para>
        /// The domain identifier for the buyer in the procurement portal. For a <c>CUSTOM</c>
        /// preference, this is a placeholder. Set it to <c>NetworkID</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public BuyerDomain BuyerDomain { get; set; }

        /// <summary>
        /// Checks to see if the BuyerDomain property is set.
        /// </summary>
        internal bool IsSetBuyerDomain() => this.BuyerDomain != null;

        /// <summary>
        /// Gets and sets the property BuyerIdentifier. 
        /// <para>
        /// The unique identifier for the buyer in the procurement portal. For a <c>CUSTOM</c>
        /// preference, specify a label of your choice, without spaces.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 1024)]
        public string BuyerIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the BuyerIdentifier property is set.
        /// </summary>
        internal bool IsSetBuyerIdentifier() => this.BuyerIdentifier != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure idempotency of the
        /// request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Contacts. 
        /// <para>
        /// List of contact information for portal administrators and technical contacts responsible
        /// for the e-invoice integration. Specify exactly one contact when <c>EinvoiceDeliveryEnabled</c>
        /// or <c>PurchaseOrderRetrievalEnabled</c> is <c>true</c>, for every procurement portal
        /// except <c>CUSTOM</c>. For a <c>CUSTOM</c> preference, omit this member.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1)]
        public List<Contact> Contacts { get; set; } = AWSConfigs.InitializeCollections ? new List<Contact>() : null;

        /// <summary>
        /// Checks to see if the Contacts property is set.
        /// </summary>
        internal bool IsSetContacts() => this.Contacts != null && (this.Contacts.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property EinvoiceDeliveryEmail. 
        /// <para>
        /// The production email address that receives customer invoices for Zip.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 1024)]
        public string EinvoiceDeliveryEmail { get; set; }

        /// <summary>
        /// Checks to see if the EinvoiceDeliveryEmail property is set.
        /// </summary>
        internal bool IsSetEinvoiceDeliveryEmail() => this.EinvoiceDeliveryEmail != null;

        /// <summary>
        /// Gets and sets the property EinvoiceDeliveryEnabled. 
        /// <para>
        /// Indicates whether e-invoice delivery is enabled for this procurement portal preference.
        /// Set to true to enable e-invoice delivery, false to disable. A <c>CUSTOM</c> preference
        /// sends events only when this is <c>true</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? EinvoiceDeliveryEnabled { get; set; }

        /// <summary>
        /// Checks to see if the EinvoiceDeliveryEnabled property is set.
        /// </summary>
        internal bool IsSetEinvoiceDeliveryEnabled() => this.EinvoiceDeliveryEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property EinvoiceDeliveryPreference. 
        /// <para>
        /// Specifies the e-invoice delivery configuration including document types, attachment
        /// types, and customization settings for the portal.
        /// </para>
        /// </summary>
        public EinvoiceDeliveryPreference EinvoiceDeliveryPreference { get; set; }

        /// <summary>
        /// Checks to see if the EinvoiceDeliveryPreference property is set.
        /// </summary>
        internal bool IsSetEinvoiceDeliveryPreference() => this.EinvoiceDeliveryPreference != null;

        /// <summary>
        /// Gets and sets the property MarketplacePunchOutEnabled. 
        /// <para>
        /// Specifies whether Amazon Web Services Marketplace PunchOut is enabled for this procurement
        /// portal connection. The default value is false.
        /// </para>
        /// </summary>
        public bool? MarketplacePunchOutEnabled { get; set; }

        /// <summary>
        /// Checks to see if the MarketplacePunchOutEnabled property is set.
        /// </summary>
        internal bool IsSetMarketplacePunchOutEnabled() => this.MarketplacePunchOutEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property MarketplacePunchOutPreference. 
        /// <para>
        /// The configuration for Amazon Web Services Marketplace PunchOut. This member is required
        /// for Coupa when <c>MarketplacePunchOutEnabled</c> is <c>true</c>.
        /// </para>
        /// </summary>
        public MarketplacePunchOutPreference MarketplacePunchOutPreference { get; set; }

        /// <summary>
        /// Checks to see if the MarketplacePunchOutPreference property is set.
        /// </summary>
        internal bool IsSetMarketplacePunchOutPreference() => this.MarketplacePunchOutPreference != null;

        /// <summary>
        /// Gets and sets the property ProcurementPortalInstanceEndpoint. 
        /// <para>
        /// The endpoint URL where e-invoices will be delivered to the procurement portal. Must
        /// be a valid HTTPS URL. Not supported for a <c>CUSTOM</c> preference.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string ProcurementPortalInstanceEndpoint { get; set; }

        /// <summary>
        /// Checks to see if the ProcurementPortalInstanceEndpoint property is set.
        /// </summary>
        internal bool IsSetProcurementPortalInstanceEndpoint() => this.ProcurementPortalInstanceEndpoint != null;

        /// <summary>
        /// Gets and sets the property ProcurementPortalName. 
        /// <para>
        /// The name of the procurement portal. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>SAP_BUSINESS_NETWORK</c>: Deliver e-invoices to SAP Business Network.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>COUPA</c>: Deliver e-invoices to Coupa.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CUSTOM</c>: Receive an Amazon EventBridge event for each matching e-invoice instead
        /// of delivering e-invoices to a procurement portal. After you create the preference,
        /// Amazon Web Services sends one test event with the e-invoice ID <c>TEST-EINVOICE</c>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public ProcurementPortalName ProcurementPortalName { get; set; }

        /// <summary>
        /// Checks to see if the ProcurementPortalName property is set.
        /// </summary>
        internal bool IsSetProcurementPortalName() => this.ProcurementPortalName != null;

        /// <summary>
        /// Gets and sets the property ProcurementPortalSharedSecret. 
        /// <para>
        /// The shared secret or authentication credential used to establish secure communication
        /// with the procurement portal. This value must be encrypted at rest. Not supported for
        /// a <c>CUSTOM</c> preference.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1024)]
        public string ProcurementPortalSharedSecret { get; set; }

        /// <summary>
        /// Checks to see if the ProcurementPortalSharedSecret property is set.
        /// </summary>
        internal bool IsSetProcurementPortalSharedSecret() => this.ProcurementPortalSharedSecret != null;

        /// <summary>
        /// Gets and sets the property PurchaseOrderRetrievalEnabled. 
        /// <para>
        /// Indicates whether purchase order retrieval is enabled for this procurement portal
        /// preference. Set to true to enable PO retrieval, false to disable. Must be <c>false</c>
        /// for a <c>CUSTOM</c> preference.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? PurchaseOrderRetrievalEnabled { get; set; }

        /// <summary>
        /// Checks to see if the PurchaseOrderRetrievalEnabled property is set.
        /// </summary>
        internal bool IsSetPurchaseOrderRetrievalEnabled() => this.PurchaseOrderRetrievalEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property ResourceTags. 
        /// <para>
        /// The tags to apply to this procurement portal preference resource. Each tag consists
        /// of a key and an optional value.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 200)]
        public List<ResourceTag> ResourceTags { get; set; } = AWSConfigs.InitializeCollections ? new List<ResourceTag>() : null;

        /// <summary>
        /// Checks to see if the ResourceTags property is set.
        /// </summary>
        internal bool IsSetResourceTags() => this.ResourceTags != null && (this.ResourceTags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Selector.
        /// </summary>
        public ProcurementPortalPreferenceSelector Selector { get; set; }

        /// <summary>
        /// Checks to see if the Selector property is set.
        /// </summary>
        internal bool IsSetSelector() => this.Selector != null;

        /// <summary>
        /// Gets and sets the property SupplierDomain. 
        /// <para>
        /// The domain identifier for the supplier in the procurement portal. For a <c>CUSTOM</c>
        /// preference, this is a placeholder. Set it to <c>NetworkID</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SupplierDomain SupplierDomain { get; set; }

        /// <summary>
        /// Checks to see if the SupplierDomain property is set.
        /// </summary>
        internal bool IsSetSupplierDomain() => this.SupplierDomain != null;

        /// <summary>
        /// Gets and sets the property SupplierIdentifier. 
        /// <para>
        /// Specifies the supplier identifier in the procurement portal. The value depends on
        /// the portal:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// For Coupa, specify a free-form value.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For <c>CUSTOM</c>, this is a placeholder. Set it to <c>AWS</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For all other portals, call <c>ListProcurementPortals</c> to get the portal identifier,
        /// and then call <c>ListProcurementPortalSuppliers</c>. Use the exact <c>SupplierIdentifier</c>
        /// that the operation returns for the appropriate environment.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 1024)]
        public string SupplierIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the SupplierIdentifier property is set.
        /// </summary>
        internal bool IsSetSupplierIdentifier() => this.SupplierIdentifier != null;

        /// <summary>
        /// Gets and sets the property TestEnvPreference. 
        /// <para>
        /// Configuration settings for the test environment of the procurement portal. Includes
        /// test credentials and endpoints that are used for validation before production deployment.
        /// Not supported for a <c>CUSTOM</c> preference.
        /// </para>
        /// </summary>
        public TestEnvPreferenceInput TestEnvPreference { get; set; }

        /// <summary>
        /// Checks to see if the TestEnvPreference property is set.
        /// </summary>
        internal bool IsSetTestEnvPreference() => this.TestEnvPreference != null;
    }
}
