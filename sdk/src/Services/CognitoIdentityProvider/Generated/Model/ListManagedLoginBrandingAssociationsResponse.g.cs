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
    /// This is the response object from the ListManagedLoginBrandingAssociations operation.
    /// </summary>
    public partial class ListManagedLoginBrandingAssociationsResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property ManagedLoginBrandingAssociations. 
        /// <para>
        /// The assignments between the requested branding style and the app clients that display
        /// it.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 60)]
        public List<ManagedLoginBrandingAssociationType> ManagedLoginBrandingAssociations { get; set; } = AWSConfigs.InitializeCollections ? new List<ManagedLoginBrandingAssociationType>() : null;

        /// <summary>
        /// Checks to see if the ManagedLoginBrandingAssociations property is set.
        /// </summary>
        internal bool IsSetManagedLoginBrandingAssociations() => this.ManagedLoginBrandingAssociations != null && (this.ManagedLoginBrandingAssociations.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// The identifier that Amazon Cognito returned with the previous request to this operation.
        /// When you include a pagination token in your request, Amazon Cognito returns the next
        /// set of items in the list. By use of this token, you can paginate through the full
        /// list of items.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 131072)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;
    }
}
