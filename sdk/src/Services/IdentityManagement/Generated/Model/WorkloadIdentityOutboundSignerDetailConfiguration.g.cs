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

namespace Amazon.IdentityManagement.Model
{
    /// <summary>
    /// Contains the authority of a listed outbound signer.
    /// 
    ///  
    /// <para>
    /// This data type is a union: only one member is set, and <c>SignerType</c> on the enclosing
    /// <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_WorkloadIdentityOutboundSignerSummary.html">WorkloadIdentityOutboundSignerSummary</a>
    /// says which one.
    /// </para>
    /// </summary>
    public partial class WorkloadIdentityOutboundSignerDetailConfiguration
    {
        /// <summary>
        /// Gets and sets the property Jwt. 
        /// <para>
        /// The IAM-managed signing key of the signer. Set when <c>SignerType</c> is <c>JWT</c>.
        /// </para>
        /// </summary>
        public WorkloadIdentityJwtSignerConfiguration Jwt { get; set; }

        /// <summary>
        /// Checks to see if the Jwt property is set.
        /// </summary>
        internal bool IsSetJwt() => this.Jwt != null;

        /// <summary>
        /// Gets and sets the property X509. 
        /// <para>
        /// The Amazon Web Services Private CA certificate authority of the signer. Set when <c>SignerType</c>
        /// is <c>X509</c>.
        /// </para>
        /// </summary>
        public WorkloadIdentityPrivateCa X509 { get; set; }

        /// <summary>
        /// Checks to see if the X509 property is set.
        /// </summary>
        internal bool IsSetX509() => this.X509 != null;
    }
}
