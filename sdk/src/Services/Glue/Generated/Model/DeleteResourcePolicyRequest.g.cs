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

namespace Amazon.Glue.Model
{
    /// <summary>
    /// Container for the parameters to the DeleteResourcePolicy operation. Deletes a specified
    /// policy. <para> To restrict who can delete the Data Catalog resource policy, use a
    /// <c>Deny</c> statement for <c>glue:DeleteResourcePolicy</c> in an identity-based policy
    /// or a service control policy (SCP), not in the Data Catalog resource policy. This prevents
    /// a resource policy from blocking its own removal. </para>
    /// </summary>
    public partial class DeleteResourcePolicyRequest : AmazonGlueRequest
    {
        /// <summary>
        /// Gets and sets the property PolicyHashCondition. 
        /// <para>
        /// The hash value returned when this policy was set.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string PolicyHashCondition { get; set; }

        /// <summary>
        /// Checks to see if the PolicyHashCondition property is set.
        /// </summary>
        internal bool IsSetPolicyHashCondition() => this.PolicyHashCondition != null;

        /// <summary>
        /// Gets and sets the property ResourceArn. 
        /// <para>
        /// The ARN of the Glue resource for the resource policy to be deleted.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 10240)]
        public string ResourceArn { get; set; }

        /// <summary>
        /// Checks to see if the ResourceArn property is set.
        /// </summary>
        internal bool IsSetResourceArn() => this.ResourceArn != null;
    }
}
