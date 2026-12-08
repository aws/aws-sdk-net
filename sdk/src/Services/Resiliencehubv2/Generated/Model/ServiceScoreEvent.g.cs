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

namespace Amazon.Resiliencehubv2.Model
{
    /// <summary>
    /// Contains a change in the resilience score of a service and its cause.
    /// </summary>
    public partial class ServiceScoreEvent
    {
        /// <summary>
        /// Gets and sets the property Band. 
        /// <para>
        /// The band of the score after the change.
        /// </para>
        /// </summary>
        public ScoreBand Band { get; set; }

        /// <summary>
        /// Checks to see if the Band property is set.
        /// </summary>
        internal bool IsSetBand() => this.Band != null;

        /// <summary>
        /// Gets and sets the property EventDetails. 
        /// <para>
        /// The title and description of the event.
        /// </para>
        /// </summary>
        public ServiceScoreEventDetails EventDetails { get; set; }

        /// <summary>
        /// Checks to see if the EventDetails property is set.
        /// </summary>
        internal bool IsSetEventDetails() => this.EventDetails != null;

        /// <summary>
        /// Gets and sets the property EventId. 
        /// <para>
        /// The unique identifier of the event.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 36, Max = 36)]
        public string EventId { get; set; }

        /// <summary>
        /// Checks to see if the EventId property is set.
        /// </summary>
        internal bool IsSetEventId() => this.EventId != null;

        /// <summary>
        /// Gets and sets the property EventType. 
        /// <para>
        /// The type of the event.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ServiceScoreEventType EventType { get; set; }

        /// <summary>
        /// Checks to see if the EventType property is set.
        /// </summary>
        internal bool IsSetEventType() => this.EventType != null;

        /// <summary>
        /// Gets and sets the property NewScore. 
        /// <para>
        /// The score of the service after the change.
        /// </para>
        /// </summary>
        public double? NewScore { get; set; }

        /// <summary>
        /// Checks to see if the NewScore property is set.
        /// </summary>
        internal bool IsSetNewScore() => this.NewScore.HasValue;

        /// <summary>
        /// Gets and sets the property OldScore. 
        /// <para>
        /// The score of the service before the change.
        /// </para>
        /// </summary>
        public double? OldScore { get; set; }

        /// <summary>
        /// Checks to see if the OldScore property is set.
        /// </summary>
        internal bool IsSetOldScore() => this.OldScore.HasValue;

        /// <summary>
        /// Gets and sets the property ServiceArn. 
        /// <para>
        /// The ARN of the service the event belongs to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 31)]
        public string ServiceArn { get; set; }

        /// <summary>
        /// Checks to see if the ServiceArn property is set.
        /// </summary>
        internal bool IsSetServiceArn() => this.ServiceArn != null;

        /// <summary>
        /// Gets and sets the property Timestamp. 
        /// <para>
        /// The timestamp of the event.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Checks to see if the Timestamp property is set.
        /// </summary>
        internal bool IsSetTimestamp() => this.Timestamp.HasValue;
    }
}
