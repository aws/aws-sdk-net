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
    /// Container for the parameters to the DescribeEntitledImages operation. Returns metadata
    /// about the images in a premium repository that you're entitled to through an Amazon
    /// Web Services Marketplace purchase.
    /// </summary>
    public partial class DescribeEntitledImagesRequest : AmazonECRPublicRequest
    {
        /// <summary>
        /// Gets and sets the property ImageIds. 
        /// <para>
        /// The list of image IDs for the requested premium repository. If you specify images
        /// with <c>imageIds</c>, you can't use <c>maxResults</c> or <c>nextToken</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public List<ImageIdentifier> ImageIds { get; set; } = AWSConfigs.InitializeCollections ? new List<ImageIdentifier>() : null;

        /// <summary>
        /// Checks to see if the ImageIds property is set.
        /// </summary>
        internal bool IsSetImageIds() => this.ImageIds != null && (this.ImageIds.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of results that <c>DescribeEntitledImages</c> returns in paginated
        /// output. When you use this parameter, <c>DescribeEntitledImages</c> returns only <c>maxResults</c>
        /// results in a single page along with a <c>nextToken</c> response element. To see the
        /// remaining results, send another <c>DescribeEntitledImages</c> request with the returned
        /// <c>nextToken</c> value. You can specify a value between 1 and 1000. If you don't use
        /// this parameter, <c>DescribeEntitledImages</c> returns up to 100 results and a <c>nextToken</c>
        /// value, if applicable.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1000)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The <c>nextToken</c> value that's returned from a previous paginated <c>DescribeEntitledImages</c>
        /// request where you used <c>maxResults</c> and the results exceeded the value of that
        /// parameter. Pagination continues from the end of the previous results that returned
        /// the <c>nextToken</c> value. If there are no more results to return, this value is
        /// <c>null</c>.
        /// </para>
        ///  <note> 
        /// <para>
        /// This token should be treated as an opaque identifier that is only used to retrieve
        /// the next items in a list and not for other programmatic purposes.
        /// </para>
        ///  </note>
        /// </summary>
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property RegistryAlias. 
        /// <para>
        /// The registry alias of the publisher that owns the premium repository. The alias is
        /// the first part of the premium repository URI.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 2, Max = 50)]
        public string RegistryAlias { get; set; }

        /// <summary>
        /// Checks to see if the RegistryAlias property is set.
        /// </summary>
        internal bool IsSetRegistryAlias() => this.RegistryAlias != null;

        /// <summary>
        /// Gets and sets the property RepositoryName. 
        /// <para>
        /// The name of the premium repository that contains the images to describe.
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
