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

namespace Amazon.RDS.Model
{
    /// <summary>
    /// Paginator for the DescribeDataGroupRestoreWindows operation
    /// </summary>
    internal sealed partial class DescribeDataGroupRestoreWindowsPaginator : IPaginator<DescribeDataGroupRestoreWindowsResponse>, IDescribeDataGroupRestoreWindowsPaginator
    {
        private readonly IAmazonRDS _client;
        private readonly DescribeDataGroupRestoreWindowsRequest _request;
        private int _isPaginatorInUse = 0;

        /// <summary>
        /// Enumerable containing all full responses for the operation
        /// </summary>
        public IPaginatedEnumerable<DescribeDataGroupRestoreWindowsResponse> Responses => new PaginatedResponse<DescribeDataGroupRestoreWindowsResponse>(this);

        /// <summary>
        /// Enumerable containing all of the DataGroupRestoreWindows
        /// </summary>
        public IPaginatedEnumerable<DataGroupRestoreWindow> DataGroupRestoreWindows =>
            new PaginatedResultKeyResponse<DescribeDataGroupRestoreWindowsResponse, DataGroupRestoreWindow>(this, (i) => i.DataGroupRestoreWindows ?? new List<DataGroupRestoreWindow>());

        internal DescribeDataGroupRestoreWindowsPaginator(IAmazonRDS client, DescribeDataGroupRestoreWindowsRequest request)
        {
            this._client = client;
            this._request = request;
        }
#if NETFRAMEWORK
        IEnumerable<DescribeDataGroupRestoreWindowsResponse> IPaginator<DescribeDataGroupRestoreWindowsResponse>.Paginate()
        {
            if (Interlocked.Exchange(ref _isPaginatorInUse, 1) != 0)
            {
                throw new System.InvalidOperationException("Paginator has already been consumed and cannot be reused. Please create a new instance.");
            }
            PaginatorUtils.SetUserAgentAdditionOnRequest(_request);
            var nextToken = _request.Marker;
            DescribeDataGroupRestoreWindowsResponse response;
            do
            {
                _request.Marker = nextToken;
                response = _client.DescribeDataGroupRestoreWindows(_request);
                nextToken = response.Marker;
                yield return response;
            }
            while (!string.IsNullOrEmpty(nextToken));
        }
#endif
#if AWS_ASYNC_ENUMERABLES_API
        async IAsyncEnumerable<DescribeDataGroupRestoreWindowsResponse> IPaginator<DescribeDataGroupRestoreWindowsResponse>.PaginateAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
        {
            if (Interlocked.Exchange(ref _isPaginatorInUse, 1) != 0)
            {
                throw new System.InvalidOperationException("Paginator has already been consumed and cannot be reused. Please create a new instance.");
            }
            PaginatorUtils.SetUserAgentAdditionOnRequest(_request);
            var nextToken = _request.Marker;
            DescribeDataGroupRestoreWindowsResponse response;
            do
            {
                _request.Marker = nextToken;
                response = await _client.DescribeDataGroupRestoreWindowsAsync(_request, cancellationToken).ConfigureAwait(false);
                nextToken = response.Marker;
                cancellationToken.ThrowIfCancellationRequested();
                yield return response;
            }
            while (!string.IsNullOrEmpty(nextToken));
        }
#endif
    }
}
