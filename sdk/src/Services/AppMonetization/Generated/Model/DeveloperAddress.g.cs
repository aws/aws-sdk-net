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
    /// A seller's postal address. All street, city, state, and postal fields are personally
    /// identifiable.
    /// </summary>
    public partial class DeveloperAddress
    {
        /// <summary>
        /// Gets and sets the property City. The city of the street address.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 100)]
        public string City { get; set; }

        /// <summary>
        /// Checks to see if the City property is set.
        /// </summary>
        internal bool IsSetCity() => this.City != null;

        /// <summary>
        /// Gets and sets the property Country. The ISO 3166-1 alpha-2 country code.
        /// </summary>
        [AWSProperty(Required = true, Min = 2, Max = 2)]
        public string Country { get; set; }

        /// <summary>
        /// Checks to see if the Country property is set.
        /// </summary>
        internal bool IsSetCountry() => this.Country != null;

        /// <summary>
        /// Gets and sets the property PostalCode. The postal or ZIP code.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 16)]
        public string PostalCode { get; set; }

        /// <summary>
        /// Checks to see if the PostalCode property is set.
        /// </summary>
        internal bool IsSetPostalCode() => this.PostalCode != null;

        /// <summary>
        /// Gets and sets the property State. The state or province.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 64)]
        public string State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;

        /// <summary>
        /// Gets and sets the property Street1. The first line of the street address.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 255)]
        public string Street1 { get; set; }

        /// <summary>
        /// Checks to see if the Street1 property is set.
        /// </summary>
        internal bool IsSetStreet1() => this.Street1 != null;

        /// <summary>
        /// Gets and sets the property Street2. The second line of the street address.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 255)]
        public string Street2 { get; set; }

        /// <summary>
        /// Checks to see if the Street2 property is set.
        /// </summary>
        internal bool IsSetStreet2() => this.Street2 != null;
    }
}
