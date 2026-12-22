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
    /// Contains the full definition of an analytics widget.
    /// </summary>
    public partial class AnalyticsWidgetDefinition
    {
        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the widget.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property Category. 
        /// <para>
        /// The category of the widget.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 25)]
        public string Category { get; set; }

        /// <summary>
        /// Checks to see if the Category property is set.
        /// </summary>
        internal bool IsSetCategory() => this.Category != null;

        /// <summary>
        /// Gets and sets the property CreatedTime. 
        /// <para>
        /// The timestamp of when the widget was created.
        /// </para>
        /// </summary>
        public DateTime? CreatedTime { get; set; }

        /// <summary>
        /// Checks to see if the CreatedTime property is set.
        /// </summary>
        internal bool IsSetCreatedTime() => this.CreatedTime.HasValue;

        /// <summary>
        /// Gets and sets the property CreatedUser. 
        /// <para>
        /// The user or identity that created the widget.
        /// </para>
        /// </summary>
        public CreatedByInfo CreatedUser { get; set; }

        /// <summary>
        /// Checks to see if the CreatedUser property is set.
        /// </summary>
        internal bool IsSetCreatedUser() => this.CreatedUser != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description of the widget.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 500)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The identifier of the widget.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 150)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property LastModifiedRegion. 
        /// <para>
        /// The Region where the widget was last modified.
        /// </para>
        /// </summary>
        public string LastModifiedRegion { get; set; }

        /// <summary>
        /// Checks to see if the LastModifiedRegion property is set.
        /// </summary>
        internal bool IsSetLastModifiedRegion() => this.LastModifiedRegion != null;

        /// <summary>
        /// Gets and sets the property LastModifiedTime. 
        /// <para>
        /// The timestamp of when the widget was last modified.
        /// </para>
        /// </summary>
        public DateTime? LastModifiedTime { get; set; }

        /// <summary>
        /// Checks to see if the LastModifiedTime property is set.
        /// </summary>
        internal bool IsSetLastModifiedTime() => this.LastModifiedTime.HasValue;

        /// <summary>
        /// Gets and sets the property LastModifiedUser. 
        /// <para>
        /// The user or identity that last modified the widget.
        /// </para>
        /// </summary>
        public CreatedByInfo LastModifiedUser { get; set; }

        /// <summary>
        /// Checks to see if the LastModifiedUser property is set.
        /// </summary>
        internal bool IsSetLastModifiedUser() => this.LastModifiedUser != null;

        /// <summary>
        /// Gets and sets the property MetricConfiguration. 
        /// <para>
        /// The metric configuration of the widget.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AnalyticsWidgetMetricConfiguration MetricConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the MetricConfiguration property is set.
        /// </summary>
        internal bool IsSetMetricConfiguration() => this.MetricConfiguration != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the widget.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Presentation. 
        /// <para>
        /// The presentation of the widget, as a JSON string.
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
        [AWSProperty(Required = true, Min = 1, Max = 10000)]
        public string Presentation { get; set; }

        /// <summary>
        /// Checks to see if the Presentation property is set.
        /// </summary>
        internal bool IsSetPresentation() => this.Presentation != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the widget. Valid values: <c>PUBLISHED</c> | <c>SAVED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AnalyticsWidgetStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags used to organize, track, or control access for this resource. For example,
        /// { "Tags": {"key1":"value1", "key2":"value2"} }.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TemplateType. 
        /// <para>
        /// The template type that the widget was created from. This is mostly relevant for Amazon
        /// Web Services managed widget templates.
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
        /// The template version that the widget was created from. This is mostly relevant for
        /// Amazon Web Services managed widget templates.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? TemplateVersion { get; set; }

        /// <summary>
        /// Checks to see if the TemplateVersion property is set.
        /// </summary>
        internal bool IsSetTemplateVersion() => this.TemplateVersion.HasValue;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The type of the widget. Valid values: <c>CUSTOMER_MANAGED</c> | <c>AWS_MANAGED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AnalyticsWidgetType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
