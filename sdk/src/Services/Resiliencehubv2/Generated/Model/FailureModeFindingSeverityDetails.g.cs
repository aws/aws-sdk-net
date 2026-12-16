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
    /// Contains the data behind the failure mode finding severity signal.
    /// </summary>
    public partial class FailureModeFindingSeverityDetails
    {
        /// <summary>
        /// Gets and sets the property OpenHighFindingCount. 
        /// <para>
        /// The number of open high severity findings.
        /// </para>
        /// </summary>
        public int? OpenHighFindingCount { get; set; }

        /// <summary>
        /// Checks to see if the OpenHighFindingCount property is set.
        /// </summary>
        internal bool IsSetOpenHighFindingCount() => this.OpenHighFindingCount.HasValue;

        /// <summary>
        /// Gets and sets the property OpenLowFindingCount. 
        /// <para>
        /// The number of open low severity findings.
        /// </para>
        /// </summary>
        public int? OpenLowFindingCount { get; set; }

        /// <summary>
        /// Checks to see if the OpenLowFindingCount property is set.
        /// </summary>
        internal bool IsSetOpenLowFindingCount() => this.OpenLowFindingCount.HasValue;

        /// <summary>
        /// Gets and sets the property OpenMediumFindingCount. 
        /// <para>
        /// The number of open medium severity findings.
        /// </para>
        /// </summary>
        public int? OpenMediumFindingCount { get; set; }

        /// <summary>
        /// Checks to see if the OpenMediumFindingCount property is set.
        /// </summary>
        internal bool IsSetOpenMediumFindingCount() => this.OpenMediumFindingCount.HasValue;
    }
}
