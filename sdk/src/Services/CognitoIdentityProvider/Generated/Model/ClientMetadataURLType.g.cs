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

namespace Amazon.CognitoIdentityProvider.Model
{
    /// <summary>
    /// A client metadata document URL that Amazon Cognito has received for a Client ID Metadata
    /// Document (CIMD) policy, with its cache state.
    /// </summary>
    public partial class ClientMetadataURLType
    {
        /// <summary>
        /// Gets and sets the property CachedDate. 
        /// <para>
        /// The date and time when Amazon Cognito cached the client metadata document from this
        /// URL. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might
        /// render the output in a human-readable format like ISO 8601 or a Java <c>Date</c> object.
        /// </para>
        /// </summary>
        public DateTime? CachedDate { get; set; }

        /// <summary>
        /// Checks to see if the CachedDate property is set.
        /// </summary>
        internal bool IsSetCachedDate() => this.CachedDate.HasValue;

        /// <summary>
        /// Gets and sets the property ExpirationDate. 
        /// <para>
        /// The date and time when the cached client metadata document expires. Amazon Cognito
        /// returns this timestamp in UNIX epoch time format. Your SDK might render the output
        /// in a human-readable format like ISO 8601 or a Java <c>Date</c> object.
        /// </para>
        /// </summary>
        public DateTime? ExpirationDate { get; set; }

        /// <summary>
        /// Checks to see if the ExpirationDate property is set.
        /// </summary>
        internal bool IsSetExpirationDate() => this.ExpirationDate.HasValue;

        /// <summary>
        /// Gets and sets the property URL. 
        /// <para>
        /// The client metadata document URL.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 256)]
        public string URL { get; set; }

        /// <summary>
        /// Checks to see if the URL property is set.
        /// </summary>
        internal bool IsSetURL() => this.URL != null;
    }
}
