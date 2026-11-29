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
    /// An ACM certificate ARN, and which of its certificates to match. An ACM certificate
    /// holds one certificate at a time, and a renewal or reimport replaces it. - CURRENT
    /// matches the certificate it holds now. This is the one ListInventoryRelatedResources
    /// reports with AssociationStatus CURRENT. - ANY matches every certificate it has held,
    /// including the current one. Both reflect the inventory as of its last update of each
    /// certificate. An ARN the inventory has not collected matches nothing.
    /// </summary>
    public partial class AcmCertificateArnPredicate
    {
        /// <summary>
        /// Gets and sets the property Match. Which of the ACM certificate's certificates to match.
        /// </summary>
        [AWSProperty(Required = true)]
        public AcmCertificateArnMatch Match { get; set; }

        /// <summary>
        /// Checks to see if the Match property is set.
        /// </summary>
        internal bool IsSetMatch() => this.Match != null;

        /// <summary>
        /// Gets and sets the property Value. The ARN of the ACM certificate.
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value != null;
    }
}
