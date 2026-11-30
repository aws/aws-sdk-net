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
    /// Container for the parameters to the PutPremiumRepositoryCatalogData operation. Updates
    /// the catalog data for a premium repository. Fields that you include replace the stored
    /// values, and fields that you leave out aren't changed. A premium repository is listed
    /// in the Amazon ECR Public Gallery when it's <c>AVAILABLE</c> and at least one of its
    /// Amazon Web Services Marketplace products is public.
    /// </summary>
    public partial class PutPremiumRepositoryCatalogDataRequest : AmazonECRPublicRequest
    {
        /// <summary>
        /// Gets and sets the property CatalogData. 
        /// <para>
        /// An object that contains the catalog data to update for the premium repository. Fields
        /// that you leave out aren't changed. To remove the logo, specify an empty <c>logoImageBlob</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public RepositoryCatalogDataInput CatalogData { get; set; }

        /// <summary>
        /// Checks to see if the CatalogData property is set.
        /// </summary>
        internal bool IsSetCatalogData() => this.CatalogData != null;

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
        /// The name of the premium repository to create or update the catalog data for.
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
