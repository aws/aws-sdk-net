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
    /// Proof of exploitability the validation agent produced by executing code against the
    /// repository under test, with the output that execution produced.
    /// </summary>
    public partial class ValidationExecutedProof
    {
        /// <summary>
        /// Gets and sets the property Code. 
        /// <para>
        /// The code.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ValidationProofCode Code { get; set; }

        /// <summary>
        /// Checks to see if the Code property is set.
        /// </summary>
        internal bool IsSetCode() => this.Code != null;

        /// <summary>
        /// Gets and sets the property ObservedEffect. 
        /// <para>
        /// The observed Effect.
        /// </para>
        /// </summary>
        public ExploitEffect ObservedEffect { get; set; }

        /// <summary>
        /// Checks to see if the ObservedEffect property is set.
        /// </summary>
        internal bool IsSetObservedEffect() => this.ObservedEffect != null;

        /// <summary>
        /// Gets and sets the property Output. 
        /// <para>
        /// The output.
        /// </para>
        /// </summary>
        public ValidationProofOutput Output { get; set; }

        /// <summary>
        /// Checks to see if the Output property is set.
        /// </summary>
        internal bool IsSetOutput() => this.Output != null;

        /// <summary>
        /// Gets and sets the property ResultMaterials. 
        /// <para>
        /// Runtime before/after states of paths declared before the gate. Empty means none declared.
        /// Absent: result materials were not recorded.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 32)]
        public List<ValidationProofResultMaterial> ResultMaterials { get; set; } = AWSConfigs.InitializeCollections ? new List<ValidationProofResultMaterial>() : null;

        /// <summary>
        /// Checks to see if the ResultMaterials property is set.
        /// </summary>
        internal bool IsSetResultMaterials() => this.ResultMaterials != null && (this.ResultMaterials.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Setting. 
        /// <para>
        /// Agent-declared real boundary, conditions and substitutions. Absent: not recorded.
        /// </para>
        /// </summary>
        public ValidationProofSetting Setting { get; set; }

        /// <summary>
        /// Checks to see if the Setting property is set.
        /// </summary>
        internal bool IsSetSetting() => this.Setting != null;
    }
}
