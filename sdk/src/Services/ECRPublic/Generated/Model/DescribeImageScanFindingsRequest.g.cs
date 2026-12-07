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
    /// Container for the parameters to the DescribeImageScanFindings operation. Returns the
    /// scan status and vulnerability findings for an image in a premium repository. Images
    /// in premium repositories are scanned automatically when they're pushed, and are rescanned
    /// as new vulnerabilities are published. Image scanning isn't currently supported for
    /// free repositories.
    /// </summary>
    public partial class DescribeImageScanFindingsRequest : AmazonECRPublicRequest
    {
        /// <summary>
        /// Gets and sets the property ImageId. 
        /// <para>
        /// The image ID of the image to describe scan findings for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ImageIdentifier ImageId { get; set; }

        /// <summary>
        /// Checks to see if the ImageId property is set.
        /// </summary>
        internal bool IsSetImageId() => this.ImageId != null;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of results that <c>DescribeImageScanFindings</c> returns in paginated
        /// output. When you use this parameter, <c>DescribeImageScanFindings</c> returns only
        /// <c>maxResults</c> results in a single page along with a <c>nextToken</c> response
        /// element. To see the remaining results, send another <c>DescribeImageScanFindings</c>
        /// request with the returned <c>nextToken</c> value. You can specify a value between
        /// 1 and 100. If you don't use this parameter, <c>DescribeImageScanFindings</c> returns
        /// up to 100 results and a <c>nextToken</c> value, if applicable.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The <c>nextToken</c> value that's returned from a previous paginated <c>DescribeImageScanFindings</c>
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
        /// Gets and sets the property RegistryId. 
        /// <para>
        /// The Amazon Web Services account ID that's associated with the public registry that
        /// contains the repository where the image is. If you do not specify a registry, the
        /// default public registry is assumed. You can specify only your own account ID. Cross-account
        /// access through a repository policy isn't supported for this operation.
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
        /// The repository that contains the image to describe scan findings for.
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
        /// The type of the repository. Currently, image scanning is supported only for premium
        /// repositories, so you must specify <c>PREMIUM</c>. If you don't specify a type, Amazon
        /// ECR uses <c>FREE</c>, and the request fails with <c>ValidationException</c>.
        /// </para>
        /// </summary>
        public RepositoryType RepositoryType { get; set; }

        /// <summary>
        /// Checks to see if the RepositoryType property is set.
        /// </summary>
        internal bool IsSetRepositoryType() => this.RepositoryType != null;
    }
}
