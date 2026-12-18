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

namespace Amazon.SageMaker.Model
{
    /// <summary>
    /// A limit on the number of cluster nodes of one instance type that a job can use.
    /// </summary>
    public partial class AIRecommendationNodeLimit
    {
        /// <summary>
        /// Gets and sets the property MaxNodes. 
        /// <para>
        /// The maximum number of nodes that the job can use at one time.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public int? MaxNodes { get; set; }

        /// <summary>
        /// Checks to see if the MaxNodes property is set.
        /// </summary>
        internal bool IsSetMaxNodes() => this.MaxNodes.HasValue;

        /// <summary>
        /// Gets and sets the property Selector. 
        /// <para>
        /// The cluster nodes that the limit applies to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AIRecommendationNodeSelector Selector { get; set; }

        /// <summary>
        /// Checks to see if the Selector property is set.
        /// </summary>
        internal bool IsSetSelector() => this.Selector != null;
    }
}
