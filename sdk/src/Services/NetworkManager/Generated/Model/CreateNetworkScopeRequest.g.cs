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

namespace Amazon.NetworkManager.Model
{
    /// <summary>
    /// Container for the parameters to the CreateNetworkScope operation. Creates a network
    /// scope for AWS Ops Agent for networking. A network scope defines the AWS accounts and
    /// Regions that AWS Ops Agent for networking analyzes. <para> The network scope starts
    /// in the <c>PENDING</c> state and moves to <c>AVAILABLE</c> when it's ready, or to <c>FAILED</c>
    /// if a prerequisite is missing. To associate accounts with it, call <c>AssociateNetworkScopePrincipal</c>.
    /// </para>
    /// </summary>
    public partial class CreateNetworkScopeRequest : AmazonNetworkManagerRequest
    {
        /// <summary>
        /// Gets and sets the property AccessMode. 
        /// <para>
        /// How the network scope admits principals. Each principal must be the ID of an AWS account
        /// that has the AWS Network Manager service-linked role. With <c>ACCOUNTS</c>, the account
        /// can be any AWS account. With <c>ORGANIZATIONS</c>, the account that owns the network
        /// scope must be the management account or a delegated administrator for AWS Network
        /// Manager in its organization, and each principal must be an active member account of
        /// that organization. A delegated administrator can't add the management account. You
        /// choose the access mode when you create the network scope, and you can't change it.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public NetworkScopeAccessMode AccessMode { get; set; }

        /// <summary>
        /// Checks to see if the AccessMode property is set.
        /// </summary>
        internal bool IsSetAccessMode() => this.AccessMode != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request. If you retry within 8 hours with the same client token and the same parameters,
        /// the operation returns the network scope that the first request created. If that network
        /// scope no longer exists, the operation returns <c>ConflictException</c>, and you need
        /// a new client token. If you reuse a client token with different parameters, the operation
        /// returns <c>ValidationException</c>. If you don't specify a client token, the AWS SDK
        /// generates one.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the network scope. The name can be up to 128 characters long and can contain
        /// letters, numbers, and spaces, as well as the following characters: . _ : / + = @ -
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property NetworkScopeRegions. 
        /// <para>
        /// The AWS Regions that the network scope covers. Each Region must be one where AWS Ops
        /// Agent for networking is available and can appear only once.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 50)]
        public List<string> NetworkScopeRegions { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the NetworkScopeRegions property is set.
        /// </summary>
        internal bool IsSetNetworkScopeRegions() => this.NetworkScopeRegions != null && (this.NetworkScopeRegions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags to apply to the resource during creation.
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
    }
}
