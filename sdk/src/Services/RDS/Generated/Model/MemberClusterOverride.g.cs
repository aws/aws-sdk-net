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
    /// Settings for a specific DB cluster that is created when you restore a DB cluster group.
    /// </summary>
    public partial class MemberClusterOverride
    {
        /// <summary>
        /// Gets and sets the property DBClusterIdentifier. 
        /// <para>
        /// The identifier of the DB cluster that is created from the source DB cluster.
        /// </para>
        ///  
        /// <para>
        /// Default: The identifier of the source DB cluster, followed by a hyphen and the last
        /// five characters of the identifier of the restored DB cluster group, in lowercase.
        /// If that identifier is already in use, Amazon RDS appends <c>-1</c>, <c>-2</c>, and
        /// so on.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string DBClusterIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterIdentifier() => this.DBClusterIdentifier != null;

        /// <summary>
        /// Gets and sets the property ProvisioningConfiguration. 
        /// <para>
        /// The settings to use for this DB cluster instead of <c>MemberClusterProvisioningConfiguration</c>.
        /// </para>
        /// </summary>
        public MemberClusterProvisioningConfiguration ProvisioningConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the ProvisioningConfiguration property is set.
        /// </summary>
        internal bool IsSetProvisioningConfiguration() => this.ProvisioningConfiguration != null;

        /// <summary>
        /// Gets and sets the property SourceDBClusterResourceId. 
        /// <para>
        /// The resource ID of the source DB cluster that these settings apply to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string SourceDBClusterResourceId { get; set; }

        /// <summary>
        /// Checks to see if the SourceDBClusterResourceId property is set.
        /// </summary>
        internal bool IsSetSourceDBClusterResourceId() => this.SourceDBClusterResourceId != null;
    }
}
