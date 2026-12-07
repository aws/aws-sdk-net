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
    /// The journal table configuration for the S3 Metadata configuration.
    /// </summary>
    public partial class JournalTableConfigurationResult
    {
        /// <summary>
        /// Gets and sets the property Error.
        /// </summary>
        public ErrorDetails Error { get; set; }

        /// <summary>
        /// Checks to see if the Error property is set.
        /// </summary>
        internal bool IsSetError() => this.Error != null;

        /// <summary>
        /// Gets and sets the property RecordExpiration. 
        /// <para>
        ///  The journal table record expiration settings for the journal table. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public RecordExpiration RecordExpiration { get; set; }

        /// <summary>
        /// Checks to see if the RecordExpiration property is set.
        /// </summary>
        internal bool IsSetRecordExpiration() => this.RecordExpiration != null;

        /// <summary>
        /// Gets and sets the property TableArn. 
        /// <para>
        ///  The Amazon Resource Name (ARN) for the journal table. 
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
        ///  The name of the journal table. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string TableName { get; set; }

        /// <summary>
        /// Checks to see if the TableName property is set.
        /// </summary>
        internal bool IsSetTableName() => this.TableName != null;

        /// <summary>
        /// Gets and sets the property TableStatus. 
        /// <para>
        ///  The status of the journal table. The status values are: 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>CREATING</c> - The journal table is in the process of being created in the specified
        /// table bucket.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ACTIVE</c> - The journal table has been created successfully, and records are
        /// being delivered to the table. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> - Amazon S3 is unable to create the journal table, or Amazon S3 is
        /// unable to deliver records.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public string TableStatus { get; set; }

        /// <summary>
        /// Checks to see if the TableStatus property is set.
        /// </summary>
        internal bool IsSetTableStatus() => this.TableStatus != null;
    }
}
