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
    /// Defines the situation of the synthetic customer, what they're trying to accomplish,
    /// and the result that counts as success.
    /// </summary>
    public partial class SyntheticCustomerScenario
    {
        /// <summary>
        /// Gets and sets the property ExpectedOutcome. 
        /// <para>
        /// The result that counts as a successful test.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string ExpectedOutcome { get; set; }

        /// <summary>
        /// Checks to see if the ExpectedOutcome property is set.
        /// </summary>
        internal bool IsSetExpectedOutcome() => this.ExpectedOutcome != null;

        /// <summary>
        /// Gets and sets the property Goal. 
        /// <para>
        /// What the synthetic customer is trying to accomplish.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string Goal { get; set; }

        /// <summary>
        /// Checks to see if the Goal property is set.
        /// </summary>
        internal bool IsSetGoal() => this.Goal != null;

        /// <summary>
        /// Gets and sets the property InitialQuery. 
        /// <para>
        /// The opening message of the synthetic customer.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 512)]
        public string InitialQuery { get; set; }

        /// <summary>
        /// Checks to see if the InitialQuery property is set.
        /// </summary>
        internal bool IsSetInitialQuery() => this.InitialQuery != null;

        /// <summary>
        /// Gets and sets the property KnownInputs. 
        /// <para>
        /// The information that the synthetic customer knows and provides when asked, such as
        /// a reservation number. You can specify up to 20 inputs.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 20)]
        public List<ScenarioKnownInput> KnownInputs { get; set; } = AWSConfigs.InitializeCollections ? new List<ScenarioKnownInput>() : null;

        /// <summary>
        /// Checks to see if the KnownInputs property is set.
        /// </summary>
        internal bool IsSetKnownInputs() => this.KnownInputs != null && (this.KnownInputs.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the scenario.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property StopConditions. 
        /// <para>
        /// The limits that end the simulation if the expected outcome isn't reached.
        /// </para>
        /// </summary>
        public ScenarioStopConditions StopConditions { get; set; }

        /// <summary>
        /// Checks to see if the StopConditions property is set.
        /// </summary>
        internal bool IsSetStopConditions() => this.StopConditions != null;
    }
}
