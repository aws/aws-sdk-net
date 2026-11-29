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
    /// An alert built on a service level objective (SLO). The service evaluates the SLO's
    /// published burn rates and error budget on the alert's behalf and GetAlert returns the
    /// rule as written. CreateAlert requires sloId, condition and evaluation. UpdateAlert
    /// applies each supplied member independently and preserves omitted members.
    /// </summary>
    public partial class SloRule
    {
        /// <summary>
        /// Gets and sets the property Condition. What makes the alert fire. Exactly one member
        /// is set. Required on create; omit on update to keep the current condition. When supplied
        /// on update, the condition block is replaced whole.
        /// </summary>
        public SloAlertCondition Condition { get; set; }

        /// <summary>
        /// Checks to see if the Condition property is set.
        /// </summary>
        internal bool IsSetCondition() => this.Condition != null;

        /// <summary>
        /// Gets and sets the property Evaluation. The evaluation cadence and durations. Required
        /// on create; omit on update to keep the current evaluation settings. When supplied on
        /// update, the evaluation block is replaced whole.
        /// </summary>
        public AlertEvaluation Evaluation { get; set; }

        /// <summary>
        /// Checks to see if the Evaluation property is set.
        /// </summary>
        internal bool IsSetEvaluation() => this.Evaluation != null;

        /// <summary>
        /// Gets and sets the property NoData. How the alert behaves when no fresh SLO measurement
        /// is available. Omit on create to use NODATA. Omit on update to keep the current behavior.
        /// When supplied on update, the noData block is replaced whole.
        /// </summary>
        public NoData NoData { get; set; }

        /// <summary>
        /// Checks to see if the NoData property is set.
        /// </summary>
        internal bool IsSetNoData() => this.NoData != null;

        /// <summary>
        /// Gets and sets the property SloId. The SLO the alert is built on. It must be in the
        /// same space as the alert, and the caller must be allowed to read it. Required on create;
        /// omit on update to keep the current SLO.
        /// </summary>
        [AWSProperty(Min = 32, Max = 32)]
        public string SloId { get; set; }

        /// <summary>
        /// Checks to see if the SloId property is set.
        /// </summary>
        internal bool IsSetSloId() => this.SloId != null;
    }
}
