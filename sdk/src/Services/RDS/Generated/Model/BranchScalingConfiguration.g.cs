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

namespace Amazon.RDS.Model
{
    /// <summary>
    /// Specifies the capacity settings of a branch: its maximum capacity in Aurora capacity
    /// units (ACUs), and how long it can be idle before it pauses. The minimum capacity of
    /// a branch is always 0 ACUs.
    /// </summary>
    public partial class BranchScalingConfiguration
    {
        /// <summary>
        /// Gets and sets the property MaxCapacity. 
        /// <para>
        /// The maximum capacity of the branch, in Aurora capacity units (ACUs).
        /// </para>
        ///  
        /// <para>
        /// Default: 16
        /// </para>
        ///  
        /// <para>
        /// The following constraints apply to this parameter:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Must be a value from 1 to 64, in steps of 0.5.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For a free plan account, must be a value from 1 to 4. The default is 4.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public double? MaxCapacity { get; set; }

        /// <summary>
        /// Checks to see if the MaxCapacity property is set.
        /// </summary>
        internal bool IsSetMaxCapacity() => this.MaxCapacity.HasValue;

        /// <summary>
        /// Gets and sets the property SecondsUntilAutoPause. 
        /// <para>
        /// The number of seconds the branch can be idle before it pauses.
        /// </para>
        ///  
        /// <para>
        /// Default: 300 (5 minutes)
        /// </para>
        ///  
        /// <para>
        /// Constraints: Must be a value from 300 (5 minutes) to 86400 (24 hours).
        /// </para>
        /// </summary>
        public int? SecondsUntilAutoPause { get; set; }

        /// <summary>
        /// Checks to see if the SecondsUntilAutoPause property is set.
        /// </summary>
        internal bool IsSetSecondsUntilAutoPause() => this.SecondsUntilAutoPause.HasValue;
    }
}
