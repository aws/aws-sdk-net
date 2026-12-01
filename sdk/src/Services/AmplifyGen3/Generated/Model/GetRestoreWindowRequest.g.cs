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

namespace Amazon.AmplifyGen3.Model
{
    /// <summary>
    /// Container for the parameters to the GetRestoreWindow operation. Returns the point-in-time
    /// restore window for the production branch. The window is the range of times that you
    /// can specify in a RestoreBranch request. The latest restorable time advances continuously.
    /// If no restore window is available yet, for example because the production branch has
    /// no completed deployment, the response omits both times.
    /// </summary>
    public partial class GetRestoreWindowRequest : AmazonAmplifyGen3Request
    {
        /// <summary>
        /// Gets and sets the property BranchArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the production branch of the Production environment.
        /// Other branches can't be restored.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string BranchArn { get; set; }

        /// <summary>
        /// Checks to see if the BranchArn property is set.
        /// </summary>
        internal bool IsSetBranchArn() => this.BranchArn != null;
    }
}
