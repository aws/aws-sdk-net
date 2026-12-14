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

namespace Amazon.Resiliencehubv2.Model
{
    /// <summary>
    /// Container for the parameters to the CreateTestTemplateVersion operation. Creates a
    /// new version of a custom test template. You must specify at least one of <c>evaluationCriteria</c>,
    /// <c>actions</c>, or <c>versionDescription</c>. Every request creates a new version,
    /// even if it matches the previous version. The new version becomes the latest version
    /// of the template, and fields that you don't specify keep their values from the previous
    /// latest version. <para> Tests that you pinned to an earlier version keep using that
    /// version until you update them. You can't create versions of recommended test templates.
    /// </para>
    /// </summary>
    public partial class CreateTestTemplateVersionRequest : AmazonResiliencehubv2Request
    {
        /// <summary>
        /// Gets and sets the property Actions. 
        /// <para>
        /// The fault actions for the new version. When specified, this list replaces all of the
        /// actions of the previous version.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public List<TestTemplateActionInput> Actions { get; set; } = AWSConfigs.InitializeCollections ? new List<TestTemplateActionInput>() : null;

        /// <summary>
        /// Checks to see if the Actions property is set.
        /// </summary>
        internal bool IsSetActions() => this.Actions != null && (this.Actions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If this token matches a previous request, AWS Resilience
        /// Hub ignores the request, but doesn't return an error.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property EvaluationCriteria. 
        /// <para>
        /// How AWS Resilience Hub evaluates the runs of tests that use this version.
        /// </para>
        /// </summary>
        public TestTemplateEvaluationCriteria EvaluationCriteria { get; set; }

        /// <summary>
        /// Checks to see if the EvaluationCriteria property is set.
        /// </summary>
        internal bool IsSetEvaluationCriteria() => this.EvaluationCriteria != null;

        /// <summary>
        /// Gets and sets the property TestTemplateArn. 
        /// <para>
        /// The ARN of the test template to create a version of.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 31)]
        public string TestTemplateArn { get; set; }

        /// <summary>
        /// Checks to see if the TestTemplateArn property is set.
        /// </summary>
        internal bool IsSetTestTemplateArn() => this.TestTemplateArn != null;

        /// <summary>
        /// Gets and sets the property VersionDescription. 
        /// <para>
        /// A description of the changes in this version.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 500)]
        public string VersionDescription { get; set; }

        /// <summary>
        /// Checks to see if the VersionDescription property is set.
        /// </summary>
        internal bool IsSetVersionDescription() => this.VersionDescription != null;
    }
}
