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

namespace Amazon.CloudFormation.Model
{
    /// <summary>
    /// Container for the parameters to the DeleteTypePolicy operation. Deletes the type policy
    /// for a private resource type. The type must be in your current account and Region.
    /// After you delete the policy, other accounts can't use the type. Only the management
    /// account can call this action. The account must belong to an organization in Organizations.
    /// <para> Deleting a type policy doesn't deregister or change the type. The type stays
    /// registered in your account. The type might have no type policy. In that case, the
    /// call still succeeds and changes nothing. </para> <para> Before you delete a type policy,
    /// check your member accounts. They might have stacks that use this type. After you delete
    /// the policy, those accounts can't use the type. Stack operations that rely on it might
    /// fail. </para> <para> CloudFormation records <c>DeleteTypePolicy</c> calls as events
    /// in CloudTrail. These events appear in the management account. We recommend that you
    /// watch them. </para> <para> For more about sharing resource types, see <a>PutTypePolicy</a>.
    /// </para>
    /// </summary>
    public partial class DeleteTypePolicyRequest : AmazonCloudFormationRequest
    {
        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The kind of extension. The only supported value is <c>RESOURCE</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public RegistryType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;

        /// <summary>
        /// Gets and sets the property TypeName. 
        /// <para>
        /// The name of the private resource type whose type policy you want to delete, for example
        /// <c>MyOrg::Storage::Bucket</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 10, Max = 204)]
        public string TypeName { get; set; }

        /// <summary>
        /// Checks to see if the TypeName property is set.
        /// </summary>
        internal bool IsSetTypeName() => this.TypeName != null;
    }
}
