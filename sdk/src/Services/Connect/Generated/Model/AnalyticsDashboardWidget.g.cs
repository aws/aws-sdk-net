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
    /// A widget on a dashboard. A widget is either a link to a saved analytics widget or
    /// an inline widget. To link a saved widget, set <c>Id</c>, and optionally <c>RefId</c>,
    /// <c>Overrides</c>, and <c>MetricConfiguration.Overrides</c>. To define an inline widget,
    /// leave out <c>Id</c> and set <c>Name</c>, <c>Presentation</c>, and <c>MetricConfiguration</c>.
    /// The inline widget can also optionally include <c>Description</c>, <c>FilterOptions</c>,
    /// <c>RefId</c>, <c>TemplateType</c>, and <c>TemplateVersion</c>.
    /// </summary>
    public partial class AnalyticsDashboardWidget
    {
        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description of an inline widget.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 500)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property FilterOptions. 
        /// <para>
        /// The filters that users viewing an inline widget can change.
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
        /// Gets and sets the property Id. 
        /// <para>
        /// The identifier of the saved widget to link.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 150)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property MetricConfiguration. 
        /// <para>
        /// The metric configuration of the widget. For an inline widget, this defines the metrics.
        /// For a linked widget, set only <c>Overrides</c>.
        /// </para>
        /// </summary>
        public AnalyticsDashboardMetricConfiguration MetricConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the MetricConfiguration property is set.
        /// </summary>
        internal bool IsSetMetricConfiguration() => this.MetricConfiguration != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of an inline widget.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Overrides. 
        /// <para>
        /// Overrides for a linked saved widget, as a JSON string.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>Name</c>: The name for the widget. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ColSpan</c>: The column span of the widget.
        /// </para>
        ///  
        /// <para>
        /// Valid Range: Minimum value of 1. Maximum value of 6.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>RowSpan</c>: The row span of the widget.
        /// </para>
        ///  
        /// <para>
        /// Valid Range: Minimum value of 1. Maximum value of 100.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PageSize</c>: The page size of the widget, for a <c>TABLE</c> or <c>CHART</c>
        /// type.
        /// </para>
        ///  
        /// <para>
        /// Valid Range: Minimum value of 1. Maximum value of 200.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ExpandAll</c>: The display setting for rows to be all expanded, for a <c>TABLE</c>
        /// type. Valid values are: <c>true</c> | <c>false</c>. It defaults to <c>false</c>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Min = 1, Max = 10000)]
        public string Overrides { get; set; }

        /// <summary>
        /// Checks to see if the Overrides property is set.
        /// </summary>
        internal bool IsSetOverrides() => this.Overrides != null;

        /// <summary>
        /// Gets and sets the property Presentation. 
        /// <para>
        /// The presentation of an inline widget, as a JSON string. Some presentation properties
        /// are required as indicated below.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>Type</c>: The presentation type for the widget. Valid values are: <c>SUMMARY_ROW</c>
        /// | <c>TABLE</c> | <c>CHART</c>.
        /// </para>
        ///  
        /// <para>
        /// Required: Yes
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ColSpan</c>: The column span of the widget.
        /// </para>
        ///  
        /// <para>
        /// Valid Range: Minimum value of 1. Maximum value of 6.
        /// </para>
        ///  
        /// <para>
        /// Required: Yes
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>RowSpan</c>: The row span of the widget.
        /// </para>
        ///  
        /// <para>
        /// Valid Range: Minimum value of 1. Maximum value of 100.
        /// </para>
        ///  
        /// <para>
        /// Required: Yes
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PageSize</c>: The page size of the widget, for a <c>TABLE</c> or <c>CHART</c>
        /// type.
        /// </para>
        ///  
        /// <para>
        /// Valid Range: Minimum value of 1. Maximum value of 200.
        /// </para>
        ///  
        /// <para>
        /// Required: No
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Layout</c>: The layout for the widget. It applies to type <c>CHART</c>. Valid
        /// values are: <c>VERTICAL</c> | <c>HORIZONTAL</c>. It defaults to <c>VERTICAL</c>.
        /// </para>
        ///  
        /// <para>
        /// Required: No
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>StackingProperties</c>: The stacking properties for the widget, which enables
        /// series stacking. It applies to type <c>CHART</c>. It includes the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>Id</c>: The identifier of the second grouping set to enable stacking on.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Required: No
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Mark</c>: The mark applied to all data for the widget. It applies to type <c>CHART</c>.
        /// Valid values are: <c>BAR</c> | <c>LINE</c>.
        /// </para>
        ///  
        /// <para>
        /// Required: No
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ExpandAll</c>: The display setting for rows to be all expanded, for a <c>TABLE</c>
        /// type. Valid values are: <c>true</c> | <c>false</c>. It defaults to <c>false</c>.
        /// </para>
        ///  
        /// <para>
        /// Required: No
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Annotations</c>: The annotations for the widget. It applies to type <c>CHART</c>.
        /// It includes the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>Mark</c>: The mark for the annotation. Valid values are: <c>LINE</c>.
        /// </para>
        ///  
        /// <para>
        /// Required: Yes
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>AnnotationType</c>: The type for the annotation. Valid values are: 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>LAST_UPDATE</c>: The most recent metric update. Useful for intraday timeseries
        /// charts.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Required: Yes
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Points</c>: The points for the annotation. It includes the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>X</c>: The point on the x-axis. Can be set to <c>{now}</c> for when <c>LAST_UPDATE</c>
        /// is set for the type.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Required: Yes
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Required: No
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Min = 1, Max = 10000)]
        public string Presentation { get; set; }

        /// <summary>
        /// Checks to see if the Presentation property is set.
        /// </summary>
        internal bool IsSetPresentation() => this.Presentation != null;

        /// <summary>
        /// Gets and sets the property RefId. 
        /// <para>
        /// The reference ID of the widget on this dashboard. If you leave it out, Connect Customer
        /// generates a new one on every create and update, so set it when the reference ID must
        /// stay stable.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 150)]
        public string RefId { get; set; }

        /// <summary>
        /// Checks to see if the RefId property is set.
        /// </summary>
        internal bool IsSetRefId() => this.RefId != null;

        /// <summary>
        /// Gets and sets the property TemplateType. 
        /// <para>
        /// The template type of an inline widget. This is only relevant for Amazon Web Services
        /// managed widget templates.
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
        /// The template version of an inline widget. This is only relevant for Amazon Web Services
        /// managed widget templates.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? TemplateVersion { get; set; }

        /// <summary>
        /// Checks to see if the TemplateVersion property is set.
        /// </summary>
        internal bool IsSetTemplateVersion() => this.TemplateVersion.HasValue;
    }
}
