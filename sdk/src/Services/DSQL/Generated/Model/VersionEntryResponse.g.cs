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
    /// A major version of a cluster, with the most recent action for that version and the
    /// status of the action.
    /// </summary>
    public partial class VersionEntryResponse
    {
        /// <summary>
        /// Gets and sets the property Action. 
        /// <para>
        /// The most recent action for the version. The following actions are available:
        /// </para>
        ///  <dl> <dt>DEFAULT</dt> <dd> 
        /// <para>
        /// The version accepts connections and is the default for new connections.
        /// </para>
        ///  </dd> <dt>ALLOW</dt> <dd> 
        /// <para>
        /// The version accepts connections that request it, but isn't the default.
        /// </para>
        ///  </dd> <dt>DRAIN</dt> <dd> 
        /// <para>
        /// The version stops accepting new connections and ends existing connections.
        /// </para>
        ///  </dd> <dt>CANCEL</dt> <dd> 
        /// <para>
        /// Aurora DSQL removes the version because the upgrade to it was canceled.
        /// </para>
        ///  </dd> <dt>DECOMMISSION</dt> <dd> 
        /// <para>
        /// Aurora DSQL retires the version permanently.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        [AWSProperty(Required = true)]
        public VersionAction Action { get; set; }

        /// <summary>
        /// Checks to see if the Action property is set.
        /// </summary>
        internal bool IsSetAction() => this.Action != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the action. The following statuses are available:
        /// </para>
        ///  <dl> <dt>IN_PROGRESS</dt> <dd> 
        /// <para>
        /// The action is in progress.
        /// </para>
        ///  </dd> <dt>PENDING_MULTI_REGION_SYNC</dt> <dd> 
        /// <para>
        /// In a multi-Region cluster, the action is waiting for the peer clusters.
        /// </para>
        ///  </dd> <dt>COMPLETE</dt> <dd> 
        /// <para>
        /// The action is complete.
        /// </para>
        ///  </dd> <dt>FAILED</dt> <dd> 
        /// <para>
        /// The action failed.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        [AWSProperty(Required = true)]
        public VersionStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// More information about the status, such as why the action failed.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 1024)]
        public string StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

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
