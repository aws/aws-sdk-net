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
    /// The names of the claims in an identity provider's tokens that Kiro reads to identify
    /// users.
    /// </summary>
    public partial class OIDCClaimKeys
    {
        /// <summary>
        /// Gets and sets the property AppClaimKey. The name of the claim that holds the application's
        /// client ID. Must be `aud`.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 100)]
        public string AppClaimKey { get; set; }

        /// <summary>
        /// Checks to see if the AppClaimKey property is set.
        /// </summary>
        internal bool IsSetAppClaimKey() => this.AppClaimKey != null;

        /// <summary>
        /// Gets and sets the property TokenIdClaimKey. The name of the claim that holds the token's
        /// unique ID.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 100)]
        public string TokenIdClaimKey { get; set; }

        /// <summary>
        /// Checks to see if the TokenIdClaimKey property is set.
        /// </summary>
        internal bool IsSetTokenIdClaimKey() => this.TokenIdClaimKey != null;

        /// <summary>
        /// Gets and sets the property UserIdClaimKey. The name of the claim that holds the user's
        /// ID, such as `sub`.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 100)]
        public string UserIdClaimKey { get; set; }

        /// <summary>
        /// Checks to see if the UserIdClaimKey property is set.
        /// </summary>
        internal bool IsSetUserIdClaimKey() => this.UserIdClaimKey != null;
    }
}
