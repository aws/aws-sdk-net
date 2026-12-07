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
    /// Filters for <c>ListCandidates</c>. If you specify more than one filter, a candidate
    /// must match all of them.
    /// </summary>
    public partial class LeaderboardCandidateFilters
    {
        /// <summary>
        /// Gets and sets the property DatasetArn. 
        /// <para>
        /// Returns only the candidates with this dataset. You can specify:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The ARN of a SageMaker hub content document of type <c>DataSet</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The S3 URI of the dataset.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Min = 8, Max = 2048)]
        public string DatasetArn { get; set; }

        /// <summary>
        /// Checks to see if the DatasetArn property is set.
        /// </summary>
        internal bool IsSetDatasetArn() => this.DatasetArn != null;

        /// <summary>
        /// Gets and sets the property EvalCriteriaArn. 
        /// <para>
        /// Returns only the candidates with this evaluation criteria ARN, the ARN of a SageMaker
        /// hub content document of type <c>JsonDoc</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string EvalCriteriaArn { get; set; }

        /// <summary>
        /// Checks to see if the EvalCriteriaArn property is set.
        /// </summary>
        internal bool IsSetEvalCriteriaArn() => this.EvalCriteriaArn != null;
    }
}
