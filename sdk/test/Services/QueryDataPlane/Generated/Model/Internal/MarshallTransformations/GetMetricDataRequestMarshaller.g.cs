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
    /// GetMetricData Request Marshaller
    /// </summary>
    public partial class GetMetricDataRequestMarshaller : IMarshaller<IRequest, GetMetricDataRequest>, IMarshaller<IRequest, AmazonWebServiceRequest>
    {
        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(AmazonWebServiceRequest input)
        {
            return this.Marshall((GetMetricDataRequest)input);
        }

        /// <summary>
        /// Marshall the request object to the HTTP request.
        /// </summary>
        public IRequest Marshall(GetMetricDataRequest publicRequest)
        {
            IRequest request = new DefaultRequest(publicRequest, "Amazon.QueryDataPlane");
            request.HttpMethod = "POST";
            request.Parameters.Add("Action", "GetMetricData");
            request.Parameters.Add("Version", "1999-12-31");

            if (publicRequest.IsSetEndTime())
            {
                request.Parameters.Add("EndTime", StringUtils.FromDateTimeToISO8601WithOptionalMs(publicRequest.EndTime.Value));
            }
            if (publicRequest.IsSetLabelOptions())
            {
                if (publicRequest.LabelOptions.IsSetTimezone())
                {
                    request.Parameters.Add("LabelOptions" + ".Timezone", StringUtils.FromString(publicRequest.LabelOptions.Timezone));
                }
            }
            if (publicRequest.IsSetMaxDatapoints())
            {
                request.Parameters.Add("MaxDatapoints", StringUtils.FromInt(publicRequest.MaxDatapoints.Value));
            }
            if (publicRequest.IsSetMetricDataQueries())
            {
                if (publicRequest.MetricDataQueries.Count == 0)
                {
                    request.Parameters.Add("MetricDataQueries", "");
                }
                else
                {
                    int index0 = 1;
                    foreach (var item0 in publicRequest.MetricDataQueries)
                    {
                        if (item0.IsSetAccountId())
                        {
                            request.Parameters.Add("MetricDataQueries" + ".member" + "." + index0 + ".AccountId", StringUtils.FromString(item0.AccountId));
                        }
                        if (item0.IsSetExpression())
                        {
                            request.Parameters.Add("MetricDataQueries" + ".member" + "." + index0 + ".Expression", StringUtils.FromString(item0.Expression));
                        }
                        if (item0.IsSetId())
                        {
                            request.Parameters.Add("MetricDataQueries" + ".member" + "." + index0 + ".Id", StringUtils.FromString(item0.Id));
                        }
                        if (item0.IsSetLabel())
                        {
                            request.Parameters.Add("MetricDataQueries" + ".member" + "." + index0 + ".Label", StringUtils.FromString(item0.Label));
                        }
                        if (item0.IsSetMetricStat())
                        {
                            if (item0.MetricStat.IsSetMetric())
                            {
                                if (item0.MetricStat.Metric.IsSetDimensions())
                                {
                                    if (item0.MetricStat.Metric.Dimensions.Count == 0)
                                    {
                                        request.Parameters.Add("MetricDataQueries" + ".member" + "." + index0 + ".MetricStat" + ".Metric" + ".Dimensions", "");
                                    }
                                    else
                                    {
                                        int index3 = 1;
                                        foreach (var item3 in item0.MetricStat.Metric.Dimensions)
                                        {
                                            if (item3.IsSetName())
                                            {
                                                request.Parameters.Add("MetricDataQueries" + ".member" + "." + index0 + ".MetricStat" + ".Metric" + ".Dimensions" + ".member" + "." + index3 + ".Name", StringUtils.FromString(item3.Name));
                                            }
                                            if (item3.IsSetValue())
                                            {
                                                request.Parameters.Add("MetricDataQueries" + ".member" + "." + index0 + ".MetricStat" + ".Metric" + ".Dimensions" + ".member" + "." + index3 + ".Value", StringUtils.FromString(item3.Value));
                                            }
                                            index3++;
                                        }
                                    }
                                }
                                if (item0.MetricStat.Metric.IsSetMetricName())
                                {
                                    request.Parameters.Add("MetricDataQueries" + ".member" + "." + index0 + ".MetricStat" + ".Metric" + ".MetricName", StringUtils.FromString(item0.MetricStat.Metric.MetricName));
                                }
                                if (item0.MetricStat.Metric.IsSetNamespace())
                                {
                                    request.Parameters.Add("MetricDataQueries" + ".member" + "." + index0 + ".MetricStat" + ".Metric" + ".Namespace", StringUtils.FromString(item0.MetricStat.Metric.Namespace));
                                }
                            }
                            if (item0.MetricStat.IsSetPeriod())
                            {
                                request.Parameters.Add("MetricDataQueries" + ".member" + "." + index0 + ".MetricStat" + ".Period", StringUtils.FromInt(item0.MetricStat.Period.Value));
                            }
                            if (item0.MetricStat.IsSetStat())
                            {
                                request.Parameters.Add("MetricDataQueries" + ".member" + "." + index0 + ".MetricStat" + ".Stat", StringUtils.FromString(item0.MetricStat.Stat));
                            }
                            if (item0.MetricStat.IsSetUnit())
                            {
                                request.Parameters.Add("MetricDataQueries" + ".member" + "." + index0 + ".MetricStat" + ".Unit", StringUtils.FromString(item0.MetricStat.Unit));
                            }
                        }
                        if (item0.IsSetPeriod())
                        {
                            request.Parameters.Add("MetricDataQueries" + ".member" + "." + index0 + ".Period", StringUtils.FromInt(item0.Period.Value));
                        }
                        if (item0.IsSetReturnData())
                        {
                            request.Parameters.Add("MetricDataQueries" + ".member" + "." + index0 + ".ReturnData", StringUtils.FromBool(item0.ReturnData.Value));
                        }
                        index0++;
                    }
                }
            }
            if (publicRequest.IsSetNextToken())
            {
                request.Parameters.Add("NextToken", StringUtils.FromString(publicRequest.NextToken));
            }
            if (publicRequest.IsSetScanBy())
            {
                request.Parameters.Add("ScanBy", StringUtils.FromString(publicRequest.ScanBy));
            }
            if (publicRequest.IsSetStartTime())
            {
                request.Parameters.Add("StartTime", StringUtils.FromDateTimeToISO8601WithOptionalMs(publicRequest.StartTime.Value));
            }

#if !NETFRAMEWORK
            request.ContentStream = Amazon.Util.AWSSDKUtils.WriteParametersToPooledStream(request);
#else
            request.Content = Amazon.Util.AWSSDKUtils.GetRequestPayloadBytes(request);
#endif

            return request;
        }

        private static readonly GetMetricDataRequestMarshaller _instance = new();

        internal static GetMetricDataRequestMarshaller GetInstance() => _instance;

        /// <summary>
        /// Gets the singleton.
        /// </summary>
        public static GetMetricDataRequestMarshaller Instance => _instance;
    }
}
