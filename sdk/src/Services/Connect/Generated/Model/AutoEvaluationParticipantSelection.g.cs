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

namespace Amazon.Connect.Model
{
    /// <summary>
    /// Specifies which automated participants in a contact to evaluate with an automated
    /// evaluation.
    /// </summary>
    public partial class AutoEvaluationParticipantSelection
    {
        /// <summary>
        /// Gets and sets the property ParticipantIdentifiers. 
        /// <para>
        /// The identifiers of the participants to evaluate. Each entry can be a resource ID or
        /// an ARN of an AI agent or an Amazon Lex bot alias; version qualifiers are ignored.
        /// This field is required when <c>SelectionMode</c> is <c>SPECIFIC</c>, and is not supported
        /// when <c>SelectionMode</c> is <c>ALL</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public List<string> ParticipantIdentifiers { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ParticipantIdentifiers property is set.
        /// </summary>
        internal bool IsSetParticipantIdentifiers() => this.ParticipantIdentifiers != null && (this.ParticipantIdentifiers.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ParticipantType. 
        /// <para>
        /// The type of automated participant to evaluate. If the evaluation form specifies an
        /// automated participant role, this value must match it.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AutoEvaluationParticipantType ParticipantType { get; set; }

        /// <summary>
        /// Checks to see if the ParticipantType property is set.
        /// </summary>
        internal bool IsSetParticipantType() => this.ParticipantType != null;

        /// <summary>
        /// Gets and sets the property SelectionMode. 
        /// <para>
        /// Whether to evaluate all participants of the specified type in the contact (<c>ALL</c>)
        /// or only the participants listed in <c>ParticipantIdentifiers</c> (<c>SPECIFIC</c>).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AutoEvaluationParticipantSelectionMode SelectionMode { get; set; }

        /// <summary>
        /// Checks to see if the SelectionMode property is set.
        /// </summary>
        internal bool IsSetSelectionMode() => this.SelectionMode != null;
    }
}
