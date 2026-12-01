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

namespace Amazon.Context.Model
{
    /// <summary>
    /// The part of the data source that a connection ingests, as a list of resource selectors.
    /// If you omit it or the list is empty, the connection ingests the whole data source.
    /// 
    ///  
    /// <para>
    /// For a <c>GLUE_DATA_CATALOG</c> connection, a selector can name the service whose resources
    /// it selects with a <c>glueService</c> segment, placed directly after the <c>glueCatalog</c>
    /// segment, or first if the selector names no <c>glueCatalog</c>. For example, <c>[{glueCatalog:
    /// C}, {glueService: SAGEMAKER_AI}]</c> selects every SageMaker AI resource in catalog
    /// <c>C</c>, including resources created later, and <c>[{glueCatalog: C}, {glueService:
    /// REDSHIFT}, {redshiftNamespace: N}]</c> selects only namespace <c>N</c>. A selector
    /// without <c>glueService</c> keeps its usual meaning, and one scope can combine selectors
    /// for different services. For the segment values, see <c>PathSegment</c>.
    /// </para>
    /// </summary>
    public partial class DataSourceScope
    {
        /// <summary>
        /// Gets and sets the property Selectors. 
        /// <para>
        /// The selectors describing which parts of the data source are in scope.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public List<ResourceSelector> Selectors { get; set; } = AWSConfigs.InitializeCollections ? new List<ResourceSelector>() : null;

        /// <summary>
        /// Checks to see if the Selectors property is set.
        /// </summary>
        internal bool IsSetSelectors() => this.Selectors != null && (this.Selectors.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
