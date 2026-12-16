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

namespace Amazon.Interconnect.Model
{
    /// <summary>
    /// A generalization of an Amazon Web Services network location to which a <a>Connection</a>
    /// can be attached.
    /// 
    ///  
    /// <para>
    /// Currently, the only supported type of AttachPoint is a DirectConnect Gateway.
    /// </para>
    /// </summary>
    public partial class AttachPoint
    {
        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// Identifies an attach point by full ARN.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 59, Max = 150)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property DirectConnectGateway. 
        /// <para>
        /// Identifies an DirectConnect Gateway attach point by DirectConnectGatewayID.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 36, Max = 36)]
        public string DirectConnectGateway { get; set; }

        /// <summary>
        /// Checks to see if the DirectConnectGateway property is set.
        /// </summary>
        internal bool IsSetDirectConnectGateway() => this.DirectConnectGateway != null;
    }
}
