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
    /// A pre-configured, AWS recommended test that defines which resilience capability to
    /// validate, the fault actions it runs, and the parameters it accepts.
    /// </summary>
    public partial class TestTemplate
    {
        /// <summary>
        /// Gets and sets the property Actions. 
        /// <para>
        /// The fault actions the test template runs.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<TestAction> Actions { get; set; } = AWSConfigs.InitializeCollections ? new List<TestAction>() : null;

        /// <summary>
        /// Checks to see if the Actions property is set.
        /// </summary>
        internal bool IsSetActions() => this.Actions != null && (this.Actions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time that the test template was created.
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
        /// A description of the test template.
        /// </para>
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property EvaluationCriteria. 
        /// <para>
        /// How AWS Resilience Hub evaluates the runs of tests that you create from this test
        /// template.
        /// </para>
        /// </summary>
        public TestTemplateEvaluationCriteria EvaluationCriteria { get; set; }

        /// <summary>
        /// Checks to see if the EvaluationCriteria property is set.
        /// </summary>
        internal bool IsSetEvaluationCriteria() => this.EvaluationCriteria != null;

        /// <summary>
        /// Gets and sets the property MaxDurationInMinutes. 
        /// <para>
        /// The maximum duration of a test run, in minutes, calculated from the longest chain
        /// of actions in the test template. Present for custom test templates only.
        /// </para>
        /// </summary>
        public int? MaxDurationInMinutes { get; set; }

        /// <summary>
        /// Checks to see if the MaxDurationInMinutes property is set.
        /// </summary>
        internal bool IsSetMaxDurationInMinutes() => this.MaxDurationInMinutes.HasValue;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the test template.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property OrganizationId. 
        /// <para>
        /// The identifier of the organization that the test template is shared with. Present
        /// only while sharing is enabled.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 12, Max = 34)]
        public string OrganizationId { get; set; }

        /// <summary>
        /// Checks to see if the OrganizationId property is set.
        /// </summary>
        internal bool IsSetOrganizationId() => this.OrganizationId != null;

        /// <summary>
        /// Gets and sets the property Parameters. 
        /// <para>
        /// The parameters the test template accepts.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<TestTemplateParameter> Parameters { get; set; } = AWSConfigs.InitializeCollections ? new List<TestTemplateParameter>() : null;

        /// <summary>
        /// Checks to see if the Parameters property is set.
        /// </summary>
        internal bool IsSetParameters() => this.Parameters != null && (this.Parameters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SharingEnabled. 
        /// <para>
        /// Specifies whether the owner shares the test template with their organization. Returned
        /// only to the account that owns the template.
        /// </para>
        /// </summary>
        public bool? SharingEnabled { get; set; }

        /// <summary>
        /// Checks to see if the SharingEnabled property is set.
        /// </summary>
        internal bool IsSetSharingEnabled() => this.SharingEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags on the test template. Recommended test templates don't have tags.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TestBoundary. 
        /// <para>
        /// The scope of the disruption that the test template simulates.
        /// </para>
        /// </summary>
        public TestTemplateTestBoundary TestBoundary { get; set; }

        /// <summary>
        /// Checks to see if the TestBoundary property is set.
        /// </summary>
        internal bool IsSetTestBoundary() => this.TestBoundary != null;

        /// <summary>
        /// Gets and sets the property TestTemplateArn. 
        /// <para>
        /// The ARN of the test template.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 31)]
        public string TestTemplateArn { get; set; }

        /// <summary>
        /// Checks to see if the TestTemplateArn property is set.
        /// </summary>
        internal bool IsSetTestTemplateArn() => this.TestTemplateArn != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time that the description or organization sharing of the test template
        /// was last updated.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Version. 
        /// <para>
        /// The version of the test template. Recommended test templates have a single version,
        /// 1.
        /// </para>
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// Checks to see if the Version property is set.
        /// </summary>
        internal bool IsSetVersion() => this.Version != null;

        /// <summary>
        /// Gets and sets the property VersionCreatedAt. 
        /// <para>
        /// The date and time that this version was created. Absent for version 1. For version
        /// 1, see <c>createdAt</c>.
        /// </para>
        /// </summary>
        public DateTime? VersionCreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the VersionCreatedAt property is set.
        /// </summary>
        internal bool IsSetVersionCreatedAt() => this.VersionCreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property VersionDescription. 
        /// <para>
        /// The description of the changes in this version. Absent when the version has no description.
        /// </para>
        /// </summary>
        public string VersionDescription { get; set; }

        /// <summary>
        /// Checks to see if the VersionDescription property is set.
        /// </summary>
        internal bool IsSetVersionDescription() => this.VersionDescription != null;
    }
}
