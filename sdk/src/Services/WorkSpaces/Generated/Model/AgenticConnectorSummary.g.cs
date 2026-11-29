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
    /// Summary information about an agentic connector.
    /// </summary>
    public partial class AgenticConnectorSummary
    {
        /// <summary>
        /// Gets and sets the property ActivationStatus. 
        /// <para>
        /// The activation status of the connector for your account:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ACTIVATED</c> – You activated the connector.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DEACTIVATED</c> – You deactivated the connector.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PENDING</c> – The service is activating the connector.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PENDING_DELETE</c> – The service is deactivating the connector.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ACTIVATION_ERROR</c> – The service couldn't activate the connector.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DEACTIVATION_ERROR</c> – The service couldn't deactivate the connector.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public AgenticConnectorActivationStatus ActivationStatus { get; set; }

        /// <summary>
        /// Checks to see if the ActivationStatus property is set.
        /// </summary>
        internal bool IsSetActivationStatus() => this.ActivationStatus != null;

        /// <summary>
        /// Gets and sets the property AuthType. 
        /// <para>
        /// How the connector authenticates:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>OAUTH</c> – The connector uses OAuth.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>API_KEY</c> – The connector uses an API key.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>NONE</c> – The connector doesn't require authentication.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public AgenticConnectorAuthType AuthType { get; set; }

        /// <summary>
        /// Checks to see if the AuthType property is set.
        /// </summary>
        internal bool IsSetAuthType() => this.AuthType != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description of the connector.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 255)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The identifier of the connector.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 10, Max = 64)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the connector.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property ServerType. 
        /// <para>
        /// Where the connector's server runs:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>HOSTED</c> – The server is accessed through a URL.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>LOCAL</c> – The server runs on the WorkSpace.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public AgenticConnectorServerType ServerType { get; set; }

        /// <summary>
        /// Checks to see if the ServerType property is set.
        /// </summary>
        internal bool IsSetServerType() => this.ServerType != null;
    }
}
