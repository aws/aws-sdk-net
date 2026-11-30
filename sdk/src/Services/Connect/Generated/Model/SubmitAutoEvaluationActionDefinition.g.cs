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
    /// Information about the submit automated evaluation action.
    /// </summary>
    public partial class SubmitAutoEvaluationActionDefinition
    {
        /// <summary>
        /// Gets and sets the property EvaluationFormId. 
        /// <para>
        /// The identifier of the auto-evaluation enabled form.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string EvaluationFormId { get; set; }

        /// <summary>
        /// Checks to see if the EvaluationFormId property is set.
        /// </summary>
        internal bool IsSetEvaluationFormId() => this.EvaluationFormId != null;

        /// <summary>
        /// Gets and sets the property ParticipantSelection. 
        /// <para>
        /// The automated participants in the contact to evaluate. Amazon Connect submits one
        /// evaluation for each selected participant. This field is required when <c>TriggerEventSource</c>
        /// is <c>OnAIAgentLogAvailable</c>, and is not supported for any other event source.
        /// </para>
        /// </summary>
        public AutoEvaluationParticipantSelection ParticipantSelection { get; set; }

        /// <summary>
        /// Checks to see if the ParticipantSelection property is set.
        /// </summary>
        internal bool IsSetParticipantSelection() => this.ParticipantSelection != null;
    }
}
