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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// Specifies the evidence source of a connection. Set exactly one member.
    /// </summary>
    public partial class ConnectionProviderConfig
    {
        /// <summary>
        /// Gets and sets the property Github. 
        /// <para>
        /// A GitHub organization or user account.
        /// </para>
        /// </summary>
        public GitHubConnectionConfig Github { get; set; }

        /// <summary>
        /// Checks to see if the Github property is set.
        /// </summary>
        internal bool IsSetGithub() => this.Github != null;

        /// <summary>
        /// Gets and sets the property S3. 
        /// <para>
        /// An Amazon S3 bucket, or a prefix within a bucket.
        /// </para>
        /// </summary>
        public S3ConnectionConfig S3 { get; set; }

        /// <summary>
        /// Checks to see if the S3 property is set.
        /// </summary>
        internal bool IsSetS3() => this.S3 != null;

        /// <summary>
        /// Gets and sets the property Sharepoint. 
        /// <para>
        /// A SharePoint Online tenant and the sites to read.
        /// </para>
        /// </summary>
        public SharePointConnectionConfig Sharepoint { get; set; }

        /// <summary>
        /// Checks to see if the Sharepoint property is set.
        /// </summary>
        internal bool IsSetSharepoint() => this.Sharepoint != null;
    }
}
