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

namespace Amazon.RDS.Model
{
    /// <summary>
    /// Container for the parameters to the MoveDataGroup operation. Runs one step of moving
    /// a data group from its DB cluster to another Aurora DB cluster in the same Amazon Web
    /// Services account and Amazon Web Services Region. <para> A move has two steps. First,
    /// run <c>prepare-move</c>. When the data group status is <c>ready-to-move</c>, run <c>execute-move</c>
    /// with the same target DB cluster to complete the move. To cancel a move before you
    /// execute it, run <c>cancel-move</c>. </para>
    /// </summary>
    public partial class MoveDataGroupRequest : AmazonRDSRequest
    {
        /// <summary>
        /// Gets and sets the property DataGroupIdentifier. 
        /// <para>
        /// The data group to move. You can specify:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The data group identifier.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The data group ARN.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string DataGroupIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DataGroupIdentifier property is set.
        /// </summary>
        internal bool IsSetDataGroupIdentifier() => this.DataGroupIdentifier != null;

        /// <summary>
        /// Gets and sets the property MoveOperation. 
        /// <para>
        /// The move step to run.
        /// </para>
        ///  
        /// <para>
        /// Valid Values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>prepare-move</c> – Prepares the target DB cluster for the data group. The data
        /// group status changes to <c>preparing-for-move</c>, and then to <c>ready-to-move</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>execute-move</c> – Moves the data group to the target DB cluster. Specify the
        /// same <c>TargetDBClusterIdentifier</c> that you specified for <c>prepare-move</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>cancel-move</c> – Cancels a move before you execute it, when the data group status
        /// is <c>preparing-for-move</c> or <c>ready-to-move</c>. The data group returns to <c>active</c>
        /// on its current DB cluster. You can't cancel a move after the status is <c>move-in-progress</c>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public MoveDataGroupOperation MoveOperation { get; set; }

        /// <summary>
        /// Checks to see if the MoveOperation property is set.
        /// </summary>
        internal bool IsSetMoveOperation() => this.MoveOperation != null;

        /// <summary>
        /// Gets and sets the property TargetDBClusterIdentifier. 
        /// <para>
        /// The identifier of the DB cluster to move the data group to.
        /// </para>
        ///  
        /// <para>
        /// Required for <c>prepare-move</c> and <c>execute-move</c>. For <c>execute-move</c>,
        /// specify the same DB cluster that you specified for <c>prepare-move</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string TargetDBClusterIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the TargetDBClusterIdentifier property is set.
        /// </summary>
        internal bool IsSetTargetDBClusterIdentifier() => this.TargetDBClusterIdentifier != null;
    }
}
