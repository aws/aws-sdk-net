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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// A decision declared on a control or requirement in a project, with its justification
    /// and attribution.
    /// </summary>
    public partial class StatusOverride
    {
        /// <summary>
        /// Gets and sets the property DeclaredAt. 
        /// <para>
        /// The time when the decision was declared. AWS Assurance sets this value and updates
        /// it each time you declare the decision again.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? DeclaredAt { get; set; }

        /// <summary>
        /// Checks to see if the DeclaredAt property is set.
        /// </summary>
        internal bool IsSetDeclaredAt() => this.DeclaredAt.HasValue;

        /// <summary>
        /// Gets and sets the property DeclaredBy. 
        /// <para>
        /// The principal who declared the decision. If you sign in through AWS IAM Identity Center,
        /// this is your user identifier. Otherwise, it's the ARN of the AWS Identity and Access
        /// Management (IAM) principal that you used to make the request.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string DeclaredBy { get; set; }

        /// <summary>
        /// Checks to see if the DeclaredBy property is set.
        /// </summary>
        internal bool IsSetDeclaredBy() => this.DeclaredBy != null;

        /// <summary>
        /// Gets and sets the property Justification. 
        /// <para>
        /// The justification supplied with the decision.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 1024)]
        public string Justification { get; set; }

        /// <summary>
        /// Checks to see if the Justification property is set.
        /// </summary>
        internal bool IsSetJustification() => this.Justification != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The decision.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public StatusOverrideType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
