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
    /// Defines the availability service level objective (SLO) for a resilience policy.
    /// </summary>
    public partial class AvailabilitySlo
    {
        /// <summary>
        /// Gets and sets the property Target. 
        /// <para>
        /// The target availability percentage. Choose the value that matches how much downtime
        /// your service can tolerate. There's no default value. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// 99.9 - Allows about 8.8 hours of downtime per year.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// 99.95 - Allows about 4.4 hours of downtime per year.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// 99.99 - Allows about 53 minutes of downtime per year.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public double? Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target.HasValue;
    }
}
