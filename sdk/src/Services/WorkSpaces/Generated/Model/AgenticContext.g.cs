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
    /// Describes an agentic context, including its body.
    /// </summary>
    public partial class AgenticContext
    {
        /// <summary>
        /// Gets and sets the property ContextBody. 
        /// <para>
        /// The Markdown content of the context.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 1048576)]
        public string ContextBody { get; set; }

        /// <summary>
        /// Checks to see if the ContextBody property is set.
        /// </summary>
        internal bool IsSetContextBody() => this.ContextBody != null;

        /// <summary>
        /// Gets and sets the property ContextBodySizeBytes. 
        /// <para>
        /// The size of the context body, in UTF-8 bytes.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? ContextBodySizeBytes { get; set; }

        /// <summary>
        /// Checks to see if the ContextBodySizeBytes property is set.
        /// </summary>
        internal bool IsSetContextBodySizeBytes() => this.ContextBodySizeBytes.HasValue;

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
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The time when the context was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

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
        /// Gets and sets the property Id. 
        /// <para>
        /// The identifier of the context.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 15, Max = 64)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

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
        /// Gets and sets the property TargetFilePath. 
        /// <para>
        /// The name of the Markdown file that the context is written to on the WorkSpace, for
        /// example <c>code-review.md</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string TargetFilePath { get; set; }

        /// <summary>
        /// Checks to see if the TargetFilePath property is set.
        /// </summary>
        internal bool IsSetTargetFilePath() => this.TargetFilePath != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The time when the context was last updated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
