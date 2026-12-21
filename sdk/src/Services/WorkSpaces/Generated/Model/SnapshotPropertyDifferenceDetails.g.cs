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
    /// Describes the details of a snapshot property difference. At most one member is set,
    /// and it matches <c>PropertyName</c>. No member exists for <c>PROTOCOL_COMPATIBILITY</c>
    /// or <c>FIRMWARE_COMPATIBILITY</c>.
    /// </summary>
    public partial class SnapshotPropertyDifferenceDetails
    {
        /// <summary>
        /// Gets and sets the property InstalledApplications. 
        /// <para>
        /// The details of an <c>INSTALLED_APPLICATIONS</c> difference.
        /// </para>
        /// </summary>
        public InstalledApplicationsDifference InstalledApplications { get; set; }

        /// <summary>
        /// Checks to see if the InstalledApplications property is set.
        /// </summary>
        internal bool IsSetInstalledApplications() => this.InstalledApplications != null;
    }
}
