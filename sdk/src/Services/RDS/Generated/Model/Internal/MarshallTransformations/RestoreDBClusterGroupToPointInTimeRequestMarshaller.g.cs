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
    /// RestoreDBClusterGroupToPointInTime Request Marshaller
    /// </summary>
    public partial class RestoreDBClusterGroupToPointInTimeRequestMarshaller : IMarshaller<IRequest, RestoreDBClusterGroupToPointInTimeRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((RestoreDBClusterGroupToPointInTimeRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(RestoreDBClusterGroupToPointInTimeRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.RDS");
            request.HttpMethod = "POST";
            request.Parameters.Add("Action", "RestoreDBClusterGroupToPointInTime");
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
            if (publicRequest.IsSetMemberClusterOverrides())
            {
                if (publicRequest.MemberClusterOverrides.Count == 0)
                {
                    request.Parameters.Add("MemberClusterOverrides", "");
                }
                else
                {
                    int index0 = 1;
                    foreach (var item0 in publicRequest.MemberClusterOverrides)
                    {
                        if (item0.IsSetDBClusterIdentifier())
                        {
                            request.Parameters.Add("MemberClusterOverrides" + ".MemberClusterOverride" + "." + index0 + ".DBClusterIdentifier", StringUtils.FromString(item0.DBClusterIdentifier));
                        }
                        if (item0.IsSetProvisioningConfiguration())
                        {
                            if (item0.ProvisioningConfiguration.IsSetCopyTagsToSnapshot())
                            {
                                request.Parameters.Add("MemberClusterOverrides" + ".MemberClusterOverride" + "." + index0 + ".ProvisioningConfiguration" + ".CopyTagsToSnapshot", StringUtils.FromBool(item0.ProvisioningConfiguration.CopyTagsToSnapshot.Value));
                            }
                            if (item0.ProvisioningConfiguration.IsSetDBSubnetGroupName())
                            {
                                request.Parameters.Add("MemberClusterOverrides" + ".MemberClusterOverride" + "." + index0 + ".ProvisioningConfiguration" + ".DBSubnetGroupName", StringUtils.FromString(item0.ProvisioningConfiguration.DBSubnetGroupName));
                            }
                            if (item0.ProvisioningConfiguration.IsSetDeletionProtection())
                            {
                                request.Parameters.Add("MemberClusterOverrides" + ".MemberClusterOverride" + "." + index0 + ".ProvisioningConfiguration" + ".DeletionProtection", StringUtils.FromBool(item0.ProvisioningConfiguration.DeletionProtection.Value));
                            }
                            if (item0.ProvisioningConfiguration.IsSetEngineLifecycleSupport())
                            {
                                request.Parameters.Add("MemberClusterOverrides" + ".MemberClusterOverride" + "." + index0 + ".ProvisioningConfiguration" + ".EngineLifecycleSupport", StringUtils.FromString(item0.ProvisioningConfiguration.EngineLifecycleSupport));
                            }
                            if (item0.ProvisioningConfiguration.IsSetKmsKeyId())
                            {
                                request.Parameters.Add("MemberClusterOverrides" + ".MemberClusterOverride" + "." + index0 + ".ProvisioningConfiguration" + ".KmsKeyId", StringUtils.FromString(item0.ProvisioningConfiguration.KmsKeyId));
                            }
                            if (item0.ProvisioningConfiguration.IsSetTagSpecifications())
                            {
                                if (item0.ProvisioningConfiguration.TagSpecifications.Count == 0)
                                {
                                    request.Parameters.Add("MemberClusterOverrides" + ".MemberClusterOverride" + "." + index0 + ".ProvisioningConfiguration" + ".TagSpecifications", "");
                                }
                                else
                                {
                                    int index2 = 1;
                                    foreach (var item2 in item0.ProvisioningConfiguration.TagSpecifications)
                                    {
                                        if (item2.IsSetResourceType())
                                        {
                                            request.Parameters.Add("MemberClusterOverrides" + ".MemberClusterOverride" + "." + index0 + ".ProvisioningConfiguration" + ".TagSpecifications" + ".item" + "." + index2 + ".ResourceType", StringUtils.FromString(item2.ResourceType));
                                        }
                                        if (item2.IsSetTags())
                                        {
                                            if (item2.Tags.Count == 0)
                                            {
                                                request.Parameters.Add("MemberClusterOverrides" + ".MemberClusterOverride" + "." + index0 + ".ProvisioningConfiguration" + ".TagSpecifications" + ".item" + "." + index2 + ".Tags", "");
                                            }
                                            else
                                            {
                                                int index3 = 1;
                                                foreach (var item3 in item2.Tags)
                                                {
                                                    if (item3.IsSetKey())
                                                    {
                                                        request.Parameters.Add("MemberClusterOverrides" + ".MemberClusterOverride" + "." + index0 + ".ProvisioningConfiguration" + ".TagSpecifications" + ".item" + "." + index2 + ".Tags" + ".Tag" + "." + index3 + ".Key", StringUtils.FromString(item3.Key));
                                                    }
                                                    if (item3.IsSetValue())
                                                    {
                                                        request.Parameters.Add("MemberClusterOverrides" + ".MemberClusterOverride" + "." + index0 + ".ProvisioningConfiguration" + ".TagSpecifications" + ".item" + "." + index2 + ".Tags" + ".Tag" + "." + index3 + ".Value", StringUtils.FromString(item3.Value));
                                                    }
                                                    index3++;
                                                }
                                            }
                                        }
                                        index2++;
                                    }
                                }
                            }
                            if (item0.ProvisioningConfiguration.IsSetTags())
                            {
                                if (item0.ProvisioningConfiguration.Tags.Count == 0)
                                {
                                    request.Parameters.Add("MemberClusterOverrides" + ".MemberClusterOverride" + "." + index0 + ".ProvisioningConfiguration" + ".Tags", "");
                                }
                                else
                                {
                                    int index2 = 1;
                                    foreach (var item2 in item0.ProvisioningConfiguration.Tags)
                                    {
                                        if (item2.IsSetKey())
                                        {
                                            request.Parameters.Add("MemberClusterOverrides" + ".MemberClusterOverride" + "." + index0 + ".ProvisioningConfiguration" + ".Tags" + ".Tag" + "." + index2 + ".Key", StringUtils.FromString(item2.Key));
                                        }
                                        if (item2.IsSetValue())
                                        {
                                            request.Parameters.Add("MemberClusterOverrides" + ".MemberClusterOverride" + "." + index0 + ".ProvisioningConfiguration" + ".Tags" + ".Tag" + "." + index2 + ".Value", StringUtils.FromString(item2.Value));
                                        }
                                        index2++;
                                    }
                                }
                            }
                        }
                        if (item0.IsSetSourceDBClusterResourceId())
                        {
                            request.Parameters.Add("MemberClusterOverrides" + ".MemberClusterOverride" + "." + index0 + ".SourceDBClusterResourceId", StringUtils.FromString(item0.SourceDBClusterResourceId));
                        }
                        index0++;
                    }
                }
            }
            if (publicRequest.IsSetMemberClusterProvisioningConfiguration())
            {
                if (publicRequest.MemberClusterProvisioningConfiguration.IsSetCopyTagsToSnapshot())
                {
                    request.Parameters.Add("MemberClusterProvisioningConfiguration" + ".CopyTagsToSnapshot", StringUtils.FromBool(publicRequest.MemberClusterProvisioningConfiguration.CopyTagsToSnapshot.Value));
                }
                if (publicRequest.MemberClusterProvisioningConfiguration.IsSetDBSubnetGroupName())
                {
                    request.Parameters.Add("MemberClusterProvisioningConfiguration" + ".DBSubnetGroupName", StringUtils.FromString(publicRequest.MemberClusterProvisioningConfiguration.DBSubnetGroupName));
                }
                if (publicRequest.MemberClusterProvisioningConfiguration.IsSetDeletionProtection())
                {
                    request.Parameters.Add("MemberClusterProvisioningConfiguration" + ".DeletionProtection", StringUtils.FromBool(publicRequest.MemberClusterProvisioningConfiguration.DeletionProtection.Value));
                }
                if (publicRequest.MemberClusterProvisioningConfiguration.IsSetEngineLifecycleSupport())
                {
                    request.Parameters.Add("MemberClusterProvisioningConfiguration" + ".EngineLifecycleSupport", StringUtils.FromString(publicRequest.MemberClusterProvisioningConfiguration.EngineLifecycleSupport));
                }
                if (publicRequest.MemberClusterProvisioningConfiguration.IsSetKmsKeyId())
                {
                    request.Parameters.Add("MemberClusterProvisioningConfiguration" + ".KmsKeyId", StringUtils.FromString(publicRequest.MemberClusterProvisioningConfiguration.KmsKeyId));
                }
                if (publicRequest.MemberClusterProvisioningConfiguration.IsSetTagSpecifications())
                {
                    if (publicRequest.MemberClusterProvisioningConfiguration.TagSpecifications.Count == 0)
                    {
                        request.Parameters.Add("MemberClusterProvisioningConfiguration" + ".TagSpecifications", "");
                    }
                    else
                    {
                        int index1 = 1;
                        foreach (var item1 in publicRequest.MemberClusterProvisioningConfiguration.TagSpecifications)
                        {
                            if (item1.IsSetResourceType())
                            {
                                request.Parameters.Add("MemberClusterProvisioningConfiguration" + ".TagSpecifications" + ".item" + "." + index1 + ".ResourceType", StringUtils.FromString(item1.ResourceType));
                            }
                            if (item1.IsSetTags())
                            {
                                if (item1.Tags.Count == 0)
                                {
                                    request.Parameters.Add("MemberClusterProvisioningConfiguration" + ".TagSpecifications" + ".item" + "." + index1 + ".Tags", "");
                                }
                                else
                                {
                                    int index2 = 1;
                                    foreach (var item2 in item1.Tags)
                                    {
                                        if (item2.IsSetKey())
                                        {
                                            request.Parameters.Add("MemberClusterProvisioningConfiguration" + ".TagSpecifications" + ".item" + "." + index1 + ".Tags" + ".Tag" + "." + index2 + ".Key", StringUtils.FromString(item2.Key));
                                        }
                                        if (item2.IsSetValue())
                                        {
                                            request.Parameters.Add("MemberClusterProvisioningConfiguration" + ".TagSpecifications" + ".item" + "." + index1 + ".Tags" + ".Tag" + "." + index2 + ".Value", StringUtils.FromString(item2.Value));
                                        }
                                        index2++;
                                    }
                                }
                            }
                            index1++;
                        }
                    }
                }
                if (publicRequest.MemberClusterProvisioningConfiguration.IsSetTags())
                {
                    if (publicRequest.MemberClusterProvisioningConfiguration.Tags.Count == 0)
                    {
                        request.Parameters.Add("MemberClusterProvisioningConfiguration" + ".Tags", "");
                    }
                    else
                    {
                        int index1 = 1;
                        foreach (var item1 in publicRequest.MemberClusterProvisioningConfiguration.Tags)
                        {
                            if (item1.IsSetKey())
                            {
                                request.Parameters.Add("MemberClusterProvisioningConfiguration" + ".Tags" + ".Tag" + "." + index1 + ".Key", StringUtils.FromString(item1.Key));
                            }
                            if (item1.IsSetValue())
                            {
                                request.Parameters.Add("MemberClusterProvisioningConfiguration" + ".Tags" + ".Tag" + "." + index1 + ".Value", StringUtils.FromString(item1.Value));
                            }
                            index1++;
                        }
                    }
                }
            }
            if (publicRequest.IsSetPreferredBackupWindow())
            {
                request.Parameters.Add("PreferredBackupWindow", StringUtils.FromString(publicRequest.PreferredBackupWindow));
            }
            if (publicRequest.IsSetPreferredMaintenanceWindow())
            {
                request.Parameters.Add("PreferredMaintenanceWindow", StringUtils.FromString(publicRequest.PreferredMaintenanceWindow));
            }
            if (publicRequest.IsSetRestoreToTime())
            {
                request.Parameters.Add("RestoreToTime", StringUtils.FromDateTimeToISO8601WithOptionalMs(publicRequest.RestoreToTime.Value));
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
            if (publicRequest.IsSetSourceDBClusterGroupIdentifier())
            {
                request.Parameters.Add("SourceDBClusterGroupIdentifier", StringUtils.FromString(publicRequest.SourceDBClusterGroupIdentifier));
            }
            if (publicRequest.IsSetSourceDBClusterGroupResourceId())
            {
                request.Parameters.Add("SourceDBClusterGroupResourceId", StringUtils.FromString(publicRequest.SourceDBClusterGroupResourceId));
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
            if (publicRequest.IsSetUseLatestRestorableTime())
            {
                request.Parameters.Add("UseLatestRestorableTime", StringUtils.FromBool(publicRequest.UseLatestRestorableTime.Value));
            }

#if !NETFRAMEWORK
            request.ContentStream = Amazon.Util.AWSSDKUtils.WriteParametersToPooledStream(request);
#else
            request.Content = Amazon.Util.AWSSDKUtils.GetRequestPayloadBytes(request);
#endif

            return request;
        }

        private static readonly RestoreDBClusterGroupToPointInTimeRequestMarshaller _instance = new();

        internal static RestoreDBClusterGroupToPointInTimeRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static RestoreDBClusterGroupToPointInTimeRequestMarshaller Instance => _instance;
    }
}
