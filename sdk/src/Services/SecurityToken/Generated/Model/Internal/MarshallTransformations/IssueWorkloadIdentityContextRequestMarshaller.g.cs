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

using Amazon.SecurityToken.Model;
#pragma warning disable CS0612,CS0618

namespace Amazon.SecurityToken.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// IssueWorkloadIdentityContext Request Marshaller
    /// </summary>
    public partial class IssueWorkloadIdentityContextRequestMarshaller : IMarshaller<IRequest, IssueWorkloadIdentityContextRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((IssueWorkloadIdentityContextRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(IssueWorkloadIdentityContextRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.SecurityToken");
            request.HttpMethod = "POST";
            request.Parameters.Add("Action", "IssueWorkloadIdentityContext");
            request.Parameters.Add("Version", "2011-06-15");

            if (publicRequest.IsSetAttestationDocument())
            {
                request.Parameters.Add("AttestationDocument", StringUtils.FromString(publicRequest.AttestationDocument));
            }
            if (publicRequest.IsSetDurationSeconds())
            {
                request.Parameters.Add("DurationSeconds", StringUtils.FromInt(publicRequest.DurationSeconds.Value));
            }
            if (publicRequest.IsSetSessionDurationSeconds())
            {
                request.Parameters.Add("SessionDurationSeconds", StringUtils.FromInt(publicRequest.SessionDurationSeconds.Value));
            }
            if (publicRequest.IsSetTargetRoleArn())
            {
                request.Parameters.Add("TargetRoleArn", StringUtils.FromString(publicRequest.TargetRoleArn));
            }
            if (publicRequest.IsSetWorkloadIdentityTemplateArn())
            {
                request.Parameters.Add("WorkloadIdentityTemplateArn", StringUtils.FromString(publicRequest.WorkloadIdentityTemplateArn));
            }

#if !NETFRAMEWORK
            request.ContentStream = Amazon.Util.AWSSDKUtils.WriteParametersToPooledStream(request);
#else
            request.Content = Amazon.Util.AWSSDKUtils.GetRequestPayloadBytes(request);
#endif

            return request;
        }

        private static readonly IssueWorkloadIdentityContextRequestMarshaller _instance = new();

        internal static IssueWorkloadIdentityContextRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static IssueWorkloadIdentityContextRequestMarshaller Instance => _instance;
    }
}
