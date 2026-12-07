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
    /// The backend of a branch. Every member except Url is read from the backend each time
    /// you call GetBranch. If the backend can't be read, GetBranch fails with a ThrottlingException
    /// when the request is throttled, or with a server error otherwise.
    /// </summary>
    public partial class BranchBackend
    {
        /// <summary>
        /// Gets and sets the property Auth. 
        /// <para>
        /// The authentication settings of the branch's live deployment, as a JSON document. These
        /// can differ from the environment's Backend.Auth settings, which take effect at the
        /// next deployment. Absent when the live deployment's configuration has no authentication
        /// settings, or when no deployment with backend settings has gone live.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 2, Max = 32768)]
        public string Auth { get; set; }

        /// <summary>
        /// Checks to see if the Auth property is set.
        /// </summary>
        internal bool IsSetAuth() => this.Auth != null;

        /// <summary>
        /// Gets and sets the property DatabaseConfig. 
        /// <para>
        /// The database settings that are in effect on the branch's database cluster. These are
        /// the settings that the most recent deployment applied, or the cluster's defaults if
        /// no deployment has set any. A deployment that changes them completes only after they
        /// are applied. They can differ from the environment's Backend.Database settings, which
        /// take effect at the next deployment. Absent before the branch has its own database
        /// cluster.
        /// </para>
        /// </summary>
        public BranchDatabaseConfiguration DatabaseConfig { get; set; }

        /// <summary>
        /// Checks to see if the DatabaseConfig property is set.
        /// </summary>
        internal bool IsSetDatabaseConfig() => this.DatabaseConfig != null;

        /// <summary>
        /// Gets and sets the property DatabaseConnection. 
        /// <para>
        /// The connection details for the branch's database. Absent when connections aren't available
        /// for the branch, or before the branch has a database.
        /// </para>
        /// </summary>
        public BranchDatabaseConnection DatabaseConnection { get; set; }

        /// <summary>
        /// Checks to see if the DatabaseConnection property is set.
        /// </summary>
        internal bool IsSetDatabaseConnection() => this.DatabaseConnection != null;

        /// <summary>
        /// Gets and sets the property DatabaseUsage. 
        /// <para>
        /// The latest usage sample of the branch's database. Absent before the first sample,
        /// or for a branch that was created by RestoreBranch.
        /// </para>
        /// </summary>
        public BranchDatabaseUsage DatabaseUsage { get; set; }

        /// <summary>
        /// Checks to see if the DatabaseUsage property is set.
        /// </summary>
        internal bool IsSetDatabaseUsage() => this.DatabaseUsage != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The lifecycle status of the branch. Absent only when the status isn't one that this
        /// API recognizes.
        /// </para>
        /// </summary>
        public BranchStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Url. 
        /// <para>
        /// The URL of the branch's backend.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string Url { get; set; }

        /// <summary>
        /// Checks to see if the Url property is set.
        /// </summary>
        internal bool IsSetUrl() => this.Url != null;
    }
}
