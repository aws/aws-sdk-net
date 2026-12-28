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
    /// Container for the parameters to the UpdateProfile operation. Updates the name, description,
    /// code reference configuration, or encryption key of a Kiro profile. The update is asynchronous:
    /// the profile status is `UPDATING` until the update finishes, and then `ACTIVE`.
    /// </summary>
    public partial class UpdateProfileRequest : AmazonKiroAdminRequest
    {
        /// <summary>
        /// Gets and sets the property Description. The new description of the profile. If you
        /// don't specify a description, the profile keeps its current description.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property KmsKeyArn. The Amazon Resource Name (ARN) of a customer
        /// managed AWS KMS key that Kiro uses to encrypt the profile's data. Specify a key ARN,
        /// not a key ID, alias name, or alias ARN. If you don't specify a key, Kiro uses an AWS
        /// owned key, even if the profile currently uses a customer managed key. To keep using
        /// a customer managed key, specify its ARN in every UpdateProfile request.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1224)]
        public string KmsKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyArn property is set.
        /// </summary>
        internal bool IsSetKmsKeyArn() => this.KmsKeyArn != null;

        /// <summary>
        /// Gets and sets the property ProfileArn. The Amazon Resource Name (ARN) of the profile
        /// to update.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 950)]
        public string ProfileArn { get; set; }

        /// <summary>
        /// Checks to see if the ProfileArn property is set.
        /// </summary>
        internal bool IsSetProfileArn() => this.ProfileArn != null;

        /// <summary>
        /// Gets and sets the property ProfileName. The new name of the profile. If you don't
        /// specify a name, the profile keeps its current name.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public string ProfileName { get; set; }

        /// <summary>
        /// Checks to see if the ProfileName property is set.
        /// </summary>
        internal bool IsSetProfileName() => this.ProfileName != null;

        /// <summary>
        /// Gets and sets the property ReferenceTrackerConfiguration. The new configuration for
        /// code suggestions that match publicly available code. If you don't specify it, the
        /// profile keeps its current configuration.
        /// </summary>
        public ReferenceTrackerConfiguration ReferenceTrackerConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the ReferenceTrackerConfiguration property is set.
        /// </summary>
        internal bool IsSetReferenceTrackerConfiguration() => this.ReferenceTrackerConfiguration != null;
    }
}
