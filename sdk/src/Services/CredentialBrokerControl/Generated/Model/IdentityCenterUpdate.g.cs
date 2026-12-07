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

namespace Amazon.CredentialBrokerControl.Model
{
    /// <summary>
    /// Union describing the Identity Center action to take during UpdateCredentialProviderPool.
    /// Omit the field entirely to preserve the existing binding (no-op).
    /// </summary>
    public partial class IdentityCenterUpdate
    {
        /// <summary>
        /// Gets and sets the property Associate. 
        /// <para>
        /// Associate Identity Center with the pool using the provided configuration.
        /// </para>
        /// </summary>
        public IdentityCenterConfiguration Associate { get; set; }

        /// <summary>
        /// Checks to see if the Associate property is set.
        /// </summary>
        internal bool IsSetAssociate() => this.Associate != null;

        /// <summary>
        /// Gets and sets the property Disassociate. 
        /// <para>
        /// Disassociate Identity Center from the pool. The existing application is deleted.
        /// </para>
        /// </summary>
        public Unit Disassociate { get; set; }

        /// <summary>
        /// Checks to see if the Disassociate property is set.
        /// </summary>
        internal bool IsSetDisassociate() => this.Disassociate != null;
    }
}
