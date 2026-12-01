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
    /// Summary information about a publisher.
    /// </summary>
    public partial class PublisherSummary
    {
        /// <summary>
        /// Gets and sets the property AssociationCount. 
        /// <para>
        /// The number of registry records associated with the publisher, in any association status.
        /// Absent when the count isn't available.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? AssociationCount { get; set; }

        /// <summary>
        /// Checks to see if the AssociationCount property is set.
        /// </summary>
        internal bool IsSetAssociationCount() => this.AssociationCount.HasValue;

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
        /// Gets and sets the property PendingAssociationApprovalCount. 
        /// <para>
        /// The number of the publisher's associations that are <c>PENDING_APPROVAL</c>. Absent
        /// when the count isn't available.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? PendingAssociationApprovalCount { get; set; }

        /// <summary>
        /// Checks to see if the PendingAssociationApprovalCount property is set.
        /// </summary>
        internal bool IsSetPendingAssociationApprovalCount() => this.PendingAssociationApprovalCount.HasValue;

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
        /// The domain verification status of the publisher. Only an <c>ACTIVE</c> publisher accepts
        /// new registry record associations. The status is one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ACTION_REQUIRED</c> - The registry is waiting to find the Domain Name System (DNS)
        /// TXT record described by the publisher's <c>domainChallenge</c>, which <c>GetPublisher</c>
        /// returns.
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
