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

namespace Amazon.BedrockAgent.Model
{
    /// <summary>
    /// Container for the parameters to the CreateKnowledgeBase operation. Creates a knowledge
    /// base. A knowledge base contains your data sources so that Large Language Models (LLMs)
    /// can use your data. To create a knowledge base, you must first set up your data sources
    /// and configure a supported vector store. For more information, see <a href="https://docs.aws.amazon.com/bedrock/latest/userguide/knowlege-base-prereq.html">Set
    /// up a knowledge base</a>. <note> <para> To create a managed knowledge base, provide
    /// a <c>managedKnowledgeBaseConfiguration</c> during creation. For more information,
    /// see <a href="https://docs.aws.amazon.com/bedrock/latest/userguide/kb-build-managed.html">Build
    /// a managed knowledge base</a>. </para> </note> <ul> <li> <para> Provide the <c>name</c>
    /// and an optional <c>description</c>. </para> </li> <li> <para> Provide the Amazon Resource
    /// Name (ARN) with permissions to create a knowledge base in the <c>roleArn</c> field.
    /// </para> </li> <li> <para> For managed knowledge bases, set <c>embeddingModelType</c>
    /// to <c>MANAGED</c> to use the service-managed embedding model, or <c>CUSTOM</c> with
    /// an <c>embeddingModelArn</c> to use your own. To use your own KMS key for encryption,
    /// provide the ARN in <c>serverSideEncryptionConfiguration</c>. No vector store configuration
    /// is required for managed knowledge bases. </para> </li> <li> <para> For self-managed
    /// knowledge bases, provide the embedding model to use in the <c>embeddingModelArn</c>
    /// field in the <c>knowledgeBaseConfiguration</c> object. </para> </li> <li> <para> For
    /// self-managed knowledge bases, provide the configuration for your vector store in the
    /// <c>storageConfiguration</c> object. </para> <ul> <li> <para> For an Amazon OpenSearch
    /// Service database, use the <c>opensearchServerlessConfiguration</c> object. For more
    /// information, see <a href="https://docs.aws.amazon.com/bedrock/latest/userguide/knowledge-base-setup-oss.html">Create
    /// a vector store in Amazon OpenSearch Service</a>. </para> </li> <li> <para> For an
    /// Amazon Aurora database, use the <c>RdsConfiguration</c> object. For more information,
    /// see <a href="https://docs.aws.amazon.com/bedrock/latest/userguide/knowledge-base-setup-rds.html">Create
    /// a vector store in Amazon Aurora</a>. </para> </li> <li> <para> For a Pinecone database,
    /// use the <c>pineconeConfiguration</c> object. For more information, see <a href="https://docs.aws.amazon.com/bedrock/latest/userguide/knowledge-base-setup-pinecone.html">Create
    /// a vector store in Pinecone</a>. </para> </li> <li> <para> For a Redis Enterprise Cloud
    /// database, use the <c>redisEnterpriseCloudConfiguration</c> object. For more information,
    /// see <a href="https://docs.aws.amazon.com/bedrock/latest/userguide/knowledge-base-setup-redis.html">Create
    /// a vector store in Redis Enterprise Cloud</a>. </para> </li> </ul> </li> </ul>
    /// </summary>
    public partial class CreateKnowledgeBaseRequest : AmazonBedrockAgentRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier to ensure that the API request completes no more
        /// than one time. If this token matches a previous request, Amazon Bedrock ignores the
        /// request, but does not return an error. For more information, see <a href="https://docs.aws.amazon.com/AWSEC2/latest/APIReference/Run_Instance_Idempotency.html">Ensuring
        /// idempotency</a>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 33, Max = 256)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the knowledge base.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 200)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property KnowledgeBaseConfiguration. 
        /// <para>
        /// Contains details about the embeddings model used for the knowledge base.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public KnowledgeBaseConfiguration KnowledgeBaseConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the KnowledgeBaseConfiguration property is set.
        /// </summary>
        internal bool IsSetKnowledgeBaseConfiguration() => this.KnowledgeBaseConfiguration != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// A name for the knowledge base.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property RoleArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the IAM role with permissions to invoke API operations
        /// on the knowledge base.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Max = 2048)]
        public string RoleArn { get; set; }

        /// <summary>
        /// Checks to see if the RoleArn property is set.
        /// </summary>
        internal bool IsSetRoleArn() => this.RoleArn != null;

        /// <summary>
        /// Gets and sets the property StorageConfiguration. 
        /// <para>
        /// Contains details about the configuration of the vector database used for the knowledge
        /// base.
        /// </para>
        /// </summary>
        public StorageConfiguration StorageConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the StorageConfiguration property is set.
        /// </summary>
        internal bool IsSetStorageConfiguration() => this.StorageConfiguration != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// Specify the key-value pairs for the tags that you want to attach to your knowledge
        /// base in this object.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TrustedIdentitySources. 
        /// <para>
        /// Specifies up to 5 identity sources that you want the knowledge base to trust for identity-enhanced
        /// sessions. An identity source is an AWS IAM Identity Center identity store or an AWS
        /// Identity and Access Management (IAM) identity provider.
        /// </para>
        ///  
        /// <para>
        /// By default, the knowledge base trusts sessions from an identity store or identity
        /// provider in your account. Use this list to also trust identity sources in other accounts.
        /// The list applies only when <c>userContextModeForRetrieval</c> isn't <c>API_INPUT_ONLY</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 5)]
        public List<TrustedIdentitySource> TrustedIdentitySources { get; set; } = AWSConfigs.InitializeCollections ? new List<TrustedIdentitySource>() : null;

        /// <summary>
        /// Checks to see if the TrustedIdentitySources property is set.
        /// </summary>
        internal bool IsSetTrustedIdentitySources() => this.TrustedIdentitySources != null && (this.TrustedIdentitySources.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property UserContextModeForRetrieval. 
        /// <para>
        /// Specifies the end-user identity that you want the knowledge base to use to filter
        /// retrieval results by document access controls. If you don't specify a value, the knowledge
        /// base uses <c>API_INPUT_ONLY</c>.
        /// </para>
        /// </summary>
        public UserContextModeForRetrieval UserContextModeForRetrieval { get; set; }

        /// <summary>
        /// Checks to see if the UserContextModeForRetrieval property is set.
        /// </summary>
        internal bool IsSetUserContextModeForRetrieval() => this.UserContextModeForRetrieval != null;
    }
}
