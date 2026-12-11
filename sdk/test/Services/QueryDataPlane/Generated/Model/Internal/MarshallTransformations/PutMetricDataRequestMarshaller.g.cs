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

using Amazon.QueryDataPlane.Model;
#pragma warning disable CS0612,CS0618

namespace Amazon.QueryDataPlane.Model.Internal.MarshallTransformations
{
    /// <summary>
    /// PutMetricData Request Marshaller
    /// </summary>
    public partial class PutMetricDataRequestMarshaller : IMarshaller<IRequest, PutMetricDataRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((PutMetricDataRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(PutMetricDataRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.QueryDataPlane");
            request.HttpMethod = "POST";
            request.Parameters.Add("Action", "PutMetricData");
            request.Parameters.Add("Version", "1999-12-31");

            if (publicRequest.IsSetEntityMetricData())
            {
                if (publicRequest.EntityMetricData.Count == 0)
                {
                    request.Parameters.Add("EntityMetricData", "");
                }
                else
                {
                    int index0 = 1;
                    foreach (var item0 in publicRequest.EntityMetricData)
                    {
                        if (item0.IsSetEntity())
                        {
                            if (item0.Entity.IsSetAttributes())
                            {
                                int index2 = 1;
                                foreach (var kvp2 in item0.Entity.Attributes)
                                {
                                    request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".Entity" + ".Attributes" + ".entry" + "." + index2 + ".key", StringUtils.FromString(kvp2.Key));
                                    request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".Entity" + ".Attributes" + ".entry" + "." + index2 + ".value", StringUtils.FromString(kvp2.Value));
                                    index2++;
                                }
                            }
                            if (item0.Entity.IsSetKeyAttributes())
                            {
                                int index2 = 1;
                                foreach (var kvp2 in item0.Entity.KeyAttributes)
                                {
                                    request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".Entity" + ".KeyAttributes" + ".entry" + "." + index2 + ".key", StringUtils.FromString(kvp2.Key));
                                    request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".Entity" + ".KeyAttributes" + ".entry" + "." + index2 + ".value", StringUtils.FromString(kvp2.Value));
                                    index2++;
                                }
                            }
                        }
                        if (item0.IsSetMetricData())
                        {
                            if (item0.MetricData.Count == 0)
                            {
                                request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData", "");
                            }
                            else
                            {
                                int index1 = 1;
                                foreach (var item1 in item0.MetricData)
                                {
                                    if (item1.IsSetCounts())
                                    {
                                        if (item1.Counts.Count == 0)
                                        {
                                            request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".Counts", "");
                                        }
                                        else
                                        {
                                            int index2 = 1;
                                            foreach (var item2 in item1.Counts)
                                            {
                                                request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".Counts" + ".member" + "." + index2, StringUtils.FromDouble(item2));
                                                index2++;
                                            }
                                        }
                                    }
                                    if (item1.IsSetDimensions())
                                    {
                                        if (item1.Dimensions.Count == 0)
                                        {
                                            request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".Dimensions", "");
                                        }
                                        else
                                        {
                                            int index2 = 1;
                                            foreach (var item2 in item1.Dimensions)
                                            {
                                                if (item2.IsSetName())
                                                {
                                                    request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".Dimensions" + ".member" + "." + index2 + ".Name", StringUtils.FromString(item2.Name));
                                                }
                                                if (item2.IsSetValue())
                                                {
                                                    request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".Dimensions" + ".member" + "." + index2 + ".Value", StringUtils.FromString(item2.Value));
                                                }
                                                index2++;
                                            }
                                        }
                                    }
                                    if (item1.IsSetMetricName())
                                    {
                                        request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".MetricName", StringUtils.FromString(item1.MetricName));
                                    }
                                    if (item1.IsSetStatisticValues())
                                    {
                                        if (item1.StatisticValues.IsSetMaximum())
                                        {
                                            request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".StatisticValues" + ".Maximum", StringUtils.FromDouble(item1.StatisticValues.Maximum.Value));
                                        }
                                        if (item1.StatisticValues.IsSetMinimum())
                                        {
                                            request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".StatisticValues" + ".Minimum", StringUtils.FromDouble(item1.StatisticValues.Minimum.Value));
                                        }
                                        if (item1.StatisticValues.IsSetSampleCount())
                                        {
                                            request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".StatisticValues" + ".SampleCount", StringUtils.FromDouble(item1.StatisticValues.SampleCount.Value));
                                        }
                                        if (item1.StatisticValues.IsSetSum())
                                        {
                                            request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".StatisticValues" + ".Sum", StringUtils.FromDouble(item1.StatisticValues.Sum.Value));
                                        }
                                    }
                                    if (item1.IsSetStorageResolution())
                                    {
                                        request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".StorageResolution", StringUtils.FromInt(item1.StorageResolution.Value));
                                    }
                                    if (item1.IsSetTimestamp())
                                    {
                                        request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".Timestamp", StringUtils.FromDateTimeToISO8601WithOptionalMs(item1.Timestamp.Value));
                                    }
                                    if (item1.IsSetUnit())
                                    {
                                        request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".Unit", StringUtils.FromString(item1.Unit));
                                    }
                                    if (item1.IsSetValue())
                                    {
                                        request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".Value", StringUtils.FromDouble(item1.Value.Value));
                                    }
                                    if (item1.IsSetValues())
                                    {
                                        if (item1.Values.Count == 0)
                                        {
                                            request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".Values", "");
                                        }
                                        else
                                        {
                                            int index2 = 1;
                                            foreach (var item2 in item1.Values)
                                            {
                                                request.Parameters.Add("EntityMetricData" + ".member" + "." + index0 + ".MetricData" + ".member" + "." + index1 + ".Values" + ".member" + "." + index2, StringUtils.FromDouble(item2));
                                                index2++;
                                            }
                                        }
                                    }
                                    index1++;
                                }
                            }
                        }
                        index0++;
                    }
                }
            }
            if (publicRequest.IsSetMetricData())
            {
                if (publicRequest.MetricData.Count == 0)
                {
                    request.Parameters.Add("MetricData", "");
                }
                else
                {
                    int index0 = 1;
                    foreach (var item0 in publicRequest.MetricData)
                    {
                        if (item0.IsSetCounts())
                        {
                            if (item0.Counts.Count == 0)
                            {
                                request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".Counts", "");
                            }
                            else
                            {
                                int index1 = 1;
                                foreach (var item1 in item0.Counts)
                                {
                                    request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".Counts" + ".member" + "." + index1, StringUtils.FromDouble(item1));
                                    index1++;
                                }
                            }
                        }
                        if (item0.IsSetDimensions())
                        {
                            if (item0.Dimensions.Count == 0)
                            {
                                request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".Dimensions", "");
                            }
                            else
                            {
                                int index1 = 1;
                                foreach (var item1 in item0.Dimensions)
                                {
                                    if (item1.IsSetName())
                                    {
                                        request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".Dimensions" + ".member" + "." + index1 + ".Name", StringUtils.FromString(item1.Name));
                                    }
                                    if (item1.IsSetValue())
                                    {
                                        request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".Dimensions" + ".member" + "." + index1 + ".Value", StringUtils.FromString(item1.Value));
                                    }
                                    index1++;
                                }
                            }
                        }
                        if (item0.IsSetMetricName())
                        {
                            request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".MetricName", StringUtils.FromString(item0.MetricName));
                        }
                        if (item0.IsSetStatisticValues())
                        {
                            if (item0.StatisticValues.IsSetMaximum())
                            {
                                request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".StatisticValues" + ".Maximum", StringUtils.FromDouble(item0.StatisticValues.Maximum.Value));
                            }
                            if (item0.StatisticValues.IsSetMinimum())
                            {
                                request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".StatisticValues" + ".Minimum", StringUtils.FromDouble(item0.StatisticValues.Minimum.Value));
                            }
                            if (item0.StatisticValues.IsSetSampleCount())
                            {
                                request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".StatisticValues" + ".SampleCount", StringUtils.FromDouble(item0.StatisticValues.SampleCount.Value));
                            }
                            if (item0.StatisticValues.IsSetSum())
                            {
                                request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".StatisticValues" + ".Sum", StringUtils.FromDouble(item0.StatisticValues.Sum.Value));
                            }
                        }
                        if (item0.IsSetStorageResolution())
                        {
                            request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".StorageResolution", StringUtils.FromInt(item0.StorageResolution.Value));
                        }
                        if (item0.IsSetTimestamp())
                        {
                            request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".Timestamp", StringUtils.FromDateTimeToISO8601WithOptionalMs(item0.Timestamp.Value));
                        }
                        if (item0.IsSetUnit())
                        {
                            request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".Unit", StringUtils.FromString(item0.Unit));
                        }
                        if (item0.IsSetValue())
                        {
                            request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".Value", StringUtils.FromDouble(item0.Value.Value));
                        }
                        if (item0.IsSetValues())
                        {
                            if (item0.Values.Count == 0)
                            {
                                request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".Values", "");
                            }
                            else
                            {
                                int index1 = 1;
                                foreach (var item1 in item0.Values)
                                {
                                    request.Parameters.Add("MetricData" + ".member" + "." + index0 + ".Values" + ".member" + "." + index1, StringUtils.FromDouble(item1));
                                    index1++;
                                }
                            }
                        }
                        index0++;
                    }
                }
            }
            if (publicRequest.IsSetNamespace())
            {
                request.Parameters.Add("Namespace", StringUtils.FromString(publicRequest.Namespace));
            }
            if (publicRequest.IsSetStrictEntityValidation())
            {
                request.Parameters.Add("StrictEntityValidation", StringUtils.FromBool(publicRequest.StrictEntityValidation.Value));
            }

#if !NETFRAMEWORK
            request.ContentStream = Amazon.Util.AWSSDKUtils.WriteParametersToPooledStream(request);
#else
            request.Content = Amazon.Util.AWSSDKUtils.GetRequestPayloadBytes(request);
#endif

            return request;
        }

        private static readonly PutMetricDataRequestMarshaller _instance = new();

        internal static PutMetricDataRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static PutMetricDataRequestMarshaller Instance => _instance;
    }
}
