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

namespace Amazon.ECR.Model
{
    /// <summary>
    /// This is the response object from the ValidatePullThroughCacheRule operation.
    /// </summary>
    public partial class ValidatePullThroughCacheRuleResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CredentialArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the Amazon Web Services Secrets Manager secret associated
        /// with the pull through cache rule.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 50, Max = 612)]
        public string CredentialArn { get; set; }

        /// <summary>
        /// Checks to see if the CredentialArn property is set.
        /// </summary>
        internal bool IsSetCredentialArn() => this.CredentialArn != null;

        /// <summary>
        /// Gets and sets the property CustomRoleArn. 
        /// <para>
        /// The ARN of the IAM role associated with the pull through cache rule.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 2048)]
        public string CustomRoleArn { get; set; }

        /// <summary>
        /// Checks to see if the CustomRoleArn property is set.
        /// </summary>
        internal bool IsSetCustomRoleArn() => this.CustomRoleArn != null;

        /// <summary>
        /// Gets and sets the property EcrRepositoryPrefix. 
        /// <para>
        /// The Amazon ECR repository prefix associated with the pull through cache rule.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 2, Max = 30)]
        public string EcrRepositoryPrefix { get; set; }

        /// <summary>
        /// Checks to see if the EcrRepositoryPrefix property is set.
        /// </summary>
        internal bool IsSetEcrRepositoryPrefix() => this.EcrRepositoryPrefix != null;

        /// <summary>
        /// Gets and sets the property Failure. 
        /// <para>
        /// The reason the validation failed. For more details about possible causes and how to
        /// address them, see <a href="https://docs.aws.amazon.com/AmazonECR/latest/userguide/pull-through-cache.html">Using
        /// pull through cache rules</a> in the <i>Amazon Elastic Container Registry User Guide</i>.
        /// </para>
        /// </summary>
        public string Failure { get; set; }

        /// <summary>
        /// Checks to see if the Failure property is set.
        /// </summary>
        internal bool IsSetFailure() => this.Failure != null;

        /// <summary>
        /// Gets and sets the property IsValid. 
        /// <para>
        /// Whether or not the pull through cache rule was validated. If <c>true</c>, Amazon ECR
        /// was able to reach the upstream registry and authentication was successful. If <c>false</c>,
        /// there was an issue and validation failed. The <c>failure</c> reason indicates the
        /// cause.
        /// </para>
        /// </summary>
        public bool? IsValid { get; set; }

        /// <summary>
        /// Checks to see if the IsValid property is set.
        /// </summary>
        internal bool IsSetIsValid() => this.IsValid.HasValue;

        /// <summary>
        /// Gets and sets the property RegistryId. 
        /// <para>
        /// The registry ID associated with the request.
        /// </para>
        /// </summary>
        public string RegistryId { get; set; }

        /// <summary>
        /// Checks to see if the RegistryId property is set.
        /// </summary>
        internal bool IsSetRegistryId() => this.RegistryId != null;

        /// <summary>
        /// Gets and sets the property UpstreamRegistryUrl. 
        /// <para>
        /// The upstream registry URL associated with the pull through cache rule.
        /// </para>
        /// </summary>
        public string UpstreamRegistryUrl { get; set; }

        /// <summary>
        /// Checks to see if the UpstreamRegistryUrl property is set.
        /// </summary>
        internal bool IsSetUpstreamRegistryUrl() => this.UpstreamRegistryUrl != null;

        /// <summary>
        /// Gets and sets the property UpstreamRepositoryPrefix. 
        /// <para>
        /// The upstream repository prefix associated with the pull through cache rule.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 2, Max = 30)]
        public string UpstreamRepositoryPrefix { get; set; }

        /// <summary>
        /// Checks to see if the UpstreamRepositoryPrefix property is set.
        /// </summary>
        internal bool IsSetUpstreamRepositoryPrefix() => this.UpstreamRepositoryPrefix != null;

        /// <summary>
        /// Gets and sets the property UpstreamRoleArn. 
        /// <para>
        /// The ARN of the IAM role that Amazon ECR assumes to authenticate to the Amazon ECR
        /// Public Premium upstream registry.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 2048)]
        public string UpstreamRoleArn { get; set; }

        /// <summary>
        /// Checks to see if the UpstreamRoleArn property is set.
        /// </summary>
        internal bool IsSetUpstreamRoleArn() => this.UpstreamRoleArn != null;
    }
}
