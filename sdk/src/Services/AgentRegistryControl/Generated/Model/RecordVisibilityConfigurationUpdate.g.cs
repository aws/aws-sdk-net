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
    /// A change to a registry's record visibility configuration. Specify exactly one of the
    /// following members:
    /// 
    ///  <ul> <li> 
    /// <para>
    ///  <c>put</c> – Adds a configuration or replaces the whole existing configuration.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>delete</c> – Removes the configuration.
    /// </para>
    ///  </li> </ul>
    /// </summary>
    public partial class RecordVisibilityConfigurationUpdate
    {
        /// <summary>
        /// Gets and sets the property Delete. 
        /// <para>
        /// Removes the record visibility configuration.
        /// </para>
        /// </summary>
        public RecordVisibilityConfigurationDelete Delete { get; set; }

        /// <summary>
        /// Checks to see if the Delete property is set.
        /// </summary>
        internal bool IsSetDelete() => this.Delete != null;

        /// <summary>
        /// Gets and sets the property Put. 
        /// <para>
        /// Adds a record visibility configuration or replaces the whole existing configuration.
        /// </para>
        /// </summary>
        public RecordVisibilityConfigurationPut Put { get; set; }

        /// <summary>
        /// Checks to see if the Put property is set.
        /// </summary>
        internal bool IsSetPut() => this.Put != null;
    }
}
