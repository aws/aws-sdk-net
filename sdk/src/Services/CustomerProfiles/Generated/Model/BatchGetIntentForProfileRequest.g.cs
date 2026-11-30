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
    /// Container for the parameters to the BatchGetIntentForProfile operation. Returns intents
    /// for a profile. Predictive Intent analyzes the recent web clickstream activity of the
    /// profile to generate the requested intents. The profile is identified using a search
    /// key, which consists of a <c>KeyName</c> and a <c>KeyValues</c> list. <para> The search
    /// key must match exactly one profile. If no profile matches the search key, the operation
    /// returns a <c>ResourceNotFoundException</c>. If more than one profile matches the search
    /// key, the operation returns a <c>BadRequestException</c>. </para> <para> The operation
    /// supports partial success. Intents that can't be generated, for example because the
    /// intent type isn't enabled in the intent definition or the profile doesn't have enough
    /// recent activity, are returned in <c>Errors</c>. </para>
    /// </summary>
    public partial class BatchGetIntentForProfileRequest : AmazonCustomerProfilesRequest
    {
        /// <summary>
        /// Gets and sets the property DomainName. 
        /// <para>
        /// The unique name of the Customer Profiles domain.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string DomainName { get; set; }

        /// <summary>
        /// Checks to see if the DomainName property is set.
        /// </summary>
        internal bool IsSetDomainName() => this.DomainName != null;

        /// <summary>
        /// Gets and sets the property IntentDomain. 
        /// <para>
        /// The intent domain of the intent definition. The only supported value is <c>DEFAULT</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public IntentDomain IntentDomain { get; set; }

        /// <summary>
        /// Checks to see if the IntentDomain property is set.
        /// </summary>
        internal bool IsSetIntentDomain() => this.IntentDomain != null;

        /// <summary>
        /// Gets and sets the property Intents. 
        /// <para>
        /// A list of intent types to generate. Intent types that aren't enabled in the intent
        /// definition are returned in <c>Errors</c> with the <c>INTENT_NOT_ENABLED</c> error
        /// code.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 10)]
        public List<string> Intents { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Intents property is set.
        /// </summary>
        internal bool IsSetIntents() => this.Intents != null && (this.Intents.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property KeyName. 
        /// <para>
        /// A searchable identifier of a customer profile. You can use a predefined key, such
        /// as <c>_profileId</c>, <c>_phone</c>, or <c>_email</c>, or a custom-defined key. For
        /// more information, see <a href="https://docs.aws.amazon.com/connect/latest/adminguide/mapping-key-definitions.html#object-type-mapping-default-search-keys">Key
        /// definitions in Customer Profiles object type mappings</a>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string KeyName { get; set; }

        /// <summary>
        /// Checks to see if the KeyName property is set.
        /// </summary>
        internal bool IsSetKeyName() => this.KeyName != null;

        /// <summary>
        /// Gets and sets the property KeyValues. 
        /// <para>
        /// A list of key values. Provide one value for each field of the search key.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 10)]
        public List<string> KeyValues { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the KeyValues property is set.
        /// </summary>
        internal bool IsSetKeyValues() => this.KeyValues != null && (this.KeyValues.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
