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

namespace Amazon.IdentityManagement.Model
{
    /// <summary>
    /// Names a service-owned template definition and carries only the values that definition
    /// leaves open.
    /// 
    ///  
    /// <para>
    /// This data type is used as a request parameter in the <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_CreateWorkloadIdentityTemplate.html">CreateWorkloadIdentityTemplate</a>
    /// operation, where supplying it selects the template definition mode. In that mode the
    /// service renders <c>PathPattern</c> and <c>AttestationPolicy</c> from the definition,
    /// so you author neither.
    /// </para>
    ///  
    /// <para>
    /// There is no <c>Tags</c> member here. Tags are the request's top-level <c>Tags</c>
    /// parameter in both modes, as on every other create operation, so a definition carries
    /// only the values it leaves open and <c>ReplacementValues</c> is never a channel for
    /// tags.
    /// </para>
    /// </summary>
    public partial class WorkloadIdentityTemplateDefinitionType
    {
        /// <summary>
        /// Gets and sets the property ReplacementValues. 
        /// <para>
        /// The values the definition leaves open, keyed by the name the definition gives each
        /// one.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 30)]
        public Dictionary<string, WorkloadIdentityReplacementValueEntry> ReplacementValues { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, WorkloadIdentityReplacementValueEntry>() : null;

        /// <summary>
        /// Checks to see if the ReplacementValues property is set.
        /// </summary>
        internal bool IsSetReplacementValues() => this.ReplacementValues != null && (this.ReplacementValues.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TemplateDefinitionArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the service-owned template definition to render
        /// from.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string TemplateDefinitionArn { get; set; }

        /// <summary>
        /// Checks to see if the TemplateDefinitionArn property is set.
        /// </summary>
        internal bool IsSetTemplateDefinitionArn() => this.TemplateDefinitionArn != null;
    }
}
