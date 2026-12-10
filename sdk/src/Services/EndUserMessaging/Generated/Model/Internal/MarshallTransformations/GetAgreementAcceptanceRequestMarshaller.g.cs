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

using Amazon.EndUserMessaging.Model;
using System.Globalization;
#if !NETFRAMEWORK
using ThirdParty.RuntimeBackports;
#endif
#pragma warning disable CS0612,CS0618

namespace Amazon.EndUserMessaging.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// GetAgreementAcceptance Request Marshaller
    /// </summary>
    public partial class GetAgreementAcceptanceRequestMarshaller : IMarshaller<IRequest, GetAgreementAcceptanceRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((GetAgreementAcceptanceRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(GetAgreementAcceptanceRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.EndUserMessaging");
            request.Headers[Amazon.Util.HeaderKeys.XAmzApiVersion] = "2026-09-21";
            request.HttpMethod = "GET";

            if (publicRequest.IsSetIncludeAgreement())
            {
                request.Parameters.Add("includeAgreement", StringUtils.FromBool(publicRequest.IncludeAgreement.Value));
            }

            if (!publicRequest.IsSetAcceptanceId())
            {
                throw new AmazonEndUserMessagingException("Request object does not have required field AcceptanceId set");
            }
            request.AddPathResource("{acceptanceId+}", StringUtils.FromString(publicRequest.AcceptanceId.TrimStart('/')));

            request.ResourcePath = "/v1/agreement-acceptances/{acceptanceId+}";

            request.UseQueryString = true;

            return request;
        }

        private static readonly GetAgreementAcceptanceRequestMarshaller _instance = new();

        internal static GetAgreementAcceptanceRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static GetAgreementAcceptanceRequestMarshaller Instance => _instance;
    }
}
