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

namespace Amazon.AmplifyGen3.Model
{
    /// <summary>
    /// The current state of a gradual rollout.
    /// </summary>
    public partial class GradualRolloutState
    {
        /// <summary>
        /// Gets and sets the property CurrentStageIndex. 
        /// <para>
        /// The index of the current gradual rollout stage.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 19)]
        public int? CurrentStageIndex { get; set; }

        /// <summary>
        /// Checks to see if the CurrentStageIndex property is set.
        /// </summary>
        internal bool IsSetCurrentStageIndex() => this.CurrentStageIndex.HasValue;

        /// <summary>
        /// Gets and sets the property EndedAt. 
        /// <para>
        /// The time at which processing ended. The value is in ISO-8601 format.
        /// </para>
        /// </summary>
        public DateTime? EndedAt { get; set; }

        /// <summary>
        /// Checks to see if the EndedAt property is set.
        /// </summary>
        internal bool IsSetEndedAt() => this.EndedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Schedule. 
        /// <para>
        /// The stages of the gradual rollout.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 20)]
        public List<RolloutStage> Schedule { get; set; } = AWSConfigs.InitializeCollections ? new List<RolloutStage>() : null;

        /// <summary>
        /// Checks to see if the Schedule property is set.
        /// </summary>
        internal bool IsSetSchedule() => this.Schedule != null && (this.Schedule.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SourceRoutingConfig. 
        /// <para>
        /// The traffic routing at the start of the gradual rollout.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1)]
        public List<RoutingConfigEntry> SourceRoutingConfig { get; set; } = AWSConfigs.InitializeCollections ? new List<RoutingConfigEntry>() : null;

        /// <summary>
        /// Checks to see if the SourceRoutingConfig property is set.
        /// </summary>
        internal bool IsSetSourceRoutingConfig() => this.SourceRoutingConfig != null && (this.SourceRoutingConfig.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property StartedAt. 
        /// <para>
        /// The time at which processing started. The value is in ISO-8601 format.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? StartedAt { get; set; }

        /// <summary>
        /// Checks to see if the StartedAt property is set.
        /// </summary>
        internal bool IsSetStartedAt() => this.StartedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the resource.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public GradualRolloutStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property TargetRoutingConfig. 
        /// <para>
        /// The traffic routing at the end of the gradual rollout.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1)]
        public List<RoutingConfigEntry> TargetRoutingConfig { get; set; } = AWSConfigs.InitializeCollections ? new List<RoutingConfigEntry>() : null;

        /// <summary>
        /// Checks to see if the TargetRoutingConfig property is set.
        /// </summary>
        internal bool IsSetTargetRoutingConfig() => this.TargetRoutingConfig != null && (this.TargetRoutingConfig.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
