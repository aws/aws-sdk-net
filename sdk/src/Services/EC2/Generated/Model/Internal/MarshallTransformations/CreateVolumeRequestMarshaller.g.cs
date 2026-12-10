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

using Amazon.EC2.Model;
#pragma warning disable CS0612,CS0618

namespace Amazon.EC2.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// CreateVolume Request Marshaller
    /// </summary>
    public partial class CreateVolumeRequestMarshaller : IMarshaller<IRequest, CreateVolumeRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((CreateVolumeRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(CreateVolumeRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.EC2");
            request.HttpMethod = "POST";
            request.Parameters.Add("Action", "CreateVolume");
            request.Parameters.Add("Version", "2016-11-15");

            if (publicRequest.IsSetAvailabilityZone())
            {
                request.Parameters.Add("AvailabilityZone", StringUtils.FromString(publicRequest.AvailabilityZone));
            }
            if (publicRequest.IsSetAvailabilityZoneId())
            {
                request.Parameters.Add("AvailabilityZoneId", StringUtils.FromString(publicRequest.AvailabilityZoneId));
            }
            if (publicRequest.IsSetClientToken())
            {
                request.Parameters.Add("ClientToken", StringUtils.FromString(publicRequest.ClientToken));
            }
            else
            {
                request.Parameters.Add("ClientToken", StringUtils.FromString(Guid.NewGuid().ToString()));
            }
            if (publicRequest.IsSetDryRun())
            {
                request.Parameters.Add("DryRun", StringUtils.FromBool(publicRequest.DryRun.Value));
            }
            if (publicRequest.IsSetEncrypted())
            {
                request.Parameters.Add("Encrypted", StringUtils.FromBool(publicRequest.Encrypted.Value));
            }
            if (publicRequest.IsSetIops())
            {
                request.Parameters.Add("Iops", StringUtils.FromInt(publicRequest.Iops.Value));
            }
            if (publicRequest.IsSetKmsKeyId())
            {
                request.Parameters.Add("KmsKeyId", StringUtils.FromString(publicRequest.KmsKeyId));
            }
            if (publicRequest.IsSetMultiAttachEnabled())
            {
                request.Parameters.Add("MultiAttachEnabled", StringUtils.FromBool(publicRequest.MultiAttachEnabled.Value));
            }
            if (publicRequest.IsSetMultiAvailabilityZoneConfiguration())
            {
                if (publicRequest.MultiAvailabilityZoneConfiguration.IsSetConfigurationType())
                {
                    request.Parameters.Add("MultiAvailabilityZoneConfiguration" + ".ConfigurationType", StringUtils.FromString(publicRequest.MultiAvailabilityZoneConfiguration.ConfigurationType));
                }
                if (publicRequest.MultiAvailabilityZoneConfiguration.IsSetStandbyAvailabilityZones())
                {
                    if (publicRequest.MultiAvailabilityZoneConfiguration.StandbyAvailabilityZones.Count == 0)
                    {
                        request.Parameters.Add("MultiAvailabilityZoneConfiguration" + ".StandbyAvailabilityZone", "");
                    }
                    else
                    {
                        int index1 = 1;
                        foreach (var item1 in publicRequest.MultiAvailabilityZoneConfiguration.StandbyAvailabilityZones)
                        {
                            if (item1.IsSetAvailabilityZone())
                            {
                                request.Parameters.Add("MultiAvailabilityZoneConfiguration" + ".StandbyAvailabilityZone" + "." + index1 + ".AvailabilityZone", StringUtils.FromString(item1.AvailabilityZone));
                            }
                            if (item1.IsSetAvailabilityZoneId())
                            {
                                request.Parameters.Add("MultiAvailabilityZoneConfiguration" + ".StandbyAvailabilityZone" + "." + index1 + ".AvailabilityZoneId", StringUtils.FromString(item1.AvailabilityZoneId));
                            }
                            index1++;
                        }
                    }
                }
            }
            if (publicRequest.IsSetOperator())
            {
                if (publicRequest.Operator.IsSetPrincipal())
                {
                    request.Parameters.Add("Operator" + ".Principal", StringUtils.FromString(publicRequest.Operator.Principal));
                }
            }
            if (publicRequest.IsSetOutpostArn())
            {
                request.Parameters.Add("OutpostArn", StringUtils.FromString(publicRequest.OutpostArn));
            }
            if (publicRequest.IsSetSize())
            {
                request.Parameters.Add("Size", StringUtils.FromInt(publicRequest.Size.Value));
            }
            if (publicRequest.IsSetSnapshotId())
            {
                request.Parameters.Add("SnapshotId", StringUtils.FromString(publicRequest.SnapshotId));
            }
            if (publicRequest.IsSetTagSpecifications())
            {
                if (publicRequest.TagSpecifications.Count == 0)
                {
                    request.Parameters.Add("TagSpecification", "");
                }
                else
                {
                    int index0 = 1;
                    foreach (var item0 in publicRequest.TagSpecifications)
                    {
                        if (item0.IsSetResourceType())
                        {
                            request.Parameters.Add("TagSpecification" + "." + index0 + ".ResourceType", StringUtils.FromString(item0.ResourceType));
                        }
                        if (item0.IsSetTags())
                        {
                            if (item0.Tags.Count == 0)
                            {
                                request.Parameters.Add("TagSpecification" + "." + index0 + ".Tag", "");
                            }
                            else
                            {
                                int index1 = 1;
                                foreach (var item1 in item0.Tags)
                                {
                                    if (item1.IsSetKey())
                                    {
                                        request.Parameters.Add("TagSpecification" + "." + index0 + ".Tag" + "." + index1 + ".Key", StringUtils.FromString(item1.Key));
                                    }
                                    if (item1.IsSetValue())
                                    {
                                        request.Parameters.Add("TagSpecification" + "." + index0 + ".Tag" + "." + index1 + ".Value", StringUtils.FromString(item1.Value));
                                    }
                                    index1++;
                                }
                            }
                        }
                        index0++;
                    }
                }
            }
            if (publicRequest.IsSetThroughput())
            {
                request.Parameters.Add("Throughput", StringUtils.FromInt(publicRequest.Throughput.Value));
            }
            if (publicRequest.IsSetTrimOnAttach())
            {
                request.Parameters.Add("TrimOnAttach", StringUtils.FromString(publicRequest.TrimOnAttach));
            }
            if (publicRequest.IsSetVolumeInitializationRate())
            {
                request.Parameters.Add("VolumeInitializationRate", StringUtils.FromInt(publicRequest.VolumeInitializationRate.Value));
            }
            if (publicRequest.IsSetVolumePlacement())
            {
                if (publicRequest.VolumePlacement.IsSetGroupId())
                {
                    request.Parameters.Add("VolumePlacement" + ".GroupId", StringUtils.FromString(publicRequest.VolumePlacement.GroupId));
                }
                if (publicRequest.VolumePlacement.IsSetPartitionNumber())
                {
                    request.Parameters.Add("VolumePlacement" + ".PartitionNumber", StringUtils.FromInt(publicRequest.VolumePlacement.PartitionNumber.Value));
                }
            }
            if (publicRequest.IsSetVolumeType())
            {
                request.Parameters.Add("VolumeType", StringUtils.FromString(publicRequest.VolumeType));
            }

#if !NETFRAMEWORK
            request.ContentStream = Amazon.Util.AWSSDKUtils.WriteParametersToPooledStream(request);
#else
            request.Content = Amazon.Util.AWSSDKUtils.GetRequestPayloadBytes(request);
#endif

            return request;
        }

        private static readonly CreateVolumeRequestMarshaller _instance = new();

        internal static CreateVolumeRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static CreateVolumeRequestMarshaller Instance => _instance;
    }
}
