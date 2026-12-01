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

namespace Amazon.ACMPCA.Model
{
    /// <summary>
    /// Container for the parameters to the BatchCreateCertificateAuthorityReplica operation.
    /// Creates replicas of an <c>ACTIVE</c> multi-Region private certificate authority (CA)
    /// in up to 20 Amazon Web Services Regions. Call this operation in the Region of the
    /// primary CA. Each replica has the same Amazon Resource Name (ARN) as the primary CA,
    /// except for the Region, and counts against the CA quota of its Region. <para> If the
    /// request is not valid, for example because the primary CA is not <c>ACTIVE</c>, the
    /// operation returns an error and creates no replicas. </para> <para> Amazon Web Services
    /// Private CA processes each Region independently and lists the results under <c>Successful</c>
    /// or <c>Failed</c>. For more information about failure reasons, see <c>FailedReplica</c>.
    /// </para> <para> To use this operation, you must have the <c>acm-pca:CreateCertificateAuthorityReplica</c>
    /// permission on the primary CA, and the <c>acm-pca:CreateCertificateAuthority</c> permission
    /// in each replica Region. If you tag the replicas, you must also have the <c>acm-pca:TagCertificateAuthority</c>
    /// permission in each replica Region. Amazon Web Services Private CA checks <c>acm-pca:CreateCertificateAuthorityReplica</c>
    /// once for each replica. If any replica is denied, the whole request is denied and Amazon
    /// Web Services Private CA creates no replicas. </para> <para> Amazon Web Services Private
    /// CA creates replicas asynchronously. To check the status of each replica, use the <c>ListCertificateAuthorityReplicas</c>
    /// operation. </para>
    /// </summary>
    public partial class BatchCreateCertificateAuthorityReplicaRequest : AmazonACMPCARequest
    {
        /// <summary>
        /// Gets and sets the property CertificateAuthorityArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the primary CA to replicate. This must be of the
        /// form:
        /// </para>
        ///  
        /// <para>
        ///  <c>arn:aws:acm-pca:<i>region</i>:<i>account</i>:certificate-authority/<i>a1b2c3d4-5678-90ab-cdef-EXAMPLE11111</i>
        /// </c> 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 5, Max = 200)]
        public string CertificateAuthorityArn { get; set; }

        /// <summary>
        /// Checks to see if the CertificateAuthorityArn property is set.
        /// </summary>
        internal bool IsSetCertificateAuthorityArn() => this.CertificateAuthorityArn != null;

        /// <summary>
        /// Gets and sets the property Replicas. 
        /// <para>
        /// The replicas to create, one entry for each replica Region. You can specify up to 20
        /// entries.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 20)]
        public List<BatchCreateCertificateAuthorityReplicaRequestEntry> Replicas { get; set; } = AWSConfigs.InitializeCollections ? new List<BatchCreateCertificateAuthorityReplicaRequestEntry>() : null;

        /// <summary>
        /// Checks to see if the Replicas property is set.
        /// </summary>
        internal bool IsSetReplicas() => this.Replicas != null && (this.Replicas.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
