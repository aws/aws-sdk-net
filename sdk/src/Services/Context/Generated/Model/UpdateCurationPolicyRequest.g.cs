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
    /// Container for the parameters to the UpdateCurationPolicy operation. Updates a curation
    /// policy's working copy.
    /// </summary>
    public partial class UpdateCurationPolicyRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AutoRejectAfterSeconds. 
        /// <para>
        /// The new auto-reject window, in seconds, from 86,400 (1 day) to 15,552,000 (180 days).
        /// If you omit it, the window is unchanged. You can't clear it with this operation.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 15552000)]
        public long? AutoRejectAfterSeconds { get; set; }

        /// <summary>
        /// Checks to see if the AutoRejectAfterSeconds property is set.
        /// </summary>
        internal bool IsSetAutoRejectAfterSeconds() => this.AutoRejectAfterSeconds.HasValue;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// Makes a retry safe: the same token with the same parameters returns the current policy
        /// instead of a ConflictException. A token used with different parameters is a ValidationException
        /// whose message names <c>clientToken</c>, checked first. A retry with the same parameters
        /// after the policy was deleted is a ConflictException.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property CurationPolicyId. 
        /// <para>
        /// The ID of the curation policy to update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string CurationPolicyId { get; set; }

        /// <summary>
        /// Checks to see if the CurationPolicyId property is set.
        /// </summary>
        internal bool IsSetCurationPolicyId() => this.CurationPolicyId != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The new description. If you omit it, the description is unchanged.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The new name. If you omit it, the name is unchanged. This operation updates only the
        /// members that you include. You can't use it to clear an optional member.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 3, Max = 63)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property PolicyDocument. 
        /// <para>
        /// The new Cedar policy document. If you omit it, the document is unchanged.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 5120)]
        public string PolicyDocument { get; set; }

        /// <summary>
        /// Checks to see if the PolicyDocument property is set.
        /// </summary>
        internal bool IsSetPolicyDocument() => this.PolicyDocument != null;

        /// <summary>
        /// Gets and sets the property RevisionId. 
        /// <para>
        /// The <c>revisionId</c> of the working copy that you edited, as you last read it. If
        /// a concurrent edit advanced the revision, the request fails with <c>ConflictException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string RevisionId { get; set; }

        /// <summary>
        /// Checks to see if the RevisionId property is set.
        /// </summary>
        internal bool IsSetRevisionId() => this.RevisionId != null;
    }
}
