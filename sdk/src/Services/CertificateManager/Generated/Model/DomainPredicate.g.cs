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
    /// A domain name and how to match it. - EQUALS matches the name exactly. - IN_DOMAIN
    /// matches the name and every name under it, at label boundaries. For example, example.com
    /// matches www.example.com but not notexample.com. - CONTAINS matches every name that
    /// contains the value anywhere. For example, example matches www.example.com and notexample.org.
    /// An asterisk is always matched literally. For example, *.example.com does not match
    /// www.example.com.
    /// </summary>
    public partial class DomainPredicate
    {
        /// <summary>
        /// Gets and sets the property Match. How to match the domain name.
        /// </summary>
        [AWSProperty(Required = true)]
        public DomainMatch Match { get; set; }

        /// <summary>
        /// Checks to see if the Match property is set.
        /// </summary>
        internal bool IsSetMatch() => this.Match != null;

        /// <summary>
        /// Gets and sets the property Value. The domain name, 1 to 253 characters. For CONTAINS,
        /// part of a name, 3 to 253 characters: letters, digits, hyphens, and dots, optionally
        /// after a leading `*.`.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 253)]
        public string Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value != null;
    }
}
