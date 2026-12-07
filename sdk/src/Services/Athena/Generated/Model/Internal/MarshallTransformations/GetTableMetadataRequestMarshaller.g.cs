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
using System.IO;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;
using System.Text.Json;
using System.Buffers;

using Amazon.Athena.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.Athena.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// GetTableMetadata Request Marshaller
    /// </summary>
    public partial class GetTableMetadataRequestMarshaller : IMarshaller<IRequest, GetTableMetadataRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((GetTableMetadataRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(GetTableMetadataRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Athena");
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2017-05-18";
            request.HttpMethod = "GET";

            if (publicRequest.IsSetWorkGroup())
            {
                request.Parameters.Add("WorkGroup", StringUtils.FromString(publicRequest.WorkGroup));
            }

            if (!publicRequest.IsSetCatalogName())
            {
                throw new AmazonAthenaException("Request object does not have required field CatalogName set");
            }
            request.AddPathResource("{CatalogName}", StringUtils.FromString(publicRequest.CatalogName));

            if (!publicRequest.IsSetDatabaseName())
            {
                throw new AmazonAthenaException("Request object does not have required field DatabaseName set");
            }
            request.AddPathResource("{DatabaseName}", StringUtils.FromString(publicRequest.DatabaseName));

            if (!publicRequest.IsSetTableName())
            {
                throw new AmazonAthenaException("Request object does not have required field TableName set");
            }
            request.AddPathResource("{TableName}", StringUtils.FromString(publicRequest.TableName));

            request.ResourcePath = "/data-catalogs/{CatalogName}/databases/{DatabaseName}/tables/{TableName}";

            request.UseQueryString = true;

            return request;
        }

        private static readonly GetTableMetadataRequestMarshaller _instance = new();

        internal static GetTableMetadataRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static GetTableMetadataRequestMarshaller Instance => _instance;
    }
}
