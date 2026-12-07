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
    /// What a rule evaluated. Exactly one member is set. Members can be added; clients must
    /// accept members they do not know.
    /// </summary>
    public partial class FindingScope
    {
        /// <summary>
        /// Gets and sets the property Series. The ACM certificate ARN, account, and Region of
        /// the series the rule evaluated. A series is the set of certificates that one ACM certificate
        /// holds across renewals and reimports.
        /// </summary>
        public SeriesFindingContext Series { get; set; }

        /// <summary>
        /// Checks to see if the Series property is set.
        /// </summary>
        internal bool IsSetSeries() => this.Series != null;
    }
}
