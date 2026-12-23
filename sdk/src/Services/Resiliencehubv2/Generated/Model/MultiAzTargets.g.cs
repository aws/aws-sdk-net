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

namespace Amazon.Resiliencehubv2.Model
{
    /// <summary>
    /// Defines the multi-AZ disaster recovery targets for a resilience policy.
    /// </summary>
    public partial class MultiAzTargets
    {
        /// <summary>
        /// Gets and sets the property DisasterRecoveryApproach. 
        /// <para>
        /// The disaster recovery approach for multi-AZ.
        /// </para>
        /// </summary>
        public MultiAzDisasterRecoveryApproach DisasterRecoveryApproach { get; set; }

        /// <summary>
        /// Checks to see if the DisasterRecoveryApproach property is set.
        /// </summary>
        internal bool IsSetDisasterRecoveryApproach() => this.DisasterRecoveryApproach != null;

        /// <summary>
        /// Gets and sets the property RpoInMinutes. 
        /// <para>
        /// Specifies the recovery point objective (RPO) target for multiple Availability Zones
        /// (multi-AZ), in minutes. This is the most data loss, measured in time, that your workload
        /// can tolerate if an Availability Zone fails. Valid values are 0–129,600 (90 days).
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 129600)]
        public int? RpoInMinutes { get; set; }

        /// <summary>
        /// Checks to see if the RpoInMinutes property is set.
        /// </summary>
        internal bool IsSetRpoInMinutes() => this.RpoInMinutes.HasValue;

        /// <summary>
        /// Gets and sets the property RtoInMinutes. 
        /// <para>
        /// Specifies the recovery time objective (RTO) target for multiple Availability Zones
        /// (multi-AZ), in minutes. This is the longest time that your workload can take to recover
        /// if an Availability Zone fails. Valid values are 0–129,600 (90 days).
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 129600)]
        public int? RtoInMinutes { get; set; }

        /// <summary>
        /// Checks to see if the RtoInMinutes property is set.
        /// </summary>
        internal bool IsSetRtoInMinutes() => this.RtoInMinutes.HasValue;
    }
}
