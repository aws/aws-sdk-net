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
#pragma warning disable CS0612,CS0618

namespace Amazon.CloudExtensions.Model
{
    /// <summary>
    /// Paginators for the CloudExtensions service
    /// </summary>
    public class CloudExtensionsPaginatorFactory : ICloudExtensionsPaginatorFactory
    {
        private readonly IAmazonCloudExtensions client;

        internal CloudExtensionsPaginatorFactory(IAmazonCloudExtensions client)
        {
            this.client = client;
        }

        /// <summary>
        /// Paginator for ListExtensionVersions operation
        /// </summary>
        public IListExtensionVersionsPaginator ListExtensionVersions(ListExtensionVersionsRequest request)
        {
            return new ListExtensionVersionsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListExtensions operation
        /// </summary>
        public IListExtensionsPaginator ListExtensions(ListExtensionsRequest request)
        {
            return new ListExtensionsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListProfileEntries operation
        /// </summary>
        public IListProfileEntriesPaginator ListProfileEntries(ListProfileEntriesRequest request)
        {
            return new ListProfileEntriesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListProfiles operation
        /// </summary>
        public IListProfilesPaginator ListProfiles(ListProfilesRequest request)
        {
            return new ListProfilesPaginator(this.client, request);
        }
    }
}
