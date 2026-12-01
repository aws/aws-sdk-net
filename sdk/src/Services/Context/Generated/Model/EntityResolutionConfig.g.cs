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

namespace Amazon.Context.Model
{
    /// <summary>
    /// Specifies whether AWS Context resolves duplicate entities in an agent context after
    /// ingestion (offline entity resolution), which produces merge suggestions in the curation
    /// queue. Also controls grounding the resource's AWS Glue Data Catalog tables in its
    /// ontologies. Merged member-wise on Update.
    /// </summary>
    public partial class EntityResolutionConfig
    {
        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Specifies whether entity resolution and AWS Glue Data Catalog grounding run. A resource
        /// that has never set it reads ENABLED. DISABLED stops new runs. A run already started
        /// finishes its current step, and a grounding pass that spans several steps stops at
        /// the next one.
        /// </para>
        /// </summary>
        public EntityResolutionStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
