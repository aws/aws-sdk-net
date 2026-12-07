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
    /// The whole declared harness and its invocation. Declaration completeness is not guaranteed.
    /// </summary>
    public partial class ValidationProofCode
    {
        /// <summary>
        /// Gets and sets the property Command. Exact command the existing gate ran. Absent: invocation
        /// was not recorded.
        /// </summary>
        [AWSProperty(Min = 1, Max = 131072)]
        public string Command { get; set; }

        /// <summary>
        /// Checks to see if the Command property is set.
        /// </summary>
        internal bool IsSetCommand() => this.Command != null;

        /// <summary>
        /// Gets and sets the property ProofCode. Runtime pre-gate text of declared program files,
        /// helpers, payloads, fixtures and configuration, in declaration order with the main
        /// file first when retained. Zero-byte helpers are skipped; whitespace-only nonempty
        /// files are retained. Legacy content has one unnamed payload entry. Command present
        /// and no entry having a path means command-only: one actual command entry.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public List<ValidationProofMaterial> ProofCode { get; set; } = AWSConfigs.InitializeCollections ? new List<ValidationProofMaterial>() : null;

        /// <summary>
        /// Checks to see if the ProofCode property is set.
        /// </summary>
        internal bool IsSetProofCode() => this.ProofCode != null && (this.ProofCode.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property WorkingDirectory. Repository-relative gate directory; a
        /// single dot means root. Absent: not recorded.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string WorkingDirectory { get; set; }

        /// <summary>
        /// Checks to see if the WorkingDirectory property is set.
        /// </summary>
        internal bool IsSetWorkingDirectory() => this.WorkingDirectory != null;
    }
}
