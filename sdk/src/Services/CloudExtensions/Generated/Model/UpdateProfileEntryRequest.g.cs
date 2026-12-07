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

namespace Amazon.CloudExtensions.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateProfileEntry operation. Updates a profile
    /// entry's configuration. Only provided fields are changed; omitted fields remain unchanged.
    /// </summary>
    public partial class UpdateProfileEntryRequest : AmazonCloudExtensionsRequest
    {
        /// <summary>
        /// Gets and sets the property Approve. The complete list of capability paths to approve,
        /// replacing the entry's current approvals. A capability left out of the list is no longer
        /// approved. Omit approve to keep the current approvals.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<string> Approve { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Approve property is set.
        /// </summary>
        internal bool IsSetApprove() => this.Approve != null && (this.Approve.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Description. A new description of the entry's purpose.
        /// An empty string removes the description.
        /// </summary>
        [AWSProperty(Max = 256)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property ExecutionRole. The IAM role an extension assumes when calling
        /// AWS services. The role must be assumable by the Cloud Extensions Runtime's principal.
        /// An empty string removes the entry's role, so the profile's default applies.
        /// </summary>
        [AWSProperty(Max = 1011)]
        public string ExecutionRole { get; set; }

        /// <summary>
        /// Checks to see if the ExecutionRole property is set.
        /// </summary>
        internal bool IsSetExecutionRole() => this.ExecutionRole != null;

        /// <summary>
        /// Gets and sets the property Identifier. The identifier of the profile entry
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string Identifier { get; set; }

        /// <summary>
        /// Checks to see if the Identifier property is set.
        /// </summary>
        internal bool IsSetIdentifier() => this.Identifier != null;

        /// <summary>
        /// Gets and sets the property Interfaces. Per-interface options, keyed by the id of an
        /// interface the extension declares.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public Dictionary<string, InterfaceOptions> Interfaces { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, InterfaceOptions>() : null;

        /// <summary>
        /// Checks to see if the Interfaces property is set.
        /// </summary>
        internal bool IsSetInterfaces() => this.Interfaces != null && (this.Interfaces.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Name. A new name for the entry, unique within the profile.
        /// </summary>
        [AWSProperty(Min = 2, Max = 32)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property ProfileIdentifier. The identifier of the owning profile.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string ProfileIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the ProfileIdentifier property is set.
        /// </summary>
        internal bool IsSetProfileIdentifier() => this.ProfileIdentifier != null;

        /// <summary>
        /// Gets and sets the property Settings. Changes to the entry's setting values, applied
        /// as a JSON merge patch (RFC 7396). An omitted setting is unchanged, null removes a
        /// setting so it takes its default if it has one, an object merges into a group's stored
        /// values, and any other value replaces the stored one. An array replaces the whole stored
        /// array, and a null inside an array is rejected. Keys are the extension's setting ids
        /// and the merged values are validated against the extension's settings definitions.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public Amazon.Runtime.Documents.Document Settings { get; set; }

        /// <summary>
        /// Checks to see if the Settings property is set.
        /// </summary>
        internal bool IsSetSettings() => !this.Settings.IsNull();

        /// <summary>
        /// Gets and sets the property VersionPolicy. Controls which extension version this entry
        /// tracks and how it adopts new releases.
        /// </summary>
        public VersionPolicy VersionPolicy { get; set; }

        /// <summary>
        /// Checks to see if the VersionPolicy property is set.
        /// </summary>
        internal bool IsSetVersionPolicy() => this.VersionPolicy != null;
    }
}
