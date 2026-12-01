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
    /// Container for the parameters to the DeleteCertificateAuthorityAssociation operation.
    /// Removes the association between an Amazon Web Services resource and a service-affiliated
    /// private certificate authority (CA). After the association is removed, the affiliated
    /// Amazon Web Services service can no longer use the CA to issue certificates for that
    /// resource. This operation is idempotent; removing an association that does not exist
    /// succeeds.
    /// </summary>
    public partial class DeleteCertificateAuthorityAssociationRequest : AmazonACMPCARequest
    {
        /// <summary>
        /// Gets and sets the property AssociatedResourceArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the associated Amazon Web Services resource to remove.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 5, Max = 256)]
        public string AssociatedResourceArn { get; set; }

        /// <summary>
        /// Checks to see if the AssociatedResourceArn property is set.
        /// </summary>
        internal bool IsSetAssociatedResourceArn() => this.AssociatedResourceArn != null;

        /// <summary>
        /// Gets and sets the property CertificateAuthorityArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the service-affiliated private CA whose association
        /// you want to remove.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 5, Max = 200)]
        public string CertificateAuthorityArn { get; set; }

        /// <summary>
        /// Checks to see if the CertificateAuthorityArn property is set.
        /// </summary>
        internal bool IsSetCertificateAuthorityArn() => this.CertificateAuthorityArn != null;
    }
}
