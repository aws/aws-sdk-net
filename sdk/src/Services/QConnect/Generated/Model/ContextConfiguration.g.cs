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

namespace Amazon.QConnect.Model
{
    /// <summary>
    /// Agent-level context configuration: the set of context sources plus list-level settings
    /// such as the merged context size cap.
    /// </summary>
    public partial class ContextConfiguration
    {
        /// <summary>
        /// Gets and sets the property Entries. 
        /// <para>
        /// The context sources for the AI Agent. You can configure between 1 and 20 context sources.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 20)]
        public List<ContextConfigurationEntry> Entries { get; set; } = AWSConfigs.InitializeCollections ? new List<ContextConfigurationEntry>() : null;

        /// <summary>
        /// Checks to see if the Entries property is set.
        /// </summary>
        internal bool IsSetEntries() => this.Entries != null && (this.Entries.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MaxMergedContextCharacters. Maximum size in characters
        /// of the merged context. Absent means the service merged-context default of 150000 characters
        /// applies
        /// </summary>
        [AWSProperty(Min = 1, Max = 200000)]
        public int? MaxMergedContextCharacters { get; set; }

        /// <summary>
        /// Checks to see if the MaxMergedContextCharacters property is set.
        /// </summary>
        internal bool IsSetMaxMergedContextCharacters() => this.MaxMergedContextCharacters.HasValue;
    }
}
