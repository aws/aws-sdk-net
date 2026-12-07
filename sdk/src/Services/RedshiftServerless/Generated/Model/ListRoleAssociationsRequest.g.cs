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

namespace Amazon.RedshiftServerless.Model
{
    /// <summary>
    /// Container for the parameters to the ListRoleAssociations operation. Returns the role
    /// associations on Amazon Redshift Serverless with express configuration, grouped by
    /// role type. The response isn't paginated: it contains at most five role types with
    /// up to 10 principals each.
    /// </summary>
    public partial class ListRoleAssociationsRequest : AmazonRedshiftServerlessRequest
    {
        /// <summary>
        /// Gets and sets the property RoleType. 
        /// <para>
        /// The case-sensitive system-defined role to list principals for. Valid values are <c>sys:superuser</c>,
        /// <c>sys:operator</c>, <c>sys:dba</c>, <c>sys:secadmin</c>, and <c>sys:monitor</c>.
        /// When omitted, returns all existing role associations for the target, grouped by role
        /// type.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string RoleType { get; set; }

        /// <summary>
        /// Checks to see if the RoleType property is set.
        /// </summary>
        internal bool IsSetRoleType() => this.RoleType != null;

        /// <summary>
        /// Gets and sets the property TargetArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the default endpoint. Only <c>express-default</c>
        /// is supported, and it must be in the same Amazon Web Services account as the caller.
        /// The ARN format is <c>arn:aws-partition:redshift-serverless:region:account-id:workgroup/express/express-default</c>,
        /// for example <c>arn:aws:redshift-serverless:us-east-1:111122223333:workgroup/express/express-default</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string TargetArn { get; set; }

        /// <summary>
        /// Checks to see if the TargetArn property is set.
        /// </summary>
        internal bool IsSetTargetArn() => this.TargetArn != null;
    }
}
