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
    /// ModifyVolume Request Marshaller
    /// </summary>
    public partial class ModifyVolumeRequestMarshaller : IMarshaller<IRequest, ModifyVolumeRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((ModifyVolumeRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(ModifyVolumeRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.EC2");
            request.HttpMethod = "POST";
            request.Parameters.Add("Action", "ModifyVolume");
            request.Parameters.Add("Version", "2016-11-15");

            if (publicRequest.IsSetDryRun())
            {
                request.Parameters.Add("DryRun", StringUtils.FromBool(publicRequest.DryRun.Value));
            }
            if (publicRequest.IsSetIops())
            {
                request.Parameters.Add("Iops", StringUtils.FromInt(publicRequest.Iops.Value));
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
                if (publicRequest.MultiAvailabilityZoneConfiguration.IsSetForceDetachStandby())
                {
                    request.Parameters.Add("MultiAvailabilityZoneConfiguration" + ".ForceDetachStandby", StringUtils.FromBool(publicRequest.MultiAvailabilityZoneConfiguration.ForceDetachStandby.Value));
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
            if (publicRequest.IsSetSize())
            {
                request.Parameters.Add("Size", StringUtils.FromInt(publicRequest.Size.Value));
            }
            if (publicRequest.IsSetThroughput())
            {
                request.Parameters.Add("Throughput", StringUtils.FromInt(publicRequest.Throughput.Value));
            }
            if (publicRequest.IsSetTrimOnAttach())
            {
                request.Parameters.Add("TrimOnAttach", StringUtils.FromString(publicRequest.TrimOnAttach));
            }
            if (publicRequest.IsSetVolumeId())
            {
                request.Parameters.Add("VolumeId", StringUtils.FromString(publicRequest.VolumeId));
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

        private static readonly ModifyVolumeRequestMarshaller _instance = new();

        internal static ModifyVolumeRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static ModifyVolumeRequestMarshaller Instance => _instance;
    }
}
