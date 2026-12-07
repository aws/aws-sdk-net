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
    /// A registry's record visibility configuration: the configuration in force and any change
    /// that hasn't taken effect yet.
    /// </summary>
    public partial class RecordVisibilityConfigurationState
    {
        /// <summary>
        /// Gets and sets the property Current. 
        /// <para>
        /// The configuration in force. Absent when the registry has no configuration.
        /// </para>
        /// </summary>
        public CurrentRecordVisibilityConfiguration Current { get; set; }

        /// <summary>
        /// Checks to see if the Current property is set.
        /// </summary>
        internal bool IsSetCurrent() => this.Current != null;

        /// <summary>
        /// Gets and sets the property Pending. 
        /// <para>
        /// The change that hasn't taken effect yet. While the registry is <c>UPDATE_FAILED</c>
        /// with this change pending, an <c>UpdateRegistry</c> request without <c>recordVisibilityConfiguration</c>
        /// fails with a <c>ConflictException</c>.
        /// </para>
        /// </summary>
        public PendingRecordVisibilityConfiguration Pending { get; set; }

        /// <summary>
        /// Checks to see if the Pending property is set.
        /// </summary>
        internal bool IsSetPending() => this.Pending != null;
    }
}
