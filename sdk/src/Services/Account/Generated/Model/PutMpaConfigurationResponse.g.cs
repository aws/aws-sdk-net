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

namespace Amazon.Account.Model
{
    /// <summary>
    /// This is the response object from the PutMpaConfiguration operation.
    /// </summary>
    public partial class PutMpaConfigurationResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CurrentTeamSessionArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the approval session for the currently associated
        /// team. This member is present only when you change an existing team.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string CurrentTeamSessionArn { get; set; }

        /// <summary>
        /// Checks to see if the CurrentTeamSessionArn property is set.
        /// </summary>
        internal bool IsSetCurrentTeamSessionArn() => this.CurrentTeamSessionArn != null;

        /// <summary>
        /// Gets and sets the property NewTeamSessionArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the approval session for the new team.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string NewTeamSessionArn { get; set; }

        /// <summary>
        /// Checks to see if the NewTeamSessionArn property is set.
        /// </summary>
        internal bool IsSetNewTeamSessionArn() => this.NewTeamSessionArn != null;
    }
}
