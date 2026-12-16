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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// The code Configuration Details.
    /// </summary>
    public partial class CodeConfigurationDetails
    {
        /// <summary>
        /// Gets and sets the property CollectorDetails. 
        /// <para>
        /// Collector data access configuration returned for an environment.
        /// </para>
        /// </summary>
        public CollectorDetails CollectorDetails { get; set; }

        /// <summary>
        /// Checks to see if the CollectorDetails property is set.
        /// </summary>
        internal bool IsSetCollectorDetails() => this.CollectorDetails != null;

        /// <summary>
        /// Gets and sets the property EnvironmentConfiguration. 
        /// <para>
        /// Environment-level operating policy.
        /// </para>
        /// </summary>
        public EnvironmentConfiguration EnvironmentConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentConfiguration property is set.
        /// </summary>
        internal bool IsSetEnvironmentConfiguration() => this.EnvironmentConfiguration != null;

        /// <summary>
        /// Gets and sets the property LatestScan. 
        /// <para>
        /// The latest Scan.
        /// </para>
        /// </summary>
        public CodeScanSummary LatestScan { get; set; }

        /// <summary>
        /// Checks to see if the LatestScan property is set.
        /// </summary>
        internal bool IsSetLatestScan() => this.LatestScan != null;

        /// <summary>
        /// Gets and sets the property SourceConfiguration. 
        /// <para>
        /// GA source configuration for code and customer-authored context.
        /// </para>
        /// </summary>
        public EnvironmentSourceConfiguration SourceConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the SourceConfiguration property is set.
        /// </summary>
        internal bool IsSetSourceConfiguration() => this.SourceConfiguration != null;
    }
}
