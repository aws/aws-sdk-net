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
    /// Contains an Amazon Web Services Private CA certificate authority, identified by its
    /// ID and its owning account.
    /// </summary>
    public partial class WorkloadIdentityPrivateCa
    {
        /// <summary>
        /// Gets and sets the property AccountId. 
        /// <para>
        /// The account that owns the certificate authority. You must specify it even when the
        /// certificate authority is in your own account.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string AccountId { get; set; }

        /// <summary>
        /// Checks to see if the AccountId property is set.
        /// </summary>
        internal bool IsSetAccountId() => this.AccountId != null;

        /// <summary>
        /// Gets and sets the property CertificateAuthorityId. 
        /// <para>
        /// The certificate authority's ID, which is the last segment of its Amazon Resource Name
        /// (ARN), for example <c>a1b2c3d4-5678-90ab-cdef-EXAMPLE11111</c>. IAM looks the certificate
        /// authority up in the Amazon Web Services Region of the IAM endpoint you call.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string CertificateAuthorityId { get; set; }

        /// <summary>
        /// Checks to see if the CertificateAuthorityId property is set.
        /// </summary>
        internal bool IsSetCertificateAuthorityId() => this.CertificateAuthorityId != null;
    }
}
