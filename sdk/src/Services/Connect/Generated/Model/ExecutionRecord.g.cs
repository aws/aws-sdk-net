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

namespace Amazon.Connect.Model
{
    /// <summary>
    /// Contains information about a test case execution record.
    /// </summary>
    public partial class ExecutionRecord
    {
        /// <summary>
        /// Gets and sets the property ObservationId. 
        /// <para>
        /// The identifier of the execution record.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string ObservationId { get; set; }

        /// <summary>
        /// Checks to see if the ObservationId property is set.
        /// </summary>
        internal bool IsSetObservationId() => this.ObservationId != null;

        /// <summary>
        /// Gets and sets the property Record. 
        /// <para>
        /// The details of the executed record.
        /// </para>
        /// </summary>
        public string Record { get; set; }

        /// <summary>
        /// Checks to see if the Record property is set.
        /// </summary>
        internal bool IsSetRecord() => this.Record != null;

        /// <summary>
        /// Gets and sets the property RecordType. 
        /// <para>
        /// The type of the execution record. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>INITIATION</c> - The test case execution was requested. If the execution couldn't
        /// start, the record includes an error message.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>EXECUTION_START</c> - The test case execution started.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>OBSERVATION</c> - An observation in the test case was evaluated.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>MESSAGE</c> - A message was exchanged during the test, such as a turn between
        /// the synthetic customer and your flow.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>COMPLETION</c> - The test case execution ended. This includes executions that
        /// passed, failed, timed out, or were stopped. The record includes the final status.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public RecordType RecordType { get; set; }

        /// <summary>
        /// Checks to see if the RecordType property is set.
        /// </summary>
        internal bool IsSetRecordType() => this.RecordType != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the action execution.
        /// </para>
        /// </summary>
        public ExecutionRecordStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Timestamp. 
        /// <para>
        /// The timestamp when the action was executed.
        /// </para>
        /// </summary>
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Checks to see if the Timestamp property is set.
        /// </summary>
        internal bool IsSetTimestamp() => this.Timestamp.HasValue;
    }
}
