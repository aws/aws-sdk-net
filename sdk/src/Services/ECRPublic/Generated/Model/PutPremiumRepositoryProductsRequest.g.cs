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
    /// Container for the parameters to the PutPremiumRepositoryProducts operation. Replaces
    /// the list of Amazon Web Services Marketplace products for a premium repository. You
    /// must specify the full list of products, from one to five. To add a product, include
    /// it with the existing products. <para> You can remove a product only while the repository
    /// is in the <c>DRAFT</c> state. After the repository leaves the <c>DRAFT</c> state,
    /// you can only add products. A request that leaves out an existing product fails with
    /// <c>InvalidParameterException</c>. </para>
    /// </summary>
    public partial class PutPremiumRepositoryProductsRequest : AmazonECRPublicRequest
    {
        /// <summary>
        /// Gets and sets the property MarketplaceProducts. 
        /// <para>
        /// The full list of Amazon Web Services Marketplace product IDs for the premium repository.
        /// This list replaces the existing list. You can specify from one to five product IDs.
        /// Your account must own each product, and each product must have an Amazon ECR Public
        /// Premium delivery option. You can't specify the same product ID more than once.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 5)]
        public List<string> MarketplaceProducts { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the MarketplaceProducts property is set.
        /// </summary>
        internal bool IsSetMarketplaceProducts() => this.MarketplaceProducts != null && (this.MarketplaceProducts.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property RegistryId. 
        /// <para>
        /// The Amazon Web Services account ID that's associated with the public registry that
        /// contains the premium repository. If you do not specify a registry, the default public
        /// registry is assumed. You can specify only your own account ID. Cross-account access
        /// through a repository policy isn't supported for this operation.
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
        /// The name of the premium repository to set the products for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 2, Max = 205)]
        public string RepositoryName { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryName property is set.
        /// </summary>
        internal bool IsSetRepositoryName() => this.RepositoryName != null;
    }
}
