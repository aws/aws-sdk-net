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

namespace Amazon.Context.Model
{
    /// <summary>
    /// This is the response object from the AgenticRetrieve operation.
    /// </summary>
    public partial class AgenticRetrieveResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Answer. The synthesized natural-language answer, when one
        /// was generated.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string Answer { get; set; }

        /// <summary>
        /// Checks to see if the Answer property is set.
        /// </summary>
        internal bool IsSetAnswer() => this.Answer != null;

        /// <summary>
        /// Gets and sets the property AuthorizationRequired. Present when you must authorize
        /// access to a third-party resource. If `retrievedContext` is empty, no result was retrieved.
        /// Otherwise, the result leaves out one or more resources that you have not authorized.
        /// Show `authorizationUrl` to the user and retry after they consent.
        /// </summary>
        public AuthorizationRequired AuthorizationRequired { get; set; }

        /// <summary>
        /// Checks to see if the AuthorizationRequired property is set.
        /// </summary>
        internal bool IsSetAuthorizationRequired() => this.AuthorizationRequired != null;

        /// <summary>
        /// Gets and sets the property Citations. Maps spans of answer to the supporting entities,
        /// when an answer was generated.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 1000)]
        public List<Citation> Citations { get; set; } = AWSConfigs.InitializeCollections ? new List<Citation>() : null;

        /// <summary>
        /// Checks to see if the Citations property is set.
        /// </summary>
        internal bool IsSetCitations() => this.Citations != null && (this.Citations.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property RetrievedContext. The ranked, structured context that the
        /// agent assembled across all iterations, without duplicates. Always present. Each entry
        /// is a graph node, a graph edge, or a document.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 1000)]
        public List<RetrievedContext> RetrievedContext { get; set; } = AWSConfigs.InitializeCollections ? new List<RetrievedContext>() : null;

        /// <summary>
        /// Checks to see if the RetrievedContext property is set.
        /// </summary>
        internal bool IsSetRetrievedContext() => this.RetrievedContext != null && (this.RetrievedContext.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
