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
    /// Container for the parameters to the GetTypePolicy operation. Returns the type policy
    /// for a private resource type. The type must be in your current account and Region.
    /// A type policy says which accounts can use the type. Those accounts are in your organization.
    /// Only the management account can call this action. The account must belong to an organization
    /// in Organizations. <para> The type might have no type policy yet. In that case, this
    /// action returns a <c>TypePolicyNotFoundException</c> error. </para> <para> For more
    /// about sharing resource types, see <a>PutTypePolicy</a>. </para>
    /// </summary>
    public partial class GetTypePolicyRequest : AmazonCloudFormationRequest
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
        /// The name of the private resource type whose type policy you want to return, for example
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
