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
    /// Describes the agentic setup of your account in a Region.
    /// </summary>
    public partial class AgenticAccountSetup
    {
        /// <summary>
        /// Gets and sets the property ErrorCode. 
        /// <para>
        /// The reason that the setup failed. This field is returned only when the status is <c>SETUP_FAILED</c>.
        /// The service can add values, so make sure that your code handles values that aren't
        /// in the list of valid values.
        /// </para>
        /// </summary>
        public AgenticAccountSetupErrorCode ErrorCode { get; set; }

        /// <summary>
        /// Checks to see if the ErrorCode property is set.
        /// </summary>
        internal bool IsSetErrorCode() => this.ErrorCode != null;

        /// <summary>
        /// Gets and sets the property ErrorMessage. 
        /// <para>
        /// A description of why the setup failed. This field is returned whenever <c>ErrorCode</c>
        /// is returned.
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
        /// The status of the account setup. The service doesn't currently return <c>FAILED</c>,
        /// <c>UPDATING</c>, or <c>UPDATE_FAILED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AgenticAccountSetupStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
