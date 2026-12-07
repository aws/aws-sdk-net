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

namespace Amazon.S3Control.Model
{
    /// <summary>
    /// The user, group, role, or attribute to which you are granting access. The grantee
    /// can be an IAM user or role, a directory user or group, or an attribute. A directory
    /// user or group comes from your corporate directory. Your users can sign in through
    /// IAM Identity Center or through <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_providers_tip_federation.html">IAM
    /// federation with trusted identity propagation (TIP)</a>. IAM Identity Center instances
    /// use the legacy experience until you turn on the <a href="https://docs.aws.amazon.com/singlesignon/latest/userguide/simplified-tip-overview.html">simplified
    /// experience for trusted identity propagation</a>. If your instance uses the legacy
    /// experience, associate it with your S3 Access Grants instance.
    /// </summary>
    public partial class Grantee
    {
        /// <summary>
        /// Gets and sets the property GranteeIdentifier. 
        /// <para>
        /// The unique identifier of the <c>Grantee</c>. The format depends on the grantee type:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>IAM</c> - The IAM Amazon Resource Name (ARN) of the user or role.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DIRECTORY_USER</c> - The user's name, or the ID that IAM Identity Center uses
        /// for the user, for example, <c>a1b2c3d4-5678-90ab-cdef-EXAMPLE11111</c>. For IAM federation,
        /// the name is the subject that IAM sets from your identity provider token, for example,
        /// the user ID <c>00u1a2b3c4EXAMPLE</c>. For IAM Identity Center, the name is the user's
        /// username.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DIRECTORY_GROUP</c> - The group's display name in IAM Identity Center, for example,
        /// <c>finance-analysts</c>, or the group's IAM Identity Center ID.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ATTRIBUTE</c> - One runtime claim and its value, in the form <c>aws:TransactionContext/IdentityProvider/<i>key</i>=<i>value</i>
        /// </c>, for example, <c>aws:TransactionContext/IdentityProvider/department=Finance</c>.
        /// Each attribute grant contains one key and one value.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// S3 Access Grants stores the identifier exactly as you enter it. It compares identifiers
        /// exactly, and the comparison is case sensitive. S3 Access Grants doesn't check that
        /// the user, group, or attribute exists when you create the grant.
        /// </para>
        ///  
        /// <para>
        /// User names can be up to 128 characters long. They can contain letters, numbers, spaces,
        /// and the characters <c>_ . : / = + - @</c>. Group names can be up to 128 characters
        /// long. They can contain any character that IAM Identity Center allows in a group display
        /// name, such as <c>R&amp;D</c> or <c>Finance (EU)</c>. Attribute keys and values can
        /// each be up to 128 characters long. Both can contain letters, numbers, and the characters
        /// <c>_ . : / + - @</c>. Values can also contain spaces and <c>=</c>. As a best practice,
        /// use an immutable user ID from your identity provider instead of an email address.
        /// </para>
        /// </summary>
        public string GranteeIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the GranteeIdentifier property is set.
        /// </summary>
        internal bool IsSetGranteeIdentifier() => this.GranteeIdentifier != null;

        /// <summary>
        /// Gets and sets the property GranteeType. 
        /// <para>
        /// The type of the grantee to which access has been granted. It can be one of the following
        /// values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>IAM</c> - An IAM user or role.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DIRECTORY_USER</c> - A user from your corporate directory. The user can sign in
        /// through IAM Identity Center or through IAM federation with your external identity
        /// provider.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DIRECTORY_GROUP</c> - A group from your corporate directory. Group grants match
        /// users who sign in through IAM Identity Center. They also match users who sign in through
        /// IAM federation when the IAM identity provider is configured for <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_providers_tip_federation_configure_group_access.html">group-based
        /// access</a>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ATTRIBUTE</c> - A runtime claim that you map on your IAM identity provider, such
        /// as a department. The grant matches every user who signs in through IAM federation
        /// with this runtime claim and value.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public GranteeType GranteeType { get; set; }

        /// <summary>
        /// Checks to see if the GranteeType property is set.
        /// </summary>
        internal bool IsSetGranteeType() => this.GranteeType != null;
    }
}
