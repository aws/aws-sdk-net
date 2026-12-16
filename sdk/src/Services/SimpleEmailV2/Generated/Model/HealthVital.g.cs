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

namespace Amazon.SimpleEmailV2.Model
{
    /// <summary>
    /// An assessment of one aspect of email deliverability. <c>READINESS</c> covers your
    /// sending setup, <c>DELIVERY</c> covers whether messages reach recipients' mail servers,
    /// and <c>ENGAGEMENT</c> covers how recipients respond to your messages.
    /// </summary>
    public partial class HealthVital
    {
        /// <summary>
        /// Gets and sets the property Issues. 
        /// <para>
        /// The issues that lower the vital, one entry for each problem.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 50)]
        public List<HealthIssue> Issues { get; set; } = AWSConfigs.InitializeCollections ? new List<HealthIssue>() : null;

        /// <summary>
        /// Checks to see if the Issues property is set.
        /// </summary>
        internal bool IsSetIssues() => this.Issues != null && (this.Issues.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MaxScore. 
        /// <para>
        /// The maximum possible score for this vital. For a scored vital, the difference between
        /// <c>MaxScore</c> and <c>Score</c> is the total points deducted by its issues.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public int? MaxScore { get; set; }

        /// <summary>
        /// Checks to see if the MaxScore property is set.
        /// </summary>
        internal bool IsSetMaxScore() => this.MaxScore.HasValue;

        /// <summary>
        /// Gets and sets the property Reason. 
        /// <para>
        /// When present, explains why the vital has the status <c>INSUFFICIENT_DATA</c>.
        /// </para>
        /// </summary>
        public HealthStatusReason Reason { get; set; }

        /// <summary>
        /// Checks to see if the Reason property is set.
        /// </summary>
        internal bool IsSetReason() => this.Reason != null;

        /// <summary>
        /// Gets and sets the property Score. 
        /// <para>
        /// The current score for this vital. Absent when <c>Status</c> is <c>INSUFFICIENT_DATA</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public int? Score { get; set; }

        /// <summary>
        /// Checks to see if the Score property is set.
        /// </summary>
        internal bool IsSetScore() => this.Score.HasValue;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the vital. Amazon SES returns <c>HEALTHY</c>, <c>WARNING</c>, or <c>INSUFFICIENT_DATA</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public HealthStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property VitalName. 
        /// <para>
        /// The name of the vital: <c>READINESS</c>, <c>DELIVERY</c>, or <c>ENGAGEMENT</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public HealthVitalName VitalName { get; set; }

        /// <summary>
        /// Checks to see if the VitalName property is set.
        /// </summary>
        internal bool IsSetVitalName() => this.VitalName != null;
    }
}
