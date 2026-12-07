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
    /// An object that describes a premium repository that you're entitled to through an Amazon
    /// Web Services Marketplace purchase.
    /// </summary>
    public partial class EntitledRepository
    {
        /// <summary>
        /// Gets and sets the property EntitledViaProductId. 
        /// <para>
        /// The ID of the Amazon Web Services Marketplace product that gives you access to the
        /// premium repository.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string EntitledViaProductId { get; set; }

        /// <summary>
        /// Checks to see if the EntitledViaProductId property is set.
        /// </summary>
        internal bool IsSetEntitledViaProductId() => this.EntitledViaProductId != null;

        /// <summary>
        /// Gets and sets the property RegistryAlias. 
        /// <para>
        /// The registry alias of the publisher that owns the premium repository.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 2, Max = 50)]
        public string RegistryAlias { get; set; }

        /// <summary>
        /// Checks to see if the RegistryAlias property is set.
        /// </summary>
        internal bool IsSetRegistryAlias() => this.RegistryAlias != null;

        /// <summary>
        /// Gets and sets the property RegistryDisplayName. 
        /// <para>
        /// The display name of the publisher's registry. This value can be empty.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public string RegistryDisplayName { get; set; }

        /// <summary>
        /// Checks to see if the RegistryDisplayName property is set.
        /// </summary>
        internal bool IsSetRegistryDisplayName() => this.RegistryDisplayName != null;

        /// <summary>
        /// Gets and sets the property RepositoryArn. 
        /// <para>
        /// The ARN of the premium repository. This ARN doesn't contain an account ID. It has
        /// the format <c>arn:aws:ecr-public:::entitled-repository/registry-alias/repository-name</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string RepositoryArn { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryArn property is set.
        /// </summary>
        internal bool IsSetRepositoryArn() => this.RepositoryArn != null;

        /// <summary>
        /// Gets and sets the property RepositoryName. 
        /// <para>
        /// The name of the premium repository.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 2, Max = 205)]
        public string RepositoryName { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryName property is set.
        /// </summary>
        internal bool IsSetRepositoryName() => this.RepositoryName != null;

        /// <summary>
        /// Gets and sets the property RepositoryUri. 
        /// <para>
        /// The URI of the premium repository. Use this URI to pull images from the repository.
        /// </para>
        /// </summary>
        public string RepositoryUri { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryUri property is set.
        /// </summary>
        internal bool IsSetRepositoryUri() => this.RepositoryUri != null;

        /// <summary>
        /// Gets and sets the property State. 
        /// <para>
        /// The state of the premium repository. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>AVAILABLE</c>: The repository is shown in the Amazon ECR Public Gallery, and you
        /// can pull from it.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>HIDDEN</c>: The repository isn't shown in the Amazon ECR Public Gallery, but because
        /// you have an active entitlement, you can still pull from it.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public RepositoryState State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;
    }
}
