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

using System.Collections.Generic;
using Amazon.Runtime;

namespace Amazon.S3.Model
{
    /// <summary>
    /// Base class for ListObjectsV2 paginators.
    /// </summary>
    internal sealed partial class ListObjectsV2Paginator : IPaginator<ListObjectsV2Response>, IListObjectsV2Paginator
    {
        /// <summary>
        /// Enumerable containing all of the CommonPrefixes
        /// </summary>
        public IPaginatedEnumerable<string> CommonPrefixes =>
            new PaginatedResultKeyResponse<ListObjectsV2Response, string>(this, (i) => i.CommonPrefixes ?? new List<string>());
    }
}