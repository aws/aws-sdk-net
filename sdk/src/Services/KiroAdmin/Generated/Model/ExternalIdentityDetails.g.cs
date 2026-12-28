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
    /// The external identity provider a profile uses.
    /// </summary>
    public partial class ExternalIdentityDetails
    {
        /// <summary>
        /// Gets and sets the property ClientId. The client ID of the application registered for
        /// Kiro in the identity provider.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 255)]
        public string ClientId { get; set; }

        /// <summary>
        /// Checks to see if the ClientId property is set.
        /// </summary>
        internal bool IsSetClientId() => this.ClientId != null;

        /// <summary>
        /// Gets and sets the property IssuerUrl. The issuer URL of the external identity provider.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 255)]
        public string IssuerUrl { get; set; }

        /// <summary>
        /// Checks to see if the IssuerUrl property is set.
        /// </summary>
        internal bool IsSetIssuerUrl() => this.IssuerUrl != null;

        /// <summary>
        /// Gets and sets the property JitSubscriptionRoleArn. The Amazon Resource Name (ARN)
        /// of the IAM role that Kiro assumes to subscribe users when they first sign in.
        /// </summary>
        [AWSProperty(Min = 17, Max = 2048)]
        public string JitSubscriptionRoleArn { get; set; }

        /// <summary>
        /// Checks to see if the JitSubscriptionRoleArn property is set.
        /// </summary>
        internal bool IsSetJitSubscriptionRoleArn() => this.JitSubscriptionRoleArn != null;

        /// <summary>
        /// Gets and sets the property ScimEndpoint. The SCIM endpoint your identity provider
        /// uses to provision users and groups to Kiro.
        /// </summary>
        public string ScimEndpoint { get; set; }

        /// <summary>
        /// Checks to see if the ScimEndpoint property is set.
        /// </summary>
        internal bool IsSetScimEndpoint() => this.ScimEndpoint != null;

        /// <summary>
        /// Gets and sets the property SubscriptionStartType. How users get a Kiro subscription.
        /// If this value is absent, the profile behaves as `ADMIN`.
        /// </summary>
        public SubscriptionStartType SubscriptionStartType { get; set; }

        /// <summary>
        /// Checks to see if the SubscriptionStartType property is set.
        /// </summary>
        internal bool IsSetSubscriptionStartType() => this.SubscriptionStartType != null;
    }
}
