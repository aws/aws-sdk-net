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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// The effective status of a single requirement of a control in a project.
    /// </summary>
    public partial class RequirementStatus
    {
        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the requirement.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 4096)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Rationale. 
        /// <para>
        /// The evaluator's explanation of the outcome from the most recent assessment.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 65536)]
        public string Rationale { get; set; }

        /// <summary>
        /// Checks to see if the Rationale property is set.
        /// </summary>
        internal bool IsSetRationale() => this.Rationale != null;

        /// <summary>
        /// Gets and sets the property RequirementId. 
        /// <para>
        /// The unique identifier of the requirement.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string RequirementId { get; set; }

        /// <summary>
        /// Checks to see if the RequirementId property is set.
        /// </summary>
        internal bool IsSetRequirementId() => this.RequirementId != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The effective outcome of the requirement. The outcome is <c>not_applicable</c> when
        /// the requirement or its control is declared not applicable, or when the most recent
        /// assessment determined that the requirement doesn't apply. It's <c>unable_to_assess</c>
        /// when no assessment produced an outcome for the requirement.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public RequirementComplianceStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusOverride. 
        /// <para>
        /// The decision declared directly on this requirement. Absent when no decision is declared
        /// on the requirement, including when the requirement is not applicable only because
        /// its control is declared not applicable.
        /// </para>
        /// </summary>
        public StatusOverride StatusOverride { get; set; }

        /// <summary>
        /// Checks to see if the StatusOverride property is set.
        /// </summary>
        internal bool IsSetStatusOverride() => this.StatusOverride != null;

        /// <summary>
        /// Gets and sets the property TaskId. 
        /// <para>
        /// The identifier of the remediation task for this requirement in the project, when one
        /// exists. The task can be in any state, including <c>CANCELLED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string TaskId { get; set; }

        /// <summary>
        /// Checks to see if the TaskId property is set.
        /// </summary>
        internal bool IsSetTaskId() => this.TaskId != null;
    }
}
