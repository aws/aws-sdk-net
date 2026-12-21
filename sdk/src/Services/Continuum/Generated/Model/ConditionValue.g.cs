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
    /// The value of a condition. Specify exactly one member, matching the signal and operator:
    /// <c>packageIdentity</c> for PACKAGE_IDENTITY with MATCHES, <c>severity</c> for INSPECTOR_SEVERITY
    /// with AT_LEAST, EQUALS, or NOT_EQUALS, and <c>stringSet</c> for INSPECTOR_SEVERITY
    /// with IN. No signal takes <c>stringValue</c>.
    /// </summary>
    public partial class ConditionValue
    {
        /// <summary>
        /// Gets and sets the property PackageIdentity. 
        /// <para>
        /// The package to match, for the PACKAGE_IDENTITY signal.
        /// </para>
        /// </summary>
        public PackageIdentity PackageIdentity { get; set; }

        /// <summary>
        /// Checks to see if the PackageIdentity property is set.
        /// </summary>
        internal bool IsSetPackageIdentity() => this.PackageIdentity != null;

        /// <summary>
        /// Gets and sets the property Severity. 
        /// <para>
        /// An Amazon Inspector severity, for the INSPECTOR_SEVERITY signal.
        /// </para>
        /// </summary>
        public InspectorSeverity Severity { get; set; }

        /// <summary>
        /// Checks to see if the Severity property is set.
        /// </summary>
        internal bool IsSetSeverity() => this.Severity != null;

        /// <summary>
        /// Gets and sets the property StringSet. 
        /// <para>
        /// A set of up to 20 values, for the IN operator.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 20)]
        public List<string> StringSet { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the StringSet property is set.
        /// </summary>
        internal bool IsSetStringSet() => this.StringSet != null && (this.StringSet.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property StringValue. 
        /// <para>
        /// A single string value. No signal accepts it, so a condition that sets <c>stringValue</c>
        /// returns <c>ValidationException</c>. For one severity, use <c>severity</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string StringValue { get; set; }

        /// <summary>
        /// Checks to see if the StringValue property is set.
        /// </summary>
        internal bool IsSetStringValue() => this.StringValue != null;
    }
}
