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

namespace Amazon.WorkSpaces.Model
{
    /// <summary>
    /// Describes the current health of the agent on a WorkSpace, as the agent reports it.
    /// </summary>
    public partial class AgenticRuntimeState
    {
        /// <summary>
        /// Gets and sets the property ErrorCode. 
        /// <para>
        /// The check or operation that set the agent's health status. This field isn't returned
        /// when the health status is <c>AVAILABLE</c>, and might not be returned for other statuses.
        /// The service can add values, so make sure that your code handles values that aren't
        /// in the list of valid values.
        /// </para>
        /// </summary>
        public AgenticRuntimeErrorCode ErrorCode { get; set; }

        /// <summary>
        /// Checks to see if the ErrorCode property is set.
        /// </summary>
        internal bool IsSetErrorCode() => this.ErrorCode != null;

        /// <summary>
        /// Gets and sets the property ErrorMessage. 
        /// <para>
        /// A description of the agent's health status. This field isn't returned when the health
        /// status is <c>AVAILABLE</c>. It's returned for every other status, even when <c>ErrorCode</c>
        /// isn't returned.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Checks to see if the ErrorMessage property is set.
        /// </summary>
        internal bool IsSetErrorMessage() => this.ErrorMessage != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The health of the agent. <c>UNKNOWN</c> indicates that the service couldn't determine
        /// the agent's health, for example, because the WorkSpace isn't running.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AgenticRuntimeStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
