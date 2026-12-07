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
    /// Container for the parameters to the CreateCurationPolicyVersion operation. Publishes
    /// a curation policy's working copy as a new, immutable version. The agent contexts associated
    /// with the policy start enforcing the new version. Returns the updated policy.
    /// </summary>
    public partial class CreateCurationPolicyVersionRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A token that makes a retry safe. A retry with the same token and the same parameters
        /// returns the current policy instead of creating another version. A token used with
        /// different parameters is a ValidationException, checked first, and a retry with the
        /// same parameters after the policy was deleted is a ConflictException. Required at run
        /// time. The AWS SDKs generate one.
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
        /// The ID of the curation policy to publish a new version of.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string CurationPolicyId { get; set; }

        /// <summary>
        /// Checks to see if the CurationPolicyId property is set.
        /// </summary>
        internal bool IsSetCurationPolicyId() => this.CurationPolicyId != null;

        /// <summary>
        /// Gets and sets the property RevisionId. 
        /// <para>
        /// The <c>revisionId</c> of the working copy to publish, as last read. A working copy
        /// whose revision has since advanced is a ConflictException.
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
