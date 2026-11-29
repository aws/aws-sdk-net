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
    /// Container for the parameters to the DeleteOmniSlo operation. Deletes an SLO by its
    /// identifier and stops its evaluation. Idempotent: deleting an SLO that has already
    /// been removed succeeds without error. An SLO that alerts reference is refused with
    /// a ConflictException (conflictType RESOURCE_IN_USE) unless force is true. The error
    /// does not name the alerts; ListAlerts with filterCriteria.sloIds lists them. With force,
    /// the alerts are not changed: the SLO's metrics stop being published, so they report
    /// their noData state (NODATA by default) until they are deleted or pointed at another
    /// SLO.
    /// </summary>
    public partial class DeleteOmniSloRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property Force. Delete the SLO even when alerts reference it. Those
        /// alerts go to their noData state. Defaults to false.
        /// </summary>
        public bool? Force { get; set; }

        /// <summary>
        /// Checks to see if the Force property is set.
        /// </summary>
        internal bool IsSetForce() => this.Force.HasValue;

        /// <summary>
        /// Gets and sets the property SloId. The SLO to delete.
        /// </summary>
        [AWSProperty(Required = true, Min = 32, Max = 32)]
        public string SloId { get; set; }

        /// <summary>
        /// Checks to see if the SloId property is set.
        /// </summary>
        internal bool IsSetSloId() => this.SloId != null;

        /// <summary>
        /// Gets and sets the property SpaceId. The unique ID of the space that owns the SLO.
        /// </summary>
        [AWSProperty(Required = true)]
        public string SpaceId { get; set; }

        /// <summary>
        /// Checks to see if the SpaceId property is set.
        /// </summary>
        internal bool IsSetSpaceId() => this.SpaceId != null;
    }
}
