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
    /// What customers could use instead of the app. Comparables that agree, with `costs.source`
    /// LIVE or ACTUALS, are needed for HIGH confidence; MEDIUM needs none.
    /// </summary>
    public partial class AlternativeInputs
    {
        /// <summary>
        /// Gets and sets the property Comparables. Comparable apps, each read from its public
        /// pricing page, used only when `comparablesOptIn` is OPTED_IN. Each usable one becomes
        /// an alternative customers weigh against the app. At most 5 are used, best quality first;
        /// the rest, and any that cannot be used, are returned in `alternatives.comparablesDropped`
        /// with the reason. With OPTED_OUT they are still validated, but not used and not listed
        /// there. Absent: no comparables.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public List<Comparable> Comparables { get; set; } = AWSConfigs.InitializeCollections ? new List<Comparable>() : null;

        /// <summary>
        /// Checks to see if the Comparables property is set.
        /// </summary>
        internal bool IsSetComparables() => this.Comparables != null && (this.Comparables.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ComparablesOptIn. The developer's explicit answer to whether
        /// comparable apps' public prices may be used. Required when `comparables` is sent. Absent
        /// otherwise: OPTED_OUT. Never inferred as OPTED_IN.
        /// </summary>
        public ComparablesOptIn ComparablesOptIn { get; set; }

        /// <summary>
        /// Checks to see if the ComparablesOptIn property is set.
        /// </summary>
        internal bool IsSetComparablesOptIn() => this.ComparablesOptIn != null;

        /// <summary>
        /// Gets and sets the property OutsideOptions. What customers do today without any product,
        /// such as doing the task by hand. Each one is an alternative customers weigh against
        /// the app, at its `monthlyCost`. These are not products, so they need no `comparablesOptIn`.
        /// Absent: none.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 5)]
        public List<OutsideOption> OutsideOptions { get; set; } = AWSConfigs.InitializeCollections ? new List<OutsideOption>() : null;

        /// <summary>
        /// Checks to see if the OutsideOptions property is set.
        /// </summary>
        internal bool IsSetOutsideOptions() => this.OutsideOptions != null && (this.OutsideOptions.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
