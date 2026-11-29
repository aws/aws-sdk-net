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

namespace Amazon.WorkSpaces.Model
{
    /// <summary>
    /// Container for the parameters to the CreateAgenticContext operation. Creates an agentic
    /// context, which is Markdown content that the service writes to a file on the WorkSpace
    /// for the agent to use. The name must be unique among the contexts in your account.
    /// If it isn't, the operation returns <c>ConflictException</c>, and its <c>ResourceId</c>
    /// identifies the existing context. If the tags would exceed the limit of 50 tags per
    /// resource, the operation returns <c>ServiceQuotaExceededException</c>.
    /// </summary>
    public partial class CreateAgenticContextRequest : AmazonWorkSpacesRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If this token matches a previous request with the
        /// same parameters, the service returns the result of that request and doesn't create
        /// another context.
        /// </para>
        ///  
        /// <para>
        /// If you reuse the token with different parameters, the operation returns <c>ValidationException</c>.
        /// If you deleted the context created with this token, the operation returns <c>ResourceNotFoundException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property ContextBody. 
        /// <para>
        /// The Markdown content of the context, up to 1 MiB of UTF-8 text. Currently, you must
        /// specify this field.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 1048576)]
        public string ContextBody { get; set; }

        /// <summary>
        /// Checks to see if the ContextBody property is set.
        /// </summary>
        internal bool IsSetContextBody() => this.ContextBody != null;

        /// <summary>
        /// Gets and sets the property ContextType. 
        /// <para>
        /// The type of the context. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>STEERING</c> – Guidance that shapes how the agent behaves.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SKILL</c> – A reusable capability that the agent can use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>WORKFLOW</c> – A multi-step procedure that the agent follows.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public AgenticContextType ContextType { get; set; }

        /// <summary>
        /// Checks to see if the ContextType property is set.
        /// </summary>
        internal bool IsSetContextType() => this.ContextType != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description of the context.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 255)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the context.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags to add to the context. Each tag key can appear only once.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TargetFilePath. 
        /// <para>
        /// The name of the Markdown file that the context is written to on the WorkSpace, for
        /// example <c>code-review.md</c>. This is a file name, not a path. It can contain letters,
        /// digits, periods (.), underscores (_), and hyphens (-), can be 1–255 characters long,
        /// and can't be <c>.</c> or <c>..</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string TargetFilePath { get; set; }

        /// <summary>
        /// Checks to see if the TargetFilePath property is set.
        /// </summary>
        internal bool IsSetTargetFilePath() => this.TargetFilePath != null;
    }
}
