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
    /// One Eval Criteria and the sampling settings that every evaluator under it shares.
    /// </summary>
    public partial class EvalCriteriaConfig
    {
        /// <summary>
        /// Gets and sets the property EvalCriteriaArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the Eval Criteria, a SageMaker AI hub content resource.
        /// The ARN can end with a version in the form <c>major.minor.patch</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string EvalCriteriaArn { get; set; }

        /// <summary>
        /// Checks to see if the EvalCriteriaArn property is set.
        /// </summary>
        internal bool IsSetEvalCriteriaArn() => this.EvalCriteriaArn != null;

        /// <summary>
        /// Gets and sets the property EvalCriteriaVersion. 
        /// <para>
        /// The version of the Eval Criteria, in the form <c>major.minor.patch</c>. Each part
        /// is 1 to 4 digits.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 5, Max = 14)]
        public string EvalCriteriaVersion { get; set; }

        /// <summary>
        /// Checks to see if the EvalCriteriaVersion property is set.
        /// </summary>
        internal bool IsSetEvalCriteriaVersion() => this.EvalCriteriaVersion != null;

        /// <summary>
        /// Gets and sets the property Sampling. 
        /// <para>
        /// The sampling settings that every evaluator under the Eval Criteria shares.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ModelMonitorSampling Sampling { get; set; }

        /// <summary>
        /// Checks to see if the Sampling property is set.
        /// </summary>
        internal bool IsSetSampling() => this.Sampling != null;
    }
}
