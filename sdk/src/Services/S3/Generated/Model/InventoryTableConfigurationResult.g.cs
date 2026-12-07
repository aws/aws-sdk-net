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

namespace Amazon.S3.Model
{
    /// <summary>
    /// The inventory table configuration for an S3 Metadata configuration.
    /// </summary>
    public partial class InventoryTableConfigurationResult
    {
        /// <summary>
        /// Gets and sets the property ConfigurationState. 
        /// <para>
        ///  The configuration state of the inventory table, indicating whether the inventory
        /// table is enabled or disabled. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public InventoryConfigurationState ConfigurationState { get; set; }

        /// <summary>
        /// Checks to see if the ConfigurationState property is set.
        /// </summary>
        internal bool IsSetConfigurationState() => this.ConfigurationState != null;

        /// <summary>
        /// Gets and sets the property Error.
        /// </summary>
        public ErrorDetails Error { get; set; }

        /// <summary>
        /// Checks to see if the Error property is set.
        /// </summary>
        internal bool IsSetError() => this.Error != null;

        /// <summary>
        /// Gets and sets the property TableArn. 
        /// <para>
        ///  The Amazon Resource Name (ARN) for the inventory table. 
        /// </para>
        /// </summary>
        public string TableArn { get; set; }

        /// <summary>
        /// Checks to see if the TableArn property is set.
        /// </summary>
        internal bool IsSetTableArn() => this.TableArn != null;

        /// <summary>
        /// Gets and sets the property TableName. 
        /// <para>
        ///  The name of the inventory table. 
        /// </para>
        /// </summary>
        public string TableName { get; set; }

        /// <summary>
        /// Checks to see if the TableName property is set.
        /// </summary>
        internal bool IsSetTableName() => this.TableName != null;

        /// <summary>
        /// Gets and sets the property TableStatus. 
        /// <para>
        ///  The status of the inventory table. The status values are: 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>CREATING</c> - The inventory table is in the process of being created in the specified
        /// Amazon Web Services managed table bucket.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>BACKFILLING</c> - The inventory table is in the process of being backfilled. When
        /// you enable the inventory table for your metadata configuration, the table goes through
        /// a process known as backfilling, during which Amazon S3 scans your general purpose
        /// bucket to retrieve the initial metadata for all objects in the bucket. Depending on
        /// the number of objects in your bucket, this process can take several hours. When the
        /// backfilling process is finished, the status of your inventory table changes from <c>BACKFILLING</c>
        /// to <c>ACTIVE</c>. After backfilling is completed, updates to your objects are reflected
        /// in the inventory table within one hour.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ACTIVE</c> - The inventory table has been created successfully, and records are
        /// being delivered to the table. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> - Amazon S3 is unable to create the inventory table, or Amazon S3 is
        /// unable to deliver records.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public string TableStatus { get; set; }

        /// <summary>
        /// Checks to see if the TableStatus property is set.
        /// </summary>
        internal bool IsSetTableStatus() => this.TableStatus != null;
    }
}
