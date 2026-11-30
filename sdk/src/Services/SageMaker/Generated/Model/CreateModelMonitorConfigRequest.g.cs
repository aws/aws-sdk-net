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
    /// Container for the parameters to the CreateModelMonitorConfig operation. Creates a
    /// model monitor configuration. <para> The operation runs synchronously and is idempotent.
    /// If you retry the request with the same <c>ClientToken</c>, you get the result of the
    /// original request. </para> <note> <para> This operation is in public preview release
    /// for Amazon SageMaker AI and is subject to change. This feature is not recommended
    /// for production environments. </para> </note>
    /// </summary>
    public partial class CreateModelMonitorConfigRequest : AmazonSageMakerRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If you retry a request with the same client token,
        /// you get the result of the original request and no error.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property EvaluationConfig. 
        /// <para>
        /// The evaluation monitoring settings. Specify <c>EvaluationConfig</c>.
        /// </para>
        /// </summary>
        public EvaluationConfig EvaluationConfig { get; set; }

        /// <summary>
        /// Checks to see if the EvaluationConfig property is set.
        /// </summary>
        internal bool IsSetEvaluationConfig() => this.EvaluationConfig != null;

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
        /// Gets and sets the property Tags. 
        /// <para>
        /// A list of key-value pairs to apply to the model monitor configuration. For information
        /// about tagging, see <a href="https://docs.aws.amazon.com/general/latest/gr/aws_tagging.html">Tagging
        /// Amazon Web Services resources</a> in the <i>Amazon Web Services General Reference</i>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
