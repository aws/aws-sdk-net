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
    /// Contains the read-only form of one JWT outbound signer, as reported in the <c>Jwt</c>
    /// member of a <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_WorkloadIdentityOutboundSigners.html">WorkloadIdentityOutboundSigners</a>
    /// object.
    /// 
    ///  
    /// <para>
    /// IAM creates these keys with the provider and rotates them on its own schedule, so
    /// you attach nothing here. What you read back is which algorithm each key signs under,
    /// and since when.
    /// </para>
    ///  
    /// <para>
    /// This data type carries no status and no retirement times, unlike the X.509 signer
    /// detail, because these keys are never disabled, deleted or scheduled to stop. Every
    /// key reported is signing.
    /// </para>
    /// </summary>
    public partial class WorkloadIdentityJwtOutboundSignerDetail
    {
        /// <summary>
        /// Gets and sets the property Configuration. 
        /// <para>
        /// The key's own configuration.
        /// </para>
        /// </summary>
        public WorkloadIdentityJwtSignerConfiguration Configuration { get; set; }

        /// <summary>
        /// Checks to see if the Configuration property is set.
        /// </summary>
        internal bool IsSetConfiguration() => this.Configuration != null;

        /// <summary>
        /// Gets and sets the property SigningAlgorithm. 
        /// <para>
        /// The JSON Web Signature (JWS) algorithm, <c>alg</c>, that the key signs under. It matches
        /// both the <c>alg</c> header of the credentials this key issues and the <c>alg</c> of
        /// its JWKS entry.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string SigningAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the SigningAlgorithm property is set.
        /// </summary>
        internal bool IsSetSigningAlgorithm() => this.SigningAlgorithm != null;

        /// <summary>
        /// Gets and sets the property StartSigningTime. 
        /// <para>
        /// The date and time, in ISO 8601 date-time format, when the provider was created. These
        /// keys sign from the moment the provider exists, with no propagation wait.
        /// </para>
        /// </summary>
        public DateTime? StartSigningTime { get; set; }

        /// <summary>
        /// Checks to see if the StartSigningTime property is set.
        /// </summary>
        internal bool IsSetStartSigningTime() => this.StartSigningTime.HasValue;
    }
}
