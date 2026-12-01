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
    /// Container for the parameters to the CreateCurationPolicy operation. Creates a curation
    /// policy, which decides which changes to an agent context are held for review as curation
    /// proposals instead of applied automatically. The policy starts as an unpublished draft.
    /// The agent contexts associated with it enforce it once CreateCurationPolicyVersion
    /// publishes it.
    /// </summary>
    public partial class CreateCurationPolicyRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AutoRejectAfterSeconds. 
        /// <para>
        /// The number of seconds that a curation proposal held for review under this policy can
        /// wait for a decision before it is rejected automatically. Valid range: 86,400 (1 day)
        /// to 15,552,000 (180 days). If you omit it, proposals held under this policy are never
        /// rejected automatically.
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
        /// A unique, case-sensitive identifier that you provide to make the request idempotent.
        /// A retry with the same token and the same parameters returns the curation policy that
        /// the first request created. If you don't specify one, the AWS SDKs generate one.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the curation policy. Up to 1,024 characters, with no control characters.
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
        /// The name of the curation policy. 3 to 63 characters: it must start with a letter and
        /// can contain only ASCII letters, digits, and hyphens.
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
        /// The policy's rules, as a Cedar policy document.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 5120)]
        public string PolicyDocument { get; set; }

        /// <summary>
        /// Checks to see if the PolicyDocument property is set.
        /// </summary>
        internal bool IsSetPolicyDocument() => this.PolicyDocument != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// Tags to add to the curation policy when you create it: up to 200 in the request, of
        /// which at most 50 can be user tags. Keys can't start with <c>aws:</c>. To add tags,
        /// you also need <c>context:TagResource</c> permission on the new curation policy. If
        /// you specify more than 50 user tags, the request fails with <c>ServiceQuotaExceededException</c>,
        /// as on TagResource. If an AWS Organizations tag policy refuses a tag, the request fails
        /// with <c>ValidationException</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 200)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
