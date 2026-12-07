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
    /// This is the response object from the UpdateModelMonitorConfig operation.
    /// </summary>
    public partial class UpdateModelMonitorConfigResponse : AmazonWebServiceResponse
    {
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
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the model monitor configuration after the update is applied: <c>Active</c>
        /// if the configuration is enabled, or <c>Inactive</c> if it's disabled. Use this field
        /// to confirm that a pause or resume took effect.
        /// </para>
        /// </summary>
        public ModelMonitorConfigStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Version. 
        /// <para>
        /// The version of the model monitor configuration after the update is applied.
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
