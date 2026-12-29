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

namespace Amazon.Connect.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateAnalyticsDashboardContent operation. Updates
    /// the content of an analytics dashboard in the specified Connect Customer instance:
    /// its data segments, filters, filter options, template, and widgets. To update the name,
    /// description, status, or owner, use <c>UpdateAnalyticsDashboardMetadata</c>.
    /// </summary>
    public partial class UpdateAnalyticsDashboardContentRequest : AmazonConnectRequest
    {
        /// <summary>
        /// Gets and sets the property DashboardId. 
        /// <para>
        /// The identifier of the dashboard to update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 150)]
        public string DashboardId { get; set; }

        /// <summary>
        /// Checks to see if the DashboardId property is set.
        /// </summary>
        internal bool IsSetDashboardId() => this.DashboardId != null;

        /// <summary>
        /// Gets and sets the property DataSegments. 
        /// <para>
        /// The updated data segments of the dashboard. One of them must have the <c>Id</c> <c>Initial</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 2)]
        public List<AnalyticsDataSegment> DataSegments { get; set; } = AWSConfigs.InitializeCollections ? new List<AnalyticsDataSegment>() : null;

        /// <summary>
        /// Checks to see if the DataSegments property is set.
        /// </summary>
        internal bool IsSetDataSegments() => this.DataSegments != null && (this.DataSegments.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property FilterOptions. 
        /// <para>
        /// The updated filters that users viewing the dashboard can change.
        /// </para>
        ///  
        /// <para>
        /// Valid filter options: <c>AGENT</c> | <c>AGENT_STATUS</c> | <c>AI_AGENT_NAME</c> |
        /// <c>AI_AGENT_TYPE</c> | <c>AI_PROMPT_TYPE</c> | <c>AI_TOOL_NAME</c> | <c>AI_USE_CASE</c>
        /// | <c>AGENT_HIERARCHY_LEVEL_ONE</c> | <c>AGENT_HIERARCHY_LEVEL_TWO</c> | <c>AGENT_HIERARCHY_LEVEL_THREE</c>
        /// | <c>AGENT_HIERARCHY_LEVEL_FOUR</c> | <c>AGENT_HIERARCHY_LEVEL_FIVE</c> | <c>ASSIGNED_USER</c>
        /// | <c>BOT_ID</c> | <c>BOT_LOCALE</c> | <c>BOT_VERSION</c> | <c>CAMPAIGN</c> | <c>CAMPAIGN_DELIVERY_EVENT_TYPE</c>
        /// | <c>CASE_STATUS</c> | <c>CASE_TEMPLATE_ARN</c> | <c>CHANNEL</c> | <c>CONTACT_CATEGORY</c>
        /// | <c>CONTACT_STATE</c> | <c>contact/segmentAttributes/connect:Subtype</c> | <c>contact/segmentAttributes/connect:ValidationTestType</c>
        /// | <c>contact/segmentAttributes/connect:WorkloadType</c> | <c>CURRENT_ACTIVE_SLOTS</c>
        /// | <c>CURRENT_AGENT_ADHERENCE_STATUS</c> | <c>CURRENT_AGENT_SCHEDULED_ACTIVITY</c>
        /// | <c>CURRENT_AGENT_ADHERENCE_STATUS_DURATION</c> | <c>CURRENT_AGENT_SCHEDULE_ADHERENCE</c>
        /// | <c>CURRENT_SLOTS_ACTIVE</c> | <c>DELIVERY_DISPOSITION</c> | <c>EMAIL_ADDRESS</c>
        /// | <c>EVALUATED_PARTICIPANT_ID</c> | <c>EVALUATED_PARTICIPANT_TYPE</c> | <c>EVALUATION_FORM</c>
        /// | <c>EVALUATION_QUESTION</c> | <c>EVALUATION_SECTION</c> | <c>EVALUATION_SOURCE</c>
        /// | <c>EVALUATOR_ID</c> | <c>FLOW_TYPE</c> | <c>FLOWS_MODULE_RESOURCE_ID</c> | <c>FLOWS_RESOURCE_ID</c>
        /// | <c>INITIATING_FLOW</c> | <c>LAST_UPDATED_USER</c> | <c>LIFETIME_VALUE</c> | <c>PERFORMED_BY_USER_ARN</c>
        /// | <c>PROFICIENCY</c> | <c>Q_CONNECT_ENABLED</c> | <c>QUEUE</c> | <c>REPEAT_CALLER</c>
        /// | <c>ROUTING_PROFILE</c> | <c>ROUTING_STEP_EXPRESSION</c> | <c>SLA_NAME</c> | <c>SLA_STATUS</c>
        /// | <c>TELEPHONE_NUMBER</c> | <c>TEST_CASE</c> | <c>TEST_CASE_EXECUTION_RESULT</c> |
        /// 
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public List<AnalyticsFilterOption> FilterOptions { get; set; } = AWSConfigs.InitializeCollections ? new List<AnalyticsFilterOption>() : null;

        /// <summary>
        /// Checks to see if the FilterOptions property is set.
        /// </summary>
        internal bool IsSetFilterOptions() => this.FilterOptions != null && (this.FilterOptions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Filters. 
        /// <para>
        /// The updated filters applied to all widgets on the dashboard.
        /// </para>
        /// </summary>
        public AnalyticsFilterSearchCriteria Filters { get; set; }

        /// <summary>
        /// Checks to see if the Filters property is set.
        /// </summary>
        internal bool IsSetFilters() => this.Filters != null;

        /// <summary>
        /// Gets and sets the property InstanceId. 
        /// <para>
        /// The identifier of the Connect Customer instance. You can <a href="https://docs.aws.amazon.com/connect/latest/adminguide/find-instance-arn.html">find
        /// the instance ID</a> in the Amazon Resource Name (ARN) of the instance.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 100)]
        public string InstanceId { get; set; }

        /// <summary>
        /// Checks to see if the InstanceId property is set.
        /// </summary>
        internal bool IsSetInstanceId() => this.InstanceId != null;

        /// <summary>
        /// Gets and sets the property TemplateType. 
        /// <para>
        /// The updated template type of the dashboard.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public string TemplateType { get; set; }

        /// <summary>
        /// Checks to see if the TemplateType property is set.
        /// </summary>
        internal bool IsSetTemplateType() => this.TemplateType != null;

        /// <summary>
        /// Gets and sets the property TemplateVersion. 
        /// <para>
        /// The updated template version of the dashboard.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? TemplateVersion { get; set; }

        /// <summary>
        /// Checks to see if the TemplateVersion property is set.
        /// </summary>
        internal bool IsSetTemplateVersion() => this.TemplateVersion.HasValue;

        /// <summary>
        /// Gets and sets the property Widgets. 
        /// <para>
        /// The updated widgets on the dashboard. A dashboard can have 1 to 11 widgets.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 11)]
        public List<AnalyticsDashboardWidget> Widgets { get; set; } = AWSConfigs.InitializeCollections ? new List<AnalyticsDashboardWidget>() : null;

        /// <summary>
        /// Checks to see if the Widgets property is set.
        /// </summary>
        internal bool IsSetWidgets() => this.Widgets != null && (this.Widgets.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
