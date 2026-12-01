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
    /// Container for the parameters to the ResumeBackend operation. Resumes the paused backend
    /// of an app by restoring its database from a snapshot. The resume runs asynchronously.
    /// Call GetApp until the backend status is READY. You can resume only a backend that
    /// is PAUSED or PAUSING. For any other status, the request fails with a ConflictException.
    /// The operation isn't idempotent: repeating the request after the backend is RESUMING
    /// or READY fails with a ConflictException. A backend that was paused because a database
    /// reached its storage limit can't be resumed until the plan covers the size of the database
    /// or the database is deleted. A backend that used its plan's monthly allowance can't
    /// be resumed until the plan is upgraded or the allowance resets at the start of the
    /// next month (UTC). In both cases, the request fails with a ConflictException. If the
    /// account already has the maximum number of backends and the resume needs a new backend,
    /// the request fails with a ServiceQuotaExceededException.
    /// </summary>
    public partial class ResumeBackendRequest : AmazonAmplifyGen3Request
    {
        /// <summary>
        /// Gets and sets the property AppName. 
        /// <para>
        /// The name of the app.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 40)]
        public string AppName { get; set; }

        /// <summary>
        /// Checks to see if the AppName property is set.
        /// </summary>
        internal bool IsSetAppName() => this.AppName != null;
    }
}
