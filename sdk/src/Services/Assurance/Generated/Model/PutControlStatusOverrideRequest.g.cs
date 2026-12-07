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
    /// Container for the parameters to the PutControlStatusOverride operation. Marks a control,
    /// or one of its requirements, as not applicable to a project, or makes it applicable
    /// again. The decision applies only to the specified project and framework version, which
    /// must be enabled in the project. <note> <para> Marking a control or requirement not
    /// applicable cancels its open remediation tasks. Making it applicable again doesn't
    /// reopen them. </para> </note> <para> If another request changes the same control at
    /// the same time, you receive a <c>ConflictException</c>. Call <c>GetControlStatus</c>
    /// before you retry. </para>
    /// </summary>
    public partial class PutControlStatusOverrideRequest : AmazonAssuranceRequest
    {
        /// <summary>
        /// Gets and sets the property ControlId. 
        /// <para>
        /// The identifier of the control. The control must exist in the framework version.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string ControlId { get; set; }

        /// <summary>
        /// Checks to see if the ControlId property is set.
        /// </summary>
        internal bool IsSetControlId() => this.ControlId != null;

        /// <summary>
        /// Gets and sets the property EnvironmentArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of this governance environment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 2048)]
        public string EnvironmentArn { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentArn property is set.
        /// </summary>
        internal bool IsSetEnvironmentArn() => this.EnvironmentArn != null;

        /// <summary>
        /// Gets and sets the property Framework. 
        /// <para>
        /// The name of the compliance framework.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Framework { get; set; }

        /// <summary>
        /// Checks to see if the Framework property is set.
        /// </summary>
        internal bool IsSetFramework() => this.Framework != null;

        /// <summary>
        /// Gets and sets the property FrameworkVersion. 
        /// <para>
        /// The version of the compliance framework.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string FrameworkVersion { get; set; }

        /// <summary>
        /// Checks to see if the FrameworkVersion property is set.
        /// </summary>
        internal bool IsSetFrameworkVersion() => this.FrameworkVersion != null;

        /// <summary>
        /// Gets and sets the property Justification. 
        /// <para>
        /// The reason that the control or requirement doesn't apply to the project. AWS Assurance
        /// keeps it as evidence for the decision. Required when <c>type</c> is <c>NOT_APPLICABLE</c>,
        /// and must contain 1–1,024 characters that aren't all whitespace. Omit it when <c>type</c>
        /// is <c>NONE</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 1024)]
        public string Justification { get; set; }

        /// <summary>
        /// Checks to see if the Justification property is set.
        /// </summary>
        internal bool IsSetJustification() => this.Justification != null;

        /// <summary>
        /// Gets and sets the property Project. 
        /// <para>
        /// The name of the project.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Project { get; set; }

        /// <summary>
        /// Checks to see if the Project property is set.
        /// </summary>
        internal bool IsSetProject() => this.Project != null;

        /// <summary>
        /// Gets and sets the property RequirementId. 
        /// <para>
        /// The identifier of a requirement of the control. Specify it to declare or remove a
        /// decision on that requirement only. Omit it to apply the decision to the whole control.
        /// If the requirement doesn't belong to the control, AWS Assurance returns a <c>ValidationException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string RequirementId { get; set; }

        /// <summary>
        /// Checks to see if the RequirementId property is set.
        /// </summary>
        internal bool IsSetRequirementId() => this.RequirementId != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The decision to declare. Specify one of the following values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>NOT_APPLICABLE</c> – Excludes the control or requirement from the project's outcome.
        /// Requires a <c>justification</c>. If a decision already exists, the new justification
        /// replaces it, and AWS Assurance updates <c>declaredBy</c> and <c>declaredAt</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>NONE</c> – Removes the current decision on the specified control or requirement.
        /// If you remove the decision on a control, the decisions on its individual requirements
        /// stay in place. A requirement stays not applicable while its control is not applicable.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public StatusOverrideType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
