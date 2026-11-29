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

namespace Amazon.BackupExternal.Model
{
    /// <summary>
    /// This is the response object from the CreateAppliance operation.
    /// </summary>
    public partial class CreateApplianceResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property ActivationToken. The token used to activate the appliance.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public string ActivationToken { get; set; }

        /// <summary>
        /// Checks to see if the ActivationToken property is set.
        /// </summary>
        internal bool IsSetActivationToken() => this.ActivationToken != null;

        /// <summary>
        /// Gets and sets the property ActivationTokenExpiresAt. The date and time that the activation
        /// token expires.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? ActivationTokenExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ActivationTokenExpiresAt property is set.
        /// </summary>
        internal bool IsSetActivationTokenExpiresAt() => this.ActivationTokenExpiresAt.HasValue;

        /// <summary>
        /// Gets and sets the property ApplianceArn. The Amazon Resource Name (ARN) of the appliance.
        /// </summary>
        [AWSProperty(Required = true, Max = 256)]
        public string ApplianceArn { get; set; }

        /// <summary>
        /// Checks to see if the ApplianceArn property is set.
        /// </summary>
        internal bool IsSetApplianceArn() => this.ApplianceArn != null;

        /// <summary>
        /// Gets and sets the property AwsOvaImageRootCertificateDownloadUrl. The URL to download
        /// the root certificate for the appliance's Open Virtual Appliance (OVA) image.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string AwsOvaImageRootCertificateDownloadUrl { get; set; }

        /// <summary>
        /// Checks to see if the AwsOvaImageRootCertificateDownloadUrl property is set.
        /// </summary>
        internal bool IsSetAwsOvaImageRootCertificateDownloadUrl() => this.AwsOvaImageRootCertificateDownloadUrl != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. The date and time that the appliance was created.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Image. The appliance image to deploy: the Amazon Machine
        /// Image (AMI) ID for an `EC2` appliance, or the URL to download the Open Virtual Appliance
        /// (OVA) image for a `VMWARE` appliance.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string Image { get; set; }

        /// <summary>
        /// Checks to see if the Image property is set.
        /// </summary>
        internal bool IsSetImage() => this.Image != null;
    }
}
