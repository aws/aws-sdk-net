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

namespace Amazon.ElasticLoadBalancingV2.Model
{
    /// <summary>
    /// Describes the QUIC connection ID encryption settings for a target group, including
    /// the secret that holds the encryption keys and the status of that secret.
    /// </summary>
    public partial class QuicCidEncryption
    {
        /// <summary>
        /// Gets and sets the property Reason. 
        /// <para>
        /// The reason that the secret status is <c>impaired</c>. The possible values are:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>Secret.AccessDenied</c> – Your keys are still readable and your connections are
        /// unaffected, but the load balancer can't rotate the secret. Restore access to the secret
        /// for Elastic Load Balancing.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Secret.Deleted</c> – The secret no longer exists, so your targets can't read keys.
        /// If the secret is still in its recovery window, restore it and then set a rotation
        /// schedule in Secrets Manager. Otherwise, create a new target group.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// After you correct the condition, the status stays <c>impaired</c> until the next rotation.
        /// </para>
        /// </summary>
        public QuicCidEncryptionSecretReasonEnum Reason { get; set; }

        /// <summary>
        /// Checks to see if the Reason property is set.
        /// </summary>
        internal bool IsSetReason() => this.Reason != null;

        /// <summary>
        /// Gets and sets the property SecretArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the secret that Elastic Load Balancing manages for
        /// you in Secrets Manager. Your targets read their encryption keys from this secret.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string SecretArn { get; set; }

        /// <summary>
        /// Checks to see if the SecretArn property is set.
        /// </summary>
        internal bool IsSetSecretArn() => this.SecretArn != null;

        /// <summary>
        /// Gets and sets the property SecretStatus. 
        /// <para>
        /// The status of the secret. The possible values are:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>active</c> – The secret is available for normal use and rotation.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>impaired</c> – The load balancer can't rotate the secret. For the cause, see <c>Reason</c>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public QuicCidEncryptionSecretStatusEnum SecretStatus { get; set; }

        /// <summary>
        /// Checks to see if the SecretStatus property is set.
        /// </summary>
        internal bool IsSetSecretStatus() => this.SecretStatus != null;
    }
}
