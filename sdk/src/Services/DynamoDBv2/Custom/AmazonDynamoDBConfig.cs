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

namespace Amazon.DynamoDBv2
{
    public partial class AmazonDynamoDBConfig
    {
        /// <summary>
        /// Whether to ask DynamoDB for gzip-compressed responses, which the client decompresses. This reduces the amount
        /// of data received, at the cost of some CPU time for each compressed response. DynamoDB decides which responses
        /// it compresses. The value is read when the service client is created.
        /// The default value is "true". Set to "false" to receive uncompressed responses.
        /// </summary>
        public bool EnableResponseCompression { get; set; } = true;
    }
}
