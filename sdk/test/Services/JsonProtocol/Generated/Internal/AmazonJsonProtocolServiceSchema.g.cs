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
namespace Amazon.JsonProtocol.Internal
{
    /// <summary>
    /// The service schema of Sample Json 1.1 Protocol Service, for schema-based serde.
    /// </summary>
    internal static class AmazonJsonProtocolServiceSchema
    {
        internal static readonly Amazon.Runtime.Serde.Internal.ServiceSchema Service = new("JsonProtocol", "aws.protocoltests.json")
        {
            Version = "2018-01-01",
            ServiceName = "Amazon.JsonProtocol",
            CreateServiceException = static response => new Amazon.JsonProtocol.AmazonJsonProtocolException(response.Message, response.InnerException, response.Type, response.Code, response.RequestId, response.StatusCode),
        };
    }
}
