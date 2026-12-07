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
    /// Container for the parameters to the DeleteFramework operation. Deletes a custom framework
    /// that you no longer need. You can delete only custom frameworks. Managed frameworks
    /// are read-only. Before you delete a framework, you must disable it in every project
    /// where it is enabled. Otherwise, you receive a <c>ConflictException</c>. <para> A framework
    /// in <c>PENDING</c> status must be empty (no control groups or controls) before you
    /// delete it. Otherwise, you receive a <c>ConflictException</c>. When you delete an <c>ACTIVE</c>
    /// (published) framework, AWS Assurance also deletes its control groups and controls.
    /// </para> <para> In every project, AWS Assurance also deletes your data for this framework
    /// version: </para> <ul> <li> <para> Assessments and their results </para> </li> <li>
    /// <para> Annotations </para> </li> <li> <para> Tasks, task history, and comments </para>
    /// </li> <li> <para> Decisions that mark a control or requirement as not applicable,
    /// and their justifications </para> </li> </ul> <para> Consider this data permanently
    /// deleted as soon as the operation succeeds. Your evidence remains available, but it
    /// is no longer linked to the framework's controls. </para> <para> To keep an assessment
    /// report, export it before you disable the framework. First, call <c>StartAssessmentReportExport</c>.
    /// Then wait until <c>GetAssessmentReportExport</c> reports <c>COMPLETED</c>. Finally,
    /// get the report with <c>GetAssessmentReportContent</c>. </para> <para> The deletion
    /// can continue after the operation returns and might take some time. For example, the
    /// deletion might take longer while an assessment that uses the framework is still running.
    /// Until the deletion completes, creating a framework with the same name and version
    /// returns a <c>ConflictException</c>. </para>
    /// </summary>
    public partial class DeleteFrameworkRequest : AmazonAssuranceRequest
    {
        /// <summary>
        /// Gets and sets the property EnvironmentArn. 
        /// <para>
        /// The ARN of this governance environment.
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
    }
}
