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
    /// Container for the parameters to the CreateTestTemplate operation. The <c>CreateTestTemplate</c>
    /// operation creates a custom test template in AWS Resilience Hub. A custom test template
    /// defines the fault actions to run, the order to run them in, the test boundary, and
    /// the evaluation criteria. You can then create tests for your services from the template.
    /// The new template starts at version 1. <para> You don't specify a test duration. The
    /// maximum duration of a test run is the duration of the longest chain of actions in
    /// the template, up to 720 minutes. Each account has a quota of 100 test templates. If
    /// you exceed this quota, the operation fails with a <c>ServiceQuotaExceededException</c>.
    /// </para>
    /// </summary>
    public partial class CreateTestTemplateRequest : AmazonResiliencehubv2Request
    {
        /// <summary>
        /// Gets and sets the property Actions. 
        /// <para>
        /// The fault actions that the test template runs. A template can have up to 10 actions,
        /// including wait actions.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 10)]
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
        /// Hub ignores the request, but doesn't return an error, and returns the test template
        /// that the first request created.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the test template. You must provide a description, and it can't be
        /// blank.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Max = 500)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property EvaluationCriteria. 
        /// <para>
        /// How AWS Resilience Hub evaluates the runs of tests that you create from this template.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public TestTemplateEvaluationCriteria EvaluationCriteria { get; set; }

        /// <summary>
        /// Checks to see if the EvaluationCriteria property is set.
        /// </summary>
        internal bool IsSetEvaluationCriteria() => this.EvaluationCriteria != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the test template. The name must meet the following requirements:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Contains 2-60 letters, numbers, hyphens, or underscores, and starts with a letter
        /// or number.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Doesn't start with <c>aws</c>, in any combination of uppercase and lowercase letters.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Is unique among the test templates in your account and Region.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can't change the name after you create the template.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 2, Max = 60)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property SharingEnabled. 
        /// <para>
        /// Specifies whether you share the test template with your organization. To enable sharing,
        /// you must be the delegated administrator or the management account of your organization.
        /// The default is false.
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
        /// The tags to add to the test template.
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
        /// The scope of the disruption that the test template simulates. You can't change the
        /// test boundary after you create the template.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public TestTemplateTestBoundary TestBoundary { get; set; }

        /// <summary>
        /// Checks to see if the TestBoundary property is set.
        /// </summary>
        internal bool IsSetTestBoundary() => this.TestBoundary != null;
    }
}
