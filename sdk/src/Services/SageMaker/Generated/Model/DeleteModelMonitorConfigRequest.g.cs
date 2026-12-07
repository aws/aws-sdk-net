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
    /// Container for the parameters to the DeleteModelMonitorConfig operation. Deletes a
    /// model monitor configuration. You identify the configuration by its name or Amazon
    /// Resource Name (ARN). Deletion is asynchronous: the status of the configuration changes
    /// to <c>Deleting</c>, and SageMaker AI removes the configuration when deletion completes.
    /// The response is empty. <note> <para> This operation is in public preview release for
    /// Amazon SageMaker AI and is subject to change. This feature is not recommended for
    /// production environments. </para> </note>
    /// </summary>
    public partial class DeleteModelMonitorConfigRequest : AmazonSageMakerRequest
    {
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
    }
}
