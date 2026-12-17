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

namespace Amazon.ConnectCases.Model
{
    /// <summary>
    /// Object to store configuration of layouts associated to the template.
    /// </summary>
    public partial class LayoutConfiguration
    {
        /// <summary>
        /// Gets and sets the property DefaultLayout. 
        /// <para>
        ///  Unique identifier of a layout. In a request, provide <c>defaultLayout</c> or <c>defaultLayoutName</c>,
        /// not both.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 500)]
        public string DefaultLayout { get; set; }

        /// <summary>
        /// Checks to see if the DefaultLayout property is set.
        /// </summary>
        internal bool IsSetDefaultLayout() => this.DefaultLayout != null;

        /// <summary>
        /// Gets and sets the property DefaultLayoutName. 
        /// <para>
        /// The name of the default layout. In a request, you can provide <c>defaultLayoutName</c>
        /// instead of <c>defaultLayout</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public string DefaultLayoutName { get; set; }

        /// <summary>
        /// Checks to see if the DefaultLayoutName property is set.
        /// </summary>
        internal bool IsSetDefaultLayoutName() => this.DefaultLayoutName != null;
    }
}
