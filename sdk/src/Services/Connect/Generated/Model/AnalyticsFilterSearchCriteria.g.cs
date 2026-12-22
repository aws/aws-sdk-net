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
    /// Filter criteria. Combine conditions with <c>AndConditions</c> and <c>OrConditions</c>.
    /// Set one condition type, or one combination, per criteria.
    /// </summary>
    public partial class AnalyticsFilterSearchCriteria
    {
        /// <summary>
        /// Gets and sets the property AndConditions. 
        /// <para>
        /// Criteria that must all match.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public List<AnalyticsFilterSearchCriteria> AndConditions { get; set; } = AWSConfigs.InitializeCollections ? new List<AnalyticsFilterSearchCriteria>() : null;

        /// <summary>
        /// Checks to see if the AndConditions property is set.
        /// </summary>
        internal bool IsSetAndConditions() => this.AndConditions != null && (this.AndConditions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property BooleanCondition. 
        /// <para>
        /// A condition on a boolean value.
        /// </para>
        /// </summary>
        public AnalyticsBooleanFilterCondition BooleanCondition { get; set; }

        /// <summary>
        /// Checks to see if the BooleanCondition property is set.
        /// </summary>
        internal bool IsSetBooleanCondition() => this.BooleanCondition != null;

        /// <summary>
        /// Gets and sets the property MetricCondition. 
        /// <para>
        /// A condition on a metric value.
        /// </para>
        /// </summary>
        public AnalyticsMetricFilterCondition MetricCondition { get; set; }

        /// <summary>
        /// Checks to see if the MetricCondition property is set.
        /// </summary>
        internal bool IsSetMetricCondition() => this.MetricCondition != null;

        /// <summary>
        /// Gets and sets the property NumberCondition. 
        /// <para>
        /// A condition on a number value.
        /// </para>
        /// </summary>
        public AnalyticsNumberFilterCondition NumberCondition { get; set; }

        /// <summary>
        /// Checks to see if the NumberCondition property is set.
        /// </summary>
        internal bool IsSetNumberCondition() => this.NumberCondition != null;

        /// <summary>
        /// Gets and sets the property OrConditions. 
        /// <para>
        /// Criteria of which at least one must match.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public List<AnalyticsFilterSearchCriteria> OrConditions { get; set; } = AWSConfigs.InitializeCollections ? new List<AnalyticsFilterSearchCriteria>() : null;

        /// <summary>
        /// Checks to see if the OrConditions property is set.
        /// </summary>
        internal bool IsSetOrConditions() => this.OrConditions != null && (this.OrConditions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property StringCondition. 
        /// <para>
        /// A condition on a string value.
        /// </para>
        /// </summary>
        public AnalyticsStringFilterCondition StringCondition { get; set; }

        /// <summary>
        /// Checks to see if the StringCondition property is set.
        /// </summary>
        internal bool IsSetStringCondition() => this.StringCondition != null;

        /// <summary>
        /// Gets and sets the property TagCondition. 
        /// <para>
        /// A condition on resource tags.
        /// </para>
        /// </summary>
        public AnalyticsTagFilterCondition TagCondition { get; set; }

        /// <summary>
        /// Checks to see if the TagCondition property is set.
        /// </summary>
        internal bool IsSetTagCondition() => this.TagCondition != null;
    }
}
