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
    /// DeleteWorkGroup Request Marshaller
    /// </summary>
    public partial class DeleteWorkGroupRequestMarshaller : IMarshaller<IRequest, DeleteWorkGroupRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((DeleteWorkGroupRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(DeleteWorkGroupRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Athena");
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2017-05-18";
            request.HttpMethod = "DELETE";

            if (publicRequest.IsSetRecursiveDeleteOption())
            {
                request.Parameters.Add("RecursiveDeleteOption", StringUtils.FromBool(publicRequest.RecursiveDeleteOption.Value));
            }

            if (!publicRequest.IsSetWorkGroup())
            {
                throw new AmazonAthenaException("Request object does not have required field WorkGroup set");
            }
            request.AddPathResource("{WorkGroup}", StringUtils.FromString(publicRequest.WorkGroup));

            request.ResourcePath = "/workgroups/{WorkGroup}";

            request.UseQueryString = true;

            return request;
        }

        private static readonly DeleteWorkGroupRequestMarshaller _instance = new();

        internal static DeleteWorkGroupRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static DeleteWorkGroupRequestMarshaller Instance => _instance;
    }
}
