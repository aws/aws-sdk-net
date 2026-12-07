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

namespace Amazon.LakeFormation.Model
{
    /// <summary>
    /// This structure contains settings for a session with a propagated identity from an
    /// external IdP. It includes <c>Scope</c> and <c>UseIAMRoleGrants</c>.
    /// 
    ///  
    /// <para>
    /// You can update the fields independently with <c>PutDataLakeSettings</c>. If you omit
    /// a field, Lake Formation preserves its stored value.
    /// </para>
    ///  
    /// <para>
    /// If you have not stored IdP settings, <c>GetDataLakeSettings</c> omits <c>IdpSettings</c>.
    /// Lake Formation uses an empty <c>Scope</c> and <c>true</c> for <c>UseIAMRoleGrants</c>
    /// as defaults.
    /// </para>
    /// </summary>
    public partial class IdpSettings
    {
        /// <summary>
        /// Gets and sets the property Scope. 
        /// <para>
        /// Use this list to identify trusted external accounts whose IAM roles carry a propagated
        /// identity. This trust applies when sessions use permissions that your account issues.
        /// Omit a scope entry for IAM roles in your own account.
        /// </para>
        ///  
        /// <para>
        /// You can include up to 100 unique entries. Each <c>DataLakePrincipalIdentifier</c>
        /// must contain one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// An Amazon Web Services account ID - Identifies a single account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// An organization ARN - Identifies the accounts in an organization.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// An organizational unit (OU) ARN - Identifies the accounts in an OU.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// For new organization or OU entries, specify your own organization or one of its OUs.
        /// </para>
        ///  
        /// <para>
        /// To replace the stored scope, supply a list in <c>PutDataLakeSettings</c>. To preserve
        /// the stored scope, omit <c>Scope</c>. To clear the scope, supply an empty list.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public List<DataLakePrincipal> Scope { get; set; } = AWSConfigs.InitializeCollections ? new List<DataLakePrincipal>() : null;

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null && (this.Scope.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property UseIAMRoleGrants. 
        /// <para>
        /// Specifies whether Lake Formation includes IAM role permissions when authorizing a
        /// session with a propagated identity. This setting applies to permissions that your
        /// account grants to the session's IAM role.
        /// </para>
        ///  
        /// <para>
        /// You can specify the following values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>true</c> (default) - Lake Formation combines applicable permissions for the session's
        /// IAM role with permissions applicable to the propagated identity.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>false</c> - Lake Formation excludes the IAM role permissions and continues to
        /// evaluate permissions applicable to the propagated identity.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Lake Formation uses the setting of the account that issues each grant. If a producer
        /// account grants permissions directly to a consumer account's IAM role, Lake Formation
        /// uses the producer's setting. If the consumer account re-grants permissions to that
        /// IAM role, Lake Formation uses the consumer's setting.
        /// </para>
        ///  
        /// <para>
        /// To keep the stored value, omit <c>UseIAMRoleGrants</c> from your <c>PutDataLakeSettings</c>
        /// request. Lake Formation preserves <c>Scope</c> unless you also supply that field.
        /// </para>
        /// </summary>
        public bool? UseIAMRoleGrants { get; set; }

        /// <summary>
        /// Checks to see if the UseIAMRoleGrants property is set.
        /// </summary>
        internal bool IsSetUseIAMRoleGrants() => this.UseIAMRoleGrants.HasValue;
    }
}
