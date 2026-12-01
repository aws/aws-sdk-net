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

namespace Amazon.AmplifyGen3.Model
{
    /// <summary>
    /// Container for the parameters to the RestoreBranch operation. Restores the data of
    /// the production branch to a point in time in a new branch of the Production environment.
    /// The production branch isn't changed, and no deployment uses the new branch. The name
    /// of the new branch is production- followed by the restore time in seconds since the
    /// epoch. The restore runs asynchronously. To connect to the new branch, call GetBranch
    /// with the returned branch ARN until it returns a DatabaseConnection. When you no longer
    /// need the branch, delete it with DeleteBranch. A request to restore to the same time
    /// as an earlier request returns the branch that the earlier request created.
    /// </summary>
    public partial class RestoreBranchRequest : AmazonAmplifyGen3Request
    {
        /// <summary>
        /// Gets and sets the property BranchArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the production branch of the Production environment.
        /// Other branches can't be restored.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string BranchArn { get; set; }

        /// <summary>
        /// Checks to see if the BranchArn property is set.
        /// </summary>
        internal bool IsSetBranchArn() => this.BranchArn != null;

        /// <summary>
        /// Gets and sets the property RestoreToTime. 
        /// <para>
        /// The point in time to restore the production branch to. The time must be within the
        /// window that GetRestoreWindow returns and can't be in the future. Fractions of a second
        /// are ignored.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? RestoreToTime { get; set; }

        /// <summary>
        /// Checks to see if the RestoreToTime property is set.
        /// </summary>
        internal bool IsSetRestoreToTime() => this.RestoreToTime.HasValue;
    }
}
