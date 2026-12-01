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
using System.Linq;
using System.Collections.Generic;
using Amazon.Kinesis.Model;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Endpoints;
using Amazon.Util;
using Amazon.Kinesis.Endpoints;

#pragma warning disable 1591

namespace Amazon.Kinesis.Internal
{
    /// <summary>
    /// Amazon Kinesis endpoint resolver.
    /// <para />
    /// Custom <see cref="PipelineHandler"/> responsible for resolving endpoint and setting authentication parameters for Kinesis service requests.
    /// <para />
    /// Collects values for <see cref="KinesisEndpointParameters"/> and then tries to resolve endpoint by calling
    /// <c>ResolveEndpoint</c> method on <see cref="GlobalEndpoints.Provider"/> if present, otherwise uses <see cref="AmazonKinesisEndpointProvider"/>.
    /// <para />
    /// Responsible for setting authentication and HTTP headers provided by resolved endpoint.
    /// </summary>
    public class AmazonKinesisEndpointResolver : BaseEndpointResolver
    {
        protected override void ServiceSpecificHandler(IExecutionContext executionContext, EndpointParameters parameters)
        {
            InjectHostPrefix(executionContext.RequestContext);
        }

        protected override EndpointParameters MapEndpointsParameters(IRequestContext requestContext)
        {
            var config = (AmazonKinesisConfig)requestContext.ClientConfig;
            var result = new KinesisEndpointParameters();
            result.Region = requestContext.Request.AlternateEndpoint?.SystemName ?? config.RegionEndpoint?.SystemName;
            result.UseDualStack = config.UseDualstackEndpoint;
            result.UseFIPS = config.UseFIPSEndpoint;
            result.Endpoint = config.ServiceURL;
            result.AccountId = requestContext.Identity is AWSCredentials credentials ? credentials.GetCredentials()?.AccountId : null;
            result.AccountIdEndpointMode = config.AccountIdEndpointMode.ToString().ToLowerInvariant();

            // The region needs to be determined from the ServiceURL if not set.
            var regionEndpoint = config.RegionEndpoint;
            if (regionEndpoint == null && !string.IsNullOrEmpty(config.ServiceURL))
            {
                // Use the specified signing region if it was provided alongside a custom ServiceURL
                if (!string.IsNullOrEmpty(config.AuthenticationRegion))
                {
                    result.Region = config.AuthenticationRegion;
                }
                else // try to extract a region from the custom ServiceURL
                {
                    var regionName = AWSSDKUtils.DetermineRegion(config.ServiceURL);
                    result.Region = RegionEndpoint.GetBySystemName(regionName).SystemName;
                }
            }

            // To support legacy endpoint overriding rules in the endpoints.json
            if (result.Region == "us-east-1-regional")
            {
                result.Region = "us-east-1";
            }

            // Use AlternateEndpoint region override if set
            if (requestContext.Request.AlternateEndpoint != null)
            {
                result.Region = requestContext.Request.AlternateEndpoint.SystemName;
            }

            // Assign staticContextParams and contextParam per operation
            if (requestContext.RequestName == "AcknowledgeDeadLetterQueueRecordsRequest")
            {
                result.ResourceType = "queue";
                result.OperationType = "data";
                var request = (AcknowledgeDeadLetterQueueRecordsRequest)requestContext.OriginalRequest;
                result.QueueARN = request.QueueARN;
                return result;
            }
            if (requestContext.RequestName == "AcknowledgeQueueRecordsRequest")
            {
                result.ResourceType = "queue";
                result.OperationType = "data";
                var request = (AcknowledgeQueueRecordsRequest)requestContext.OriginalRequest;
                result.QueueARN = request.QueueARN;
                return result;
            }
            if (requestContext.RequestName == "AddTagsToStreamRequest")
            {
                result.OperationType = "control";
                var request = (AddTagsToStreamRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "CreateChannelRequest")
            {
                result.OperationType = "control";
                return result;
            }
            if (requestContext.RequestName == "CreateQueueRequest")
            {
                result.ResourceType = "queue";
                result.OperationType = "control";
                return result;
            }
            if (requestContext.RequestName == "CreateStreamRequest")
            {
                result.OperationType = "control";
                return result;
            }
            if (requestContext.RequestName == "DecreaseStreamRetentionPeriodRequest")
            {
                result.OperationType = "control";
                var request = (DecreaseStreamRetentionPeriodRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "DeleteChannelRequest")
            {
                result.OperationType = "control";
                var request = (DeleteChannelRequest)requestContext.OriginalRequest;
                result.ChannelARN = request.ChannelARN;
                return result;
            }
            if (requestContext.RequestName == "DeleteQueueRequest")
            {
                result.ResourceType = "queue";
                result.OperationType = "control";
                var request = (DeleteQueueRequest)requestContext.OriginalRequest;
                result.QueueARN = request.QueueARN;
                return result;
            }
            if (requestContext.RequestName == "DeleteResourcePolicyRequest")
            {
                result.OperationType = "control";
                var request = (DeleteResourcePolicyRequest)requestContext.OriginalRequest;
                result.ResourceARN = request.ResourceARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "DeleteStreamRequest")
            {
                result.OperationType = "control";
                var request = (DeleteStreamRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "DeregisterStreamConsumerRequest")
            {
                result.OperationType = "control";
                var request = (DeregisterStreamConsumerRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.ConsumerARN = request.ConsumerARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "DescribeAccountSettingsRequest")
            {
                result.OperationType = "control";
                return result;
            }
            if (requestContext.RequestName == "DescribeChannelRequest")
            {
                result.OperationType = "control";
                var request = (DescribeChannelRequest)requestContext.OriginalRequest;
                result.ChannelARN = request.ChannelARN;
                return result;
            }
            if (requestContext.RequestName == "DescribeLimitsRequest")
            {
                result.OperationType = "control";
                return result;
            }
            if (requestContext.RequestName == "DescribeQueueRequest")
            {
                result.ResourceType = "queue";
                result.OperationType = "control";
                var request = (DescribeQueueRequest)requestContext.OriginalRequest;
                result.QueueARN = request.QueueARN;
                return result;
            }
            if (requestContext.RequestName == "DescribeStreamRequest")
            {
                result.OperationType = "control";
                var request = (DescribeStreamRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "DescribeStreamConsumerRequest")
            {
                result.OperationType = "control";
                var request = (DescribeStreamConsumerRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.ConsumerARN = request.ConsumerARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "DescribeStreamSummaryRequest")
            {
                result.OperationType = "control";
                var request = (DescribeStreamSummaryRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "DisableEnhancedMonitoringRequest")
            {
                result.OperationType = "control";
                var request = (DisableEnhancedMonitoringRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "EnableEnhancedMonitoringRequest")
            {
                result.OperationType = "control";
                var request = (EnableEnhancedMonitoringRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "GetRecordsRequest")
            {
                result.OperationType = "data";
                var request = (GetRecordsRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "GetResourcePolicyRequest")
            {
                result.OperationType = "control";
                var request = (GetResourcePolicyRequest)requestContext.OriginalRequest;
                result.ResourceARN = request.ResourceARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "GetShardIteratorRequest")
            {
                result.OperationType = "data";
                var request = (GetShardIteratorRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "IncreaseStreamRetentionPeriodRequest")
            {
                result.OperationType = "control";
                var request = (IncreaseStreamRetentionPeriodRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "ListChannelsRequest")
            {
                result.OperationType = "control";
                return result;
            }
            if (requestContext.RequestName == "ListQueuesRequest")
            {
                result.ResourceType = "queue";
                result.OperationType = "control";
                return result;
            }
            if (requestContext.RequestName == "ListShardsRequest")
            {
                result.OperationType = "control";
                var request = (ListShardsRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "ListStreamConsumersRequest")
            {
                result.OperationType = "control";
                var request = (ListStreamConsumersRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "ListStreamsRequest")
            {
                result.OperationType = "control";
                return result;
            }
            if (requestContext.RequestName == "ListTagsForResourceRequest")
            {
                result.OperationType = "control";
                var request = (ListTagsForResourceRequest)requestContext.OriginalRequest;
                result.ResourceARN = request.ResourceARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "ListTagsForStreamRequest")
            {
                result.OperationType = "control";
                var request = (ListTagsForStreamRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "MergeShardsRequest")
            {
                result.OperationType = "control";
                var request = (MergeShardsRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "PutRecordRequest")
            {
                result.OperationType = "data";
                var request = (PutRecordRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "PutRecordsRequest")
            {
                result.OperationType = "data";
                var request = (PutRecordsRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "PutResourcePolicyRequest")
            {
                result.OperationType = "control";
                var request = (PutResourcePolicyRequest)requestContext.OriginalRequest;
                result.ResourceARN = request.ResourceARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "ReceiveDeadLetterQueueRecordsRequest")
            {
                result.ResourceType = "queue";
                result.OperationType = "data";
                var request = (ReceiveDeadLetterQueueRecordsRequest)requestContext.OriginalRequest;
                result.QueueARN = request.QueueARN;
                return result;
            }
            if (requestContext.RequestName == "ReceiveQueueRecordsRequest")
            {
                result.ResourceType = "queue";
                result.OperationType = "data";
                var request = (ReceiveQueueRecordsRequest)requestContext.OriginalRequest;
                result.QueueARN = request.QueueARN;
                return result;
            }
            if (requestContext.RequestName == "RegisterStreamConsumerRequest")
            {
                result.OperationType = "control";
                var request = (RegisterStreamConsumerRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "RemoveTagsFromStreamRequest")
            {
                result.OperationType = "control";
                var request = (RemoveTagsFromStreamRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "RestoreDeadLetterQueueRecordsRequest")
            {
                result.ResourceType = "queue";
                result.OperationType = "data";
                var request = (RestoreDeadLetterQueueRecordsRequest)requestContext.OriginalRequest;
                result.QueueARN = request.QueueARN;
                return result;
            }
            if (requestContext.RequestName == "SplitShardRequest")
            {
                result.OperationType = "control";
                var request = (SplitShardRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "StartStreamEncryptionRequest")
            {
                result.OperationType = "control";
                var request = (StartStreamEncryptionRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "StopStreamEncryptionRequest")
            {
                result.OperationType = "control";
                var request = (StopStreamEncryptionRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "SubscribeToShardRequest")
            {
                result.OperationType = "data";
                var request = (SubscribeToShardRequest)requestContext.OriginalRequest;
                result.ConsumerARN = request.ConsumerARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "TagResourceRequest")
            {
                result.OperationType = "control";
                var request = (TagResourceRequest)requestContext.OriginalRequest;
                result.ResourceARN = request.ResourceARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "UntagResourceRequest")
            {
                result.OperationType = "control";
                var request = (UntagResourceRequest)requestContext.OriginalRequest;
                result.ResourceARN = request.ResourceARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "UpdateAccountSettingsRequest")
            {
                result.OperationType = "control";
                return result;
            }
            if (requestContext.RequestName == "UpdateChannelRequest")
            {
                result.OperationType = "control";
                var request = (UpdateChannelRequest)requestContext.OriginalRequest;
                result.ChannelARN = request.ChannelARN;
                return result;
            }
            if (requestContext.RequestName == "UpdateDeadLetterQueueRecordsVisibilityRequest")
            {
                result.ResourceType = "queue";
                result.OperationType = "data";
                var request = (UpdateDeadLetterQueueRecordsVisibilityRequest)requestContext.OriginalRequest;
                result.QueueARN = request.QueueARN;
                return result;
            }
            if (requestContext.RequestName == "UpdateMaxRecordSizeRequest")
            {
                result.OperationType = "control";
                var request = (UpdateMaxRecordSizeRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "UpdateQueueRequest")
            {
                result.ResourceType = "queue";
                result.OperationType = "control";
                var request = (UpdateQueueRequest)requestContext.OriginalRequest;
                result.QueueARN = request.QueueARN;
                return result;
            }
            if (requestContext.RequestName == "UpdateQueueRecordsVisibilityRequest")
            {
                result.ResourceType = "queue";
                result.OperationType = "data";
                var request = (UpdateQueueRecordsVisibilityRequest)requestContext.OriginalRequest;
                result.QueueARN = request.QueueARN;
                return result;
            }
            if (requestContext.RequestName == "UpdateShardCountRequest")
            {
                result.OperationType = "control";
                var request = (UpdateShardCountRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "UpdateStreamModeRequest")
            {
                result.OperationType = "control";
                var request = (UpdateStreamModeRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "UpdateStreamRecordDistributionStrategyRequest")
            {
                result.OperationType = "control";
                var request = (UpdateStreamRecordDistributionStrategyRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }
            if (requestContext.RequestName == "UpdateStreamWarmThroughputRequest")
            {
                result.OperationType = "control";
                var request = (UpdateStreamWarmThroughputRequest)requestContext.OriginalRequest;
                result.StreamARN = request.StreamARN;
                result.StreamId = request.StreamId;
                return result;
            }

            return result;
        }
    }
}
