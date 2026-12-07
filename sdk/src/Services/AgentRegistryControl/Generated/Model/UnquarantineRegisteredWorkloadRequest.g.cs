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

namespace Amazon.AgentRegistryControl.Model
{
    /// <summary>
    /// Container for the parameters to the UnquarantineRegisteredWorkload operation. Lifts
    /// the quarantine on the workload that a registry record describes. You can call this
    /// operation from any registry that has auto-detection enabled and whose auto-detected
    /// record comes from the quarantined workload. This operation is asynchronous. Call <c>GetRegistryRecord</c>
    /// to confirm that the record no longer has a quarantine status.
    /// </summary>
    public partial class UnquarantineRegisteredWorkloadRequest : AmazonAgentRegistryControlRequest
    {
        /// <summary>
        /// Gets and sets the property RecordId. 
        /// <para>
        /// The identifier of the registry record. You can specify:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The registry record ARN.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The registry record ID.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string RecordId { get; set; }

        /// <summary>
        /// Checks to see if the RecordId property is set.
        /// </summary>
        internal bool IsSetRecordId() => this.RecordId != null;

        /// <summary>
        /// Gets and sets the property RegistryId. 
        /// <para>
        /// The identifier of the registry. You can specify:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The registry ARN.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The registry ID.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string RegistryId { get; set; }

        /// <summary>
        /// Checks to see if the RegistryId property is set.
        /// </summary>
        internal bool IsSetRegistryId() => this.RegistryId != null;
    }
}
