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
    /// An object that represents a premium repository.
    /// </summary>
    public partial class PremiumRepository
    {
        /// <summary>
        /// Gets and sets the property AssociatedRepositories. 
        /// <para>
        /// The repositories that are associated with the premium repository.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1)]
        public List<AssociatedRepository> AssociatedRepositories { get; set; } = AWSConfigs.InitializeCollections ? new List<AssociatedRepository>() : null;

        /// <summary>
        /// Checks to see if the AssociatedRepositories property is set.
        /// </summary>
        internal bool IsSetAssociatedRepositories() => this.AssociatedRepositories != null && (this.AssociatedRepositories.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time, in JavaScript date format, when the premium repository was created.
        /// </para>
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property MarketplaceProducts. 
        /// <para>
        /// The Amazon Web Services Marketplace product IDs for the premium repository.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 5)]
        public List<string> MarketplaceProducts { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the MarketplaceProducts property is set.
        /// </summary>
        internal bool IsSetMarketplaceProducts() => this.MarketplaceProducts != null && (this.MarketplaceProducts.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property RegistryId. 
        /// <para>
        /// The Amazon Web Services account ID that's associated with the public registry that
        /// contains the premium repository.
        /// </para>
        /// </summary>
        public string RegistryId { get; set; }

        /// <summary>
        /// Checks to see if the RegistryId property is set.
        /// </summary>
        internal bool IsSetRegistryId() => this.RegistryId != null;

        /// <summary>
        /// Gets and sets the property RepositoryArn. 
        /// <para>
        /// The ARN for the premium repository. The ARN has the format <c>arn:aws:ecr-public::012345678910:premium-repository/repository-name</c>.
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
        /// The URI of the premium repository. You can use this URI for image <c>push</c> and
        /// <c>pull</c> operations.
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
        /// The state of the premium repository. A premium repository in the <c>DRAFT</c> state
        /// is only accessible to you. A premium repository in the <c>AVAILABLE</c> state is listed
        /// in the Amazon ECR Public Gallery when at least one of its Amazon Web Services Marketplace
        /// products is public. A premium repository in the <c>HIDDEN</c> state isn't listed in
        /// the Amazon ECR Public Gallery, but buyers with an active entitlement can still pull
        /// from it.
        /// </para>
        /// </summary>
        public RepositoryState State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;
    }
}
