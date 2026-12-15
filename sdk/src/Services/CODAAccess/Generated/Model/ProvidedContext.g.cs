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

namespace Amazon.CODAAccess.Model
{
    /// <summary>
    /// A context assertion and the context provider that issued it. Pass the two values together
    /// as an entry of <c>ProvidedContexts</c> on AssumeRole, under the same member names.
    /// </summary>
    public partial class ProvidedContext
    {
        /// <summary>
        /// Gets and sets the property ContextAssertion. 
        /// <para>
        /// The signed, opaque assertion. Pass it through unaltered; any change invalidates it.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 8192)]
        public string ContextAssertion { get; set; }

        /// <summary>
        /// Checks to see if the ContextAssertion property is set.
        /// </summary>
        internal bool IsSetContextAssertion() => this.ContextAssertion != null;

        /// <summary>
        /// Gets and sets the property ProviderArn. 
        /// <para>
        /// The ARN of the IAM CODA context provider for STS.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string ProviderArn { get; set; }

        /// <summary>
        /// Checks to see if the ProviderArn property is set.
        /// </summary>
        internal bool IsSetProviderArn() => this.ProviderArn != null;
    }
}
