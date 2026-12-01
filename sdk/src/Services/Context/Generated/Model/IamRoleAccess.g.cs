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

namespace Amazon.Context.Model
{
    /// <summary>
    /// The IAM role in your account that AWS Context assumes to read the connection's data
    /// source.
    /// </summary>
    public partial class IamRoleAccess
    {
        /// <summary>
        /// Gets and sets the property RoleArn. 
        /// <para>
        /// The IAM role that AWS Context assumes to read this connection's data source. The role
        /// must be in your account. AWS Context rejects a role in another account. It has the
        /// same format as <c>ingestionConfig.roleArn</c>. You must have <c>iam:PassRole</c> permission
        /// on the role to pass it to AWS Context. Otherwise, CreateConnection and UpdateConnection
        /// fail with <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 1011)]
        public string RoleArn { get; set; }

        /// <summary>
        /// Checks to see if the RoleArn property is set.
        /// </summary>
        internal bool IsSetRoleArn() => this.RoleArn != null;
    }
}
