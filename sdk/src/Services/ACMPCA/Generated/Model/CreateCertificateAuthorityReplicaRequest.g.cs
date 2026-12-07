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
    /// Container for the parameters to the CreateCertificateAuthorityReplica operation. Creates
    /// a replica of an <c>ACTIVE</c> multi-Region private certificate authority (CA) in the
    /// Amazon Web Services Region that you specify. Call this operation in the Region of
    /// the primary CA. The replica has the same Amazon Resource Name (ARN) as the primary
    /// CA, except for the Region, and counts against the CA quota of its Region. If the Region
    /// already has a replica, the operation returns a <c>ConflictException</c>. <para> Amazon
    /// Web Services Private CA creates the replica in its Region with your credentials. To
    /// use this operation, you must also have the <c>acm-pca:CreateCertificateAuthority</c>
    /// permission in the replica Region, and the <c>acm-pca:TagCertificateAuthority</c> permission
    /// there if you tag the replica. </para> <para> Amazon Web Services Private CA creates
    /// replicas asynchronously. To check the status of the replica, use the <c>ListCertificateAuthorityReplicas</c>
    /// operation. </para>
    /// </summary>
    public partial class CreateCertificateAuthorityReplicaRequest : AmazonACMPCARequest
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
        /// Gets and sets the property IdempotencyToken. 
        /// <para>
        /// A unique, case-sensitive string that ensures the request completes no more than one
        /// time. If this token matches a previous request, Amazon Web Services Private CA returns
        /// the same replica instead of creating another one.
        /// </para>
        ///  
        /// <para>
        /// If you don't specify an idempotency token, the Amazon Web Services SDK generates one
        /// for you.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string IdempotencyToken { get; set; }

        /// <summary>
        /// Checks to see if the IdempotencyToken property is set.
        /// </summary>
        internal bool IsSetIdempotencyToken() => this.IdempotencyToken != null;

        /// <summary>
        /// Gets and sets the property ReplicaRegion. 
        /// <para>
        /// The Amazon Web Services Region in which to create the replica. Specify a Region other
        /// than the Region of the primary CA. If the Region is an opt-in Region, you must enable
        /// it for your account first.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string ReplicaRegion { get; set; }

        /// <summary>
        /// Checks to see if the ReplicaRegion property is set.
        /// </summary>
        internal bool IsSetReplicaRegion() => this.ReplicaRegion != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The key-value pairs to attach to the replica. You can attach up to 50 tags to a private
        /// CA. Amazon Web Services Private CA doesn't copy the tags of the primary CA to the
        /// replica.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
