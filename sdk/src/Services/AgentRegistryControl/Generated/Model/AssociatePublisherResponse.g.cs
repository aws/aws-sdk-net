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

namespace Amazon.AgentRegistryControl.Model
{
    /// <summary>
    /// This is the response object from the AssociatePublisher operation.
    /// </summary>
    public partial class AssociatePublisherResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property PublicIdentifier. 
        /// <para>
        /// The public identifier assigned to the registry record. It has the form <c>urn:air:authority:[category/...]name[:kind]</c>:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>authority</c> - The publisher's domain, prefixed by the subdomain if you specified
        /// one, in lowercase.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>category</c> - The categories that you specified, in order, each followed by <c>/</c>.
        /// Absent if you specified none.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>name</c> - The registry record's name.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>kind</c> - A suffix derived from the record type: <c>mcp</c> for <c>MCP</c>, <c>agent</c>
        /// for <c>AGENT</c> and <c>CUSTOM</c>, <c>skill</c> for <c>SKILL</c>, and <c>webbot</c>
        /// for <c>WEB_BOT</c>. Gateway records have no suffix.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// For example, <c>urn:air:example.com:finance-agent</c>, <c>urn:air:agents.example.com:financial/money/finance-agent</c>,
        /// and <c>urn:air:example.com:weather:mcp</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string PublicIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the PublicIdentifier property is set.
        /// </summary>
        internal bool IsSetPublicIdentifier() => this.PublicIdentifier != null;

        /// <summary>
        /// Gets and sets the property Publisher. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the publisher that the registry record is associated
        /// with.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string Publisher { get; set; }

        /// <summary>
        /// Checks to see if the Publisher property is set.
        /// </summary>
        internal bool IsSetPublisher() => this.Publisher != null;

        /// <summary>
        /// Gets and sets the property RecordArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the associated registry record.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string RecordArn { get; set; }

        /// <summary>
        /// Checks to see if the RecordArn property is set.
        /// </summary>
        internal bool IsSetRecordArn() => this.RecordArn != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the association. A newly created association is <c>PENDING_APPROVAL</c>.
        /// A retry with the original <c>clientToken</c> returns the association's current status,
        /// which is one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>PENDING_APPROVAL</c> - The association is waiting for a curator to approve or
        /// reject it.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>APPROVED</c> - A curator approved the association.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>REJECTED</c> - A curator rejected the association.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SUSPENDED</c> - The association was approved but is suspended, for example because
        /// the publisher's domain could no longer be verified. <c>statusReason</c>, when present,
        /// describes why.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public AssociationStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// The reason for the association's current status. Present only when a reason is available.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 255)]
        public string StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;
    }
}
