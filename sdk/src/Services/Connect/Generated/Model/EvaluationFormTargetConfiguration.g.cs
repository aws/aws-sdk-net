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
    /// Configuration that specifies the target for an evaluation form.
    /// </summary>
    public partial class EvaluationFormTargetConfiguration
    {
        /// <summary>
        /// Gets and sets the property AutomatedParticipantRole. 
        /// <para>
        /// The role of the automated participant that this evaluation form targets. This applies
        /// when the <c>ContactInteractionType</c> is <c>AUTOMATED</c>, and identifies which automated
        /// participant the evaluation is for, such as an Amazon Lex bot (<c>LEX_BOT</c>), an
        /// AI agent (<c>AI_AGENT</c>), or the system (<c>SYSTEM</c>).
        /// </para>
        /// </summary>
        public EvaluationFormAutomatedParticipantRole AutomatedParticipantRole { get; set; }

        /// <summary>
        /// Checks to see if the AutomatedParticipantRole property is set.
        /// </summary>
        internal bool IsSetAutomatedParticipantRole() => this.AutomatedParticipantRole != null;

        /// <summary>
        /// Gets and sets the property ContactInteractionType. 
        /// <para>
        /// The contact interaction type for this evaluation form.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ContactInteractionType ContactInteractionType { get; set; }

        /// <summary>
        /// Checks to see if the ContactInteractionType property is set.
        /// </summary>
        internal bool IsSetContactInteractionType() => this.ContactInteractionType != null;
    }
}
