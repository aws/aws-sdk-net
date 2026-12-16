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
using System.Collections.Generic;
using Amazon.Runtime;
using Amazon.Runtime.Endpoints;
using Amazon.NetworkManager.Internal;

namespace Amazon.NetworkManager.Endpoints
{
    /// <summary>
    /// Contains parameters used for resolving NetworkManager endpoints.
    /// <para />
    /// Parameters can be sourced from client config and service operations used by the
    /// internal <see cref="AmazonNetworkManagerEndpointProvider"/> and <see cref="AmazonNetworkManagerEndpointResolver"/>.
    /// <para />
    /// Can be used by custom Endpoint Providers, <see cref="ClientConfig.EndpointProvider"/>
    /// </summary>
    public class NetworkManagerEndpointParameters : EndpointParameters
    {
        /// <summary>
        /// NetworkManagerEndpointParameters constructor
        /// </summary>
        public NetworkManagerEndpointParameters()
        {
            UseDualStack = false;
            UseFIPS = false;
        }

        /// <summary>
        /// The AWS region used to dispatch the request.
        /// </summary>
        public string Region { get; set; }

        /// <summary>
        /// When true, use the dual-stack endpoint. If the configured endpoint does not support dual-stack, dispatching the request MAY return an error.
        /// </summary>
        public bool? UseDualStack { get; set; }

        /// <summary>
        /// When true, send this request to the FIPS-compliant regional endpoint. If the configured endpoint does not have a FIPS compliant endpoint, dispatching the request will return an error.
        /// </summary>
        public bool? UseFIPS { get; set; }

        /// <summary>
        /// Override the endpoint used to send this request
        /// </summary>
        public string Endpoint { get; set; }

        /// <summary>
        /// Internal parameter marking an operation that a regional Network Agent (NetworkScope) front end serves. Unset for every other NetworkManager operation, which remains served from the partition endpoint.
        /// </summary>
        public bool? NetworkAgentRegional { get; set; }

        /// <summary>
        /// Internal parameter to distinguish Tagging APIs. For non tagging APIs, this is unset. For tagging API's, this value is TAGGING
        /// </summary>
        public string OperationType { get; set; }

        /// <summary>
        /// The ARN of the resource a tag operation addresses. Bound from the request member; unset on every other operation.
        /// </summary>
        public string ResourceARN { get; set; }

        /// <summary>
        /// Gets or sets an endpoint parameter by name. Known parameters read and write the typed
        /// properties; any other name falls through to the underlying property bag.
        /// </summary>
        public override object this[string name]
        {
            get => name switch
            {
                "Region" => Region,
                "UseDualStack" => UseDualStack,
                "UseFIPS" => UseFIPS,
                "Endpoint" => Endpoint,
                "NetworkAgentRegional" => NetworkAgentRegional,
                "OperationType" => OperationType,
                "ResourceARN" => ResourceARN,
                _ => base[name],
            };
            set
            {
                switch (name)
                {
                    case "Region": Region = (string)value; break;
                    case "UseDualStack": UseDualStack = (bool?)value; break;
                    case "UseFIPS": UseFIPS = (bool?)value; break;
                    case "Endpoint": Endpoint = (string)value; break;
                    case "NetworkAgentRegional": NetworkAgentRegional = (bool?)value; break;
                    case "OperationType": OperationType = (string)value; break;
                    case "ResourceARN": ResourceARN = (string)value; break;
                    default: base[name] = value; break;
                }
            }
        }

        /// <inheritdoc/>
        protected override bool ParameterValuesEqual(EndpointParameters other)
        {
            var o = (NetworkManagerEndpointParameters)other;
            return Region == o.Region
                && UseDualStack == o.UseDualStack
                && UseFIPS == o.UseFIPS
                && Endpoint == o.Endpoint
                && NetworkAgentRegional == o.NetworkAgentRegional
                && OperationType == o.OperationType
                && ResourceARN == o.ResourceARN
                && base.ParameterValuesEqual(other);
        }
    }
}
