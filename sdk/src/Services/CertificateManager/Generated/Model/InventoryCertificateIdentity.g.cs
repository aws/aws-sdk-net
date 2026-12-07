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
    /// Who or what a certificate identifies.
    /// </summary>
    public partial class InventoryCertificateIdentity
    {
        /// <summary>
        /// Gets and sets the property HasAdditionalIdentifiers. Whether the certificate has more
        /// identifiers than are returned in Identifiers. If true, only the first 100 are returned.
        /// If false, Identifiers holds them all.
        /// </summary>
        public bool? HasAdditionalIdentifiers { get; set; }

        /// <summary>
        /// Checks to see if the HasAdditionalIdentifiers property is set.
        /// </summary>
        internal bool IsSetHasAdditionalIdentifiers() => this.HasAdditionalIdentifiers.HasValue;

        /// <summary>
        /// Gets and sets the property Identifiers. The names the certificate identifies, such
        /// as its DNS subject alternative names. Holds at most the first 100 names. HasAdditionalIdentifiers
        /// says whether there are more. For every name, see SubjectAlternativeNames in the certificate's
        /// X509Details.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 100)]
        public List<string> Identifiers { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Identifiers property is set.
        /// </summary>
        internal bool IsSetIdentifiers() => this.Identifiers != null && (this.Identifiers.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Subject. The subject distinguished name. Absent for a certificate
        /// without a subject.
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Checks to see if the Subject property is set.
        /// </summary>
        internal bool IsSetSubject() => this.Subject != null;
    }
}
