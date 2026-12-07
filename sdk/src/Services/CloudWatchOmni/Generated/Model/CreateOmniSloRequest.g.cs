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
    /// Container for the parameters to the CreateOmniSlo operation. Creates a service level
    /// objective (SLO) within a space. The SLO measures a service against a reliability target
    /// over a time window.
    /// </summary>
    public partial class CreateOmniSloRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. Idempotency token for safe retries. Retrying
        /// with the same token returns the original SLO instead of creating a duplicate.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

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
        /// Gets and sets the property Name. The display name of the SLO. Not unique within a
        /// space; the sloId returned in the response identifies the SLO.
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
        /// Gets and sets the property ServiceAttributes. The service the SLO is about. Descriptive
        /// only: it is not checked against the SLI and never used for authorization.
        /// </summary>
        [AWSProperty(Required = true)]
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
        /// Gets and sets the property SpaceId. The unique ID of the space to create the SLO in.
        /// </summary>
        [AWSProperty(Required = true)]
        public string SpaceId { get; set; }

        /// <summary>
        /// Checks to see if the SpaceId property is set.
        /// </summary>
        internal bool IsSetSpaceId() => this.SpaceId != null;

        /// <summary>
        /// Gets and sets the property Tags. The tags to associate with the SLO.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
