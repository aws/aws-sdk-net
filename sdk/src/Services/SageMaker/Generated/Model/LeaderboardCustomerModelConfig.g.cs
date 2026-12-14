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

namespace Amazon.SageMaker.Model
{
    /// <summary>
    /// The configuration of a candidate that is one of your models. The values of <c>ModelRef</c>,
    /// <c>DatasetArn</c>, <c>EvalCriteriaArn</c>, <c>PromptTemplateArn</c>, and <c>Dimensions</c>
    /// together identify the candidate. If any of these values differ, the configurations
    /// are different candidates.
    /// 
    ///  
    /// <para>
    ///  <c>Dimensions</c> supports the following keys. If you specify another key, <c>AddCandidate</c>
    /// returns a <c>ValidationException</c> error.
    /// </para>
    ///  <ul> <li> 
    /// <para>
    ///  <c>RAG_KNOWLEDGE_BASE_ARN</c> - The ARN of the Amazon Bedrock knowledge base used
    /// for retrieval, in the format <c>arn:partition:bedrock:region:account-id:knowledge-base/knowledge-base-id</c>.
    /// The partition is <c>aws</c>, <c>aws-cn</c>, or <c>aws-us-gov</c>, the account ID is
    /// 12 digits, and the knowledge base ID is 10 letters or digits. You can add a revision
    /// suffix, a colon followed by 12 lowercase hexadecimal characters.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>RAG_NUMBER_OF_RESULTS</c> - The number of passages retrieved from the knowledge
    /// base, from 1 to 100, with no leading zeros. Required when you specify <c>RAG_KNOWLEDGE_BASE_ARN</c>.
    /// Specify the value even if it's the default.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>RAG_PROMPT_TEMPLATE_ARN</c> - The versioned ARN of the Amazon Bedrock prompt used
    /// as the retrieval-augmented generation (RAG) prompt template, in the format <c>arn:partition:bedrock:region:account-id:prompt/prompt-id:version</c>.
    /// The prompt ID is 10 letters or digits, and the version number (1 to 5 digits) is required.
    /// This key is optional. If you don't specify it, the default RAG prompt template is
    /// used. Requires <c>RAG_KNOWLEDGE_BASE_ARN</c>.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>RAG_KNOWLEDGE_BASE_LAST_MODIFIED_TIME</c> - When the knowledge base's settings
    /// or synced content last changed, as an RFC 3339 timestamp in UTC that ends in <c>Z</c>,
    /// such as <c>2026-11-20T18:30:00Z</c>. A fractional second can have 1 to 9 digits, without
    /// trailing zeros. Optional. Requires <c>RAG_KNOWLEDGE_BASE_ARN</c>.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>PROMPT_TEMPLATE_ARN</c> - The ARN of the candidate's prompt template, from 20
    /// to 2048 characters. This is the same as <c>PromptTemplateArn</c>. If you specify both,
    /// they must have the same value.
    /// </para>
    ///  </li> </ul> 
    /// <para>
    /// You must specify <c>RAG_KNOWLEDGE_BASE_ARN</c> and <c>RAG_NUMBER_OF_RESULTS</c> together.
    /// Each key can appear only once. Dimension values can't contain whitespace, control
    /// characters, format characters, or the <c>|</c> character.
    /// </para>
    /// </summary>
    public partial class LeaderboardCustomerModelConfig
    {
        /// <summary>
        /// Gets and sets the property DatasetArn. 
        /// <para>
        /// The dataset that the candidate was evaluated on. Optional. Specify the ARN of a SageMaker
        /// hub content <c>DataSet</c>, or the Amazon S3 URI of the dataset.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 8, Max = 2048)]
        public string DatasetArn { get; set; }

        /// <summary>
        /// Checks to see if the DatasetArn property is set.
        /// </summary>
        internal bool IsSetDatasetArn() => this.DatasetArn != null;

        /// <summary>
        /// Gets and sets the property Dimensions. 
        /// <para>
        /// Additional key-value pairs that define the candidate, such as the retrieval-augmented
        /// generation (RAG) knowledge base, RAG prompt template, and RAG number of results. Dimensions
        /// are part of the candidate's identity: two candidates that differ only in their dimensions
        /// are distinct candidates. Each key can appear at most once.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public List<LeaderboardCandidateDimension> Dimensions { get; set; } = AWSConfigs.InitializeCollections ? new List<LeaderboardCandidateDimension>() : null;

        /// <summary>
        /// Checks to see if the Dimensions property is set.
        /// </summary>
        internal bool IsSetDimensions() => this.Dimensions != null && (this.Dimensions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property EvalCriteriaArn. 
        /// <para>
        /// The ARN of the evaluation criteria that the candidate was evaluated with. Specify
        /// the ARN of a SageMaker hub content document of type <c>JsonDoc</c>, optionally with
        /// its version, for example <c>arn:aws:sagemaker:aa-example-3:111122223333:hub-content/my-hub/JsonDoc/my-criteria/1.0.0</c>.
        /// For content in a public hub, the account is <c>aws</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string EvalCriteriaArn { get; set; }

        /// <summary>
        /// Checks to see if the EvalCriteriaArn property is set.
        /// </summary>
        internal bool IsSetEvalCriteriaArn() => this.EvalCriteriaArn != null;

        /// <summary>
        /// Gets and sets the property ModelRef. 
        /// <para>
        /// A reference to the model that was evaluated, such as the ARN of a SageMaker model
        /// package or a model identifier.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string ModelRef { get; set; }

        /// <summary>
        /// Checks to see if the ModelRef property is set.
        /// </summary>
        internal bool IsSetModelRef() => this.ModelRef != null;

        /// <summary>
        /// Gets and sets the property PromptTemplateArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the prompt template that you use with the model.
        /// Optional. Specify the ARN of a SageMaker hub content document or of an Amazon Bedrock
        /// prompt, such as a prompt version ARN.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string PromptTemplateArn { get; set; }

        /// <summary>
        /// Checks to see if the PromptTemplateArn property is set.
        /// </summary>
        internal bool IsSetPromptTemplateArn() => this.PromptTemplateArn != null;
    }
}
