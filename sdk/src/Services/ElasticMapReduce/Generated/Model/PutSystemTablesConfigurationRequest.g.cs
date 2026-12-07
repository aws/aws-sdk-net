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

namespace Amazon.ElasticMapReduce.Model
{
    /// <summary>
    /// Container for the parameters to the PutSystemTablesConfiguration operation. Enables
    /// or disables system tables for one or more Amazon EMR platforms in your account in
    /// the current Region. System tables store Amazon EMR operational data as Apache Iceberg
    /// tables in Amazon S3 Tables in your account. For each platform in the request, the
    /// operation replaces that platform's system tables configuration; platforms that you
    /// don't specify are unchanged. The operation isn't atomic across platforms: if it returns
    /// an error, some of the platforms in the request might already be updated. Call <c>GetSystemTablesConfiguration</c>
    /// to see the current configuration of each platform before you retry. Tables are set
    /// up asynchronously: a table that you enable reports <c>PROVISIONING</c> until it is
    /// ready. Use <c>GetSystemTablesConfiguration</c> to check its status. If the storage
    /// for your system tables is still transitioning after a recent deletion, the operation
    /// returns a <c>ConflictException</c>. Wait a few minutes and retry.
    /// </summary>
    public partial class PutSystemTablesConfigurationRequest : AmazonElasticMapReduceRequest
    {
        /// <summary>
        /// Gets and sets the property Platforms. 
        /// <para>
        /// The system tables configuration to apply to each platform. Specify each platform at
        /// most once.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 4)]
        public List<SystemTablesConfiguration> Platforms { get; set; } = AWSConfigs.InitializeCollections ? new List<SystemTablesConfiguration>() : null;

        /// <summary>
        /// Checks to see if the Platforms property is set.
        /// </summary>
        internal bool IsSetPlatforms() => this.Platforms != null && (this.Platforms.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
