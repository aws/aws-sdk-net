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
    /// Container for the parameters to the UpdateMemberCertificateOptions operation. Updates
    /// the options of an AWS Certificate Manager (ACM) certificate in a member account of
    /// the caller's organization. ACM applies the rules of its UpdateCertificateOptions operation,
    /// including which options can change after a certificate is created. For details, see
    /// UpdateCertificateOptions in the AWS Certificate Manager API Reference. An option you
    /// omit is not sent to ACM, so it is unchanged. A request that sets neither Export nor
    /// ValidationMethod returns ValidationException. The caller must be the organization's
    /// management account or its delegated administrator, Certificate actions for organizations
    /// must be on, and the call must be made in the organization's home Region. For every
    /// check and error, see RenewMemberCertificate.
    /// </summary>
    public partial class UpdateMemberCertificateOptionsRequest : AmazonCertificateManagerRequest
    {
        /// <summary>
        /// Gets and sets the property CertificateArn. The ARN of the certificate to update.
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string CertificateArn { get; set; }

        /// <summary>
        /// Checks to see if the CertificateArn property is set.
        /// </summary>
        internal bool IsSetCertificateArn() => this.CertificateArn != null;

        /// <summary>
        /// Gets and sets the property Options. The options to set. Set at least one. An option
        /// you omit is not sent to ACM, so it is unchanged.
        /// </summary>
        [AWSProperty(Required = true)]
        public AcmCertificateOptions Options { get; set; }

        /// <summary>
        /// Checks to see if the Options property is set.
        /// </summary>
        internal bool IsSetOptions() => this.Options != null;
    }
}
