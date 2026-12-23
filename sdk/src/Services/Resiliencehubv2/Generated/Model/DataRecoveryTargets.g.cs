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
    /// Defines data recovery targets for a resilience policy.
    /// </summary>
    public partial class DataRecoveryTargets
    {
        /// <summary>
        /// Gets and sets the property TimeBetweenBackupsInMinutes. 
        /// <para>
        /// Specifies the target time between backups, in minutes. This is the longest interval
        /// between backups that your workload can tolerate. Valid values are 0–129,600 (90 days).
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 129600)]
        public int? TimeBetweenBackupsInMinutes { get; set; }

        /// <summary>
        /// Checks to see if the TimeBetweenBackupsInMinutes property is set.
        /// </summary>
        internal bool IsSetTimeBetweenBackupsInMinutes() => this.TimeBetweenBackupsInMinutes.HasValue;
    }
}
