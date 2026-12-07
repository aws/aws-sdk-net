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
    /// Container for the parameters to the UpdateTestCase operation. Updates any of the metadata
    /// for a test case, such as the name, description, and status or content of an existing
    /// test case. This API doesn't allow customers to update the tags of the test case resource
    /// for the specified Amazon Connect instance.
    /// </summary>
    public partial class UpdateTestCaseRequest : AmazonConnectRequest
    {
        /// <summary>
        /// Gets and sets the property Content. 
        /// <para>
        /// The JSON string that represents the content of the test.
        /// </para>
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Checks to see if the Content property is set.
        /// </summary>
        internal bool IsSetContent() => this.Content != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description of the test case.
        /// </para>
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property EntryPoint. 
        /// <para>
        /// Defines the starting point for your test.
        /// </para>
        /// </summary>
        public TestCaseEntryPoint EntryPoint { get; set; }

        /// <summary>
        /// Checks to see if the EntryPoint property is set.
        /// </summary>
        internal bool IsSetEntryPoint() => this.EntryPoint != null;

        /// <summary>
        /// Gets and sets the property InitializationData. 
        /// <para>
        /// Defines the test attributes for precise data representation.
        /// </para>
        /// </summary>
        public string InitializationData { get; set; }

        /// <summary>
        /// Checks to see if the InitializationData property is set.
        /// </summary>
        internal bool IsSetInitializationData() => this.InitializationData != null;

        /// <summary>
        /// Gets and sets the property InstanceId. 
        /// <para>
        /// The identifier of the Amazon Connect instance.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 250)]
        public string InstanceId { get; set; }

        /// <summary>
        /// Checks to see if the InstanceId property is set.
        /// </summary>
        internal bool IsSetInstanceId() => this.InstanceId != null;

        /// <summary>
        /// Gets and sets the property LastModifiedRegion. 
        /// <para>
        /// The region in which the resource was last modified
        /// </para>
        /// </summary>
        public string LastModifiedRegion { get; set; }

        /// <summary>
        /// Checks to see if the LastModifiedRegion property is set.
        /// </summary>
        internal bool IsSetLastModifiedRegion() => this.LastModifiedRegion != null;

        /// <summary>
        /// Gets and sets the property LastModifiedTime. 
        /// <para>
        /// The time at which the resource was last modified.
        /// </para>
        /// </summary>
        public DateTime? LastModifiedTime { get; set; }

        /// <summary>
        /// Checks to see if the LastModifiedTime property is set.
        /// </summary>
        internal bool IsSetLastModifiedTime() => this.LastModifiedTime.HasValue;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the test case.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Indicates the test status as either SAVED or PUBLISHED. The PUBLISHED status will
        /// initiate validation on the content. The SAVED status does not initiate validation
        /// of the content.
        /// </para>
        /// </summary>
        public TestCaseStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property SyntheticCustomerConfiguration. 
        /// <para>
        /// The configuration of an AI-driven synthetic customer that you use to simulate the
        /// customer side of the test. If you specify this parameter, it replaces your entire
        /// existing configuration. If you omit it, Amazon Connect keeps your existing configuration.
        /// If you set <c>Enabled</c> to <c>true</c> and the test case status to <c>PUBLISHED</c>,
        /// you must provide a <c>Persona</c> with a <c>Name</c>, and a <c>Scenario</c> with a
        /// <c>Name</c>, <c>Goal</c>, and <c>ExpectedOutcome</c>.
        /// </para>
        /// </summary>
        public SyntheticCustomerConfiguration SyntheticCustomerConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the SyntheticCustomerConfiguration property is set.
        /// </summary>
        internal bool IsSetSyntheticCustomerConfiguration() => this.SyntheticCustomerConfiguration != null;

        /// <summary>
        /// Gets and sets the property TestCaseId. 
        /// <para>
        /// The identifier of the test case to update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 500)]
        public string TestCaseId { get; set; }

        /// <summary>
        /// Checks to see if the TestCaseId property is set.
        /// </summary>
        internal bool IsSetTestCaseId() => this.TestCaseId != null;
    }
}
