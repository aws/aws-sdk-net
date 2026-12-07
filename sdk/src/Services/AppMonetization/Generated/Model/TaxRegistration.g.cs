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
    /// A jurisdiction where the seller is registered to collect tax.
    /// </summary>
    public partial class TaxRegistration
    {
        /// <summary>
        /// Gets and sets the property CollectionType. The country-specific collection type (for
        /// example, "state_sales_tax", "standard", or "simplified").
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string CollectionType { get; set; }

        /// <summary>
        /// Checks to see if the CollectionType property is set.
        /// </summary>
        internal bool IsSetCollectionType() => this.CollectionType != null;

        /// <summary>
        /// Gets and sets the property CountryCode. The ISO 3166-1 alpha-2 country code.
        /// </summary>
        [AWSProperty(Required = true, Min = 2, Max = 2)]
        public string CountryCode { get; set; }

        /// <summary>
        /// Checks to see if the CountryCode property is set.
        /// </summary>
        internal bool IsSetCountryCode() => this.CountryCode != null;

        /// <summary>
        /// Gets and sets the property Locality. Jurisdiction below the state, as a code rather
        /// than a name: a FIPS code in the US, an IBGE code in Brazil. Requires state. Optional.
        /// </summary>
        [AWSProperty(Min = 1, Max = 16)]
        public string Locality { get; set; }

        /// <summary>
        /// Checks to see if the Locality property is set.
        /// </summary>
        internal bool IsSetLocality() => this.Locality != null;

        /// <summary>
        /// Gets and sets the property RegistrationId. The tax ID issued for this registration
        /// (permit number or tax registration number). Optional.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 64)]
        public string RegistrationId { get; set; }

        /// <summary>
        /// Checks to see if the RegistrationId property is set.
        /// </summary>
        internal bool IsSetRegistrationId() => this.RegistrationId != null;

        /// <summary>
        /// Gets and sets the property RegistrationType. Which tax this registration is for, or
        /// which entity identifier it carries (for example SALES_USE for a US state, VAT or GST
        /// elsewhere, FEDERAL_EIN for a US employer identification number). Optional.
        /// </summary>
        public TaxRegistrationType RegistrationType { get; set; }

        /// <summary>
        /// Checks to see if the RegistrationType property is set.
        /// </summary>
        internal bool IsSetRegistrationType() => this.RegistrationType != null;

        /// <summary>
        /// Gets and sets the property State. The state or province code (for example, "NY" or
        /// "CA"). Required for US and CA.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 64)]
        public string State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;
    }
}
