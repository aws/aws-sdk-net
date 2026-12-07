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
    /// A summary view of a released extension, returned in list operations.
    /// </summary>
    public partial class ExtensionSummary
    {
        /// <summary>
        /// Gets and sets the property Arn. The Amazon Resource Name (ARN) of the extension.
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 1011)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property DisplayName. The extension's display name.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string DisplayName { get; set; }

        /// <summary>
        /// Checks to see if the DisplayName property is set.
        /// </summary>
        internal bool IsSetDisplayName() => this.DisplayName != null;

        /// <summary>
        /// Gets and sets the property DocumentationLink. A link to external documentation for
        /// this extension.
        /// </summary>
        [AWSProperty(Min = 12, Max = 256)]
        public string DocumentationLink { get; set; }

        /// <summary>
        /// Checks to see if the DocumentationLink property is set.
        /// </summary>
        internal bool IsSetDocumentationLink() => this.DocumentationLink != null;

        /// <summary>
        /// Gets and sets the property Id. The extension's id, in the form namespace:name, such
        /// as aws:secretsmanager.
        /// </summary>
        [AWSProperty(Required = true, Min = 6, Max = 49)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property Overview. A short summary of what the extension does, suitable
        /// for a catalog listing.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Overview { get; set; }

        /// <summary>
        /// Checks to see if the Overview property is set.
        /// </summary>
        internal bool IsSetOverview() => this.Overview != null;

        /// <summary>
        /// Gets and sets the property ReleaseNotes. Author-provided notes describing what changed
        /// in this release.
        /// </summary>
        [AWSProperty(Min = 12, Max = 512)]
        public string ReleaseNotes { get; set; }

        /// <summary>
        /// Checks to see if the ReleaseNotes property is set.
        /// </summary>
        internal bool IsSetReleaseNotes() => this.ReleaseNotes != null;

        /// <summary>
        /// Gets and sets the property ReleasedAt. The timestamp when this version was released.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? ReleasedAt { get; set; }

        /// <summary>
        /// Checks to see if the ReleasedAt property is set.
        /// </summary>
        internal bool IsSetReleasedAt() => this.ReleasedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Version. The semantic version of this release.
        /// </summary>
        [AWSProperty(Required = true)]
        public string Version { get; set; }

        /// <summary>
        /// Checks to see if the Version property is set.
        /// </summary>
        internal bool IsSetVersion() => this.Version != null;
    }
}
