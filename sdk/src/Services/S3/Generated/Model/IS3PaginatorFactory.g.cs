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
using System.Threading;
using System.Threading.Tasks;
using Amazon.Runtime;
using Amazon.Runtime.Internal;

#pragma warning disable CS0612,CS0618

namespace Amazon.S3.Model
{
    /// <summary>
    /// Paginators for the S3 service
    /// </summary>
    public partial interface IS3PaginatorFactory
    {
        /// <summary>
        /// Paginator for ListBuckets operation
        /// </summary>
        [AWSPaginator(InputToken = ["ContinuationToken"], LimitKey = "MaxBuckets", OutputToken = ["ContinuationToken"])]
        IListBucketsPaginator ListBuckets(ListBucketsRequest request);

        /// <summary>
        /// Paginator for ListDirectoryBuckets operation
        /// </summary>
        [AWSPaginator(InputToken = ["ContinuationToken"], LimitKey = "MaxDirectoryBuckets", OutputToken = ["ContinuationToken"])]
        IListDirectoryBucketsPaginator ListDirectoryBuckets(ListDirectoryBucketsRequest request);

        /// <summary>
        /// Paginator for ListMultipartUploads operation
        /// </summary>
        [AWSPaginator(InputToken = ["KeyMarker", "UploadIdMarker"], LimitKey = "MaxUploads", OutputToken = ["NextKeyMarker", "NextUploadIdMarker"])]
        IListMultipartUploadsPaginator ListMultipartUploads(ListMultipartUploadsRequest request);

        /// <summary>
        /// Paginator for ListObjectAnnotations operation
        /// </summary>
        [AWSPaginator(InputToken = ["ContinuationToken"], LimitKey = "MaxAnnotationResults", OutputToken = ["NextContinuationToken"])]
        IListObjectAnnotationsPaginator ListObjectAnnotations(ListObjectAnnotationsRequest request);

        /// <summary>
        /// Paginator for ListVersions operation
        /// </summary>
        [AWSPaginator(InputToken = ["KeyMarker", "VersionIdMarker"], LimitKey = "MaxKeys", OutputToken = ["NextKeyMarker", "NextVersionIdMarker"])]
        IListVersionsPaginator ListVersions(ListVersionsRequest request);

        /// <summary>
        /// Paginator for ListObjectsV2 operation
        /// </summary>
        [AWSPaginator(InputToken = ["ContinuationToken"], LimitKey = "MaxKeys", OutputToken = ["NextContinuationToken"])]
        IListObjectsV2Paginator ListObjectsV2(ListObjectsV2Request request);

        /// <summary>
        /// Paginator for ListParts operation
        /// </summary>
        [AWSPaginator(InputToken = ["PartNumberMarker"], LimitKey = "MaxParts", OutputToken = ["NextPartNumberMarker"])]
        IListPartsPaginator ListParts(ListPartsRequest request);
    }
}
