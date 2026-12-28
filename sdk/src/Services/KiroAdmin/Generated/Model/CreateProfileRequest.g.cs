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

namespace Amazon.KiroAdmin.Model
{
    /// <summary>
    /// Container for the parameters to the CreateProfile operation. Creates a Kiro profile,
    /// which you can then use to give the users and groups of an identity source access to
    /// Kiro. Creation is asynchronous: the profile status is `CREATING` until it is `ACTIVE`
    /// or `CREATE_FAILED`. An account can have one profile.
    /// </summary>
    public partial class CreateProfileRequest : AmazonKiroAdminRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. A unique, case-sensitive identifier that you
        /// provide to ensure the idempotency of the request. If you retry a request with the
        /// same client token within 8 hours, Kiro returns the profile that the first request
        /// created. If you reuse the token with a different identity source, profile name, or
        /// reference tracker configuration, the request fails with a `ConflictException`. If
        /// you don't specify a client token, the AWS SDK generates one.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Description. A description of the profile.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property IdentitySource. The identity source whose users and groups
        /// can use Kiro through this profile.
        /// </summary>
        [AWSProperty(Required = true)]
        public IdentitySource IdentitySource { get; set; }

        /// <summary>
        /// Checks to see if the IdentitySource property is set.
        /// </summary>
        internal bool IsSetIdentitySource() => this.IdentitySource != null;

        /// <summary>
        /// Gets and sets the property KmsKeyArn. The Amazon Resource Name (ARN) of a customer
        /// managed AWS KMS key that Kiro uses to encrypt the profile's data. Specify a key ARN,
        /// not a key ID, alias name, or alias ARN. If you don't specify a key, Kiro uses an AWS
        /// owned key.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1224)]
        public string KmsKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyArn property is set.
        /// </summary>
        internal bool IsSetKmsKeyArn() => this.KmsKeyArn != null;

        /// <summary>
        /// Gets and sets the property ProfileName. The name of the profile.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 100)]
        public string ProfileName { get; set; }

        /// <summary>
        /// Checks to see if the ProfileName property is set.
        /// </summary>
        internal bool IsSetProfileName() => this.ProfileName != null;

        /// <summary>
        /// Gets and sets the property ReferenceTrackerConfiguration. The configuration for code
        /// suggestions that match publicly available code.
        /// </summary>
        [AWSProperty(Required = true)]
        public ReferenceTrackerConfiguration ReferenceTrackerConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the ReferenceTrackerConfiguration property is set.
        /// </summary>
        internal bool IsSetReferenceTrackerConfiguration() => this.ReferenceTrackerConfiguration != null;

        /// <summary>
        /// Gets and sets the property Tags. The tags to attach to the profile. Each tag is a
        /// key-value pair.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
