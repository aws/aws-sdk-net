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

namespace Amazon.Lambda.Model
{
    /// <summary>
    /// This is the response object from the CreateLayer operation.
    /// </summary>
    public partial class CreateLayerResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description of the layer.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property LastModified. 
        /// <para>
        /// The date and time that the layer was last modified.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public string LastModified { get; set; }

        /// <summary>
        /// Checks to see if the LastModified property is set.
        /// </summary>
        internal bool IsSetLastModified() => this.LastModified != null;

        /// <summary>
        /// Gets and sets the property LastUpdateStatus. 
        /// <para>
        /// The status of the last update to the layer. CreateLayer doesn't return this value.
        /// </para>
        /// </summary>
        public LastUpdateStatus LastUpdateStatus { get; set; }

        /// <summary>
        /// Checks to see if the LastUpdateStatus property is set.
        /// </summary>
        internal bool IsSetLastUpdateStatus() => this.LastUpdateStatus != null;

        /// <summary>
        /// Gets and sets the property LastUpdateStatusReason. 
        /// <para>
        /// The reason for the last update to the layer. You get this value only when <c>LastUpdateStatus</c>
        /// is <c>Failed</c>.
        /// </para>
        /// </summary>
        public string LastUpdateStatusReason { get; set; }

        /// <summary>
        /// Checks to see if the LastUpdateStatusReason property is set.
        /// </summary>
        internal bool IsSetLastUpdateStatusReason() => this.LastUpdateStatusReason != null;

        /// <summary>
        /// Gets and sets the property LastUpdateStatusReasonCode. 
        /// <para>
        /// The reason code for the last update to the layer. You get this value only when <c>LastUpdateStatus</c>
        /// is <c>Failed</c>.
        /// </para>
        /// </summary>
        public LayerLastUpdateStatusReasonCode LastUpdateStatusReasonCode { get; set; }

        /// <summary>
        /// Checks to see if the LastUpdateStatusReasonCode property is set.
        /// </summary>
        internal bool IsSetLastUpdateStatusReasonCode() => this.LastUpdateStatusReasonCode != null;

        /// <summary>
        /// Gets and sets the property LayerArn. 
        /// <para>
        /// The ARN of the layer.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string LayerArn { get; set; }

        /// <summary>
        /// Checks to see if the LayerArn property is set.
        /// </summary>
        internal bool IsSetLayerArn() => this.LayerArn != null;

        /// <summary>
        /// Gets and sets the property LayerName. 
        /// <para>
        /// The name of the layer.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 140)]
        public string LayerName { get; set; }

        /// <summary>
        /// Checks to see if the LayerName property is set.
        /// </summary>
        internal bool IsSetLayerName() => this.LayerName != null;

        /// <summary>
        /// Gets and sets the property State. 
        /// <para>
        /// The current state of the layer. Possible values are <c>Pending</c>, <c>Active</c>,
        /// <c>Failed</c>, and <c>Deleting</c>.
        /// </para>
        /// </summary>
        public LayerState State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;

        /// <summary>
        /// Gets and sets the property StateReason. 
        /// <para>
        /// The reason for the layer's current state. You get this value only when <c>State</c>
        /// is <c>Failed</c>.
        /// </para>
        /// </summary>
        public string StateReason { get; set; }

        /// <summary>
        /// Checks to see if the StateReason property is set.
        /// </summary>
        internal bool IsSetStateReason() => this.StateReason != null;

        /// <summary>
        /// Gets and sets the property StateReasonCode. 
        /// <para>
        /// The reason code for the layer's current state. You get this value only when <c>State</c>
        /// is <c>Failed</c>.
        /// </para>
        /// </summary>
        public LayerStateReasonCode StateReasonCode { get; set; }

        /// <summary>
        /// Checks to see if the StateReasonCode property is set.
        /// </summary>
        internal bool IsSetStateReasonCode() => this.StateReasonCode != null;
    }
}
