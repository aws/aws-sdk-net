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

namespace Amazon.PartnerCentralAccount.Model
{
    /// <summary>
    /// Paginators for the PartnerCentralAccount service
    /// </summary>
    public interface IPartnerCentralAccountPaginatorFactory
    {
        /// <summary>
        /// Paginator for ListBusinessPlanAssociations operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListBusinessPlanAssociationsPaginator ListBusinessPlanAssociations(ListBusinessPlanAssociationsRequest request);

        /// <summary>
        /// Paginator for ListBusinessPlanAttachmentImportTasks operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListBusinessPlanAttachmentImportTasksPaginator ListBusinessPlanAttachmentImportTasks(ListBusinessPlanAttachmentImportTasksRequest request);

        /// <summary>
        /// Paginator for ListBusinessPlanAttachments operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListBusinessPlanAttachmentsPaginator ListBusinessPlanAttachments(ListBusinessPlanAttachmentsRequest request);

        /// <summary>
        /// Paginator for ListBusinessPlanHistory operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListBusinessPlanHistoryPaginator ListBusinessPlanHistory(ListBusinessPlanHistoryRequest request);

        /// <summary>
        /// Paginator for ListBusinessPlanItems operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListBusinessPlanItemsPaginator ListBusinessPlanItems(ListBusinessPlanItemsRequest request);

        /// <summary>
        /// Paginator for ListBusinessPlanSubmissionTasks operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListBusinessPlanSubmissionTasksPaginator ListBusinessPlanSubmissionTasks(ListBusinessPlanSubmissionTasksRequest request);

        /// <summary>
        /// Paginator for ListBusinessPlans operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListBusinessPlansPaginator ListBusinessPlans(ListBusinessPlansRequest request);

        /// <summary>
        /// Paginator for ListConnectionInvitations operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListConnectionInvitationsPaginator ListConnectionInvitations(ListConnectionInvitationsRequest request);

        /// <summary>
        /// Paginator for ListConnections operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListConnectionsPaginator ListConnections(ListConnectionsRequest request);

        /// <summary>
        /// Paginator for ListPartners operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], OutputToken = ["NextToken"])]
        IListPartnersPaginator ListPartners(ListPartnersRequest request);
    }
}
