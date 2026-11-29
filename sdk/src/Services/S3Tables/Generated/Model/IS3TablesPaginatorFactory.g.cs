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

namespace Amazon.S3Tables.Model
{
    /// <summary>
    /// Paginators for the S3Tables service
    /// </summary>
    public interface IS3TablesPaginatorFactory
    {
        /// <summary>
        /// Paginator for ListNamespaces operation
        /// </summary>
        [AWSPaginator(InputToken = ["ContinuationToken"], LimitKey = "MaxNamespaces", OutputToken = ["ContinuationToken"])]
        IListNamespacesPaginator ListNamespaces(ListNamespacesRequest request);

        /// <summary>
        /// Paginator for ListStorageLensConfigurations operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], OutputToken = ["NextToken"])]
        IListStorageLensConfigurationsPaginator ListStorageLensConfigurations(ListStorageLensConfigurationsRequest request);

        /// <summary>
        /// Paginator for ListTableBuckets operation
        /// </summary>
        [AWSPaginator(InputToken = ["ContinuationToken"], LimitKey = "MaxBuckets", OutputToken = ["ContinuationToken"])]
        IListTableBucketsPaginator ListTableBuckets(ListTableBucketsRequest request);

        /// <summary>
        /// Paginator for ListTableMigrations operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListTableMigrationsPaginator ListTableMigrations(ListTableMigrationsRequest request);

        /// <summary>
        /// Paginator for ListTables operation
        /// </summary>
        [AWSPaginator(InputToken = ["ContinuationToken"], LimitKey = "MaxTables", OutputToken = ["ContinuationToken"])]
        IListTablesPaginator ListTables(ListTablesRequest request);
    }
}
