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
    /// Default runtime settings for the profile entries in this profile.
    /// </summary>
    public partial class ExtensionDefaults
    {
        /// <summary>
        /// Gets and sets the property ExecutionRole. The IAM role an extension should assume
        /// when calling AWS services. This role must be assumable by the Cloud Extensions Runtime's
        /// principal. On update, an empty string removes the default role.
        /// </summary>
        [AWSProperty(Max = 1011)]
        public string ExecutionRole { get; set; }

        /// <summary>
        /// Checks to see if the ExecutionRole property is set.
        /// </summary>
        internal bool IsSetExecutionRole() => this.ExecutionRole != null;

        /// <summary>
        /// Gets and sets the property InterfaceDefaults. Default options for the interfaces of
        /// the extensions in this profile, by interface type.
        /// </summary>
        public InterfaceDefaults InterfaceDefaults { get; set; }

        /// <summary>
        /// Checks to see if the InterfaceDefaults property is set.
        /// </summary>
        internal bool IsSetInterfaceDefaults() => this.InterfaceDefaults != null;
    }
}
