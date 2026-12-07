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
    /// Container for the parameters to the UpdateProfile operation. Updates a profile's mutable
    /// properties. Only provided fields are changed; omitted fields remain unchanged.
    /// </summary>
    public partial class UpdateProfileRequest : AmazonCloudExtensionsRequest
    {
        /// <summary>
        /// Gets and sets the property Description. A human-readable description of the profile's
        /// purpose or target environment. An empty string removes the description.
        /// </summary>
        [AWSProperty(Max = 256)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property ExtensionDefaults. Default values used by the extensions
        /// in this profile. These can be overridden at the profile entry level.
        /// </summary>
        public ExtensionDefaults ExtensionDefaults { get; set; }

        /// <summary>
        /// Checks to see if the ExtensionDefaults property is set.
        /// </summary>
        internal bool IsSetExtensionDefaults() => this.ExtensionDefaults != null;

        /// <summary>
        /// Gets and sets the property Identifier. The identifier (id or name) of the profile
        /// to update.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string Identifier { get; set; }

        /// <summary>
        /// Checks to see if the Identifier property is set.
        /// </summary>
        internal bool IsSetIdentifier() => this.Identifier != null;

        /// <summary>
        /// Gets and sets the property Name. The new name of the profile. Must be unique within
        /// the account.
        /// </summary>
        [AWSProperty(Min = 2, Max = 32)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;
    }
}
