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

namespace Amazon.ObservabilityAdmin.Model
{
    /// <summary>
    /// Specifies the tag keys to include in the flow log records for one resource type.
    /// The <c>ResourceType</c> field identifies the resource type, and the <c>TagKeys</c>
    /// field lists the tag keys whose values are included.
    /// </summary>
    public partial class VPCFlowLogTagFieldSpecification
    {
        /// <summary>
        /// Gets and sets the property ResourceType. 
        /// <para>
        ///  Specify the resource type whose tags are included in the flow log records. Each resource
        /// type can appear only once. Valid values are the following: 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>network-interface</c> - Used for <c>${interface-tag}</c> and <c>${interface-tag-2}</c>.
        /// 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>instance</c> - Used for <c>${instance-tag}</c> and <c>${instance-tag-2}</c>. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>auto-scaling-group</c> - Used for <c>${asg-tag}</c> and <c>${asg-tag-2}</c>. 
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public VPCFlowLogTagFieldResourceType ResourceType { get; set; }

        /// <summary>
        /// Checks to see if the ResourceType property is set.
        /// </summary>
        internal bool IsSetResourceType() => this.ResourceType != null;

        /// <summary>
        /// Gets and sets the property TagKeys. 
        /// <para>
        ///  Specify one or two tag keys whose values are included in the flow log records. The
        /// first key populates the first tag field of the resource type, for example <c>${instance-tag}</c>.
        /// The second key populates the second tag field, for example <c>${instance-tag-2}</c>.
        /// 
        /// </para>
        ///  
        /// <para>
        ///  The number of keys must equal the number of tag fields for the resource type in <c>LogFormat</c>.
        /// You can use the second tag field only together with the first. Each key must be unique
        /// within the entry. 
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2)]
        public List<string> TagKeys { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the TagKeys property is set.
        /// </summary>
        internal bool IsSetTagKeys() => this.TagKeys != null && (this.TagKeys.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
