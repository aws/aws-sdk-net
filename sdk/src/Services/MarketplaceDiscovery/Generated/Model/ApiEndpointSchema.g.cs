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
    /// Contains information about a schema, such as its type and URL, that describes the
    /// shape of data exchanged with an endpoint.
    /// </summary>
    public partial class ApiEndpointSchema
    {
        /// <summary>
        /// Gets and sets the property EndpointSchemaType. 
        /// <para>
        /// The schema type.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ApiEndpointSchemaType EndpointSchemaType { get; set; }

        /// <summary>
        /// Checks to see if the EndpointSchemaType property is set.
        /// </summary>
        internal bool IsSetEndpointSchemaType() => this.EndpointSchemaType != null;

        /// <summary>
        /// Gets and sets the property SchemaUrl. 
        /// <para>
        /// The URL of the schema.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string SchemaUrl { get; set; }

        /// <summary>
        /// Checks to see if the SchemaUrl property is set.
        /// </summary>
        internal bool IsSetSchemaUrl() => this.SchemaUrl != null;
    }
}
