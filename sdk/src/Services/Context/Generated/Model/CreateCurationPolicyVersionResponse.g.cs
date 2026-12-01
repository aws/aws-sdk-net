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

namespace Amazon.Context.Model
{
    /// <summary>
    /// This is the response object from the CreateCurationPolicyVersion operation.
    /// </summary>
    public partial class CreateCurationPolicyVersionResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The ARN of the curation policy.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property AutoRejectAfterSeconds. 
        /// <para>
        /// The number of seconds that a proposal held for review under this policy can wait for
        /// a decision before AWS Context rejects it with <c>statusReasonCode</c> <c>REQUEST_EXPIRED</c>.
        /// From 86,400 seconds (1 day) to 15,552,000 seconds (180 days). Absent if proposals
        /// held under this policy are never rejected automatically.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 15552000)]
        public long? AutoRejectAfterSeconds { get; set; }

        /// <summary>
        /// Checks to see if the AutoRejectAfterSeconds property is set.
        /// </summary>
        internal bool IsSetAutoRejectAfterSeconds() => this.AutoRejectAfterSeconds.HasValue;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time when the curation policy was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description of the curation policy.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The ID of the curation policy. Requests take it as <c>curationPolicyId</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property LastPublishedVersion. 
        /// <para>
        /// Newest published version. Absent until the policy's first version is created (a DRAFT
        /// that has never been published has no version).
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 6)]
        public string LastPublishedVersion { get; set; }

        /// <summary>
        /// Checks to see if the LastPublishedVersion property is set.
        /// </summary>
        internal bool IsSetLastPublishedVersion() => this.LastPublishedVersion != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the curation policy.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 63)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property PolicyDocument. 
        /// <para>
        /// The policy's rules, as a Cedar policy document: the rule the engine evaluates. Always
        /// present on the resource.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 5120)]
        public string PolicyDocument { get; set; }

        /// <summary>
        /// Checks to see if the PolicyDocument property is set.
        /// </summary>
        internal bool IsSetPolicyDocument() => this.PolicyDocument != null;

        /// <summary>
        /// Gets and sets the property RevisionId. 
        /// <para>
        /// An opaque revision token for the working copy. Pass it as <c>revisionId</c> on <c>UpdateCurationPolicy</c>.
        /// The update applies only if the token still matches the current working copy.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string RevisionId { get; set; }

        /// <summary>
        /// Checks to see if the RevisionId property is set.
        /// </summary>
        internal bool IsSetRevisionId() => this.RevisionId != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The policy's status.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>DRAFT</c> - The policy has never been published, so no agent context enforces
        /// it.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ACTIVE</c> - The policy has a published version, which the agent contexts associated
        /// with it enforce.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DELETED</c> - The policy is deleted. Nothing enforces it, and only GetCurationPolicy
        /// still returns it.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public CurationPolicyStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// When the resource last changed. Equal to <c>createdAt</c> until the first update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
