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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// Container for the parameters to the ListPackageDecisions operation. Lists the package
    /// decisions made for the calling account, newest first by completedAt. Decisions are
    /// retained for 45 days.
    /// </summary>
    public partial class ListPackageDecisionsRequest : AmazonContinuumRequest
    {
        /// <summary>
        /// Gets and sets the property CompletedAfter. 
        /// <para>
        /// Only return decisions completed at or after this time.
        /// </para>
        /// </summary>
        public DateTime? CompletedAfter { get; set; }

        /// <summary>
        /// Checks to see if the CompletedAfter property is set.
        /// </summary>
        internal bool IsSetCompletedAfter() => this.CompletedAfter.HasValue;

        /// <summary>
        /// Gets and sets the property CompletedBefore. 
        /// <para>
        /// Only return decisions completed before this time.
        /// </para>
        /// </summary>
        public DateTime? CompletedBefore { get; set; }

        /// <summary>
        /// Checks to see if the CompletedBefore property is set.
        /// </summary>
        internal bool IsSetCompletedBefore() => this.CompletedBefore.HasValue;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// The maximum number of decisions to return, from 1 to 100.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The token returned by a previous call, to get the next page of decisions.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;
    }
}
