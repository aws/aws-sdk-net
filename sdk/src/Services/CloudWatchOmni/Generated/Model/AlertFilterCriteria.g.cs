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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// Filter criteria for ListAlerts. All members are optional; each omitted member is unconstrained.
    /// At most one of {@code names}, {@code namePrefix}, {@code ids} may be provided (mutually
    /// exclusive; the service rejects more than one). The remaining members combine with
    /// AND.
    /// </summary>
    public partial class AlertFilterCriteria
    {
        /// <summary>
        /// Gets and sets the property Ids. Filter to alerts whose {@link AlertId} exactly matches
        /// any entry (OR semantics). Mutually exclusive with {@code names} and {@code namePrefix}.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public List<string> Ids { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Ids property is set.
        /// </summary>
        internal bool IsSetIds() => this.Ids != null && (this.Ids.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property NamePrefix. Filter to alerts whose name starts with this
        /// prefix. Mutually exclusive with {@code names} and {@code ids}.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string NamePrefix { get; set; }

        /// <summary>
        /// Checks to see if the NamePrefix property is set.
        /// </summary>
        internal bool IsSetNamePrefix() => this.NamePrefix != null;

        /// <summary>
        /// Gets and sets the property Names. Filter to alerts whose name exactly matches any
        /// entry (OR semantics). Mutually exclusive with {@code namePrefix} and {@code ids}.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public List<string> Names { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Names property is set.
        /// </summary>
        internal bool IsSetNames() => this.Names != null && (this.Names.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property NotificationsEnabled. Filter to alerts by whether notifications
        /// are enabled.
        /// </summary>
        public bool? NotificationsEnabled { get; set; }

        /// <summary>
        /// Checks to see if the NotificationsEnabled property is set.
        /// </summary>
        internal bool IsSetNotificationsEnabled() => this.NotificationsEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property SloIds. Filter to alerts whose {@code rule.sloRule.sloId}
        /// matches any entry (OR semantics). Alerts with a telemetryRule never match, and an
        /// unknown id matches nothing. Combines with the other filters using AND; it is not part
        /// of the {@code names}, {@code namePrefix}, {@code ids} exclusion.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public List<string> SloIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the SloIds property is set.
        /// </summary>
        internal bool IsSetSloIds() => this.SloIds != null && (this.SloIds.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property StateValue. Filter to alerts currently in any of these
        /// states (OR semantics).
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 4)]
        public List<string> StateValue { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the StateValue property is set.
        /// </summary>
        internal bool IsSetStateValue() => this.StateValue != null && (this.StateValue.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
