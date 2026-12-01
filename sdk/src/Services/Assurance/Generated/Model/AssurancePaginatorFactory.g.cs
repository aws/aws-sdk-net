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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// Paginators for the Assurance service
    /// </summary>
    public class AssurancePaginatorFactory : IAssurancePaginatorFactory
    {
        private readonly IAmazonAssurance client;

        internal AssurancePaginatorFactory(IAmazonAssurance client)
        {
            this.client = client;
        }

        /// <summary>
        /// Paginator for GetChatMessages operation
        /// </summary>
        public IGetChatMessagesPaginator GetChatMessages(GetChatMessagesRequest request)
        {
            return new GetChatMessagesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for GetResourceActivitiesQueryResults operation
        /// </summary>
        public IGetResourceActivitiesQueryResultsPaginator GetResourceActivitiesQueryResults(GetResourceActivitiesQueryResultsRequest request)
        {
            return new GetResourceActivitiesQueryResultsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListAssessmentAnnotations operation
        /// </summary>
        public IListAssessmentAnnotationsPaginator ListAssessmentAnnotations(ListAssessmentAnnotationsRequest request)
        {
            return new ListAssessmentAnnotationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListAssessmentJournalRecords operation
        /// </summary>
        public IListAssessmentJournalRecordsPaginator ListAssessmentJournalRecords(ListAssessmentJournalRecordsRequest request)
        {
            return new ListAssessmentJournalRecordsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListAssessmentOutcomes operation
        /// </summary>
        public IListAssessmentOutcomesPaginator ListAssessmentOutcomes(ListAssessmentOutcomesRequest request)
        {
            return new ListAssessmentOutcomesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListAssessments operation
        /// </summary>
        public IListAssessmentsPaginator ListAssessments(ListAssessmentsRequest request)
        {
            return new ListAssessmentsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListChatSessions operation
        /// </summary>
        public IListChatSessionsPaginator ListChatSessions(ListChatSessionsRequest request)
        {
            return new ListChatSessionsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListComments operation
        /// </summary>
        public IListCommentsPaginator ListComments(ListCommentsRequest request)
        {
            return new ListCommentsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListConnectionItems operation
        /// </summary>
        public IListConnectionItemsPaginator ListConnectionItems(ListConnectionItemsRequest request)
        {
            return new ListConnectionItemsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListControlGroups operation
        /// </summary>
        public IListControlGroupsPaginator ListControlGroups(ListControlGroupsRequest request)
        {
            return new ListControlGroupsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListControlResources operation
        /// </summary>
        public IListControlResourcesPaginator ListControlResources(ListControlResourcesRequest request)
        {
            return new ListControlResourcesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListControls operation
        /// </summary>
        public IListControlsPaginator ListControls(ListControlsRequest request)
        {
            return new ListControlsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListDiscoveredResources operation
        /// </summary>
        public IListDiscoveredResourcesPaginator ListDiscoveredResources(ListDiscoveredResourcesRequest request)
        {
            return new ListDiscoveredResourcesPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListEnabledFrameworks operation
        /// </summary>
        public IListEnabledFrameworksPaginator ListEnabledFrameworks(ListEnabledFrameworksRequest request)
        {
            return new ListEnabledFrameworksPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListEnvironmentConnections operation
        /// </summary>
        public IListEnvironmentConnectionsPaginator ListEnvironmentConnections(ListEnvironmentConnectionsRequest request)
        {
            return new ListEnvironmentConnectionsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListEnvironments operation
        /// </summary>
        public IListEnvironmentsPaginator ListEnvironments(ListEnvironmentsRequest request)
        {
            return new ListEnvironmentsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListEvidence operation
        /// </summary>
        public IListEvidencePaginator ListEvidence(ListEvidenceRequest request)
        {
            return new ListEvidencePaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListEvidenceAnnotations operation
        /// </summary>
        public IListEvidenceAnnotationsPaginator ListEvidenceAnnotations(ListEvidenceAnnotationsRequest request)
        {
            return new ListEvidenceAnnotationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListFrameworks operation
        /// </summary>
        public IListFrameworksPaginator ListFrameworks(ListFrameworksRequest request)
        {
            return new ListFrameworksPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListInboundInvitations operation
        /// </summary>
        public IListInboundInvitationsPaginator ListInboundInvitations(ListInboundInvitationsRequest request)
        {
            return new ListInboundInvitationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListOutboundInvitations operation
        /// </summary>
        public IListOutboundInvitationsPaginator ListOutboundInvitations(ListOutboundInvitationsRequest request)
        {
            return new ListOutboundInvitationsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListPermissionSetAssignments operation
        /// </summary>
        public IListPermissionSetAssignmentsPaginator ListPermissionSetAssignments(ListPermissionSetAssignmentsRequest request)
        {
            return new ListPermissionSetAssignmentsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListPermissionSets operation
        /// </summary>
        public IListPermissionSetsPaginator ListPermissionSets(ListPermissionSetsRequest request)
        {
            return new ListPermissionSetsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListProjects operation
        /// </summary>
        public IListProjectsPaginator ListProjects(ListProjectsRequest request)
        {
            return new ListProjectsPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListTaskHistory operation
        /// </summary>
        public IListTaskHistoryPaginator ListTaskHistory(ListTaskHistoryRequest request)
        {
            return new ListTaskHistoryPaginator(this.client, request);
        }

        /// <summary>
        /// Paginator for ListTasks operation
        /// </summary>
        public IListTasksPaginator ListTasks(ListTasksRequest request)
        {
            return new ListTasksPaginator(this.client, request);
        }
    }
}
