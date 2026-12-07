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
    /// Defines a filter on the intents of a profile. An event trigger with an intent filter
    /// triggers the destination only for profiles whose intents meet the filter.
    /// </summary>
    public partial class IntentFilterDefinition
    {
        /// <summary>
        /// Gets and sets the property Groups. 
        /// <para>
        /// A list of groups of intent conditions. Only one group is supported.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1)]
        public List<IntentFilterGroup> Groups { get; set; } = AWSConfigs.InitializeCollections ? new List<IntentFilterGroup>() : null;

        /// <summary>
        /// Checks to see if the Groups property is set.
        /// </summary>
        internal bool IsSetGroups() => this.Groups != null && (this.Groups.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property LogicalOperator. 
        /// <para>
        /// The operator used to combine the groups.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public EventTriggerLogicalOperator LogicalOperator { get; set; }

        /// <summary>
        /// Checks to see if the LogicalOperator property is set.
        /// </summary>
        internal bool IsSetLogicalOperator() => this.LogicalOperator != null;
    }
}
