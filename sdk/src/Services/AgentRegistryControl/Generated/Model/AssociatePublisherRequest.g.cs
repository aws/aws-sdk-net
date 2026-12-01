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
    /// Container for the parameters to the AssociatePublisher operation. Associates a registry
    /// record in Amazon Web Services Agent Registry with a publisher and assigns the record
    /// a public identifier under the publisher's verified domain. The registry record must
    /// be <c>APPROVED</c>, and the publisher must be <c>ACTIVE</c>. A registry record supports
    /// only one publisher association. The new association starts in <c>PENDING_APPROVAL</c>.
    /// A curator approves or rejects it by calling <c>UpdatePublisherAssociationApprovalStatus</c>.
    /// <para> The request fails with <c>ConflictException</c> in these cases: </para> <ul>
    /// <li> <para> The publisher isn't <c>ACTIVE</c>. Call <c>GetPublisher</c> to check its
    /// status. </para> </li> <li> <para> The registry record already has an association.
    /// To change it, call <c>DisassociatePublisher</c> first. </para> </li> <li> <para> Another
    /// registry record already uses the same public identifier. Specify a different <c>subdomain</c>
    /// or different <c>categories</c>. </para> </li> </ul> <para> To retry safely, repeat
    /// the request with the same <c>clientToken</c>. A retry returns the original association
    /// instead of failing. </para> <para> If the publisher has reached its association quota,
    /// the request fails with <c>ServiceQuotaExceededException</c>. You can remove an unused
    /// association or request a quota increase. </para> <para> If your account doesn't own
    /// the registry record, the request fails with <c>AccessDeniedException</c>. Call the
    /// operation from the account that owns the registry record. </para> <para> If a service
    /// that the request depends on is temporarily unavailable, the request fails with <c>DependencyException</c>.
    /// Retry the request. </para>
    /// </summary>
    public partial class AssociatePublisherRequest : AmazonAgentRegistryControlRequest
    {
        /// <summary>
        /// Gets and sets the property Categories. 
        /// <para>
        /// An optional ordered list of categories to include in the public identifier, after
        /// the domain. You can specify up to 8 categories. Each category can be up to 64 characters
        /// long and can contain lowercase letters, digits, periods (.), underscores (_), and
        /// hyphens (-).
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 8)]
        public List<string> Categories { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Categories property is set.
        /// </summary>
        internal bool IsSetCategories() => this.Categories != null && (this.Categories.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If you retry a request with the same client token,
        /// the service returns the original association instead of creating a new one.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 33, Max = 256)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property PublisherArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the publisher to associate the registry record with.
        /// The publisher must be <c>ACTIVE</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string PublisherArn { get; set; }

        /// <summary>
        /// Checks to see if the PublisherArn property is set.
        /// </summary>
        internal bool IsSetPublisherArn() => this.PublisherArn != null;

        /// <summary>
        /// Gets and sets the property RecordArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the registry record to associate with the publisher.
        /// The registry record must be <c>APPROVED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string RecordArn { get; set; }

        /// <summary>
        /// Checks to see if the RecordArn property is set.
        /// </summary>
        internal bool IsSetRecordArn() => this.RecordArn != null;

        /// <summary>
        /// Gets and sets the property Subdomain. 
        /// <para>
        /// An optional Domain Name System (DNS) label to place in front of the publisher's domain
        /// in the public identifier. For example, <c>agents</c> with the domain <c>example.com</c>
        /// produces the authority <c>agents.example.com</c>. If you omit it, the public identifier
        /// uses the publisher's domain. The label can contain letters, digits, and hyphens, can't
        /// start or end with a hyphen, and can be up to 63 characters long.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string Subdomain { get; set; }

        /// <summary>
        /// Checks to see if the Subdomain property is set.
        /// </summary>
        internal bool IsSetSubdomain() => this.Subdomain != null;
    }
}
