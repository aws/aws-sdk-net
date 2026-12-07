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

namespace Amazon.ECRPublic.Model
{
    /// <summary>
    /// Contains the current status of an image scan and a description of that status.
    /// </summary>
    public partial class ImageScanStatus
    {
        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description of the image scan status.
        /// </para>
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The current state of the image scan. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ACTIVE</c>: The scan is complete and the findings are available. Amazon ECR keeps
        /// the findings up to date as new vulnerabilities are published.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PENDING</c>: The scan is in progress, and the findings aren't available yet.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>COMPLETE</c>: The scan completed successfully.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c>: The scan failed.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>UNSUPPORTED_IMAGE</c>: The image can't be scanned because its media type, operating
        /// system, or package manager isn't supported.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FINDINGS_UNAVAILABLE</c>: The findings aren't available for the image.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SCAN_ELIGIBILITY_EXPIRED</c>: The image is no longer eligible for scanning, so
        /// its findings aren't updated.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public ScanStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
