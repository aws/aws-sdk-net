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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateSpace operation. Updates a space. Only the
    /// provided fields are changed; omitted fields are left unchanged.
    /// </summary>
    public partial class UpdateSpaceRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property AgentCoreEvaluationRoleArn. The ARN of the IAM role used
        /// by AgentCore online evaluation. Must be in the caller's account. Omit if the space
        /// does not use AgentCore online evaluation.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string AgentCoreEvaluationRoleArn { get; set; }

        /// <summary>
        /// Checks to see if the AgentCoreEvaluationRoleArn property is set.
        /// </summary>
        internal bool IsSetAgentCoreEvaluationRoleArn() => this.AgentCoreEvaluationRoleArn != null;

        /// <summary>
        /// Gets and sets the property EncryptionConfiguration. How to encrypt the space's data
        /// at rest. Omit to leave encryption unchanged. Pass `encryptionStrategy` AWS_OWNED to
        /// stop using a customer managed key and revert to service owned encryption.
        /// </summary>
        public EncryptionConfiguration EncryptionConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionConfiguration property is set.
        /// </summary>
        internal bool IsSetEncryptionConfiguration() => this.EncryptionConfiguration != null;

        /// <summary>
        /// Gets and sets the property IdentityCenterConfiguration. Identity Center settings for
        /// this space. Omit to leave the configuration unchanged.
        /// </summary>
        public SpaceIdentityCenterConfiguration IdentityCenterConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the IdentityCenterConfiguration property is set.
        /// </summary>
        internal bool IsSetIdentityCenterConfiguration() => this.IdentityCenterConfiguration != null;

        /// <summary>
        /// Gets and sets the property Name. A new name for the space. Omit to leave unchanged.
        /// Must be 3-64 characters: lowercase letters, numbers, and hyphens. It must begin and
        /// end with a letter or number and cannot contain consecutive hyphens.
        /// </summary>
        [AWSProperty(Min = 3, Max = 64)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property SpaceId. The unique ID of the space to update.
        /// </summary>
        [AWSProperty(Required = true)]
        public string SpaceId { get; set; }

        /// <summary>
        /// Checks to see if the SpaceId property is set.
        /// </summary>
        internal bool IsSetSpaceId() => this.SpaceId != null;
    }
}
