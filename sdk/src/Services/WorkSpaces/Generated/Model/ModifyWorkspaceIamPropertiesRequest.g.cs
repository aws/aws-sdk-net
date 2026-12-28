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

namespace Amazon.WorkSpaces.Model
{
    /// <summary>
    /// Container for the parameters to the ModifyWorkspaceIamProperties operation. Modifies
    /// the IAM role associated with a WorkSpace or with a WorkSpace directory. <para> Specify
    /// the identifier of a WorkSpace to set the role for that WorkSpace, or the identifier
    /// of a directory to set the default role for the WorkSpaces in that directory. WorkSpaces
    /// that have a role of their own keep it; a WorkSpace that has no role of its own uses
    /// the default role of its directory. </para> <para> To remove a role instead of replacing
    /// it, specify <c>WORKSPACE_IAM_ROLE_ARN</c> in <c>PropertiesToDelete</c>. </para> <note>
    /// <para> Removing or replacing a role does not revoke credentials that a WorkSpace already
    /// obtained for it. Those credentials remain valid until they expire. To end them sooner,
    /// revoke the active sessions for the role in IAM. </para> <para> Revoking sessions affects
    /// every use of the role, not only the WorkSpaces that you changed. A WorkSpace that
    /// still uses the role obtains new credentials the next time it requests them. </para>
    /// </note>
    /// </summary>
    public partial class ModifyWorkspaceIamPropertiesRequest : AmazonWorkSpacesRequest
    {
        /// <summary>
        /// Gets and sets the property PropertiesToDelete. 
        /// <para>
        /// The IAM properties to remove.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> PropertiesToDelete { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the PropertiesToDelete property is set.
        /// </summary>
        internal bool IsSetPropertiesToDelete() => this.PropertiesToDelete != null && (this.PropertiesToDelete.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ResourceId. 
        /// <para>
        /// The identifier of the WorkSpace or of the WorkSpace directory.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string ResourceId { get; set; }

        /// <summary>
        /// Checks to see if the ResourceId property is set.
        /// </summary>
        internal bool IsSetResourceId() => this.ResourceId != null;

        /// <summary>
        /// Gets and sets the property WorkspaceIamRoleArn. 
        /// <para>
        /// The ARN of the IAM role to associate. Omit this member when you are removing the role
        /// with <c>PropertiesToDelete</c>.
        /// </para>
        /// </summary>
        public string WorkspaceIamRoleArn { get; set; }

        /// <summary>
        /// Checks to see if the WorkspaceIamRoleArn property is set.
        /// </summary>
        internal bool IsSetWorkspaceIamRoleArn() => this.WorkspaceIamRoleArn != null;
    }
}
