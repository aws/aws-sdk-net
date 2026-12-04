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

namespace Amazon.S3.Model
{
    /// <summary>
    /// Contains the current state of the annotation table associated with a bucket's Amazon
    /// S3 Metadata configuration, including its provisioning status and identifiers.
    /// </summary>
    public partial class AnnotationTableConfigurationResult
    {
        /// <summary>
        /// Gets and sets the property ConfigurationState. 
        /// <para>
        /// The current configuration state of the annotation table.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AnnotationConfigurationState ConfigurationState { get; set; }

        /// <summary>
        /// Checks to see if the ConfigurationState property is set.
        /// </summary>
        internal bool IsSetConfigurationState() => this.ConfigurationState != null;

        /// <summary>
        /// Gets and sets the property Error.
        /// </summary>
        public ErrorDetails Error { get; set; }

        /// <summary>
        /// Checks to see if the Error property is set.
        /// </summary>
        internal bool IsSetError() => this.Error != null;

        /// <summary>
        /// Gets and sets the property Role. 
        /// <para>
        /// The ARN of the IAM role associated with the annotation table.
        /// </para>
        /// </summary>
        public string Role { get; set; }

        /// <summary>
        /// Checks to see if the Role property is set.
        /// </summary>
        internal bool IsSetRole() => this.Role != null;

        /// <summary>
        /// Gets and sets the property TableArn. 
        /// <para>
        /// The ARN of the annotation table.
        /// </para>
        /// </summary>
        public string TableArn { get; set; }

        /// <summary>
        /// Checks to see if the TableArn property is set.
        /// </summary>
        internal bool IsSetTableArn() => this.TableArn != null;

        /// <summary>
        /// Gets and sets the property TableName. 
        /// <para>
        /// The name of the annotation table.
        /// </para>
        /// </summary>
        public string TableName { get; set; }

        /// <summary>
        /// Checks to see if the TableName property is set.
        /// </summary>
        internal bool IsSetTableName() => this.TableName != null;

        /// <summary>
        /// Gets and sets the property TableStatus. 
        /// <para>
        /// The provisioning status of the annotation table. Possible values: <c>CREATING</c>,
        /// <c>BACKFILLING</c>, <c>ACTIVE</c>, <c>FAILED</c>.
        /// </para>
        /// </summary>
        public string TableStatus { get; set; }

        /// <summary>
        /// Checks to see if the TableStatus property is set.
        /// </summary>
        internal bool IsSetTableStatus() => this.TableStatus != null;
    }
}
