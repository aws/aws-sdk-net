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
    /// Summary information about a model monitor configuration.
    /// </summary>
    public partial class ModelMonitorConfigSummary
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
        /// Gets and sets the property Target. 
        /// <para>
        /// The target that the model monitor configuration is attached to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ModelMonitorTarget Target { get; set; }

        /// <summary>
        /// Checks to see if the Target property is set.
        /// </summary>
        internal bool IsSetTarget() => this.Target != null;
    }
}
