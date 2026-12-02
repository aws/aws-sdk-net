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

using System;
using System.Net;
using Amazon.Runtime.Internal;

namespace Amazon.Runtime.Serde.Internal
{
    /// <summary>
    /// An error structure. <see cref="Exception.Message"/> is constructor-only, so the schema holds the exception's
    /// constructor; the protocol calls it, then reads the modeled members into the exception.
    /// </summary>
    public sealed class ErrorSchema : StructureSchema
    {
        public ErrorSchema(string name, Func<ErrorResponse, AmazonServiceException> createException) : base(name, ShapeType.Structure)
        {
            CreateException = createException ?? throw new ArgumentNullException(nameof(createException));
        }

        public Func<ErrorResponse, AmazonServiceException> CreateException { get; }

        /// <summary>The <c>httpError</c> trait: the status code the service returns this error with, or null.</summary>
        public int? HttpError { get; init; }

        /// <summary>The <c>aws.protocols#awsQueryError</c> trait, or null. Its code replaces the shape name as the error code in awsQuery and awsQueryCompatible.</summary>
        public AwsQueryErrorTrait AwsQueryError { get; init; }
    }
}
