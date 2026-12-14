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
    /// Contains the reason that a cluster is in its current status. <i>GetCluster</i> returns
    /// it when the status is <c>FAILED</c>, for example when a cluster that you create from
    /// a source can't be restored.
    /// </summary>
    public partial class ClusterStatusReason
    {
        /// <summary>
        /// Gets and sets the property Error. 
        /// <para>
        /// The reason code. For what each code means, see <a href="https://docs.aws.amazon.com/aurora-dsql/latest/userguide/point-in-time-recovery.html#pitr-restore-failures">Troubleshooting
        /// point-in-time restore failures</a> in the <i>Aurora DSQL User Guide</i>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ClusterStatusReasonCode Error { get; set; }

        /// <summary>
        /// Checks to see if the Error property is set.
        /// </summary>
        internal bool IsSetError() => this.Error != null;
    }
}
