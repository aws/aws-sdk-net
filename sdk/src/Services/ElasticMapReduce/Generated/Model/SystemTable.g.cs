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

namespace Amazon.ElasticMapReduce.Model
{
    /// <summary>
    /// A system table and its status for a platform.
    /// </summary>
    public partial class SystemTable
    {
        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the system table for the platform.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SystemTableStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// Why the table is <c>FAILED</c>. Present only when <c>Status</c> is <c>FAILED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

        /// <summary>
        /// Gets and sets the property TableType. 
        /// <para>
        /// The type of the system table.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SystemTableType TableType { get; set; }

        /// <summary>
        /// Checks to see if the TableType property is set.
        /// </summary>
        internal bool IsSetTableType() => this.TableType != null;
    }
}
