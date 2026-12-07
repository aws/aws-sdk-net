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
    /// The target that an experiment tests. Each run specifies the version of the target
    /// it tests.
    /// </summary>
    public partial class ExperimentTarget
    {
        /// <summary>
        /// Gets and sets the property Definition. The kind of target and its identity. Cannot
        /// be changed after the experiment is created.
        /// </summary>
        [AWSProperty(Required = true)]
        public TargetDefinition Definition { get; set; }

        /// <summary>
        /// Checks to see if the Definition property is set.
        /// </summary>
        internal bool IsSetDefinition() => this.Definition != null;

        /// <summary>
        /// Gets and sets the property Environment. The environment the target runs in, for example
        /// beta or prod. Copied, with serviceName, into every case and run record.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Environment { get; set; }

        /// <summary>
        /// Checks to see if the Environment property is set.
        /// </summary>
        internal bool IsSetEnvironment() => this.Environment != null;

        /// <summary>
        /// Gets and sets the property Name. A display name for the target.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property ServiceName. The service.name of the target's spans. Copied,
        /// with environment, into every case and run record. Control characters, apostrophes
        /// and backslashes are not allowed, because this value and environment are matched against
        /// span attributes and interpolated into telemetry query filters.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string ServiceName { get; set; }

        /// <summary>
        /// Checks to see if the ServiceName property is set.
        /// </summary>
        internal bool IsSetServiceName() => this.ServiceName != null;
    }
}
