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
using System.Globalization;
using System.IO;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Internal.Util;

using Amazon.IdentityManagement.Model;
#pragma warning disable CS0612,CS0618

namespace Amazon.IdentityManagement.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// UpdateWorkloadIdentityProviderOutboundSigner Request Marshaller
    /// </summary>
    public partial class UpdateWorkloadIdentityProviderOutboundSignerRequestMarshaller : IMarshaller<IRequest, UpdateWorkloadIdentityProviderOutboundSignerRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((UpdateWorkloadIdentityProviderOutboundSignerRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(UpdateWorkloadIdentityProviderOutboundSignerRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.IdentityManagement");
            request.HttpMethod = "POST";
            request.Parameters.Add("Action", "UpdateWorkloadIdentityProviderOutboundSigner");
            request.Parameters.Add("Version", "2010-05-08");

            if (publicRequest.IsSetOutboundSigner())
            {
                if (publicRequest.OutboundSigner.IsSetX509())
                {
                    if (publicRequest.OutboundSigner.X509.IsSetAccountId())
                    {
                        request.Parameters.Add("OutboundSigner" + ".X509" + ".AccountId", StringUtils.FromString(publicRequest.OutboundSigner.X509.AccountId));
                    }
                    if (publicRequest.OutboundSigner.X509.IsSetCertificateAuthorityId())
                    {
                        request.Parameters.Add("OutboundSigner" + ".X509" + ".CertificateAuthorityId", StringUtils.FromString(publicRequest.OutboundSigner.X509.CertificateAuthorityId));
                    }
                }
            }
            if (publicRequest.IsSetSigningDelayInHours())
            {
                request.Parameters.Add("SigningDelayInHours", StringUtils.FromInt(publicRequest.SigningDelayInHours.Value));
            }
            if (publicRequest.IsSetWorkloadIdentityProviderArn())
            {
                request.Parameters.Add("WorkloadIdentityProviderArn", StringUtils.FromString(publicRequest.WorkloadIdentityProviderArn));
            }

#if !NETFRAMEWORK
            request.ContentStream = Amazon.Util.AWSSDKUtils.WriteParametersToPooledStream(request);
#else
            request.Content = Amazon.Util.AWSSDKUtils.GetRequestPayloadBytes(request);
#endif

            return request;
        }

        private static readonly UpdateWorkloadIdentityProviderOutboundSignerRequestMarshaller _instance = new();

        internal static UpdateWorkloadIdentityProviderOutboundSignerRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static UpdateWorkloadIdentityProviderOutboundSignerRequestMarshaller Instance => _instance;
    }
}
