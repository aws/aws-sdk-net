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

namespace Amazon.DevOpsAgent.Model
{
    /// <summary>
    /// Criteria that choose which investigations post to an integration, by priority, source
    /// integration and triage outcome. A field that you omit doesn't filter.
    /// </summary>
    public partial class NotificationFilter
    {
        /// <summary>
        /// Gets and sets the property ExcludedTriageOutcomes. 
        /// <para>
        /// The triage outcomes whose notices AWS DevOps Agent leaves out. <c>LINKED</c> leaves
        /// out notices that triage linked an incident to another investigation, and <c>SKIPPED</c>
        /// leaves out notices that triage skipped one. A left-out outcome also leaves out the
        /// later notice when the incident is unlinked, unskipped or canceled.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2)]
        public List<string> ExcludedTriageOutcomes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ExcludedTriageOutcomes property is set.
        /// </summary>
        internal bool IsSetExcludedTriageOutcomes() => this.ExcludedTriageOutcomes != null && (this.ExcludedTriageOutcomes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Priorities. 
        /// <para>
        /// The investigation priorities that post to the integration. AWS DevOps Agent doesn't
        /// post updates about an investigation whose priority isn't in this list.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 5)]
        public List<string> Priorities { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Priorities property is set.
        /// </summary>
        internal bool IsSetPriorities() => this.Priorities != null && (this.Priorities.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SourceAssociationIds. 
        /// <para>
        /// The IDs of the associations, in the same agent space, whose investigations post to
        /// the integration. An investigation's source is the integration that started it. An
        /// investigation without a source always matches. Valid only on Slack and Microsoft Teams
        /// associations.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 25)]
        public List<string> SourceAssociationIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the SourceAssociationIds property is set.
        /// </summary>
        internal bool IsSetSourceAssociationIds() => this.SourceAssociationIds != null && (this.SourceAssociationIds.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
