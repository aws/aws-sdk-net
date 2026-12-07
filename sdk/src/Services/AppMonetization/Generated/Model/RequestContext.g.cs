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
    /// Where the inputs came from, and notes on them. None of these members changes a price,
    /// plan, verdict or confidence label; they only label and word the inputs in `summary`
    /// and `details`.
    /// </summary>
    public partial class RequestContext
    {
        /// <summary>
        /// Gets and sets the property CustomerTypeDescriptions. One line on who each customer
        /// type is, by `market.customerTypes` name. Absent for a type: only its name is shown.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 3)]
        public Dictionary<string, string> CustomerTypeDescriptions { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the CustomerTypeDescriptions property is set.
        /// </summary>
        internal bool IsSetCustomerTypeDescriptions() => this.CustomerTypeDescriptions != null && (this.CustomerTypeDescriptions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ExpectedUsersBasis. Where `market.expectedUsers` came from.
        /// Absent: the rendered text labels it a rough guess from the app's category.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 256)]
        public string ExpectedUsersBasis { get; set; }

        /// <summary>
        /// Checks to see if the ExpectedUsersBasis property is set.
        /// </summary>
        internal bool IsSetExpectedUsersBasis() => this.ExpectedUsersBasis != null;

        /// <summary>
        /// Gets and sets the property NonAwsCostsNote. The developer's note on non-AWS costs.
        /// Absent: the rendered text says none were found (and names any `costs.unknown` items).
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 256)]
        public string NonAwsCostsNote { get; set; }

        /// <summary>
        /// Checks to see if the NonAwsCostsNote property is set.
        /// </summary>
        internal bool IsSetNonAwsCostsNote() => this.NonAwsCostsNote != null;

        /// <summary>
        /// Gets and sets the property UsageSources. Whether each action's `typicalMonthlyUsage`
        /// is an estimate or was measured on a deployed app (the last 30 days' average per active
        /// user), by action name. Absent for an action: ESTIMATE.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 10)]
        public Dictionary<string, string> UsageSources { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the UsageSources property is set.
        /// </summary>
        internal bool IsSetUsageSources() => this.UsageSources != null && (this.UsageSources.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ValueBasis. How the value figures (`minutesSaved`, `moneySaved`
        /// or `valuePerUse`, and `valueShare`) were worked out, for example "drafting a reply
        /// by hand takes about 10 minutes". Shown on the Value row of `summary`, and with the
        /// value inputs in `details`. Absent: not shown.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 256)]
        public string ValueBasis { get; set; }

        /// <summary>
        /// Checks to see if the ValueBasis property is set.
        /// </summary>
        internal bool IsSetValueBasis() => this.ValueBasis != null;
    }
}
