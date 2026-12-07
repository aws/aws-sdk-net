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
    /// A DNS record that must be configured for a domain association.
    /// </summary>
    public partial class DnsRecord
    {
        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the DNS record.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Purpose. 
        /// <para>
        /// The purpose of the DNS record.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DnsRecordPurpose Purpose { get; set; }

        /// <summary>
        /// Checks to see if the Purpose property is set.
        /// </summary>
        internal bool IsSetPurpose() => this.Purpose != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The type of the DNS record.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DnsRecordType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;

        /// <summary>
        /// Gets and sets the property Value. 
        /// <para>
        /// The value of the DNS record.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value != null;
    }
}
