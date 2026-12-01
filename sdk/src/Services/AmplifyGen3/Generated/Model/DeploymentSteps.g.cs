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

namespace Amazon.AmplifyGen3.Model
{
    /// <summary>
    /// The steps of a deployment. A step that doesn't apply to the deployment is absent.
    /// For example, a frontend-only app has no migration step. A step that hasn't run has
    /// a status of NOT_STARTED.
    /// </summary>
    public partial class DeploymentSteps
    {
        /// <summary>
        /// Gets and sets the property Build. 
        /// <para>
        /// The build step.
        /// </para>
        /// </summary>
        public BuildStep Build { get; set; }

        /// <summary>
        /// Checks to see if the Build property is set.
        /// </summary>
        internal bool IsSetBuild() => this.Build != null;

        /// <summary>
        /// Gets and sets the property Deploy. 
        /// <para>
        /// The deploy step.
        /// </para>
        /// </summary>
        public DeployStep Deploy { get; set; }

        /// <summary>
        /// Checks to see if the Deploy property is set.
        /// </summary>
        internal bool IsSetDeploy() => this.Deploy != null;

        /// <summary>
        /// Gets and sets the property Migration. 
        /// <para>
        /// The database migration step.
        /// </para>
        /// </summary>
        public MigrationStep Migration { get; set; }

        /// <summary>
        /// Checks to see if the Migration property is set.
        /// </summary>
        internal bool IsSetMigration() => this.Migration != null;
    }
}
