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

namespace Amazon.ECRPublic.Model
{
    /// <summary>
    /// Container for the parameters to the SetRepositoryState operation. Sets the state of
    /// a premium repository. Use the state to control whether the repository is shown in
    /// the Amazon ECR Public Gallery. A premium repository is listed in the Amazon ECR Public
    /// Gallery when it's <c>AVAILABLE</c> and at least one of its Amazon Web Services Marketplace
    /// products is public.
    /// </summary>
    public partial class SetRepositoryStateRequest : AmazonECRPublicRequest
    {
        /// <summary>
        /// Gets and sets the property RegistryId. 
        /// <para>
        /// The Amazon Web Services account ID that's associated with the public registry that
        /// contains the repository. If you do not specify a registry, the default public registry
        /// is assumed. You can specify only your own account ID. Cross-account access through
        /// a repository policy isn't supported for this operation.
        /// </para>
        /// </summary>
        public string RegistryId { get; set; }

        /// <summary>
        /// Checks to see if the RegistryId property is set.
        /// </summary>
        internal bool IsSetRegistryId() => this.RegistryId != null;

        /// <summary>
        /// Gets and sets the property RepositoryName. 
        /// <para>
        /// The name of the repository to set the state for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 2, Max = 205)]
        public string RepositoryName { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryName property is set.
        /// </summary>
        internal bool IsSetRepositoryName() => this.RepositoryName != null;

        /// <summary>
        /// Gets and sets the property RepositoryType. 
        /// <para>
        /// The type of the repository. Currently, you can set the state only for a <c>PREMIUM</c>
        /// repository. <c>FREE</c> isn't supported, and the request fails with <c>InvalidParameterException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public RepositoryType RepositoryType { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryType property is set.
        /// </summary>
        internal bool IsSetRepositoryType() => this.RepositoryType != null;

        /// <summary>
        /// Gets and sets the property State. 
        /// <para>
        /// The state to set on the repository. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>AVAILABLE</c>: Entitled buyers can pull from the repository, and it's listed in
        /// the Amazon ECR Public Gallery when at least one of its Amazon Web Services Marketplace
        /// products is public.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>HIDDEN</c>: The repository isn't listed in the Amazon ECR Public Gallery. Buyers
        /// with an active entitlement can still pull from it.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// A repository can move from <c>DRAFT</c> to <c>AVAILABLE</c>, and between <c>AVAILABLE</c>
        /// and <c>HIDDEN</c>. It can't return to <c>DRAFT</c>. Other changes fail with <c>InvalidParameterException</c>.
        /// If you specify the current state, the request succeeds and nothing changes.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public RepositoryState State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;
    }
}
