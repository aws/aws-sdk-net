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
    /// Container for the parameters to the PutTypePolicy operation. Creates or replaces the
    /// type policy for a private resource type. The type must be in your current account
    /// and Region. A type policy shares the type with other accounts. Those accounts are
    /// in your organization in Organizations. Allowed accounts can use the type in their
    /// templates. They refer to it by its type name. They don't need to register or activate
    /// it. <para> You must call this action as the organization's management account. That
    /// account must own the type. To register the type, use <a>RegisterType</a>. You can
    /// share only private resource types (<c>RESOURCE</c>). You can't share modules or Hooks.
    /// You can't share a type with accounts outside the organization. A type policy works
    /// only in the Region where you create it. </para> <para> Each type has no more than
    /// one type policy. If a policy already exists, <c>PutTypePolicy</c> replaces it. </para>
    /// <para> A type policy uses the IAM JSON policy format. It can have 1 to 25 statements.
    /// The document can be up to 8,192 characters. A type policy must meet the following
    /// requirements: </para> <ul> <li> <para> <c>Version</c> must be <c>2012-10-17</c>. </para>
    /// </li> <li> <para> <c>Effect</c> must be <c>Allow</c> or <c>Deny</c>. An explicit <c>Deny</c>
    /// beats any <c>Allow</c>. </para> </li> <li> <para> <c>Action</c> must be exactly <c>cloudformation:DescribeType</c>.
    /// </para> </li> <li> <para> <c>Resource</c> must be the unversioned ARN of the type.
    /// Use the ARN in the management account and current Region. For example: <c>arn:aws:cloudformation:us-east-1:123456789012:type/resource/MyOrg-Storage-Bucket</c>.
    /// Don't add a version ID. Don't add a trailing wildcard such as <c>/*</c>. </para> </li>
    /// <li> <para> <c>Principal</c> must be <c>"*"</c> or an <c>AWS</c> principal. An <c>AWS</c>
    /// principal lists 1 to 50 account IDs or account root ARNs. A <c>"*"</c> principal must
    /// also include a <c>Condition</c>. The condition must use <c>aws:PrincipalOrgID</c>
    /// or <c>aws:PrincipalOrgPaths</c>. </para> </li> <li> <para> <c>Condition</c> supports
    /// only a few operators and keys. Use <c>StringEquals</c> with <c>aws:PrincipalOrgID</c>.
    /// Or use <c>ForAnyValue:StringEquals</c> or <c>ForAnyValue:StringLike</c> with <c>aws:PrincipalOrgPaths</c>.
    /// Condition values must stay in your own organization. <c>ForAnyValue:StringEquals</c>
    /// matches an account's full path. To cover an organizational unit (OU), use <c>ForAnyValue:StringLike</c>.
    /// This also covers its child OUs. Use a path that ends in <c>/*</c>. </para> </li> <li>
    /// <para> <c>NotAction</c>, <c>NotResource</c>, and <c>NotPrincipal</c> aren't supported.
    /// <c>Sid</c> values must be alphanumeric. </para> </li> </ul> <para> A shared type has
    /// these security notes: </para> <ul> <li> <para> <b>Credentials in member accounts</b>
    /// – The type's execution role isn't shared. The management account set that role. It
    /// did so when it registered the type. In a member account, the type's handlers need
    /// Amazon Web Services credentials. They get them from the stack operation's <c>RoleARN</c>
    /// parameter. The caller sets this service role. Without a <c>RoleARN</c>, the handlers
    /// get no credentials. CloudFormation doesn't pass the caller's credentials to them.
    /// The shared type might call Amazon Web Services services. Then the member account must
    /// set a <c>RoleARN</c>. That role must grant the permissions the type needs. </para>
    /// </li> <li> <para> <b>Handler logs</b> – The management account can set a logging configuration
    /// (<c>LoggingConfig</c>). It sets this when it registers the type. If it does, CloudFormation
    /// sends handler logs to the management account's log group. These logs come from stack
    /// operations in member accounts. They can include resource property values. They can
    /// also include error messages. </para> </li> <li> <para> <b>Name precedence</b> – Templates
    /// refer to types by name. A member account might have its own private type with the
    /// same name. A public or Amazon Web Services type might also share the name. In either
    /// case, CloudFormation uses that type instead of the shared type. To prevent this, deny
    /// <c>cloudformation:RegisterType</c> for those accounts. Use IAM policies or service
    /// control policies (SCPs). </para> </li> <li> <para> <b>Monitoring</b> – CloudFormation
    /// records <c>PutTypePolicy</c> and <c>DeleteTypePolicy</c> calls as events in CloudTrail.
    /// These events appear in the management account. Watch them. They track which accounts
    /// can use your types. </para> </li> </ul> <para> To view a type policy, use <a>GetTypePolicy</a>.
    /// To stop sharing a type, use <a>DeleteTypePolicy</a>. </para> <para> Type policies
    /// aren't supported in the Amazon Web Services GovCloud (US) Regions or the Amazon Web
    /// Services China Regions. </para>
    /// </summary>
    public partial class PutTypePolicyRequest : AmazonCloudFormationRequest
    {
        /// <summary>
        /// Gets and sets the property PolicyDocument. 
        /// <para>
        /// The type policy document, in JSON format, that specifies which accounts in your organization
        /// can use the resource type. The document can be up to 8,192 characters.
        /// </para>
        ///  
        /// <para>
        /// Each statement's <c>Resource</c> must be exactly the unversioned ARN of the resource
        /// type, for example <c>arn:aws:cloudformation:us-east-1:123456789012:type/resource/MyOrg-Storage-Bucket</c>,
        /// with no version ID and no trailing wildcard. For the full list of policy requirements,
        /// see <a>PutTypePolicy</a>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 8192)]
        public string PolicyDocument { get; set; }

        /// <summary>
        /// Checks to see if the PolicyDocument property is set.
        /// </summary>
        internal bool IsSetPolicyDocument() => this.PolicyDocument != null;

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
        /// The name of the private resource type to share, for example <c>MyOrg::Storage::Bucket</c>.
        /// The resource type must be registered in the management account in the current Region
        /// and must not be deprecated.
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
