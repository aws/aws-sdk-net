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
using Amazon.S3.Internal;

namespace Amazon.S3.Endpoints
{
    /// <summary>
    /// Contains parameters used for resolving S3 endpoints.
    /// <para />
    /// Parameters can be sourced from client config and service operations used by the
    /// internal <see cref="AmazonS3EndpointProvider"/> and <see cref="AmazonS3EndpointResolver"/>.
    /// <para />
    /// Can be used by custom Endpoint Providers, <see cref="ClientConfig.EndpointProvider"/>
    /// </summary>
    public class S3EndpointParameters : EndpointParameters
    {
        /// <summary>
        /// S3EndpointParameters constructor
        /// </summary>
        public S3EndpointParameters()
        {
            UseFIPS = false;
            UseDualStack = false;
            ForcePathStyle = false;
            Accelerate = false;
            UseGlobalEndpoint = false;
            DisableMultiRegionAccessPoints = false;
        }

        /// <summary>
        /// The S3 bucket used to send the request. This is an optional parameter that will be set automatically for operations that are scoped to an S3 bucket.
        /// </summary>
        public string Bucket { get; set; }

        /// <summary>
        /// The AWS region used to dispatch the request.
        /// </summary>
        public string Region { get; set; }

        /// <summary>
        /// When true, send this request to the FIPS-compliant regional endpoint. If the configured endpoint does not have a FIPS compliant endpoint, dispatching the request will return an error.
        /// </summary>
        public bool? UseFIPS { get; set; }

        /// <summary>
        /// When true, use the dual-stack endpoint. If the configured endpoint does not support dual-stack, dispatching the request MAY return an error.
        /// </summary>
        public bool? UseDualStack { get; set; }

        /// <summary>
        /// Override the endpoint used to send this request
        /// </summary>
        public string Endpoint { get; set; }

        /// <summary>
        /// When true, force a path-style endpoint to be used where the bucket name is part of the path.
        /// </summary>
        public bool? ForcePathStyle { get; set; }

        /// <summary>
        /// When true, use S3 Accelerate. NOTE: Not all regions support S3 accelerate.
        /// </summary>
        public bool? Accelerate { get; set; }

        /// <summary>
        /// Whether the global endpoint should be used, rather then the regional endpoint for us-east-1.
        /// </summary>
        public bool? UseGlobalEndpoint { get; set; }

        /// <summary>
        /// Internal parameter to use object lambda endpoint for an operation (eg: WriteGetObjectResponse)
        /// </summary>
        public bool? UseObjectLambdaEndpoint { get; set; }

        /// <summary>
        /// The S3 Key used to send the request. This is an optional parameter that will be set automatically for operations that are scoped to an S3 Key.
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// The S3 Prefix used to send the request. This is an optional parameter that will be set automatically for operations that are scoped to an S3 Prefix.
        /// </summary>
        public string Prefix { get; set; }

        /// <summary>
        /// The Copy Source used for Copy Object request. This is an optional parameter that will be set automatically for operations that are scoped to Copy Source.
        /// </summary>
        public string CopySource { get; set; }

        /// <summary>
        /// Internal parameter to disable Access Point Buckets
        /// </summary>
        public bool? DisableAccessPoints { get; set; }

        /// <summary>
        /// Whether multi-region access points (MRAP) should be disabled.
        /// </summary>
        public bool? DisableMultiRegionAccessPoints { get; set; }

        /// <summary>
        /// When an Access Point ARN is provided and this flag is enabled, the SDK MUST use the ARN's region when constructing the endpoint instead of the client's configured region.
        /// </summary>
        public bool? UseArnRegion { get; set; }

        /// <summary>
        /// Internal parameter to indicate whether S3Express operation should use control plane, (ex. CreateBucket)
        /// </summary>
        public bool? UseS3ExpressControlEndpoint { get; set; }

