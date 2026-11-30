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

namespace Amazon.SageMaker.Model
{
    /// <summary>
    /// The fine-grained access control (FGAC) configuration for an MLflow App. FGAC is an
    /// optional authorization layer that uses workspaces, roles, and permissions to control
    /// what an IAM principal can do with MLflow resources in the app. FGAC supplements IAM:
    /// a principal must still have <c>sagemaker:CallMlflowAppApi</c> permission to reach
    /// the app. For more information, see <a href="https://docs.aws.amazon.com/sagemaker/latest/dg/mlflow-fine-grained-access-control.html">Manage
    /// fine-grained access control for MLflow Apps</a>.
    /// </summary>
    public partial class AccessControlConfiguration
    {
        /// <summary>
        /// Gets and sets the property AdminPrincipalArn. 
        /// <para>
        /// The ARN of the IAM role that you designate as the Platform Admin for the MLflow App.
        /// When you use this role while FGAC is enabled, you have unrestricted access inside
        /// the app. You can set the Platform Admin only with <c>CreateMlflowApp</c> or <c>UpdateMlflowApp</c>,
        /// not from the MLflow UI or MLflow APIs.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string AdminPrincipalArn { get; set; }

        /// <summary>
        /// Checks to see if the AdminPrincipalArn property is set.
        /// </summary>
        internal bool IsSetAdminPrincipalArn() => this.AdminPrincipalArn != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Specifies whether the MLflow App uses fine-grained access control (FGAC). If you don't
        /// specify this parameter, the app doesn't use FGAC. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ENABLED</c> – You must register each principal other than the Platform Admin and
        /// grant it access before it has permissions in the app.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DISABLED</c> – The app uses IAM-only access.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public AccessControlStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
