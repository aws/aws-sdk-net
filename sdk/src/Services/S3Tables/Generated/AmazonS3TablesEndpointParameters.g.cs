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
using Amazon.S3Tables.Internal;

namespace Amazon.S3Tables.Endpoints
{
    /// <summary>
    /// Contains parameters used for resolving S3Tables endpoints.
    /// <para />
    /// Parameters can be sourced from client config and service operations used by the
    /// internal <see cref="AmazonS3TablesEndpointProvider"/> and <see cref="AmazonS3TablesEndpointResolver"/>.
    /// <para />
    /// Can be used by custom Endpoint Providers, <see cref="ClientConfig.EndpointProvider"/>
    /// </summary>
    public class S3TablesEndpointParameters : EndpointParameters
    {
        /// <summary>
        /// S3TablesEndpointParameters constructor
        /// </summary>
        public S3TablesEndpointParameters()
        {
            UseDualStack = false;
            UseFIPS = false;
        }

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
        /// The AWS region used to dispatch the request.
        /// </summary>
        public string Region { get; set; }

        /// <summary>
        /// Set by the operations that the S3 Tables data plane serves, such as PutRows, to select the data-plane endpoint. Left unset by every other operation.
        /// </summary>
        public bool? IsPutRowsEndpoint { get; set; }

        /// <summary>
        /// The ARN of the table that the request addresses. Its account ID becomes the first label of the data-plane hostname.
        /// </summary>
        public string TableResourceArn { get; set; }

        /// <summary>
        /// Gets or sets an endpoint parameter by name. Known parameters read and write the typed
        /// properties; any other name falls through to the underlying property bag.
        /// </summary>
        public override object this[string name]
        {
            get => name switch
            {
                "UseDualStack" => UseDualStack,
                "UseFIPS" => UseFIPS,
                "Endpoint" => Endpoint,
                "Region" => Region,
                "IsPutRowsEndpoint" => IsPutRowsEndpoint,
                "TableResourceArn" => TableResourceArn,
                _ => base[name],
            };
            set
            {
                switch (name)
                {
                    case "UseDualStack": UseDualStack = (bool?)value; break;
                    case "UseFIPS": UseFIPS = (bool?)value; break;
                    case "Endpoint": Endpoint = (string)value; break;
                    case "Region": Region = (string)value; break;
                    case "IsPutRowsEndpoint": IsPutRowsEndpoint = (bool?)value; break;
                    case "TableResourceArn": TableResourceArn = (string)value; break;
                    default: base[name] = value; break;
                }
            }
        }

        /// <inheritdoc/>
        protected override bool ParameterValuesEqual(EndpointParameters other)
        {
            var o = (S3TablesEndpointParameters)other;
            return UseDualStack == o.UseDualStack
                && UseFIPS == o.UseFIPS
                && Endpoint == o.Endpoint
                && Region == o.Region
                && IsPutRowsEndpoint == o.IsPutRowsEndpoint
                && TableResourceArn == o.TableResourceArn
                && base.ParameterValuesEqual(other);
        }
    }
}
