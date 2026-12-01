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
    /// The authorization that AWS Context uses to read a connection's data source at search
    /// time. Specify at most one member. For a third-party connection, configure Credential
    /// Broker settings on its AWS Glue connection, not in this structure.
    /// </summary>
    public partial class AccessConfig
    {
        /// <summary>
        /// Gets and sets the property IamRole. 
        /// <para>
        /// Assume-role access. The service assumes <c>roleArn</c> to read the connection's data
        /// source.
        /// </para>
        /// </summary>
        public IamRoleAccess IamRole { get; set; }

        /// <summary>
        /// Checks to see if the IamRole property is set.
        /// </summary>
        internal bool IsSetIamRole() => this.IamRole != null;
    }
}
