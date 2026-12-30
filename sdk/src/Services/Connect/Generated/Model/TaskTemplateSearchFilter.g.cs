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

namespace Amazon.Connect.Model
{
    /// <summary>
    /// Filters to be applied to search results.
    /// </summary>
    public partial class TaskTemplateSearchFilter
    {
        /// <summary>
        /// Gets and sets the property AttributeFilter.
        /// </summary>
        public ControlPlaneAttributeFilter AttributeFilter { get; set; }

        /// <summary>
        /// Checks to see if the AttributeFilter property is set.
        /// </summary>
        internal bool IsSetAttributeFilter() => this.AttributeFilter != null;

        /// <summary>
        /// Gets and sets the property TaskTemplateAttributeFilter. 
        /// <para>
        /// An object that can be used to specify Tag conditions inside the <c>SearchFilter</c>.
        /// </para>
        ///  
        /// <para>
        /// This accepts an <c>OR</c> of <c>AND</c> input, expressed as a list of lists, where:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The top level list specifies conditions that need to be applied with <c>OR</c> operator.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The inner list specifies conditions that need to be applied with <c>AND</c> operator.
        /// </para>
        ///  </li> </ul> <note> 
        /// <para>
        /// Only one of <c>AttributeFilter</c> or <c>TaskTemplateAttributeFilter</c> can be specified
        /// in the <c>SearchFilter</c>. A combination of both is not supported.
        /// </para>
        ///  </note>
        /// </summary>
        public TaskTemplateAttributeFilter TaskTemplateAttributeFilter { get; set; }

        /// <summary>
        /// Checks to see if the TaskTemplateAttributeFilter property is set.
        /// </summary>
        internal bool IsSetTaskTemplateAttributeFilter() => this.TaskTemplateAttributeFilter != null;
    }
}
