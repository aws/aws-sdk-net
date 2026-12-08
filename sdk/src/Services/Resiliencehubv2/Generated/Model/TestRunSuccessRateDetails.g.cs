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
    /// Contains the data behind the test run success rate signal.
    /// </summary>
    public partial class TestRunSuccessRateDetails
    {
        /// <summary>
        /// Gets and sets the property PassedTestRunCount. 
        /// <para>
        /// The number of recommended test templates whose latest run passed.
        /// </para>
        /// </summary>
        public int? PassedTestRunCount { get; set; }

        /// <summary>
        /// Checks to see if the PassedTestRunCount property is set.
        /// </summary>
        internal bool IsSetPassedTestRunCount() => this.PassedTestRunCount.HasValue;

        /// <summary>
        /// Gets and sets the property TotalTestRunCount. 
        /// <para>
        /// The number of recommended test templates whose latest run passed or failed.
        /// </para>
        /// </summary>
        public int? TotalTestRunCount { get; set; }

        /// <summary>
        /// Checks to see if the TotalTestRunCount property is set.
        /// </summary>
        internal bool IsSetTotalTestRunCount() => this.TotalTestRunCount.HasValue;
    }
}
