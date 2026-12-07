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
    /// Container for the parameters to the GetTrustBundles operation. Returns the trust bundles
    /// for a workload identity provider. Relying parties use a trust bundle to verify the
    /// X509-SVIDs and JWT-SVIDs of the workloads of that provider. For more information,
    /// see <a>GetCertificate</a> and <a>GetWebIdentityToken</a>. <para> A trust bundle contains
    /// the public keys that the provider currently publishes. Amazon Web Services STS publishes
    /// the key of a new signer before the signer starts signing. After a signer stops signing,
    /// Amazon Web Services STS continues to publish its key for at least as long as any certificate
    /// or token that it signed is valid. Get the trust bundle again at the interval in its
    /// <c>spiffe_refresh_hint</c> value, and trust every key that it contains. If the provider
    /// has no signers, the trust bundle contains no keys. </para> <para> You can get the
    /// trust bundles for a provider that your account owns. For a provider that an organization
    /// owns, you can get its trust bundles from any account in that organization. If you
    /// specify a provider that doesn't exist or that is outside that scope, the request fails
    /// with <c>ResourceNotFoundException</c>. </para> <para> You can call <c>GetTrustBundles</c>
    /// with long-term or temporary credentials. You must have permission for the <c>sts:GetTrustBundles</c>
    /// action. The action doesn't support resource-level permissions. </para> <note> <para>
    /// The <c>GetTrustBundles</c> API is not available on the STS global endpoint. Send requests
    /// to an STS endpoint in an Amazon Web Services Region. </para> </note>
    /// </summary>
    public partial class GetTrustBundlesRequest : AmazonSecurityTokenServiceRequest
    {
        /// <summary>
        /// Gets and sets the property ProviderArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the workload identity provider. The ARN of a provider
        /// that an account owns contains the account ID, and the ARN of a provider that an organization
        /// owns contains the organization ID in place of the account ID. For example:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>arn:aws:iam::444455556666:workload-identity-provider/provider-id</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>arn:aws:iam::o-a1b2c3d4e5:workload-identity-provider/provider-id</c> 
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// If the value isn't a valid workload identity provider ARN, the request fails with
        /// a validation error.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string ProviderArn { get; set; }

        /// <summary>
        /// Checks to see if the ProviderArn property is set.
        /// </summary>
        internal bool IsSetProviderArn() => this.ProviderArn != null;
    }
}
