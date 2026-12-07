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

namespace Amazon.CertificateManager.Model
{
    /// <summary>
    /// Options for the HIGHEST_FINDING_SEVERITY aggregate.
    /// </summary>
    public partial class InventoryHighestFindingSeverityOptions
    {
        /// <summary>
        /// Gets and sets the property GroupBy. Adds a second breakdown to the result. CERTIFICATE_TYPE
        /// returns the severity groups of each certificate type, in CertificateTypeGroups. These
        /// come from the same precomputed counts as Groups. The result is FAILED until the organization's
        /// per-type counts have first been computed. If you omit it, the result has only the
        /// severity groups.
        /// </summary>
        public InventoryHighestFindingSeverityGroupBy GroupBy { get; set; }

        /// <summary>
        /// Checks to see if the GroupBy property is set.
        /// </summary>
        internal bool IsSetGroupBy() => this.GroupBy != null;
    }
}
