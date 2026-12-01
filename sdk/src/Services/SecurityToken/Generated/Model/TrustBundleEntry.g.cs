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

namespace Amazon.SecurityToken.Model
{
    /// <summary>
    /// A SPIFFE trust bundle and the trust domain that it belongs to.
    /// </summary>
    public partial class TrustBundleEntry
    {
        /// <summary>
        /// Gets and sets the property Bundle. 
        /// <para>
        /// The SPIFFE trust bundle for the trust domain, as a JSON document. The document is
        /// a JSON Web Key (JWK) Set, as defined in <a href="https://tools.ietf.org/html/rfc7517">RFC
        /// 7517</a>, with the following members:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>spiffe_refresh_hint</c> – How often, in seconds, to get the trust bundle again.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>keys</c> – The public keys for the trust domain. A key with a <c>use</c> value
        /// of <c>x509-svid</c> verifies X509-SVIDs, and its <c>x5c</c> member contains the root
        /// certificate authority (CA) certificate. A key with a <c>use</c> value of <c>jwt-svid</c>
        /// verifies JWT-SVIDs, and its <c>kid</c> member matches the <c>kid</c> header of the
        /// JWT-SVIDs that it signs.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// For more information, see <a href="https://github.com/spiffe/spiffe/blob/main/standards/SPIFFE_Trust_Domain_and_Bundle.md">SPIFFE
        /// Trust Domain and Bundle</a>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Bundle { get; set; }

        /// <summary>
        /// Checks to see if the Bundle property is set.
        /// </summary>
        internal bool IsSetBundle() => this.Bundle != null;

        /// <summary>
        /// Gets and sets the property TrustDomain. 
        /// <para>
        /// The SPIFFE trust domain that the trust bundle is for, for example <c>example.org</c>.
        /// The SPIFFE IDs of workloads in this trust domain begin with <c>spiffe://</c> followed
        /// by the trust domain.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string TrustDomain { get; set; }

        /// <summary>
        /// Checks to see if the TrustDomain property is set.
        /// </summary>
        internal bool IsSetTrustDomain() => this.TrustDomain != null;
    }
}
