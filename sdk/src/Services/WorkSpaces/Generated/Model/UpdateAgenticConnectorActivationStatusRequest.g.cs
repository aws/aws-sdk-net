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

namespace Amazon.WorkSpaces.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateAgenticConnectorActivationStatus operation.
    /// Activates or deactivates an agentic connector for your account. Your account setup
    /// must be <c>READY</c> first. The change is asynchronous. To track it, check the connector's
    /// <c>ActivationStatus</c>. You can repeat the same change safely. An account can have
    /// up to 25 activated connectors. If activating a connector would exceed this limit,
    /// the operation returns <c>ServiceQuotaExceededException</c>.
    /// </summary>
    public partial class UpdateAgenticConnectorActivationStatusRequest : AmazonWorkSpacesRequest
    {
        /// <summary>
        /// Gets and sets the property ActivationStatus. 
        /// <para>
        /// The activation status to set:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ACTIVATED</c> – You activated the connector.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DEACTIVATED</c> – You deactivated the connector.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public AgenticConnectorTargetActivationStatus ActivationStatus { get; set; }

        /// <summary>
        /// Checks to see if the ActivationStatus property is set.
        /// </summary>
        internal bool IsSetActivationStatus() => this.ActivationStatus != null;

        /// <summary>
        /// Gets and sets the property AgenticConnectorId. 
        /// <para>
        /// The identifier of the connector.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 10, Max = 64)]
        public string AgenticConnectorId { get; set; }

        /// <summary>
        /// Checks to see if the AgenticConnectorId property is set.
        /// </summary>
        internal bool IsSetAgenticConnectorId() => this.AgenticConnectorId != null;
    }
}