        /// <summary>
        /// Parameter to indicate whether S3Express session auth should be disabled
        /// </summary>
        public bool? DisableS3ExpressSessionAuth { get; set; }

        /// <summary>
        /// Gets or sets an endpoint parameter by name. Known parameters read and write the typed
        /// properties; any other name falls through to the underlying property bag.
        /// </summary>
        public override object this[string name]
        {
            get => name switch
            {
                "Bucket" => Bucket,
                "Region" => Region,
                "UseFIPS" => UseFIPS,
                "UseDualStack" => UseDualStack,
                "Endpoint" => Endpoint,
                "ForcePathStyle" => ForcePathStyle,
                "Accelerate" => Accelerate,
                "UseGlobalEndpoint" => UseGlobalEndpoint,
                "UseObjectLambdaEndpoint" => UseObjectLambdaEndpoint,
                "Key" => Key,
                "Prefix" => Prefix,
                "CopySource" => CopySource,
                "DisableAccessPoints" => DisableAccessPoints,
                "DisableMultiRegionAccessPoints" => DisableMultiRegionAccessPoints,
                "UseArnRegion" => UseArnRegion,
                "UseS3ExpressControlEndpoint" => UseS3ExpressControlEndpoint,
                "DisableS3ExpressSessionAuth" => DisableS3ExpressSessionAuth,
                _ => base[name],
            };
            set
            {
                switch (name)
                {
                    case "Bucket": Bucket = (string)value; break;
                    case "Region": Region = (string)value; break;
                    case "UseFIPS": UseFIPS = (bool?)value; break;
                    case "UseDualStack": UseDualStack = (bool?)value; break;
                    case "Endpoint": Endpoint = (string)value; break;
                    case "ForcePathStyle": ForcePathStyle = (bool?)value; break;
                    case "Accelerate": Accelerate = (bool?)value; break;
                    case "UseGlobalEndpoint": UseGlobalEndpoint = (bool?)value; break;
                    case "UseObjectLambdaEndpoint": UseObjectLambdaEndpoint = (bool?)value; break;
                    case "Key": Key = (string)value; break;
                    case "Prefix": Prefix = (string)value; break;
                    case "CopySource": CopySource = (string)value; break;
                    case "DisableAccessPoints": DisableAccessPoints = (bool?)value; break;
                    case "DisableMultiRegionAccessPoints": DisableMultiRegionAccessPoints = (bool?)value; break;
                    case "UseArnRegion": UseArnRegion = (bool?)value; break;
                    case "UseS3ExpressControlEndpoint": UseS3ExpressControlEndpoint = (bool?)value; break;
                    case "DisableS3ExpressSessionAuth": DisableS3ExpressSessionAuth = (bool?)value; break;
                    default: base[name] = value; break;
                }
            }
        }

        /// <inheritdoc/>
        protected override bool ParameterValuesEqual(EndpointParameters other)
        {
            var o = (S3EndpointParameters)other;
            return Bucket == o.Bucket
                && Region == o.Region
                && UseFIPS == o.UseFIPS
                && UseDualStack == o.UseDualStack
                && Endpoint == o.Endpoint
                && ForcePathStyle == o.ForcePathStyle
                && Accelerate == o.Accelerate
                && UseGlobalEndpoint == o.UseGlobalEndpoint
                && UseObjectLambdaEndpoint == o.UseObjectLambdaEndpoint
                && Key == o.Key
                && Prefix == o.Prefix
                && CopySource == o.CopySource
                && DisableAccessPoints == o.DisableAccessPoints
                && DisableMultiRegionAccessPoints == o.DisableMultiRegionAccessPoints
                && UseArnRegion == o.UseArnRegion
                && UseS3ExpressControlEndpoint == o.UseS3ExpressControlEndpoint
                && DisableS3ExpressSessionAuth == o.DisableS3ExpressSessionAuth
                && base.ParameterValuesEqual(other);
        }
    }
}
