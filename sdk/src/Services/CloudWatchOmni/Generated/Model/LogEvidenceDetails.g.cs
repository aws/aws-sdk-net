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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// This data type is part of Observations, which is in preview release for Amazon CloudWatch
    /// Omni and is subject to change. Fields specific to a log anomaly's evidence window.
    /// </summary>
    public partial class LogEvidenceDetails
    {
        /// <summary>
        /// Gets and sets the property StatusClass. The class of HTTP status code a status-code
        /// anomaly counted: "1xx" through "5xx". Open-ended — treat an unrecognized value as
        /// opaque rather than failing.
        /// </summary>
        [AWSProperty(Min = 1, Max = 16)]
        public string StatusClass { get; set; }

        /// <summary>
        /// Checks to see if the StatusClass property is set.
        /// </summary>
        internal bool IsSetStatusClass() => this.StatusClass != null;

        /// <summary>
        /// Gets and sets the property StatusCodeField. The name of the log field the status codes
        /// were read from.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string StatusCodeField { get; set; }

        /// <summary>
        /// Checks to see if the StatusCodeField property is set.
        /// </summary>
        internal bool IsSetStatusCodeField() => this.StatusCodeField != null;
    }
}
