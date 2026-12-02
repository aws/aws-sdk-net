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
    /// Container for the parameters to the DeleteDBClusterGroup operation. Deletes a DB cluster
    /// group. You can't delete a DB cluster group that has deletion protection enabled. <para>
    /// Remove all DB clusters from the DB cluster group with <c>RemoveDBClusterFromDBClusterGroup</c>
    /// before you delete it. </para>
    /// </summary>
    public partial class DeleteDBClusterGroupRequest : AmazonRDSRequest
    {
        /// <summary>
        /// Gets and sets the property DBClusterGroupIdentifier. 
        /// <para>
        /// The identifier of the DB cluster group to delete.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 63)]
        public string DBClusterGroupIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupIdentifier() => this.DBClusterGroupIdentifier != null;

        /// <summary>
        /// Gets and sets the property DeleteAutomatedBackups. 
        /// <para>
        /// Specifies whether to remove the automated backups of the DB cluster group immediately
        /// after you delete the DB cluster group. If you keep them, Amazon RDS retains them and
        /// you can restore from them with <c>RestoreDBClusterGroupToPointInTime</c>.
        /// </para>
        ///  
        /// <para>
        /// The default is to remove the automated backups immediately after the DB cluster group
        /// is deleted.
        /// </para>
        /// </summary>
        public bool? DeleteAutomatedBackups { get; set; }

        /// <summary>
        /// Checks to see if the DeleteAutomatedBackups property is set.
        /// </summary>
        internal bool IsSetDeleteAutomatedBackups() => this.DeleteAutomatedBackups.HasValue;
    }
}
