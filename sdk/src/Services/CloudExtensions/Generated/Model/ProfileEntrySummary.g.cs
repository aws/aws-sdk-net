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
    /// A summary view of a profile entry.
    /// </summary>
    public partial class ProfileEntrySummary
    {
        /// <summary>
        /// Gets and sets the property Arn. The Amazon Resource Name (ARN) of the profile entry.
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 1011)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. When the profile entry was created.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property ExtensionDisplayName. The display name of the extension
        /// this entry references.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string ExtensionDisplayName { get; set; }

        /// <summary>
        /// Checks to see if the ExtensionDisplayName property is set.
        /// </summary>
        internal bool IsSetExtensionDisplayName() => this.ExtensionDisplayName != null;

        /// <summary>
        /// Gets and sets the property ExtensionId. The id of the extension this entry references,
        /// such as aws:secretsmanager.
        /// </summary>
        [AWSProperty(Required = true, Min = 6, Max = 49)]
        public string ExtensionId { get; set; }

        /// <summary>
        /// Checks to see if the ExtensionId property is set.
        /// </summary>
        internal bool IsSetExtensionId() => this.ExtensionId != null;

        /// <summary>
        /// Gets and sets the property Id. The service-generated id of the profile entry.
        /// </summary>
        [AWSProperty(Required = true)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property LatestVersion. The extension's latest released version,
        /// whether or not the entry's version policy selects it.
        /// </summary>
        public string LatestVersion { get; set; }

        /// <summary>
        /// Checks to see if the LatestVersion property is set.
        /// </summary>
        internal bool IsSetLatestVersion() => this.LatestVersion != null;

        /// <summary>
        /// Gets and sets the property Name. The name of the profile entry, unique within the
        /// profile. Defaults to the name in the extension's id.
        /// </summary>
        [AWSProperty(Required = true, Min = 2, Max = 32)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property ProfileId. The id of the profile this entry belongs to.
        /// </summary>
        [AWSProperty(Required = true)]
        public string ProfileId { get; set; }

        /// <summary>
        /// Checks to see if the ProfileId property is set.
        /// </summary>
        internal bool IsSetProfileId() => this.ProfileId != null;

        /// <summary>
        /// Gets and sets the property ProfileName. The name of the profile this entry belongs
        /// to.
        /// </summary>
        [AWSProperty(Required = true, Min = 2, Max = 32)]
        public string ProfileName { get; set; }

        /// <summary>
        /// Checks to see if the ProfileName property is set.
        /// </summary>
        internal bool IsSetProfileName() => this.ProfileName != null;

        /// <summary>
        /// Gets and sets the property ResolvedVersion. The extension version the entry's version
        /// policy selects, which the Cloud Extensions Runtime runs.
        /// </summary>
        public string ResolvedVersion { get; set; }

        /// <summary>
        /// Checks to see if the ResolvedVersion property is set.
        /// </summary>
        internal bool IsSetResolvedVersion() => this.ResolvedVersion != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. When the profile entry was last updated. Equal
        /// to createdAt until the first update.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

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
