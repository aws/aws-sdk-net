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

namespace Amazon.DSQL.Model
{
    /// <summary>
    /// A major version of a cluster and the action for that version, in an <i>UpdateCluster</i>
    /// request.
    /// </summary>
    public partial class VersionEntryRequest
    {
        /// <summary>
        /// Gets and sets the property Action. 
        /// <para>
        /// The action for the version. You can specify the following actions:
        /// </para>
        ///  <dl> <dt>DEFAULT</dt> <dd> 
        /// <para>
        /// The version accepts connections and is the default for new connections. Exactly one
        /// version in the list must have this action.
        /// </para>
        ///  </dd> <dt>ALLOW</dt> <dd> 
        /// <para>
        /// The version accepts connections that request it, but isn't the default.
        /// </para>
        ///  </dd> <dt>DRAIN</dt> <dd> 
        /// <para>
        /// The version stops accepting new connections and ends existing connections.
        /// </para>
        ///  </dd> <dt>DECOMMISSION</dt> <dd> 
        /// <para>
        /// Aurora DSQL retires the version permanently. You can't undo this action.
        /// </para>
        ///  </dd> </dl> 
        /// <para>
        /// You can't specify <c>CANCEL</c>, which appears only in responses. To cancel an upgrade,
        /// omit the new version from the list.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public VersionAction Action { get; set; }

        /// <summary>
        /// Checks to see if the Action property is set.
        /// </summary>
        internal bool IsSetAction() => this.Action != null;

        /// <summary>
        /// Gets and sets the property Version. 
        /// <para>
        /// The major version, such as <c>MVR.2026.1</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 10, Max = 11)]
        public string Version { get; set; }

        /// <summary>
        /// Checks to see if the Version property is set.
        /// </summary>
        internal bool IsSetVersion() => this.Version != null;
    }
}
