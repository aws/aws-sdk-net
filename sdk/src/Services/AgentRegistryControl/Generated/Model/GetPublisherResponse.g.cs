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
    /// This is the response object from the GetPublisher operation.
    /// </summary>
    public partial class GetPublisherResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time that the publisher was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property DomainChallenge. 
        /// <para>
        /// The DNS TXT record to create to verify that you control the publisher's domain.
        /// </para>
        /// </summary>
        public DomainChallenge DomainChallenge { get; set; }

        /// <summary>
        /// Checks to see if the DomainChallenge property is set.
        /// </summary>
        internal bool IsSetDomainChallenge() => this.DomainChallenge != null;

        /// <summary>
        /// Gets and sets the property IdentifierType. 
        /// <para>
        /// The type of the publisher's identifier. <c>DOMAIN</c> is the only supported value.
        /// </para>
        /// </summary>
        public IdentifierType IdentifierType { get; set; }

        /// <summary>
        /// Checks to see if the IdentifierType property is set.
        /// </summary>
        internal bool IsSetIdentifierType() => this.IdentifierType != null;

        /// <summary>
        /// Gets and sets the property PublisherArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the publisher.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string PublisherArn { get; set; }

        /// <summary>
        /// Checks to see if the PublisherArn property is set.
        /// </summary>
        internal bool IsSetPublisherArn() => this.PublisherArn != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The domain verification status of the publisher:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ACTION_REQUIRED</c> - The registry is waiting to find the DNS TXT record described
        /// by <c>domainChallenge</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ACTIVE</c> - The domain is verified. You can associate registry records with the
        /// publisher.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SUSPENDED</c> - The domain was verified, but a later check found the TXT record
        /// missing or changed. The publisher returns to <c>ACTIVE</c> when the record is found
        /// again, and becomes <c>FAILED</c> if the record stays missing. If you can't restore
        /// the record, call <c>ValidatePublisher</c> to restart verification with a new challenge.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> - Verification didn't succeed, for example because the TXT record wasn't
        /// found in time or another account verified the domain first. Call <c>ValidatePublisher</c>
        /// to try again.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DELETING</c> - A delete is in progress. You can't associate registry records with
        /// the publisher.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public VerificationStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// The reason for the publisher's current status, such as why verification failed. Present
        /// only when a reason is available.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 255)]
        public string StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags attached to the publisher.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time that the publisher was last updated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Value. 
        /// <para>
        /// The domain that the publisher represents.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public Identifier Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value != null;
    }
}
