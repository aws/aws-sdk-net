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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// This is the response object from the EnableFramework operation.
    /// </summary>
    public partial class EnableFrameworkResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AssessmentMode. 
        /// <para>
        /// The way that assessments run for the framework. This field is empty if assessment
        /// modes aren't available for your account.
        /// </para>
        /// </summary>
        public AssessmentMode AssessmentMode { get; set; }

        /// <summary>
        /// Checks to see if the AssessmentMode property is set.
        /// </summary>
        internal bool IsSetAssessmentMode() => this.AssessmentMode != null;

        /// <summary>
        /// Gets and sets the property Environment. 
        /// <para>
        /// The name of the governance environment the framework belongs to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 36)]
        public string Environment { get; set; }

        /// <summary>
        /// Checks to see if the Environment property is set.
        /// </summary>
        internal bool IsSetEnvironment() => this.Environment != null;

        /// <summary>
        /// Gets and sets the property Framework. 
        /// <para>
        /// The name of the compliance framework.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Framework { get; set; }

        /// <summary>
        /// Checks to see if the Framework property is set.
        /// </summary>
        internal bool IsSetFramework() => this.Framework != null;

        /// <summary>
        /// Gets and sets the property FrameworkVersion. 
        /// <para>
        /// The version of the compliance framework.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string FrameworkVersion { get; set; }

        /// <summary>
        /// Checks to see if the FrameworkVersion property is set.
        /// </summary>
        internal bool IsSetFrameworkVersion() => this.FrameworkVersion != null;

        /// <summary>
        /// Gets and sets the property Project. 
        /// <para>
        /// The name of the project.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Project { get; set; }

        /// <summary>
        /// Checks to see if the Project property is set.
        /// </summary>
        internal bool IsSetProject() => this.Project != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The type of the compliance framework.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public FrameworkType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
