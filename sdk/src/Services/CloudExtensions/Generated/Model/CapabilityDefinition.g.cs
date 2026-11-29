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
    /// The definition for a requested capability. Exactly one member must be set, indicating
    /// the capability type.
    /// </summary>
    public partial class CapabilityDefinition
    {
        /// <summary>
        /// Gets and sets the property Aws. Permission to call AWS service APIs.
        /// </summary>
        public AwsServiceCapability Aws { get; set; }

        /// <summary>
        /// Checks to see if the Aws property is set.
        /// </summary>
        internal bool IsSetAws() => this.Aws != null;

        /// <summary>
        /// Gets and sets the property Exec. Permission to execute a host command.
        /// </summary>
        public ExecCapability Exec { get; set; }

        /// <summary>
        /// Checks to see if the Exec property is set.
        /// </summary>
        internal bool IsSetExec() => this.Exec != null;

        /// <summary>
        /// Gets and sets the property Filesystem. Access to the host filesystem.
        /// </summary>
        public FileSystemCapability Filesystem { get; set; }

        /// <summary>
        /// Checks to see if the Filesystem property is set.
        /// </summary>
        internal bool IsSetFilesystem() => this.Filesystem != null;
    }
}
