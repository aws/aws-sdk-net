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
    /// Describes an agentic connector that the service couldn't return.
    /// </summary>
    public partial class AgenticConnectorError
    {
        /// <summary>
        /// Gets and sets the property AgenticConnectorId. 
        /// <para>
        /// The identifier of the connector.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 10, Max = 64)]
        public string AgenticConnectorId { get; set; }

        /// <summary>
        /// Checks to see if the AgenticConnectorId property is set.
        /// </summary>
        internal bool IsSetAgenticConnectorId() => this.AgenticConnectorId != null;

        /// <summary>
        /// Gets and sets the property ErrorCode. 
        /// <para>
        /// The reason that the service couldn't return the item. <c>NOT_FOUND</c> indicates that
        /// the item doesn't exist or isn't available to your account.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AgenticConnectorErrorCode ErrorCode { get; set; }

        /// <summary>
        /// Checks to see if the ErrorCode property is set.
        /// </summary>
        internal bool IsSetErrorCode() => this.ErrorCode != null;

        /// <summary>
        /// Gets and sets the property Message. 
        /// <para>
        /// A description of the error.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string Message { get; set; }

        /// <summary>
        /// Checks to see if the Message property is set.
        /// </summary>
        internal bool IsSetMessage() => this.Message != null;
    }
}
