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
    /// Container for the parameters to the CreateRoleAssociation operation. Associates an
    /// IAM principal with an Amazon Redshift system-defined role on Amazon Redshift Serverless
    /// with express configuration. When the principal connects to the regional endpoint,
    /// its database user gets the associated system-defined role for monitoring, operational,
    /// or administrative tasks. A role association doesn't give access to your data. You
    /// must also have separate permissions to obtain credentials and connect to the regional
    /// endpoint. To associate multiple principals or role types, submit a separate request
    /// for each association. You can associate up to 10 principals with each role type.
    /// </summary>
    public partial class CreateRoleAssociationRequest : AmazonRedshiftServerlessRequest
    {
        /// <summary>
        /// Gets and sets the property Principal. 
        /// <para>
        /// The IAM role or IAM user to associate with the role type, specified by its ARN. The
        /// principal must exist and must be in the same Amazon Web Services account as the caller.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PrincipalInput Principal { get; set; }

        /// <summary>
        /// Checks to see if the Principal property is set.
        /// </summary>
        internal bool IsSetPrincipal() => this.Principal != null;

        /// <summary>
        /// Gets and sets the property RoleType. 
        /// <para>
        /// The case-sensitive system-defined role to associate the principal with. Valid values
        /// are <c>sys:superuser</c>, <c>sys:operator</c>, <c>sys:dba</c>, <c>sys:secadmin</c>,
        /// and <c>sys:monitor</c>. On the express configuration, <c>sys:operator</c>, <c>sys:dba</c>,
        /// and <c>sys:superuser</c> give the same permissions.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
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
