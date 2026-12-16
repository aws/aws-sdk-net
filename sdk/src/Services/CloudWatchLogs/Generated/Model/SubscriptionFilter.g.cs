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

namespace Amazon.CloudWatchLogs.Model
{
    /// <summary>
    /// Represents a subscription filter.
    /// </summary>
    public partial class SubscriptionFilter
    {
        /// <summary>
        /// Gets and sets the property ApplyOnTransformedLogs. 
        /// <para>
        /// This parameter is valid only for log groups that have an active log transformer. For
        /// more information about log transformers, see <a href="https://docs.aws.amazon.com/AmazonCloudWatchLogs/latest/APIReference/API_PutTransformer.html">PutTransformer</a>.
        /// </para>
        ///  
        /// <para>
        /// If this value is <c>true</c>, the subscription filter is applied on the transformed
        /// version of the log events instead of the original ingested log events.
        /// </para>
        /// </summary>
        public bool? ApplyOnTransformedLogs { get; set; }

        /// <summary>
        /// Checks to see if the ApplyOnTransformedLogs property is set.
        /// </summary>
        internal bool IsSetApplyOnTransformedLogs() => this.ApplyOnTransformedLogs.HasValue;

        /// <summary>
        /// Gets and sets the property CreationTime. 
        /// <para>
        /// The creation time of the subscription filter, expressed as the number of milliseconds
        /// after <c>Jan 1, 1970 00:00:00 UTC</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public long? CreationTime { get; set; }

        /// <summary>
        /// Checks to see if the CreationTime property is set.
        /// </summary>
        internal bool IsSetCreationTime() => this.CreationTime.HasValue;

        /// <summary>
        /// Gets and sets the property DestinationArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the destination. This is absent for subscription
        /// filters that deliver to an OTLP endpoint. For those, see <c>otlpDestination</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public string DestinationArn { get; set; }

        /// <summary>
        /// Checks to see if the DestinationArn property is set.
        /// </summary>
        internal bool IsSetDestinationArn() => this.DestinationArn != null;

        /// <summary>
        /// Gets and sets the property Distribution.
        /// </summary>
        public Distribution Distribution { get; set; }

        /// <summary>
        /// Checks to see if the Distribution property is set.
        /// </summary>
        internal bool IsSetDistribution() => this.Distribution != null;

        /// <summary>
        /// Gets and sets the property EmitSystemFields. 
        /// <para>
        /// The list of system fields that are included in the log events sent to the subscription
        /// destination. Returns the <c>emitSystemFields</c> value if it was specified when the
        /// subscription filter was created.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> EmitSystemFields { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the EmitSystemFields property is set.
        /// </summary>
        internal bool IsSetEmitSystemFields() => this.EmitSystemFields != null && (this.EmitSystemFields.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property FieldSelectionCriteria. 
        /// <para>
        /// The filter expression that specifies which log events are processed by this subscription
        /// filter based on system fields. Returns the <c>fieldSelectionCriteria</c> value if
        /// it was specified when the subscription filter was created.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 2000)]
        public string FieldSelectionCriteria { get; set; }

        /// <summary>
        /// Checks to see if the FieldSelectionCriteria property is set.
        /// </summary>
        internal bool IsSetFieldSelectionCriteria() => this.FieldSelectionCriteria != null;

        /// <summary>
        /// Gets and sets the property FilterName. 
        /// <para>
        /// The name of the subscription filter.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string FilterName { get; set; }

        /// <summary>
        /// Checks to see if the FilterName property is set.
        /// </summary>
        internal bool IsSetFilterName() => this.FilterName != null;

        /// <summary>
        /// Gets and sets the property FilterPattern.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string FilterPattern { get; set; }

        /// <summary>
        /// Checks to see if the FilterPattern property is set.
        /// </summary>
        internal bool IsSetFilterPattern() => this.FilterPattern != null;

        /// <summary>
        /// Gets and sets the property LogGroupName. 
        /// <para>
        /// The name of the log group.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string LogGroupName { get; set; }

        /// <summary>
        /// Checks to see if the LogGroupName property is set.
        /// </summary>
        internal bool IsSetLogGroupName() => this.LogGroupName != null;

        /// <summary>
        /// Gets and sets the property OtlpDestination. 
        /// <para>
        /// The configuration of the OTLP endpoint that this subscription filter delivers log
        /// events to. This is present only for subscription filters created with <c>otlpDestination</c>.
        /// For these filters, <c>destinationArn</c>, <c>roleArn</c>, and <c>distribution</c>
        /// are absent. Secret values are never returned, only the ARNs of the secrets.
        /// </para>
        /// </summary>
        public OtlpDestinationConfiguration OtlpDestination { get; set; }

        /// <summary>
        /// Checks to see if the OtlpDestination property is set.
        /// </summary>
        internal bool IsSetOtlpDestination() => this.OtlpDestination != null;

        /// <summary>
        /// Gets and sets the property RoleArn. 
        /// <para>
        /// 
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public string RoleArn { get; set; }

        /// <summary>
        /// Checks to see if the RoleArn property is set.
        /// </summary>
        internal bool IsSetRoleArn() => this.RoleArn != null;
    }
}
