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

namespace Amazon.EC2.Model
{
    /// <summary>
    /// Paginator for the DescribeSecondaryNetworkAclAssociations operation
    /// </summary>
    internal sealed partial class DescribeSecondaryNetworkAclAssociationsPaginator : IPaginator<DescribeSecondaryNetworkAclAssociationsResponse>, IDescribeSecondaryNetworkAclAssociationsPaginator
    {
        private readonly IAmazonEC2 _client;
        private readonly DescribeSecondaryNetworkAclAssociationsRequest _request;
        private int _isPaginatorInUse = 0;

        /// <summary>
        /// Enumerable containing all full responses for the operation
        /// </summary>
        public IPaginatedEnumerable<DescribeSecondaryNetworkAclAssociationsResponse> Responses => new PaginatedResponse<DescribeSecondaryNetworkAclAssociationsResponse>(this);

        /// <summary>
        /// Enumerable containing all of the SecondaryNetworkAclAssociations
        /// </summary>
        public IPaginatedEnumerable<SecondaryNetworkAclAssociation> SecondaryNetworkAclAssociations =>
            new PaginatedResultKeyResponse<DescribeSecondaryNetworkAclAssociationsResponse, SecondaryNetworkAclAssociation>(this, (i) => i.SecondaryNetworkAclAssociations ?? new List<SecondaryNetworkAclAssociation>());

        internal DescribeSecondaryNetworkAclAssociationsPaginator(IAmazonEC2 client, DescribeSecondaryNetworkAclAssociationsRequest request)
        {
            this._client = client;
            this._request = request;
        }
#if NETFRAMEWORK
        IEnumerable<DescribeSecondaryNetworkAclAssociationsResponse> IPaginator<DescribeSecondaryNetworkAclAssociationsResponse>.Paginate()
        {
            if (Interlocked.Exchange(ref _isPaginatorInUse, 1) != 0)
            {
                throw new System.InvalidOperationException("Paginator has already been consumed and cannot be reused. Please create a new instance.");
            }
            PaginatorUtils.SetUserAgentAdditionOnRequest(_request);
            var nextToken = _request.NextToken;
            DescribeSecondaryNetworkAclAssociationsResponse response;
            do
            {
                _request.NextToken = nextToken;
                response = _client.DescribeSecondaryNetworkAclAssociations(_request);
                nextToken = response.NextToken;
                yield return response;
            }
            while (!string.IsNullOrEmpty(nextToken));
        }
#endif
#if AWS_ASYNC_ENUMERABLES_API
        async IAsyncEnumerable<DescribeSecondaryNetworkAclAssociationsResponse> IPaginator<DescribeSecondaryNetworkAclAssociationsResponse>.PaginateAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
        {
            if (Interlocked.Exchange(ref _isPaginatorInUse, 1) != 0)
            {
                throw new System.InvalidOperationException("Paginator has already been consumed and cannot be reused. Please create a new instance.");
            }
            PaginatorUtils.SetUserAgentAdditionOnRequest(_request);
            var nextToken = _request.NextToken;
            DescribeSecondaryNetworkAclAssociationsResponse response;
            do
            {
                _request.NextToken = nextToken;
                response = await _client.DescribeSecondaryNetworkAclAssociationsAsync(_request, cancellationToken).ConfigureAwait(false);
                nextToken = response.NextToken;
                cancellationToken.ThrowIfCancellationRequested();
                yield return response;
            }
            while (!string.IsNullOrEmpty(nextToken));
        }
#endif
    }
}
