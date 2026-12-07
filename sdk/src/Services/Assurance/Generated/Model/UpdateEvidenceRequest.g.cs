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
    /// Container for the parameters to the UpdateEvidence operation. Updates evidence metadata
    /// and manages control links (add or remove) and re-analysis without creating a new evidence
    /// version.
    /// </summary>
    public partial class UpdateEvidenceRequest : AmazonAssuranceRequest
    {
        /// <summary>
        /// Gets and sets the property AddControlReferenceLinks. 
        /// <para>
        /// The control links to add.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<ControlReference> AddControlReferenceLinks { get; set; } = AWSConfigs.InitializeCollections ? new List<ControlReference>() : null;

        /// <summary>
        /// Checks to see if the AddControlReferenceLinks property is set.
        /// </summary>
        internal bool IsSetAddControlReferenceLinks() => this.AddControlReferenceLinks != null && (this.AddControlReferenceLinks.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The optional new description.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 4096)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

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
        /// Gets and sets the property EvidenceId. 
        /// <para>
        /// The unique identifier of the evidence item.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string EvidenceId { get; set; }

        /// <summary>
        /// Checks to see if the EvidenceId property is set.
        /// </summary>
        internal bool IsSetEvidenceId() => this.EvidenceId != null;

        /// <summary>
        /// Gets and sets the property LinkMode. 
        /// <para>
        /// Controls whether AWS Assurance analyzes the latest version of the evidence again and
        /// suggests new control links. Specify one of the following values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>AUTO</c> – Starts an analysis. The analysis only adds links. It keeps existing
        /// links, and it doesn't suggest links that you removed.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>MANUAL</c> – Doesn't run an analysis. This is the default if you omit this parameter.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can't specify <c>DISABLED</c>. If an analysis that started less than 10 minutes
        /// ago is still running, AWS Assurance returns a <c>ConflictException</c>. Other changes
        /// in the same request might already be applied, so it's safe to retry.
        /// </para>
        /// </summary>
        public LinkMode LinkMode { get; set; }

        /// <summary>
        /// Checks to see if the LinkMode property is set.
        /// </summary>
        internal bool IsSetLinkMode() => this.LinkMode != null;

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
        /// Gets and sets the property RemoveControlReferenceLinks. 
        /// <para>
        /// The control links to remove. AWS Assurance doesn't suggest removed links again.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<ControlReference> RemoveControlReferenceLinks { get; set; } = AWSConfigs.InitializeCollections ? new List<ControlReference>() : null;

        /// <summary>
        /// Checks to see if the RemoveControlReferenceLinks property is set.
        /// </summary>
        internal bool IsSetRemoveControlReferenceLinks() => this.RemoveControlReferenceLinks != null && (this.RemoveControlReferenceLinks.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Title. 
        /// <para>
        /// The optional new title.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 1024)]
        public string Title { get; set; }

        /// <summary>
        /// Checks to see if the Title property is set.
        /// </summary>
        internal bool IsSetTitle() => this.Title != null;
    }
}
