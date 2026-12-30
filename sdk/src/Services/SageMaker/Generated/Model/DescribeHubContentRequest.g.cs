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

namespace Amazon.SageMaker.Model
{
    /// <summary>
    /// Container for the parameters to the DescribeHubContent operation. Describe the content
    /// of a hub. <important> <para> To read hub content metadata without <c>kms:Decrypt</c>
    /// permission on the hub's customer managed key in KMS, set <c>IncludedData</c> to <c>MetadataOnly</c>.
    /// The default is <c>AllData</c>, which returns the full hub content. If the hub uses
    /// a customer managed key, you need <c>kms:Decrypt</c> permission on the key for <c>AllData</c>.
    /// </para> </important>
    /// </summary>
    public partial class DescribeHubContentRequest : AmazonSageMakerRequest
    {
        /// <summary>
        /// Gets and sets the property HubContentName. 
        /// <para>
        /// The name of the content to describe.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 63)]
        public string HubContentName { get; set; }

        /// <summary>
        /// Checks to see if the HubContentName property is set.
        /// </summary>
        internal bool IsSetHubContentName() => this.HubContentName != null;

        /// <summary>
        /// Gets and sets the property HubContentType. 
        /// <para>
        /// The type of content in the hub.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public HubContentType HubContentType { get; set; }

        /// <summary>
        /// Checks to see if the HubContentType property is set.
        /// </summary>
        internal bool IsSetHubContentType() => this.HubContentType != null;

        /// <summary>
        /// Gets and sets the property HubContentVersion. 
        /// <para>
        /// The version of the content to describe.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 5, Max = 14)]
        public string HubContentVersion { get; set; }

        /// <summary>
        /// Checks to see if the HubContentVersion property is set.
        /// </summary>
        internal bool IsSetHubContentVersion() => this.HubContentVersion != null;

        /// <summary>
        /// Gets and sets the property HubName. 
        /// <para>
        /// The name of the hub that contains the content to describe.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string HubName { get; set; }

        /// <summary>
        /// Checks to see if the HubName property is set.
        /// </summary>
        internal bool IsSetHubName() => this.HubName != null;

        /// <summary>
        /// Gets and sets the property IncludedData. 
        /// <para>
        /// The hub content data to include in the response. Use this parameter to call <c>DescribeHubContent</c>
        /// without <c>kms:Decrypt</c> permission on the hub's customer managed key in KMS.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>AllData</c>: Returns the full hub content, including the full <c>HubContentDocument</c>
        /// and <c>HubContentMarkdown</c>. If the hub uses a customer managed key, you need <c>kms:Decrypt</c>
        /// permission on the key. This is the default.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>MetadataOnly</c>: Returns a <c>HubContentDocument</c> that holds only the document
        /// fields that a customer managed key doesn't protect, and no <c>HubContentMarkdown</c>.
        /// For hub content encrypted with a customer managed key, it also returns no <c>HubContentDependencies</c>.
        /// The response includes every other member that <c>AllData</c> returns. This option
        /// makes no call to the key, so you don't need any KMS permission. For the document fields
        /// that it returns, see <c>HubContentDocument</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// If you don't specify a value, SageMaker returns <c>AllData</c>.
        /// </para>
        ///  
        /// <para>
        /// If a hub that another account shares with you uses a customer managed key, SageMaker
        /// doesn't support <c>MetadataOnly</c> for DataSet content in that hub and returns a
        /// <c>ValidationException</c>. To read that content, set <c>IncludedData</c> to <c>AllData</c>.
        /// For that read, you need <c>kms:Decrypt</c> permission on the hub's customer managed
        /// key.
        /// </para>
        /// </summary>
        public IncludedData IncludedData { get; set; }

        /// <summary>
        /// Checks to see if the IncludedData property is set.
        /// </summary>
        internal bool IsSetIncludedData() => this.IncludedData != null;
    }
}
