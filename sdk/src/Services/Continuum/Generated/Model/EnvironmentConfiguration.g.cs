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
    /// Environment-level operating policy.
    /// </summary>
    public partial class EnvironmentConfiguration
    {
        /// <summary>
        /// Gets and sets the property FocusMode. 
        /// <para>
        /// Which findings Continuum pursues, by the severity reported when the finding is created.
        /// Defaults to COMPREHENSIVE.
        /// </para>
        /// </summary>
        public FocusMode FocusMode { get; set; }

        /// <summary>
        /// Checks to see if the FocusMode property is set.
        /// </summary>
        internal bool IsSetFocusMode() => this.FocusMode != null;

        /// <summary>
        /// Gets and sets the property IssueBudget. 
        /// <para>
        /// Caps the new issues each scan may start. Absent, or maxIssuesPerScan 0, means no cap.
        /// A change takes effect at the next scan.
        /// </para>
        /// </summary>
        public IssueBudget IssueBudget { get; set; }

        /// <summary>
        /// Checks to see if the IssueBudget property is set.
        /// </summary>
        internal bool IsSetIssueBudget() => this.IssueBudget != null;

        /// <summary>
        /// Gets and sets the property Network. 
        /// <para>
        /// Network policy for agent execution.
        /// </para>
        /// </summary>
        public EnvironmentNetworkConfiguration Network { get; set; }

        /// <summary>
        /// Checks to see if the Network property is set.
        /// </summary>
        internal bool IsSetNetwork() => this.Network != null;

        /// <summary>
        /// Gets and sets the property PatchCreationPolicy. 
        /// <para>
        /// The patch Creation Policy.
        /// </para>
        /// </summary>
        public PatchCreationPolicy PatchCreationPolicy { get; set; }

        /// <summary>
        /// Checks to see if the PatchCreationPolicy property is set.
        /// </summary>
        internal bool IsSetPatchCreationPolicy() => this.PatchCreationPolicy != null;

        /// <summary>
        /// Gets and sets the property ScanFrequency. 
        /// <para>
        /// The scan Frequency.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 3, Max = 64)]
        public string ScanFrequency { get; set; }

        /// <summary>
        /// Checks to see if the ScanFrequency property is set.
        /// </summary>
        internal bool IsSetScanFrequency() => this.ScanFrequency != null;
    }
}
