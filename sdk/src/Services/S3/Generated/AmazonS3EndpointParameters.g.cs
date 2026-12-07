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
        public string Bucket
        {
            get => (string)this["Bucket"];
            set => this["Bucket"] = value;
        }

        /// <summary>
        /// The AWS region used to dispatch the request.
        /// </summary>
        public string Region
        {
            get => (string)this["Region"];
            set => this["Region"] = value;
        }

        /// <summary>
        /// When true, send this request to the FIPS-compliant regional endpoint. If the configured endpoint does not have a FIPS compliant endpoint, dispatching the request will return an error.
        /// </summary>
        public bool? UseFIPS
        {
            get => (bool?)this["UseFIPS"];
            set => this["UseFIPS"] = value;
        }

        /// <summary>
        /// When true, use the dual-stack endpoint. If the configured endpoint does not support dual-stack, dispatching the request MAY return an error.
        /// </summary>
        public bool? UseDualStack
        {
            get => (bool?)this["UseDualStack"];
            set => this["UseDualStack"] = value;
        }

        /// <summary>
        /// Override the endpoint used to send this request
        /// </summary>
        public string Endpoint
        {
            get => (string)this["Endpoint"];
            set => this["Endpoint"] = value;
        }

        /// <summary>
        /// When true, force a path-style endpoint to be used where the bucket name is part of the path.
        /// </summary>
        public bool? ForcePathStyle
        {
            get => (bool?)this["ForcePathStyle"];
            set => this["ForcePathStyle"] = value;
        }

        /// <summary>
        /// When true, use S3 Accelerate. NOTE: Not all regions support S3 accelerate.
        /// </summary>
        public bool? Accelerate
        {
            get => (bool?)this["Accelerate"];
            set => this["Accelerate"] = value;
        }

        /// <summary>
        /// Whether the global endpoint should be used, rather then the regional endpoint for us-east-1.
        /// </summary>
        public bool? UseGlobalEndpoint
        {
            get => (bool?)this["UseGlobalEndpoint"];
            set => this["UseGlobalEndpoint"] = value;
        }

        /// <summary>
        /// Internal parameter to use object lambda endpoint for an operation (eg: WriteGetObjectResponse)
        /// </summary>
        public bool? UseObjectLambdaEndpoint
        {
            get => (bool?)this["UseObjectLambdaEndpoint"];
            set => this["UseObjectLambdaEndpoint"] = value;
        }

        /// <summary>
        /// The S3 Key used to send the request. This is an optional parameter that will be set automatically for operations that are scoped to an S3 Key.
        /// </summary>
        public string Key
        {
            get => (string)this["Key"];
            set => this["Key"] = value;
        }

        /// <summary>
        /// The S3 Prefix used to send the request. This is an optional parameter that will be set automatically for operations that are scoped to an S3 Prefix.
        /// </summary>
        public string Prefix
        {
            get => (string)this["Prefix"];
            set => this["Prefix"] = value;
        }

        /// <summary>
        /// The Copy Source used for Copy Object request. This is an optional parameter that will be set automatically for operations that are scoped to Copy Source.
        /// </summary>
        public string CopySource
        {
            get => (string)this["CopySource"];
            set => this["CopySource"] = value;
        }

        /// <summary>
        /// Internal parameter to disable Access Point Buckets
        /// </summary>
        public bool? DisableAccessPoints
        {
            get => (bool?)this["DisableAccessPoints"];
            set => this["DisableAccessPoints"] = value;
        }

        /// <summary>
        /// Whether multi-region access points (MRAP) should be disabled.
        /// </summary>
        public bool? DisableMultiRegionAccessPoints
        {
            get => (bool?)this["DisableMultiRegionAccessPoints"];
            set => this["DisableMultiRegionAccessPoints"] = value;
        }

        /// <summary>
        /// When an Access Point ARN is provided and this flag is enabled, the SDK MUST use the ARN's region when constructing the endpoint instead of the client's configured region.
        /// </summary>
        public bool? UseArnRegion
        {
            get => (bool?)this["UseArnRegion"];
            set => this["UseArnRegion"] = value;
        }

        /// <summary>
        /// Internal parameter to indicate whether S3Express operation should use control plane, (ex. CreateBucket)
        /// </summary>
        public bool? UseS3ExpressControlEndpoint
        {
            get => (bool?)this["UseS3ExpressControlEndpoint"];
            set => this["UseS3ExpressControlEndpoint"] = value;
        }

        /// <summary>
        /// Parameter to indicate whether S3Express session auth should be disabled
        /// </summary>
        public bool? DisableS3ExpressSessionAuth
        {
            get => (bool?)this["DisableS3ExpressSessionAuth"];
            set => this["DisableS3ExpressSessionAuth"] = value;
        }
    }
}
