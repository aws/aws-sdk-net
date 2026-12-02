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

namespace Amazon.Runtime.Serde.Internal
{
    /// <summary>
    /// The <c>aws.protocols#awsQueryError</c> trait: the error code and status the awsQuery service returns.
    /// </summary>
    public sealed class AwsQueryErrorTrait
    {
        public AwsQueryErrorTrait(string code, int httpResponseCode)
        {
            Code = code ?? throw new ArgumentNullException(nameof(code));
            HttpResponseCode = httpResponseCode;
        }

        public string Code { get; }

        public int HttpResponseCode { get; }
    }
}
