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

namespace Amazon.WorkSpaces.Model
{
    /// <summary>
    /// Container for the parameters to the CreateWorkspaceEnforcedPolicy operation. Creates
    /// a WorkSpace-enforced policy, which the WorkSpace applies. The name must be unique
    /// among the WorkSpace-enforced policies in your account. If it isn't, the operation
    /// returns <c>ConflictException</c>, and its <c>ResourceId</c> identifies the existing
    /// policy. If your account would exceed its maximum number of WorkSpace-enforced policies,
    /// the operation returns <c>ServiceQuotaExceededException</c>.
    /// </summary>
    public partial class CreateWorkspaceEnforcedPolicyRequest : AmazonWorkSpacesRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If this token matches a previous request with the
        /// same parameters, the service returns the result of that request and doesn't create
        /// another WorkSpace-enforced policy.
        /// </para>
        ///  
        /// <para>
        /// If you reuse the token with different parameters, the operation returns <c>ValidationException</c>.
        /// If you deleted the policy created with this token, the operation returns <c>ConflictException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the WorkSpace-enforced policy.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property PolicyBody. 
        /// <para>
        /// Specifies the policy document, in JSON format, that defines the enforced policy. It
        /// can be up to 65,536 characters long and can't contain control characters other than
        /// tab, line feed, and carriage return.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 65536)]
        public string PolicyBody { get; set; }

        /// <summary>
        /// Checks to see if the PolicyBody property is set.
        /// </summary>
        internal bool IsSetPolicyBody() => this.PolicyBody != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags to add to the WorkSpace-enforced policy. Each tag key can appear only once.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
