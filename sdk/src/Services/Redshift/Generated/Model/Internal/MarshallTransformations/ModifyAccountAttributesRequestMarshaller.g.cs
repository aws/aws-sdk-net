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

using Amazon.Redshift.Model;
#pragma warning disable CS0612,CS0618

namespace Amazon.Redshift.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// ModifyAccountAttributes Request Marshaller
    /// </summary>
    public partial class ModifyAccountAttributesRequestMarshaller : IMarshaller<IRequest, ModifyAccountAttributesRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((ModifyAccountAttributesRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(ModifyAccountAttributesRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.Redshift");
            request.HttpMethod = "POST";
            request.Parameters.Add("Action", "ModifyAccountAttributes");
            request.Parameters.Add("Version", "2012-12-01");

            if (publicRequest.IsSetIdentityConfiguration())
            {
                if (publicRequest.IdentityConfiguration.IsSetIdentityFederation())
                {
                    if (publicRequest.IdentityConfiguration.IdentityFederation.IsSetMode())
                    {
                        request.Parameters.Add("IdentityConfiguration" + ".IdentityFederation" + ".Mode", StringUtils.FromString(publicRequest.IdentityConfiguration.IdentityFederation.Mode));
                    }
                }
                if (publicRequest.IdentityConfiguration.IsSetSystemRolesFederation())
                {
                    if (publicRequest.IdentityConfiguration.SystemRolesFederation.IsSetRoles())
                    {
                        if (publicRequest.IdentityConfiguration.SystemRolesFederation.Roles.Count == 0)
                        {
                            request.Parameters.Add("IdentityConfiguration" + ".SystemRolesFederation" + ".Roles", "");
                        }
                        else
                        {
                            int index2 = 1;
                            foreach (var item2 in publicRequest.IdentityConfiguration.SystemRolesFederation.Roles)
                            {
                                request.Parameters.Add("IdentityConfiguration" + ".SystemRolesFederation" + ".Roles" + ".SystemRoleName" + "." + index2, StringUtils.FromString(item2));
                                index2++;
                            }
                        }
                    }
                }
            }

#if !NETFRAMEWORK
            request.ContentStream = Amazon.Util.AWSSDKUtils.WriteParametersToPooledStream(request);
#else
            request.Content = Amazon.Util.AWSSDKUtils.GetRequestPayloadBytes(request);
#endif

            return request;
        }

        private static readonly ModifyAccountAttributesRequestMarshaller _instance = new();

        internal static ModifyAccountAttributesRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ModifyAccountAttributesRequestMarshaller Instance => _instance;
    }
}
