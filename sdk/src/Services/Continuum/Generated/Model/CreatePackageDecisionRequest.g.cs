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
    /// Container for the parameters to the CreatePackageDecision operation. Evaluates one
    /// package against the service-managed malicious-package baseline and the calling account's
    /// policies, and records an immutable decision. Call it before installing a package to
    /// learn whether to allow or deny it.
    /// </summary>
    public partial class CreatePackageDecisionRequest : AmazonContinuumRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// Idempotency token. Generated SDKs fill it automatically. Within one hour, the same
        /// token with the same parameters returns the original decision, and the same token with
        /// different parameters returns ValidationException. Requests without a token are rejected
        /// with ValidationException.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Purl. 
        /// <para>
        /// The package URL (purl) of the package version to evaluate, such as <c>pkg:npm/lodash@4.17.21</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 7, Max = 4096)]
        public string Purl { get; set; }

        /// <summary>
        /// Checks to see if the Purl property is set.
        /// </summary>
        internal bool IsSetPurl() => this.Purl != null;
    }
}
