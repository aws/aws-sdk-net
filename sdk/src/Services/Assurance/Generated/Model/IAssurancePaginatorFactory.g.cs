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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// Paginators for the Assurance service
    /// </summary>
    public interface IAssurancePaginatorFactory
    {
        /// <summary>
        /// Paginator for GetChatMessages operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IGetChatMessagesPaginator GetChatMessages(GetChatMessagesRequest request);

        /// <summary>
        /// Paginator for GetResourceActivitiesQueryResults operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IGetResourceActivitiesQueryResultsPaginator GetResourceActivitiesQueryResults(GetResourceActivitiesQueryResultsRequest request);

        /// <summary>
        /// Paginator for ListAssessmentAnnotations operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListAssessmentAnnotationsPaginator ListAssessmentAnnotations(ListAssessmentAnnotationsRequest request);

        /// <summary>
        /// Paginator for ListAssessmentJournalRecords operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListAssessmentJournalRecordsPaginator ListAssessmentJournalRecords(ListAssessmentJournalRecordsRequest request);

        /// <summary>
        /// Paginator for ListAssessmentOutcomes operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListAssessmentOutcomesPaginator ListAssessmentOutcomes(ListAssessmentOutcomesRequest request);

        /// <summary>
        /// Paginator for ListAssessments operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListAssessmentsPaginator ListAssessments(ListAssessmentsRequest request);

        /// <summary>
        /// Paginator for ListChatSessions operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListChatSessionsPaginator ListChatSessions(ListChatSessionsRequest request);

        /// <summary>
        /// Paginator for ListComments operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListCommentsPaginator ListComments(ListCommentsRequest request);

        /// <summary>
        /// Paginator for ListConnectionItems operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListConnectionItemsPaginator ListConnectionItems(ListConnectionItemsRequest request);

        /// <summary>
        /// Paginator for ListControlGroups operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListControlGroupsPaginator ListControlGroups(ListControlGroupsRequest request);

        /// <summary>
        /// Paginator for ListControlResources operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListControlResourcesPaginator ListControlResources(ListControlResourcesRequest request);

        /// <summary>
        /// Paginator for ListControls operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListControlsPaginator ListControls(ListControlsRequest request);

        /// <summary>
        /// Paginator for ListDiscoveredResources operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListDiscoveredResourcesPaginator ListDiscoveredResources(ListDiscoveredResourcesRequest request);

        /// <summary>
        /// Paginator for ListEnabledFrameworks operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListEnabledFrameworksPaginator ListEnabledFrameworks(ListEnabledFrameworksRequest request);

        /// <summary>
        /// Paginator for ListEnvironmentConnections operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListEnvironmentConnectionsPaginator ListEnvironmentConnections(ListEnvironmentConnectionsRequest request);

        /// <summary>
        /// Paginator for ListEnvironments operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListEnvironmentsPaginator ListEnvironments(ListEnvironmentsRequest request);

        /// <summary>
        /// Paginator for ListEvidence operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListEvidencePaginator ListEvidence(ListEvidenceRequest request);

        /// <summary>
        /// Paginator for ListEvidenceAnnotations operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListEvidenceAnnotationsPaginator ListEvidenceAnnotations(ListEvidenceAnnotationsRequest request);

        /// <summary>
        /// Paginator for ListFrameworks operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListFrameworksPaginator ListFrameworks(ListFrameworksRequest request);

        /// <summary>
        /// Paginator for ListInboundInvitations operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListInboundInvitationsPaginator ListInboundInvitations(ListInboundInvitationsRequest request);

        /// <summary>
        /// Paginator for ListOutboundInvitations operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListOutboundInvitationsPaginator ListOutboundInvitations(ListOutboundInvitationsRequest request);

        /// <summary>
        /// Paginator for ListPermissionSetAssignments operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListPermissionSetAssignmentsPaginator ListPermissionSetAssignments(ListPermissionSetAssignmentsRequest request);

        /// <summary>
        /// Paginator for ListPermissionSets operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListPermissionSetsPaginator ListPermissionSets(ListPermissionSetsRequest request);

        /// <summary>
        /// Paginator for ListProjects operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListProjectsPaginator ListProjects(ListProjectsRequest request);

        /// <summary>
        /// Paginator for ListTaskHistory operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListTaskHistoryPaginator ListTaskHistory(ListTaskHistoryRequest request);

        /// <summary>
        /// Paginator for ListTasks operation
        /// </summary>
        [AWSPaginator(InputToken = ["NextToken"], LimitKey = "MaxResults", OutputToken = ["NextToken"])]
        IListTasksPaginator ListTasks(ListTasksRequest request);
    }
}
