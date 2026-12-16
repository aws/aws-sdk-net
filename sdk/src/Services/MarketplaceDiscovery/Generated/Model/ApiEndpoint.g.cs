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

namespace Amazon.MarketplaceDiscovery.Model
{
    /// <summary>
    /// Contains information about an endpoint through which you access an API fulfillment
    /// option, including its URL, authorization types, integration protocols, and schemas.
    /// </summary>
    public partial class ApiEndpoint
    {
        /// <summary>
        /// Gets and sets the property AuthorizationTypes. 
        /// <para>
        /// The authorization types supported by this endpoint.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 25)]
        public List<string> AuthorizationTypes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AuthorizationTypes property is set.
        /// </summary>
        internal bool IsSetAuthorizationTypes() => this.AuthorizationTypes != null && (this.AuthorizationTypes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of this endpoint.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 4096)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property EndpointType. 
        /// <para>
        /// The behavior of this endpoint, which determines whether the URL is static or contains
        /// placeholder variables.
        /// </para>
        /// </summary>
        public ApiEndpointType EndpointType { get; set; }

        /// <summary>
        /// Checks to see if the EndpointType property is set.
        /// </summary>
        internal bool IsSetEndpointType() => this.EndpointType != null;

        /// <summary>
        /// Gets and sets the property EndpointUrl. 
        /// <para>
        /// The URL of this endpoint. It can include Request for Comments (RFC) 6570 Level 1 placeholders
        /// when <c>endpointType</c> is <c>DYNAMIC</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string EndpointUrl { get; set; }

        /// <summary>
        /// Checks to see if the EndpointUrl property is set.
        /// </summary>
        internal bool IsSetEndpointUrl() => this.EndpointUrl != null;

        /// <summary>
        /// Gets and sets the property EndpointUrlParameters. 
        /// <para>
        /// The parameters that define placeholder variables in a dynamic endpoint URL. Required
        /// when <c>endpointType</c> is <c>DYNAMIC</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 25)]
        public List<ApiEndpointUrlParameter> EndpointUrlParameters { get; set; } = AWSConfigs.InitializeCollections ? new List<ApiEndpointUrlParameter>() : null;

        /// <summary>
        /// Checks to see if the EndpointUrlParameters property is set.
        /// </summary>
        internal bool IsSetEndpointUrlParameters() => this.EndpointUrlParameters != null && (this.EndpointUrlParameters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property EstimatedCostDescription. 
        /// <para>
        /// A seller-provided, free-form description of the estimated cost of a request to this
        /// endpoint.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 200)]
        public string EstimatedCostDescription { get; set; }

        /// <summary>
        /// Checks to see if the EstimatedCostDescription property is set.
        /// </summary>
        internal bool IsSetEstimatedCostDescription() => this.EstimatedCostDescription != null;

        /// <summary>
        /// Gets and sets the property IntegrationProtocols. 
        /// <para>
        /// The integration protocols supported by this endpoint.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 25)]
        public List<ApiIntegrationProtocol> IntegrationProtocols { get; set; } = AWSConfigs.InitializeCollections ? new List<ApiIntegrationProtocol>() : null;

        /// <summary>
        /// Checks to see if the IntegrationProtocols property is set.
        /// </summary>
        internal bool IsSetIntegrationProtocols() => this.IntegrationProtocols != null && (this.IntegrationProtocols.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of this endpoint.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 4096)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Schemas. 
        /// <para>
        /// The schemas describing this endpoint.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 25)]
        public List<ApiEndpointSchema> Schemas { get; set; } = AWSConfigs.InitializeCollections ? new List<ApiEndpointSchema>() : null;

        /// <summary>
        /// Checks to see if the Schemas property is set.
        /// </summary>
        internal bool IsSetSchemas() => this.Schemas != null && (this.Schemas.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
