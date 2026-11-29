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
    /// An AWS Private Certificate Authority (AWS Private CA) certificate authority ARN and
    /// how certificates relate to it. ISSUED_BY matches the certificates the certificate
    /// authority issued. CA_CERTIFICATE matches the certificate authority's own certificate.
    /// Both reflect the inventory as of its last update of each certificate. An ARN the inventory
    /// has not collected matches nothing.
    /// </summary>
    public partial class PrivateCaCertificateAuthorityArnPredicate
    {
        /// <summary>
        /// Gets and sets the property Relationship. How a matching certificate relates to the
        /// certificate authority.
        /// </summary>
        [AWSProperty(Required = true)]
        public PrivateCaCertificateAuthorityRelationship Relationship { get; set; }

        /// <summary>
        /// Checks to see if the Relationship property is set.
        /// </summary>
        internal bool IsSetRelationship() => this.Relationship != null;

        /// <summary>
        /// Gets and sets the property Value. The ARN of the AWS Private CA certificate authority.
        /// </summary>
        [AWSProperty(Required = true, Min = 5, Max = 200)]
        public string Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value != null;
    }
}
