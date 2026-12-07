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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// Identifies a package or a set of versions of a package. The ecosystem and name are
    /// required; the version members narrow the match when present. Omitting both version
    /// members matches every version.
    /// </summary>
    public partial class PackageIdentity
    {
        /// <summary>
        /// Gets and sets the property Ecosystem. 
        /// <para>
        /// The package ecosystem, such as <c>npm</c> or <c>pypi</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Ecosystem { get; set; }

        /// <summary>
        /// Checks to see if the Ecosystem property is set.
        /// </summary>
        internal bool IsSetEcosystem() => this.Ecosystem != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The package name, as used in its ecosystem.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Version. 
        /// <para>
        /// Exact version. Mutually exclusive with versionRange, validated server-side.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Version { get; set; }

        /// <summary>
        /// Checks to see if the Version property is set.
        /// </summary>
        internal bool IsSetVersion() => this.Version != null;

        /// <summary>
        /// Gets and sets the property VersionRange. 
        /// <para>
        /// A version range as one or more comparisons separated by commas, such as <c>&gt;=1.0,
        /// &lt;2.0</c>. Each comparison is <c>=</c>, <c>&gt;</c>, <c>&gt;=</c>, <c>&lt;</c>,
        /// or <c>&lt;=</c> followed by a version in the ecosystem's own format. Ecosystem shorthands
        /// such as <c>^1.0</c> or <c>~=1.2</c> aren't accepted. Mutually exclusive with version.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string VersionRange { get; set; }

        /// <summary>
        /// Checks to see if the VersionRange property is set.
        /// </summary>
        internal bool IsSetVersionRange() => this.VersionRange != null;
    }
}
