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
    /// Container for the parameters to the DeleteBranch operation. Deletes a branch. Amazon
    /// RDS sets the status of the branch to <c>deleting</c> and deletes it asynchronously.
    /// <para> You can't delete a branch that other branches were created from. Delete those
    /// branches first. </para>
    /// </summary>
    public partial class DeleteBranchRequest : AmazonRDSRequest
    {
        /// <summary>
        /// Gets and sets the property BranchName. 
        /// <para>
        /// The name or Amazon Resource Name (ARN) of the branch to delete. The branch must belong
        /// to the DB cluster that you specify in <c>DBClusterIdentifier</c>.
        /// </para>
        ///  
        /// <para>
        /// The following constraints apply to this parameter:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// A branch name must contain from 1 to 63 alphanumeric characters or hyphens, and start
        /// with a letter.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A branch ARN must be the ARN of a branch in your Amazon Web Services account and Amazon
        /// Web Services Region.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string BranchName { get; set; }

        /// <summary>
        /// Checks to see if the BranchName property is set.
        /// </summary>
        internal bool IsSetBranchName() => this.BranchName != null;

        /// <summary>
        /// Gets and sets the property DBClusterIdentifier. 
        /// <para>
        /// The name of the root DB cluster of the branch.
        /// </para>
        ///  
        /// <para>
        /// Constraints: Must match the name of an existing DB cluster.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string DBClusterIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterIdentifier() => this.DBClusterIdentifier != null;
    }
}
