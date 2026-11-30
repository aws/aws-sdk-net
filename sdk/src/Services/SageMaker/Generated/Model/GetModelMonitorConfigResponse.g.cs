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

namespace Amazon.SageMaker.Model
{
    /// <summary>
    /// This is the response object from the GetModelMonitorConfig operation.
    /// </summary>
    public partial class GetModelMonitorConfigResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time that the model monitor configuration was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property EvaluationConfig. 
        /// <para>
        /// The evaluation monitoring settings. This field is present for an evaluation monitor.
        /// </para>
        /// </summary>
        public EvaluationConfig EvaluationConfig { get; set; }

        /// <summary>
        /// Checks to see if the EvaluationConfig property is set.
        /// </summary>
        internal bool IsSetEvaluationConfig() => this.EvaluationConfig != null;

        /// <summary>
        /// Gets and sets the property ModelMonitorConfigArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the model monitor configuration.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string ModelMonitorConfigArn { get; set; }

        /// <summary>
        /// Checks to see if the ModelMonitorConfigArn property is set.
        /// </summary>
        internal bool IsSetModelMonitorConfigArn() => this.ModelMonitorConfigArn != null;

        /// <summary>
        /// Gets and sets the property ModelMonitorConfigName. 
        /// <para>
        /// The name of the model monitor configuration.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string ModelMonitorConfigName { get; set; }

        /// <summary>
        /// Checks to see if the ModelMonitorConfigName property is set.
        /// </summary>
        internal bool IsSetModelMonitorConfigName() => this.ModelMonitorConfigName != null;

        /// <summary>
        /// Gets and sets the property MonitoringSource. 
        /// <para>
        /// The source that the model monitor configuration monitors.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public MonitoringSource MonitoringSource { get; set; }

        /// <summary>
        /// Checks to see if the MonitoringSource property is set.
        /// </summary>
        internal bool IsSetMonitoringSource() => this.MonitoringSource != null;

        /// <summary>
        /// Gets and sets the property RoleArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the IAM role that the model monitor configuration
        /// uses.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string RoleArn { get; set; }

        /// <summary>
        /// Checks to see if the RoleArn property is set.
        /// </summary>
        internal bool IsSetRoleArn() => this.RoleArn != null;

        /// <summary>
        /// Gets and sets the property ScheduleConfig. 
        /// <para>
        /// The schedule on which the model monitor configuration runs.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ModelMonitorScheduleConfig ScheduleConfig { get; set; }

        /// <summary>
        /// Checks to see if the ScheduleConfig property is set.
        /// </summary>
        internal bool IsSetScheduleConfig() => this.ScheduleConfig != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the model monitor configuration.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ModelMonitorConfigStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// Details about the failure, if the status of the model monitor configuration is <c>Failed</c>
        /// or <c>DeleteFailed</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time that the model monitor configuration was last updated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Version. 
        /// <para>
        /// The version of the model monitor configuration. The version increments each time you
        /// update the configuration, so you can trace results to the configuration that produced
        /// them.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public long? Version { get; set; }

        /// <summary>
        /// Checks to see if the Version property is set.
        /// </summary>
        internal bool IsSetVersion() => this.Version.HasValue;
    }
}
