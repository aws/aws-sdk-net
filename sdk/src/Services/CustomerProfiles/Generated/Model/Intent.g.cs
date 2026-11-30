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
    /// Identifies an intent by its intent domain and intent type.
    /// </summary>
    public partial class Intent
    {
        /// <summary>
        /// Gets and sets the property IntentDomain. 
        /// <para>
        /// The intent domain of the intent. The only supported value is <c>DEFAULT</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public IntentDomain IntentDomain { get; set; }

        /// <summary>
        /// Checks to see if the IntentDomain property is set.
        /// </summary>
        internal bool IsSetIntentDomain() => this.IntentDomain != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The intent type. You can use <c>PRICE_SENSITIVITY</c>, <c>UPGRADE_UPSELL_PROPENSITY</c>,
        /// or <c>LAST_SEARCH_INTENT</c>. <c>WEB_SESSION_SUMMARY</c> can't be used in an intent
        /// filter.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public IntentType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
