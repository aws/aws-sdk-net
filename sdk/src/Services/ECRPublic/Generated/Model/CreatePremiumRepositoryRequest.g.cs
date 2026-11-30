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
    /// Container for the parameters to the CreatePremiumRepository operation. Creates a premium
    /// repository in a public registry for paid content that's sold through Amazon Web Services
    /// Marketplace. Your registry must be verified and have an approved custom registry alias;
    /// otherwise, the request fails with <c>ValidationException</c>. The repository starts
    /// in the <c>DRAFT</c> state, and you make it available with <c>SetRepositoryState</c>.
    /// </summary>
    public partial class CreatePremiumRepositoryRequest : AmazonECRPublicRequest
    {
        /// <summary>
        /// Gets and sets the property CatalogData. 
        /// <para>
        /// The details about the premium repository that are publicly visible in the Amazon ECR
        /// Public Gallery. A premium repository is listed in the Amazon ECR Public Gallery when
        /// it's <c>AVAILABLE</c> and at least one of its Amazon Web Services Marketplace products
        /// is public.
        /// </para>
        /// </summary>
        public RepositoryCatalogDataInput CatalogData { get; set; }

        /// <summary>
        /// Checks to see if the CatalogData property is set.
        /// </summary>
        internal bool IsSetCatalogData() => this.CatalogData != null;

        /// <summary>
        /// Gets and sets the property MarketplaceProducts. 
        /// <para>
        /// The list of Amazon Web Services Marketplace product IDs for the premium repository.
        /// You can specify from one to five product IDs. Your account must own each product,
        /// and each product must have an Amazon ECR Public Premium delivery option. You can't
        /// specify the same product ID more than once.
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
        /// Gets and sets the property RepositoryName. 
        /// <para>
        /// The name to use for the premium repository. You can specify the name on its own (for
        /// example <c>nginx-web-app</c>) or prepend a namespace to group the repository into
        /// a category (for example <c>project-a/nginx-web-app</c>). You can give a premium repository
        /// the same name as a free repository in the same registry.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 2, Max = 205)]
        public string RepositoryName { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryName property is set.
        /// </summary>
        internal bool IsSetRepositoryName() => this.RepositoryName != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The metadata that you apply to the premium repository to help categorize and organize
        /// your repositories. Each tag consists of a key and an optional value. You define both
        /// of them. Tag keys can have a maximum character length of 128 characters, and tag values
        /// can have a maximum length of 256 characters.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 200)]
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
