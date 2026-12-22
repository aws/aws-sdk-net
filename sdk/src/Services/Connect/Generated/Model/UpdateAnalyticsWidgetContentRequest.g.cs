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
    /// Container for the parameters to the UpdateAnalyticsWidgetContent operation. Updates
    /// the presentation and metric configuration of an analytics widget in the specified
    /// Connect Customer instance. To update the name, description, or status, use <c>UpdateAnalyticsWidgetMetadata</c>.
    /// </summary>
    public partial class UpdateAnalyticsWidgetContentRequest : AmazonConnectRequest
    {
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
        /// Gets and sets the property MetricConfiguration. 
        /// <para>
        /// The updated metric configuration of the widget.
        /// </para>
        /// </summary>
        public AnalyticsWidgetMetricConfiguration MetricConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the MetricConfiguration property is set.
        /// </summary>
        internal bool IsSetMetricConfiguration() => this.MetricConfiguration != null;

        /// <summary>
        /// Gets and sets the property Presentation. 
        /// <para>
        /// The updated presentation of the widget, as a JSON string.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 10000)]
        public string Presentation { get; set; }

        /// <summary>
        /// Checks to see if the Presentation property is set.
        /// </summary>
        internal bool IsSetPresentation() => this.Presentation != null;

        /// <summary>
        /// Gets and sets the property TemplateType. 
        /// <para>
        /// The updated template type of the widget. This is mostly relevant for Amazon Web Services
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
        /// The updated template version of the widget. This is mostly relevant for Amazon Web
        /// Services managed widget templates.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? TemplateVersion { get; set; }

        /// <summary>
        /// Checks to see if the TemplateVersion property is set.
        /// </summary>
        internal bool IsSetTemplateVersion() => this.TemplateVersion.HasValue;

        /// <summary>
        /// Gets and sets the property WidgetId. 
        /// <para>
        /// The identifier of the widget to update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 150)]
        public string WidgetId { get; set; }

        /// <summary>
        /// Checks to see if the WidgetId property is set.
        /// </summary>
        internal bool IsSetWidgetId() => this.WidgetId != null;
    }
}
