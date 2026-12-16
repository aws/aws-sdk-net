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

namespace Amazon.MarketplaceDiscovery.Model
{
    /// <summary>
    /// A term attached to a principal offer. Each element contains exactly one term type,
    /// such as a discount pricing term, validity term, or legal term.
    /// </summary>
    public partial class PrincipalOfferTerm
    {
        /// <summary>
        /// Gets and sets the property DiscountPricingTerm. 
        /// <para>
        /// A discount pricing term defining per-product, per-dimension discount percentages.
        /// </para>
        /// </summary>
        public DiscountPricingTerm DiscountPricingTerm { get; set; }

        /// <summary>
        /// Checks to see if the DiscountPricingTerm property is set.
        /// </summary>
        internal bool IsSetDiscountPricingTerm() => this.DiscountPricingTerm != null;

        /// <summary>
        /// Gets and sets the property LegalTerm. 
        /// <para>
        /// A legal term containing documents proposed to you.
        /// </para>
        /// </summary>
        public LegalTerm LegalTerm { get; set; }

        /// <summary>
        /// Checks to see if the LegalTerm property is set.
        /// </summary>
        internal bool IsSetLegalTerm() => this.LegalTerm != null;

        /// <summary>
        /// Gets and sets the property ValidityTerm. 
        /// <para>
        /// A validity term specifying the duration or date range of the agreement.
        /// </para>
        /// </summary>
        public ValidityTerm ValidityTerm { get; set; }

        /// <summary>
        /// Checks to see if the ValidityTerm property is set.
        /// </summary>
        internal bool IsSetValidityTerm() => this.ValidityTerm != null;
    }
}
