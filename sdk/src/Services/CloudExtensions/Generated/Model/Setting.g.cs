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
    /// Defines a configurable setting that an extension exposes to deployers. Settings are
    /// part of an extension's declared configuration schema.
    /// </summary>
    public partial class Setting
    {
        /// <summary>
        /// Gets and sets the property ActiveWhen. A conditional expression referencing another
        /// setting's id. When specified, this setting is only active (visible and applicable)
        /// when the referenced condition is met.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string ActiveWhen { get; set; }

        /// <summary>
        /// Checks to see if the ActiveWhen property is set.
        /// </summary>
        internal bool IsSetActiveWhen() => this.ActiveWhen != null;

        /// <summary>
        /// Gets and sets the property Definition. The type and constraints for this setting's
        /// value.
        /// </summary>
        [AWSProperty(Required = true)]
        public SettingDefinition Definition { get; set; }

        /// <summary>
        /// Checks to see if the Definition property is set.
        /// </summary>
        internal bool IsSetDefinition() => this.Definition != null;

        /// <summary>
        /// Gets and sets the property Description. A description of what this setting controls
        /// and how it affects the extension's behavior.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property DisplayName. A short, human-readable label for this setting,
        /// suitable for display in a UI.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string DisplayName { get; set; }

        /// <summary>
        /// Checks to see if the DisplayName property is set.
        /// </summary>
        internal bool IsSetDisplayName() => this.DisplayName != null;

        /// <summary>
        /// Gets and sets the property Id. A unique identifier for this setting within the extension's
        /// configuration.
        /// </summary>
        [AWSProperty(Required = true)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property Required. Whether the deployer must provide a value for
        /// this setting. Defaults to false.
        /// </summary>
        public bool? Required { get; set; }

        /// <summary>
        /// Checks to see if the Required property is set.
        /// </summary>
        internal bool IsSetRequired() => this.Required.HasValue;
    }
}
