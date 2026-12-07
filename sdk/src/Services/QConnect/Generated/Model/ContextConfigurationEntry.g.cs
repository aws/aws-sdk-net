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

namespace Amazon.QConnect.Model
{
    /// <summary>
    /// A single self-contained context source: its destination, fulfillment timing, and fulfillment.
    /// </summary>
    public partial class ContextConfigurationEntry
    {
        /// <summary>
        /// Gets and sets the property DataConfiguration. 
        /// <para>
        /// The timing and the fulfillment method for this context source.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DataConfiguration DataConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the DataConfiguration property is set.
        /// </summary>
        internal bool IsSetDataConfiguration() => this.DataConfiguration != null;

        /// <summary>
        /// Gets and sets the property DestinationConfiguration. 
        /// <para>
        /// The destination that this hydrated context is written to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DestinationConfiguration DestinationConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the DestinationConfiguration property is set.
        /// </summary>
        internal bool IsSetDestinationConfiguration() => this.DestinationConfiguration != null;
    }
}
