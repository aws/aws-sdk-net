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

namespace Amazon.CertificateManager.Model
{
    /// <summary>
    /// Detail about a usage that a provider reported. Exactly one member is set.
    /// </summary>
    public partial class AgentUsageDetail
    {
        /// <summary>
        /// Gets and sets the property Automation. A usage the provider reported while it renewed
        /// one configured certificate.
        /// </summary>
        public AgentAutomationDetail Automation { get; set; }

        /// <summary>
        /// Checks to see if the Automation property is set.
        /// </summary>
        internal bool IsSetAutomation() => this.Automation != null;

        /// <summary>
        /// Gets and sets the property Discovery. A usage the provider observed while it scanned
        /// a host for served certificates.
        /// </summary>
        public AgentDiscoveryDetail Discovery { get; set; }

        /// <summary>
        /// Checks to see if the Discovery property is set.
        /// </summary>
        internal bool IsSetDiscovery() => this.Discovery != null;
    }
}
