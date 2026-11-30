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
    /// Contains the configuration of an AI-driven synthetic customer that you use to simulate
    /// the customer side of a test case.
    /// </summary>
    public partial class SyntheticCustomerConfiguration
    {
        /// <summary>
        /// Gets and sets the property Enabled. 
        /// <para>
        /// Specifies whether the test case runs with the AI-driven synthetic customer. If you
        /// set this to <c>true</c>, the synthetic customer interacts with your flow, and you
        /// must include a <c>Persona</c> with a <c>Name</c>, and a <c>Scenario</c> with a <c>Name</c>,
        /// <c>Goal</c>, and <c>ExpectedOutcome</c>, before you publish the test case. If you
        /// set this to <c>false</c>, the test case runs from its observations. Your <c>Persona</c>
        /// and <c>Scenario</c> remain part of the test case, so you can turn the synthetic customer
        /// back on later, but they aren't used in the test.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Checks to see if the Enabled property is set.
        /// </summary>
        internal bool IsSetEnabled() => this.Enabled.HasValue;

        /// <summary>
        /// Gets and sets the property Persona. 
        /// <para>
        /// Who the synthetic customer is.
        /// </para>
        /// </summary>
        public SyntheticCustomerPersona Persona { get; set; }

        /// <summary>
        /// Checks to see if the Persona property is set.
        /// </summary>
        internal bool IsSetPersona() => this.Persona != null;

        /// <summary>
        /// Gets and sets the property Scenario. 
        /// <para>
        /// The situation and goal of the synthetic customer.
        /// </para>
        /// </summary>
        public SyntheticCustomerScenario Scenario { get; set; }

        /// <summary>
        /// Checks to see if the Scenario property is set.
        /// </summary>
        internal bool IsSetScenario() => this.Scenario != null;
    }
}
