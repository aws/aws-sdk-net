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
    /// A condition on a string value.
    /// </summary>
    public partial class AnalyticsStringFilterCondition
    {
        /// <summary>
        /// Gets and sets the property Comparison. 
        /// <para>
        /// The comparison operator. Valid values: <c>MATCHES_ANY</c> | <c>NOT_EXISTS</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AnalyticsStringConditionComparison Comparison { get; set; }

        /// <summary>
        /// Checks to see if the Comparison property is set.
        /// </summary>
        internal bool IsSetComparison() => this.Comparison != null;

        /// <summary>
        /// Gets and sets the property FilterKeyType. 
        /// <para>
        /// The type of the filter key. Valid values: <c>PROFICIENCY</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 25)]
        public string FilterKeyType { get; set; }

        /// <summary>
        /// Checks to see if the FilterKeyType property is set.
        /// </summary>
        internal bool IsSetFilterKeyType() => this.FilterKeyType != null;

        /// <summary>
        /// Gets and sets the property Key. 
        /// <para>
        /// The filter key.
        /// </para>
        ///  
        /// <para>
        /// Valid filter keys: <c>AGENT</c> | <c>AGENT_STATUS</c> | <c>AI_AGENT_NAME</c> | <c>AI_AGENT_TYPE</c>
        /// | <c>AI_PROMPT_TYPE</c> | <c>AI_TOOL_NAME</c> | <c>AI_USE_CASE</c> | <c>AGENT_HIERARCHY_LEVEL_ONE</c>
        /// | <c>AGENT_HIERARCHY_LEVEL_TWO</c> | <c>AGENT_HIERARCHY_LEVEL_THREE</c> | <c>AGENT_HIERARCHY_LEVEL_FOUR</c>
        /// | <c>AGENT_HIERARCHY_LEVEL_FIVE</c> | <c>ASSIGNED_USER</c> | <c>BOT_ID</c> | <c>BOT_LOCALE</c>
        /// | <c>BOT_VERSION</c> | <c>CAMPAIGN</c> | <c>CAMPAIGN_DELIVERY_EVENT_TYPE</c> | <c>CASE_STATUS</c>
        /// | <c>CASE_TEMPLATE_ARN</c> | <c>CHANNEL</c> | <c>CONTACT_CATEGORY</c> | <c>CONTACT_STATE</c>
        /// | <c>contact/segmentAttributes/connect:Subtype</c> | <c>contact/segmentAttributes/connect:ValidationTestType</c>
        /// | <c>contact/segmentAttributes/connect:WorkloadType</c> | <c>CURRENT_AGENT_ADHERENCE_STATUS</c>
        /// | <c>CURRENT_AGENT_SCHEDULED_ACTIVITY</c> | <c>DELIVERY_DISPOSITION</c> | <c>EMAIL_ADDRESS</c>
        /// | <c>EVALUATED_PARTICIPANT_ID</c> | <c>EVALUATED_PARTICIPANT_TYPE</c> | <c>EVALUATION_FORM</c>
        /// | <c>EVALUATION_QUESTION</c> | <c>EVALUATION_SECTION</c> | <c>EVALUATION_SOURCE</c>
        /// | <c>EVALUATOR_ID</c> | <c>FLOW_TYPE</c> | <c>FLOWS_MODULE_RESOURCE_ID</c> | <c>FLOWS_RESOURCE_ID</c>
        /// | <c>INITIATING_FLOW</c> | <c>LAST_UPDATED_USER</c> | <c>LIFETIME_VALUE</c> | <c>PERFORMED_BY_USER_ARN</c>
        /// | <c>QUEUE</c> | <c>REPEAT_CALLER</c> | <c>ROUTING_PROFILE</c> | <c>ROUTING_STEP_EXPRESSION</c>
        /// | <c>SLA_NAME</c> | <c>SLA_STATUS</c> | <c>TELEPHONE_NUMBER</c> | <c>TEST_CASE</c>
        /// | <c>TEST_CASE_EXECUTION_RESULT</c> | 
        /// </para>
        ///  
        /// <para>
        ///  Other valid values include user defined predefined attribute keys that have been
        /// enabled to be used for analytics.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Key { get; set; }

        /// <summary>
        /// Checks to see if the Key property is set.
        /// </summary>
        internal bool IsSetKey() => this.Key != null;

        /// <summary>
        /// Gets and sets the property Values. 
        /// <para>
        /// The values to compare against.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public List<string> Values { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Values property is set.
        /// </summary>
        internal bool IsSetValues() => this.Values != null && (this.Values.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
