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

namespace Amazon.MWAAServerless.Model
{
    /// <summary>
    /// Describes the identity context that a workflow or workflow run carries in addition
    /// to the execution role. For a workflow, Amazon Managed Workflows for Apache Airflow
    /// Serverless returns this information only when the workflow has <c>OnBehalfOf</c> set
    /// to <c>ORIGIN_IDENTITY</c>. For a workflow run, Amazon Managed Workflows for Apache
    /// Airflow Serverless returns this information only when the run executes with identity
    /// context, whatever the <c>OnBehalfOf</c> value of the workflow is.
    /// </summary>
    public partial class OnBehalfOfDetails
    {
        /// <summary>
        /// Gets and sets the property Subject. 
        /// <para>
        /// The display identifier from the identity context that the workflow or workflow run
        /// carries, such as an email address or user ID.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 2048)]
        public string Subject { get; set; }

        /// <summary>
        /// Checks to see if the Subject property is set.
        /// </summary>
        internal bool IsSetSubject() => this.Subject != null;
    }
}
