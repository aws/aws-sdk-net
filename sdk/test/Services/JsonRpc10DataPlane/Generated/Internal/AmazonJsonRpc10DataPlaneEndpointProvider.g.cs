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
using Amazon.Runtime;
using Amazon.Runtime.Endpoints;
using static Amazon.Runtime.Internal.Endpoints.StandardLibrary.Fn;
using Amazon.JsonRpc10DataPlane.Endpoints;

namespace Amazon.JsonRpc10DataPlane.Internal
{
    /// <summary>
    /// AWS JSON RPC 1.0 Data Plane endpoint provider.
    /// <para />
    /// Resolves endpoint for given set of <see cref="JsonRpc10DataPlaneEndpointParameters"/>.
    /// Can throw <see cref="AmazonClientException"/> if endpoint resolution is unsuccessful.
    /// </summary>
    public class AmazonJsonRpc10DataPlaneEndpointProvider : IEndpointProvider
    {
        /// <summary>
        /// Resolve endpoint for JsonRpc10DataPlaneEndpointParameters
        /// </summary>
        public Endpoint ResolveEndpoint(EndpointParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException("parameters");
            }

            var refs = new Dictionary<string, object>()
            {
                ["Region"] = parameters["Region"],
                ["Endpoint"] = parameters["Endpoint"],
            };
            return new Endpoint("https://example.com", InterpolateJson(@"", refs), InterpolateJson(@"", refs));
        }
    }
}
