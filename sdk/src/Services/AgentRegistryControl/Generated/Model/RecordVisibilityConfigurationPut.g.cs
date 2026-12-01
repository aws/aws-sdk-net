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

namespace Amazon.AgentRegistryControl.Model
{
    /// <summary>
    /// Adds a record visibility configuration or replaces the whole existing configuration.
    /// </summary>
    public partial class RecordVisibilityConfigurationPut
    {
        /// <summary>
        /// Gets and sets the property Document. 
        /// <para>
        /// The configuration document, as a stringified JSON object.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 20480)]
        public string Document { get; set; }

        /// <summary>
        /// Checks to see if the Document property is set.
        /// </summary>
        internal bool IsSetDocument() => this.Document != null;

        /// <summary>
        /// Gets and sets the property Revision. 
        /// <para>
        /// The <c>recordVisibilityConfigurationState.current.revision</c> value from your last
        /// read of the registry, or <c>NO_CONFIG</c> to put the configuration only if the registry
        /// has none. If the precondition isn't met, the request fails with a <c>ConflictException</c>.
        /// Omit the revision to put the configuration unconditionally.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string Revision { get; set; }

        /// <summary>
        /// Checks to see if the Revision property is set.
        /// </summary>
        internal bool IsSetRevision() => this.Revision != null;
    }
}
