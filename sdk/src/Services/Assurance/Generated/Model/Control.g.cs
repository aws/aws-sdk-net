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
    /// A leaf control within a framework version, with its full attributes including its
    /// requirements. To retrieve the attributes of the control group it belongs to, use <c>GetControlGroup</c>.
    /// To retrieve the other controls in that group, use <c>ListControls</c>.
    /// </summary>
    public partial class Control
    {
        /// <summary>
        /// Gets and sets the property ControlId. 
        /// <para>
        /// The control identifier. Optional. If omitted, the operation applies to the full framework.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string ControlId { get; set; }

        /// <summary>
        /// Checks to see if the ControlId property is set.
        /// </summary>
        internal bool IsSetControlId() => this.ControlId != null;

        /// <summary>
        /// Gets and sets the property ControlIntents. 
        /// <para>
        /// The technical control intents classify how an assessment evaluates this leaf control.
        /// Leaf controls only.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 20)]
        public List<string> ControlIntents { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ControlIntents property is set.
        /// </summary>
        internal bool IsSetControlIntents() => this.ControlIntents != null && (this.ControlIntents.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The time when you created the control. The response includes it only for controls
        /// in custom frameworks.
        /// </para>
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the control.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 4096)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Framework. 
        /// <para>
        /// The name of the compliance framework.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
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
        [AWSProperty(Min = 1, Max = 64)]
        public string FrameworkVersion { get; set; }

        /// <summary>
        /// Checks to see if the FrameworkVersion property is set.
        /// </summary>
        internal bool IsSetFrameworkVersion() => this.FrameworkVersion != null;

        /// <summary>
        /// Gets and sets the property GroupId. 
        /// <para>
        /// The parent group ID (for example, "A.2" for control "A.2.2").
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string GroupId { get; set; }

        /// <summary>
        /// Checks to see if the GroupId property is set.
        /// </summary>
        internal bool IsSetGroupId() => this.GroupId != null;

        /// <summary>
        /// Gets and sets the property Requirements. 
        /// <para>
        /// The individual checks an assessment scores for this control. Absent when the control
        /// has none.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<Requirement> Requirements { get; set; } = AWSConfigs.InitializeCollections ? new List<Requirement>() : null;

        /// <summary>
        /// Checks to see if the Requirements property is set.
        /// </summary>
        internal bool IsSetRequirements() => this.Requirements != null && (this.Requirements.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The lifecycle status of the control.
        /// </para>
        /// </summary>
        public ReleaseStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Title. 
        /// <para>
        /// The human-readable title of the control.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 512)]
        public string Title { get; set; }

        /// <summary>
        /// Checks to see if the Title property is set.
        /// </summary>
        internal bool IsSetTitle() => this.Title != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The type of the control.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ControlType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The time when the control was last modified. Returned for controls in custom frameworks
        /// only.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property WorkflowType. 
        /// <para>
        /// How AWS Assurance evaluates the control. Applies only to leaf controls. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>automated-scan</c> – Evaluates the configuration of your AWS resources.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>document</c> – Evaluates the evidence documents that you provide.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>hybrid</c> – Evaluates both resource configuration and evidence documents.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public WorkflowType WorkflowType { get; set; }

        /// <summary>
        /// Checks to see if the WorkflowType property is set.
        /// </summary>
        internal bool IsSetWorkflowType() => this.WorkflowType != null;
    }
}
