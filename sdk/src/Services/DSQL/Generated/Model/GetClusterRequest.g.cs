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
    /// Container for the parameters to the GetCluster operation. Retrieves information about
    /// a cluster.
    /// </summary>
    public partial class GetClusterRequest : AmazonDSQLRequest
    {
        /// <summary>
        /// Gets and sets the property Identifier. 
        /// <para>
        /// The ID of the cluster to retrieve.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Identifier { get; set; }

        /// <summary>
        /// Checks to see if the Identifier property is set.
        /// </summary>
        internal bool IsSetIdentifier() => this.Identifier != null;

        /// <summary>
        /// Gets and sets the property IncludeDeleted. 
        /// <para>
        /// Specifies whether to return a deleted cluster that you can still recover. If <c>true</c>,
        /// a deleted cluster is returned with the status <c>DELETED</c> until its <c>recoverableUntil</c>
        /// time. If you omit this parameter or specify <c>false</c>, a deleted cluster isn't
        /// found.
        /// </para>
        /// </summary>
        public bool? IncludeDeleted { get; set; }

        /// <summary>
        /// Checks to see if the IncludeDeleted property is set.
        /// </summary>
        internal bool IsSetIncludeDeleted() => this.IncludeDeleted.HasValue;
    }
}
