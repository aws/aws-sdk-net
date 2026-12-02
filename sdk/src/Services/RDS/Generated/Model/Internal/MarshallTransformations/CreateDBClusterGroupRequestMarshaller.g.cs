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

using Amazon.RDS.Model;
#pragma warning disable CS0612,CS0618

namespace Amazon.RDS.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateDBClusterGroup Request Marshaller
    /// </summary>
    public partial class CreateDBClusterGroupRequestMarshaller : IMarshaller<IRequest, CreateDBClusterGroupRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateDBClusterGroupRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateDBClusterGroupRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.RDS");
            request.HttpMethod = "POST";
            request.Parameters.Add("Action", "CreateDBClusterGroup");
            request.Parameters.Add("Version", "2014-10-31");

            if (publicRequest.IsSetAdminUserPassword())
            {
                request.Parameters.Add("AdminUserPassword", StringUtils.FromString(publicRequest.AdminUserPassword));
            }
            if (publicRequest.IsSetAdminUsername())
            {
                request.Parameters.Add("AdminUsername", StringUtils.FromString(publicRequest.AdminUsername));
            }
            if (publicRequest.IsSetBackupRetentionPeriod())
            {
                request.Parameters.Add("BackupRetentionPeriod", StringUtils.FromInt(publicRequest.BackupRetentionPeriod.Value));
            }
            if (publicRequest.IsSetCopyTagsToSnapshot())
            {
                request.Parameters.Add("CopyTagsToSnapshot", StringUtils.FromBool(publicRequest.CopyTagsToSnapshot.Value));
            }
            if (publicRequest.IsSetDBClusterGroupIdentifier())
            {
                request.Parameters.Add("DBClusterGroupIdentifier", StringUtils.FromString(publicRequest.DBClusterGroupIdentifier));
            }
            if (publicRequest.IsSetDeletionProtection())
            {
                request.Parameters.Add("DeletionProtection", StringUtils.FromBool(publicRequest.DeletionProtection.Value));
            }
            if (publicRequest.IsSetEnableRouting())
            {
                request.Parameters.Add("EnableRouting", StringUtils.FromBool(publicRequest.EnableRouting.Value));
            }
            if (publicRequest.IsSetEngine())
            {
                request.Parameters.Add("Engine", StringUtils.FromString(publicRequest.Engine));
            }
            if (publicRequest.IsSetPreferredBackupWindow())
            {
                request.Parameters.Add("PreferredBackupWindow", StringUtils.FromString(publicRequest.PreferredBackupWindow));
            }
            if (publicRequest.IsSetPreferredMaintenanceWindow())
            {
                request.Parameters.Add("PreferredMaintenanceWindow", StringUtils.FromString(publicRequest.PreferredMaintenanceWindow));
            }
            if (publicRequest.IsSetRoutingEndpointConfiguration())
            {
                if (publicRequest.RoutingEndpointConfiguration.IsSetNetworkType())
                {
                    request.Parameters.Add("RoutingEndpointConfiguration" + ".NetworkType", StringUtils.FromString(publicRequest.RoutingEndpointConfiguration.NetworkType));
                }
                if (publicRequest.RoutingEndpointConfiguration.IsSetParameters())
                {
                    int index1 = 1;
                    foreach (var kvp1 in publicRequest.RoutingEndpointConfiguration.Parameters)
                    {
                        request.Parameters.Add("RoutingEndpointConfiguration" + ".Parameters" + ".entry" + "." + index1 + ".key", StringUtils.FromString(kvp1.Key));
                        request.Parameters.Add("RoutingEndpointConfiguration" + ".Parameters" + ".entry" + "." + index1 + ".value", StringUtils.FromString(kvp1.Value));
                        index1++;
                    }
                }
                if (publicRequest.RoutingEndpointConfiguration.IsSetVpcSecurityGroupIds())
                {
                    if (publicRequest.RoutingEndpointConfiguration.VpcSecurityGroupIds.Count == 0)
                    {
                        request.Parameters.Add("RoutingEndpointConfiguration" + ".VpcSecurityGroupIds", "");
                    }
                    else
                    {
                        int index1 = 1;
                        foreach (var item1 in publicRequest.RoutingEndpointConfiguration.VpcSecurityGroupIds)
                        {
                            request.Parameters.Add("RoutingEndpointConfiguration" + ".VpcSecurityGroupIds" + ".VpcSecurityGroupId" + "." + index1, StringUtils.FromString(item1));
                            index1++;
                        }
                    }
                }
                if (publicRequest.RoutingEndpointConfiguration.IsSetVpcSubnetIds())
                {
                    if (publicRequest.RoutingEndpointConfiguration.VpcSubnetIds.Count == 0)
                    {
                        request.Parameters.Add("RoutingEndpointConfiguration" + ".VpcSubnetIds", "");
                    }
                    else
                    {
                        int index1 = 1;
                        foreach (var item1 in publicRequest.RoutingEndpointConfiguration.VpcSubnetIds)
                        {
                            request.Parameters.Add("RoutingEndpointConfiguration" + ".VpcSubnetIds" + ".SubnetIdentifier" + "." + index1, StringUtils.FromString(item1));
                            index1++;
                        }
                    }
                }
            }
            if (publicRequest.IsSetTagSpecifications())
            {
                if (publicRequest.TagSpecifications.Count == 0)
                {
                    request.Parameters.Add("TagSpecifications", "");
                }
                else
                {
                    int index0 = 1;
                    foreach (var item0 in publicRequest.TagSpecifications)
                    {
                        if (item0.IsSetResourceType())
                        {
                            request.Parameters.Add("TagSpecifications" + ".item" + "." + index0 + ".ResourceType", StringUtils.FromString(item0.ResourceType));
                        }
                        if (item0.IsSetTags())
                        {
                            if (item0.Tags.Count == 0)
                            {
                                request.Parameters.Add("TagSpecifications" + ".item" + "." + index0 + ".Tags", "");
                            }
                            else
                            {
                                int index1 = 1;
                                foreach (var item1 in item0.Tags)
                                {
                                    if (item1.IsSetKey())
                                    {
                                        request.Parameters.Add("TagSpecifications" + ".item" + "." + index0 + ".Tags" + ".Tag" + "." + index1 + ".Key", StringUtils.FromString(item1.Key));
                                    }
                                    if (item1.IsSetValue())
                                    {
                                        request.Parameters.Add("TagSpecifications" + ".item" + "." + index0 + ".Tags" + ".Tag" + "." + index1 + ".Value", StringUtils.FromString(item1.Value));
                                    }
                                    index1++;
                                }
                            }
                        }
                        index0++;
                    }
                }
            }
            if (publicRequest.IsSetTags())
            {
                if (publicRequest.Tags.Count == 0)
                {
                    request.Parameters.Add("Tags", "");
                }
                else
                {
                    int index0 = 1;
                    foreach (var item0 in publicRequest.Tags)
                    {
                        if (item0.IsSetKey())
                        {
                            request.Parameters.Add("Tags" + ".Tag" + "." + index0 + ".Key", StringUtils.FromString(item0.Key));
                        }
                        if (item0.IsSetValue())
                        {
                            request.Parameters.Add("Tags" + ".Tag" + "." + index0 + ".Value", StringUtils.FromString(item0.Value));
                        }
                        index0++;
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

        private static readonly CreateDBClusterGroupRequestMarshaller _instance = new();

        internal static CreateDBClusterGroupRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateDBClusterGroupRequestMarshaller Instance => _instance;
    }
}
