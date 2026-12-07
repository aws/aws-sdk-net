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
    /// Summary view of a single environment connection.
    /// </summary>
    public partial class EnvironmentConnectionSummary
    {
        /// <summary>
        /// Gets and sets the property ConnectionId. 
        /// <para>
        /// The ID of the connection. Pass it as <c>connectionId</c> to <c>ListConnectionItems</c>,
        /// <c>PutEvidence</c>, and <c>DeleteEnvironmentConnection</c>. An environment can have
        /// more than one connection to the same provider, and this ID identifies one of them.
        /// </para>
        ///  
        /// <para>
        /// An Amazon S3 connection doesn't have this value. To identify an Amazon S3 connection,
        /// use <c>s3.sourceUri</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 36, Max = 36)]
        public string ConnectionId { get; set; }

        /// <summary>
        /// Checks to see if the ConnectionId property is set.
        /// </summary>
        internal bool IsSetConnectionId() => this.ConnectionId != null;

        /// <summary>
        /// Gets and sets the property ConnectionType. 
        /// <para>
        /// The type of provider for the connection.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ConnectionType ConnectionType { get; set; }

        /// <summary>
        /// Checks to see if the ConnectionType property is set.
        /// </summary>
        internal bool IsSetConnectionType() => this.ConnectionType != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The timestamp when the connection was created.
        /// </para>
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Github. 
        /// <para>
        /// The configuration of a GitHub connection. The summary includes this field when <c>connectionType</c>
        /// is <c>github</c>.
        /// </para>
        /// </summary>
        public GitHubConnectionDetails Github { get; set; }

        /// <summary>
        /// Checks to see if the Github property is set.
        /// </summary>
        internal bool IsSetGithub() => this.Github != null;

        /// <summary>
        /// Gets and sets the property S3. 
        /// <para>
        /// The configuration of an Amazon S3 connection. Present when <c>connectionType</c> is
        /// <c>s3</c>.
        /// </para>
        /// </summary>
        public S3ConnectionDetails S3 { get; set; }

        /// <summary>
        /// Checks to see if the S3 property is set.
        /// </summary>
        internal bool IsSetS3() => this.S3 != null;

        /// <summary>
        /// Gets and sets the property Sharepoint. 
        /// <para>
        /// The configuration of a SharePoint connection. The summary includes this field when
        /// <c>connectionType</c> is <c>sharepoint</c>.
        /// </para>
        /// </summary>
        public SharePointConnectionDetails Sharepoint { get; set; }

        /// <summary>
        /// Checks to see if the Sharepoint property is set.
        /// </summary>
        internal bool IsSetSharepoint() => this.Sharepoint != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The current lifecycle state of the environment connection.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ConnectionStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
