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
    /// This is the response object from the GetAgentDownload operation.
    /// </summary>
    public partial class GetAgentDownloadResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AgentCertificateBundleDownloadUrl. Presigned URL for this
        /// appliance's agent certificate bundle, passed to the agent installer. Valid for 15
        /// minutes.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string AgentCertificateBundleDownloadUrl { get; set; }

        /// <summary>
        /// Checks to see if the AgentCertificateBundleDownloadUrl property is set.
        /// </summary>
        internal bool IsSetAgentCertificateBundleDownloadUrl() => this.AgentCertificateBundleDownloadUrl != null;

        /// <summary>
        /// Gets and sets the property AgentDownloadUrl. The URL to download the agent installer.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true)]
        public string AgentDownloadUrl { get; set; }

        /// <summary>
        /// Checks to see if the AgentDownloadUrl property is set.
        /// </summary>
        internal bool IsSetAgentDownloadUrl() => this.AgentDownloadUrl != null;

        /// <summary>
        /// Gets and sets the property AgentVersion. The version of the agent available for download.
        /// </summary>
        [AWSProperty(Required = true)]
        public string AgentVersion { get; set; }

        /// <summary>
        /// Checks to see if the AgentVersion property is set.
        /// </summary>
        internal bool IsSetAgentVersion() => this.AgentVersion != null;

        /// <summary>
        /// Gets and sets the property SigningCertificateDownloadUrl. Public URL of the certificate
        /// that signed the installer.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string SigningCertificateDownloadUrl { get; set; }

        /// <summary>
        /// Checks to see if the SigningCertificateDownloadUrl property is set.
        /// </summary>
        internal bool IsSetSigningCertificateDownloadUrl() => this.SigningCertificateDownloadUrl != null;
    }
}
