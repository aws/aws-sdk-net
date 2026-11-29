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
    /// A certificate authority's certificate revocation list (CRL), as in the CrlConfiguration
    /// type of AWS Private Certificate Authority (AWS Private CA). For details, see CrlConfiguration
    /// in the AWS Private CA API Reference. AWS Private CA writes CRLs to the Amazon S3 bucket
    /// named by S3BucketName in its own CrlConfiguration, which you set with AWS Private
    /// CA in the member account.
    /// </summary>
    public partial class PrivateCaCrlConfiguration
    {
        /// <summary>
        /// Gets and sets the property CrlDistributionPointExtensionConfiguration. Whether certificates
        /// the certificate authority issues name the CRL distribution point.
        /// </summary>
        public PrivateCaCrlDistributionPointExtensionConfiguration CrlDistributionPointExtensionConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the CrlDistributionPointExtensionConfiguration property is set.
        /// </summary>
        internal bool IsSetCrlDistributionPointExtensionConfiguration() => this.CrlDistributionPointExtensionConfiguration != null;

        /// <summary>
        /// Gets and sets the property CrlType. Whether the certificate authority publishes one
        /// complete CRL or partitioned CRLs.
        /// </summary>
        public PrivateCaCrlType CrlType { get; set; }

        /// <summary>
        /// Checks to see if the CrlType property is set.
        /// </summary>
        internal bool IsSetCrlType() => this.CrlType != null;

        /// <summary>
        /// Gets and sets the property CustomCname. A DNS name that certificates name as the CRL
        /// distribution point in place of the Amazon S3 bucket's name.
        /// </summary>
        [AWSProperty(Min = 0, Max = 253)]
        public string CustomCname { get; set; }

        /// <summary>
        /// Checks to see if the CustomCname property is set.
        /// </summary>
        internal bool IsSetCustomCname() => this.CustomCname != null;

        /// <summary>
        /// Gets and sets the property CustomPath. The path of the CRL in the Amazon S3 bucket.
        /// </summary>
        [AWSProperty(Min = 0, Max = 253)]
        public string CustomPath { get; set; }

        /// <summary>
        /// Checks to see if the CustomPath property is set.
        /// </summary>
        internal bool IsSetCustomPath() => this.CustomPath != null;

        /// <summary>
        /// Gets and sets the property Enabled. Whether the certificate authority publishes a
        /// CRL.
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Checks to see if the Enabled property is set.
        /// </summary>
        internal bool IsSetEnabled() => this.Enabled.HasValue;

        /// <summary>
        /// Gets and sets the property ExpirationInDays. How many days a published CRL is valid,
        /// 1 to 5,000.
        /// </summary>
        [AWSProperty(Min = 1, Max = 5000)]
        public int? ExpirationInDays { get; set; }

        /// <summary>
        /// Checks to see if the ExpirationInDays property is set.
        /// </summary>
        internal bool IsSetExpirationInDays() => this.ExpirationInDays.HasValue;

        /// <summary>
        /// Gets and sets the property S3ObjectAcl. Who can read the CRL object in the Amazon
        /// S3 bucket.
        /// </summary>
        public PrivateCaS3ObjectAcl S3ObjectAcl { get; set; }

        /// <summary>
        /// Checks to see if the S3ObjectAcl property is set.
        /// </summary>
        internal bool IsSetS3ObjectAcl() => this.S3ObjectAcl != null;
    }
}
