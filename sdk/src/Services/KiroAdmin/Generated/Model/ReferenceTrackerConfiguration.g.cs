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

namespace Amazon.KiroAdmin.Model
{
    /// <summary>
    /// The configuration for code suggestions that match publicly available code.
    /// </summary>
    public partial class ReferenceTrackerConfiguration
    {
        /// <summary>
        /// Gets and sets the property RecommendationsWithReferences. Whether Kiro returns code
        /// suggestions that match public code and include a reference to it. - `ALLOW` - Return
        /// these suggestions, with their references. - `BLOCK` - Don't return these suggestions.
        /// </summary>
        [AWSProperty(Required = true)]
        public RecommendationsWithReferencesPreference RecommendationsWithReferences { get; set; }

        /// <summary>
        /// Checks to see if the RecommendationsWithReferences property is set.
        /// </summary>
        internal bool IsSetRecommendationsWithReferences() => this.RecommendationsWithReferences != null;
    }
}
