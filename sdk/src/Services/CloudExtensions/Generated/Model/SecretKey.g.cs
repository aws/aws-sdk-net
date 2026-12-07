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

namespace Amazon.CloudExtensions.Model
{
    /// <summary>
    /// A SigV4 secret key, supplied inline or by reference to a Secrets Manager secret. Exactly
    /// one member must be set.
    /// </summary>
    public partial class SecretKey
    {
        /// <summary>
        /// Gets and sets the property Literal. The secret key value supplied inline. Returned
        /// unmasked only in the create or update response that sets or rotates it; masked everywhere
        /// else.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string Literal { get; set; }

        /// <summary>
        /// Checks to see if the Literal property is set.
        /// </summary>
        internal bool IsSetLiteral() => this.Literal != null;

        /// <summary>
        /// Gets and sets the property Reference. The ARN of a Secrets Manager secret holding
        /// the secret key.
        /// </summary>
        [AWSProperty(Min = 54, Max = 566)]
        public string Reference { get; set; }

        /// <summary>
        /// Checks to see if the Reference property is set.
        /// </summary>
        internal bool IsSetReference() => this.Reference != null;
    }
}
