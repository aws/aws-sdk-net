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
    /// The certificate options a member operation can set: the Export and ValidationMethod
    /// options of the ACM CertificateOptions type. The ACM certificate transparency logging
    /// preference is not included. For details, see CertificateOptions in the AWS Certificate
    /// Manager API Reference.
    /// </summary>
    public partial class AcmCertificateOptions
    {
        /// <summary>
        /// Gets and sets the property Export. Whether the certificate can be exported. ACM decides
        /// whether this value can change. For details, see CertificateOptions in the AWS Certificate
        /// Manager API Reference.
        /// </summary>
        public AcmCertificateExport Export { get; set; }

        /// <summary>
        /// Checks to see if the Export property is set.
        /// </summary>
        internal bool IsSetExport() => this.Export != null;

        /// <summary>
        /// Gets and sets the property ValidationMethod. How ACM validates that the certificate's
        /// owner controls its domains.
        /// </summary>
        public AcmValidationMethod ValidationMethod { get; set; }

        /// <summary>
        /// Checks to see if the ValidationMethod property is set.
        /// </summary>
        internal bool IsSetValidationMethod() => this.ValidationMethod != null;
    }
}
