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
    /// Contains the data behind the failure mode finding resolution rate signal.
    /// </summary>
    public partial class FailureModeFindingResolutionRateDetails
    {
        /// <summary>
        /// Gets and sets the property OpenFindingCount. 
        /// <para>
        /// The number of open findings that the signal counted.
        /// </para>
        /// </summary>
        public int? OpenFindingCount { get; set; }

        /// <summary>
        /// Checks to see if the OpenFindingCount property is set.
        /// </summary>
        internal bool IsSetOpenFindingCount() => this.OpenFindingCount.HasValue;

        /// <summary>
        /// Gets and sets the property ResolvedFindingCount. 
        /// <para>
        /// The number of resolved findings that the signal counted.
        /// </para>
        /// </summary>
        public int? ResolvedFindingCount { get; set; }

        /// <summary>
        /// Checks to see if the ResolvedFindingCount property is set.
        /// </summary>
        internal bool IsSetResolvedFindingCount() => this.ResolvedFindingCount.HasValue;

        /// <summary>
        /// Gets and sets the property TotalOpenDays. 
        /// <para>
        /// The total number of days that those findings have been open, counted when the score
        /// was calculated.
        /// </para>
        /// </summary>
        public int? TotalOpenDays { get; set; }

        /// <summary>
        /// Checks to see if the TotalOpenDays property is set.
        /// </summary>
        internal bool IsSetTotalOpenDays() => this.TotalOpenDays.HasValue;

        /// <summary>
        /// Gets and sets the property TotalResolutionDays. 
        /// <para>
        /// The total number of days that your team took to resolve those findings.
        /// </para>
        /// </summary>
        public int? TotalResolutionDays { get; set; }

        /// <summary>
        /// Checks to see if the TotalResolutionDays property is set.
        /// </summary>
        internal bool IsSetTotalResolutionDays() => this.TotalResolutionDays.HasValue;
    }
}
