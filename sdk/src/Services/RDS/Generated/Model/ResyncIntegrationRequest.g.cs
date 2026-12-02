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

namespace Amazon.RDS.Model
{
    /// <summary>
    /// Container for the parameters to the ResyncIntegration operation. Resynchronizes the
    /// data in an integration with an Amazon S3 Tables target. You can resynchronize all
    /// tables in the integration, or specify individual tables to resynchronize.
    /// </summary>
    public partial class ResyncIntegrationRequest : AmazonRDSRequest
    {
        /// <summary>
        /// Gets and sets the property FullResync. 
        /// <para>
        /// Specifies whether to resynchronize all tables in the integration. Specify either <c>FullResync</c>
        /// or <c>Tables</c>, but not both.
        /// </para>
        /// </summary>
        public bool? FullResync { get; set; }

        /// <summary>
        /// Checks to see if the FullResync property is set.
        /// </summary>
        internal bool IsSetFullResync() => this.FullResync.HasValue;

        /// <summary>
        /// Gets and sets the property IntegrationIdentifier. 
        /// <para>
        /// The unique identifier of the integration to resynchronize.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string IntegrationIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the IntegrationIdentifier property is set.
        /// </summary>
        internal bool IsSetIntegrationIdentifier() => this.IntegrationIdentifier != null;

        /// <summary>
        /// Gets and sets the property Tables. 
        /// <para>
        /// The tables to resynchronize. Each entry is <c>database.schema.table</c>, <c>database.schema.*</c>,
        /// or <c>database.*.*</c>. You can specify up to 99 entries. Specify either <c>Tables</c>
        /// or <c>FullResync</c>, but not both.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public List<string> Tables { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Tables property is set.
        /// </summary>
        internal bool IsSetTables() => this.Tables != null && (this.Tables.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
