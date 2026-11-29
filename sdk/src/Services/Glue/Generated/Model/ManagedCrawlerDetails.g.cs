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

namespace Amazon.Glue.Model
{
    /// <summary>
    /// Details of a crawler that Glue creates and manages to synchronize a federated catalog.
    /// </summary>
    public partial class ManagedCrawlerDetails
    {
        /// <summary>
        /// Gets and sets the property CrawlerArn. 
        /// <para>
        /// The ARN of the managed crawler.
        /// </para>
        /// </summary>
        public string CrawlerArn { get; set; }

        /// <summary>
        /// Checks to see if the CrawlerArn property is set.
        /// </summary>
        internal bool IsSetCrawlerArn() => this.CrawlerArn != null;

        /// <summary>
        /// Gets and sets the property Error. 
        /// <para>
        /// The error that occurred when provisioning the managed crawler failed.
        /// </para>
        /// </summary>
        public ErrorDetail Error { get; set; }

        /// <summary>
        /// Checks to see if the Error property is set.
        /// </summary>
        internal bool IsSetError() => this.Error != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The provisioning status of the managed crawler: <c>PROVISIONING</c>, <c>PROVISIONED</c>,
        /// or <c>FAILED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public CrawlerProvisioningStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
