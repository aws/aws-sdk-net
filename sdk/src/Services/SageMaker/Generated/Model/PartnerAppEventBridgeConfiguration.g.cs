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
    /// Specifies the Amazon EventBridge event bus that a SageMaker Partner AI App publishes
    /// alert events to.
    /// </summary>
    public partial class PartnerAppEventBridgeConfiguration
    {
        /// <summary>
        /// Gets and sets the property EventBusName. 
        /// <para>
        /// The name of an event bus in the same Amazon Web Services account and Region as the
        /// SageMaker Partner AI App. Specify the name, not the ARN. SageMaker doesn't check that
        /// the event bus exists, so create the event bus and allow the app's execution role to
        /// call <c>events:PutEvents</c> on it before you specify it.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string EventBusName { get; set; }

        /// <summary>
        /// Checks to see if the EventBusName property is set.
        /// </summary>
        internal bool IsSetEventBusName() => this.EventBusName != null;
    }
}
