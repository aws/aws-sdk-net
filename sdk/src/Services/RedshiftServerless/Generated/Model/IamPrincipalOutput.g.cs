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
    /// An IAM role or IAM user in a role association.
    /// </summary>
    public partial class IamPrincipalOutput
    {
        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The ARN of the IAM role or IAM user.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property ResolvedUniqueId. 
        /// <para>
        /// The unique ID that IAM assigned to the principal. Amazon Redshift looks up this ID
        /// from the principal ARN when it creates the association. Role IDs begin with <c>AROA</c>,
        /// and user IDs begin with <c>AIDA</c>. The association is tied to this ID. A deleted
        /// and recreated IAM principal with the same ARN doesn't inherit the previous principal's
        /// association. The response omits this field when an idempotent <c>DeleteRoleAssociation</c>
        /// request finds no existing association.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 16, Max = 128)]
        public string ResolvedUniqueId { get; set; }

        /// <summary>
        /// Checks to see if the ResolvedUniqueId property is set.
        /// </summary>
        internal bool IsSetResolvedUniqueId() => this.ResolvedUniqueId != null;
    }
}
