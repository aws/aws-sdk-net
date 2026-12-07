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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// A service level objective: a reliability target for a service, measured over a time
    /// window, for example 99.9 percent of checkout requests succeed over a rolling 30 days.
    /// </summary>
    public partial class OmniSlo
    {
        /// <summary>
        /// Gets and sets the property AccountId. The AWS account ID that owns the SLO.
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 12)]
        public string AccountId { get; set; }

        /// <summary>
        /// Checks to see if the AccountId property is set.
        /// </summary>
        internal bool IsSetAccountId() => this.AccountId != null;

        /// <summary>
        /// Gets and sets the property Description. An optional description of the SLO.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Name. The display name of the SLO.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Objective. The reliability target, the warning threshold
        /// and the window the target is measured over.
        /// </summary>
        [AWSProperty(Required = true)]
        public SloObjective Objective { get; set; }

        /// <summary>
        /// Checks to see if the Objective property is set.
        /// </summary>
        internal bool IsSetObjective() => this.Objective != null;

        /// <summary>
        /// Gets and sets the property Revision. Increments when the SLI changes, including its
        /// period length. Marks the point at which the window totals restarted.
        /// </summary>
        [AWSProperty(Required = true)]
        public int? Revision { get; set; }

        /// <summary>
        /// Checks to see if the Revision property is set.
        /// </summary>
        internal bool IsSetRevision() => this.Revision.HasValue;

        /// <summary>
        /// Gets and sets the property ServiceAttributes. The service the SLO is about. Absent
        /// when the SLO has none. Descriptive only: never used for authorization.
        /// </summary>
        public SloServiceAttributes ServiceAttributes { get; set; }

        /// <summary>
        /// Checks to see if the ServiceAttributes property is set.
        /// </summary>
        internal bool IsSetServiceAttributes() => this.ServiceAttributes != null;

        /// <summary>
        /// Gets and sets the property Sli. What the SLO measures.
        /// </summary>
        [AWSProperty(Required = true)]
        public Sli Sli { get; set; }

        /// <summary>
        /// Checks to see if the Sli property is set.
        /// </summary>
        internal bool IsSetSli() => this.Sli != null;

        /// <summary>
        /// Gets and sets the property SloArn. The Amazon Resource Name (ARN) of the SLO.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string SloArn { get; set; }

        /// <summary>
        /// Checks to see if the SloArn property is set.
        /// </summary>
        internal bool IsSetSloArn() => this.SloArn != null;

        /// <summary>
        /// Gets and sets the property SloId. The stable identifier of the SLO, used to address
        /// it in every operation.
        /// </summary>
        [AWSProperty(Required = true, Min = 32, Max = 32)]
        public string SloId { get; set; }

        /// <summary>
        /// Checks to see if the SloId property is set.
        /// </summary>
        internal bool IsSetSloId() => this.SloId != null;

        /// <summary>
        /// Gets and sets the property SpaceId. The ID of the space that owns the SLO.
        /// </summary>
        [AWSProperty(Required = true)]
        public string SpaceId { get; set; }

        /// <summary>
        /// Checks to see if the SpaceId property is set.
        /// </summary>
        internal bool IsSetSpaceId() => this.SpaceId != null;

        /// <summary>
        /// Gets and sets the property State. The current state of the SLO. Read-only and system-managed.
        /// Absent when the SLO has not been evaluated yet.
        /// </summary>
        public SloStateInfo State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. The timestamp when the SLO was last updated.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
