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
    /// Container for the parameters to the UpdateModelMonitorConfig operation. Updates a
    /// model monitor configuration. Parameters that you don't specify keep their current
    /// values. If another request modifies the configuration at the same time, you get a
    /// <c>ConflictException</c>. <para> The operation runs synchronously and is idempotent.
    /// If you retry the request with the same <c>ClientToken</c>, you get the result of the
    /// original request. </para> <note> <para> This operation is in public preview release
    /// for Amazon SageMaker AI and is subject to change. This feature is not recommended
    /// for production environments. </para> </note>
    /// </summary>
    public partial class UpdateModelMonitorConfigRequest : AmazonSageMakerRequest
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
        /// Gets and sets the property Enabled. 
        /// <para>
        /// Specifies whether the model monitor configuration is enabled. Use this parameter to
        /// pause or resume the configuration.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>true</c> - Resume the configuration. The status becomes <c>Active</c>, and the
        /// configuration runs on its schedule.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>false</c> - Pause the configuration. The status becomes <c>Inactive</c>. The configuration
        /// keeps its schedule but doesn't run.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// If you omit this parameter, the configuration stays enabled or disabled as it is.
        /// You can enable or disable a configuration only when its status is <c>Active</c> or
        /// <c>Inactive</c>. Otherwise, you get a <c>ConflictException</c>.
        /// </para>
        /// </summary>
        public bool? Enabled { get; set; }

        /// <summary>
        /// Checks to see if the Enabled property is set.
        /// </summary>
        internal bool IsSetEnabled() => this.Enabled.HasValue;

        /// <summary>
        /// Gets and sets the property EvaluationConfig. 
        /// <para>
        /// The evaluation monitoring settings. The settings that you specify replace the current
        /// evaluation settings. If you omit this parameter, the current value doesn't change.
        /// </para>
        /// </summary>
        public EvaluationConfig EvaluationConfig { get; set; }

        /// <summary>
        /// Checks to see if the EvaluationConfig property is set.
        /// </summary>
        internal bool IsSetEvaluationConfig() => this.EvaluationConfig != null;

        /// <summary>
        /// Gets and sets the property ModelMonitorConfigNameOrArn. 
        /// <para>
        /// The name or Amazon Resource Name (ARN) of the model monitor configuration. Specify
        /// one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The name of the model monitor configuration.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The Amazon Resource Name (ARN) of the model monitor configuration.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string ModelMonitorConfigNameOrArn { get; set; }

        /// <summary>
        /// Checks to see if the ModelMonitorConfigNameOrArn property is set.
        /// </summary>
        internal bool IsSetModelMonitorConfigNameOrArn() => this.ModelMonitorConfigNameOrArn != null;

        /// <summary>
        /// Gets and sets the property RoleArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the IAM role that the model monitor configuration
        /// uses. If you omit this parameter, the current value doesn't change.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string RoleArn { get; set; }

        /// <summary>
        /// Checks to see if the RoleArn property is set.
        /// </summary>
        internal bool IsSetRoleArn() => this.RoleArn != null;

        /// <summary>
        /// Gets and sets the property ScheduleConfig. 
        /// <para>
        /// The schedule on which the model monitor configuration runs. If you omit this parameter,
        /// the current value doesn't change.
        /// </para>
        /// </summary>
        public ModelMonitorScheduleConfig ScheduleConfig { get; set; }

        /// <summary>
        /// Checks to see if the ScheduleConfig property is set.
        /// </summary>
        internal bool IsSetScheduleConfig() => this.ScheduleConfig != null;
    }
}
