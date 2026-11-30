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

namespace Amazon.CustomerProfiles.Model
{
    /// <summary>
    /// An intent generated for a profile.
    /// </summary>
    public partial class IntentResult
    {
        /// <summary>
        /// Gets and sets the property IntentType. 
        /// <para>
        /// The intent type.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public IntentType IntentType { get; set; }

        /// <summary>
        /// Checks to see if the IntentType property is set.
        /// </summary>
        internal bool IsSetIntentType() => this.IntentType != null;

        /// <summary>
        /// Gets and sets the property Summary. 
        /// <para>
        /// A natural language summary of the intent. This is returned for the <c>WEB_SESSION_SUMMARY</c>
        /// and <c>LAST_SEARCH_INTENT</c> intent types.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 4000)]
        public string Summary { get; set; }

        /// <summary>
        /// Checks to see if the Summary property is set.
        /// </summary>
        internal bool IsSetSummary() => this.Summary != null;

        /// <summary>
        /// Gets and sets the property Value. 
        /// <para>
        /// The classification of the intent, such as <c>HIGH</c> or <c>LOW</c>. This is returned
        /// for the <c>PRICE_SENSITIVITY</c> and <c>UPGRADE_UPSELL_PROPENSITY</c> intent types.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 255)]
        public string Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value != null;
    }
}
