### 4.1.33.0 (2026-12-30 19:22 UTC)
* BedrockAgentCoreControl (4.1.104.0)
	* Prompt Caching support for custom evaluators
* Connect (4.1.104.0)
	* Amazon Connect now supports agent proficiency levels from 0 to 10. New SearchTaskTemplates API allows for users to search for task templates based on task template name, task template description, field names, and field descriptions. CreateTaskTemplate now supports tag-on-create capabilities.
* EMRContainers (4.1.101.0)
	* This feature adds managedLogs and the S3 log encryptionKeyArn to job template monitoring configuration.
* SageMaker (4.1.105.0)
	* Adds the SecurityConfig parameter to CreateHub and DescribeHub to encrypt hub content with a customer managed AWS KMS key. Adds the IncludedData parameter to DescribeHubContent. Set it to MetadataOnly to retrieve metadata without decrypt permission on the key (default AllData returns full content).
* Core 4.1.100.5
	* CredentialProfile.Properties now keeps a profile's own custom settings instead of replacing them with the contents of the referenced [services] section.
	* Service clients now use the profile's endpoint_url when the referenced [services] section has no endpoint_url, or a blank one, for that service.
	* To follow the service-specific endpoint URL specification, service clients no longer use an endpoint_url placed in a service sub-section of the profile itself, which the specification does not allow; move it into a [services] section referenced by the profile's services setting.

### 4.1.32.0 (2026-12-29 19:13 UTC)
* BedrockAgentCore (4.1.102.0)
	* Adds a completionCode parameter to CompleteResourceTokenAuth. Pass back the single-use code that is appended to the authorization redirect, so that completing a session requires having received that redirect rather than only knowing the session URI.
* BedrockAgentCoreControl (4.1.103.0)
	* Amazon Bedrock AgentCore Gateway Lambda targets now support an optional propagatedHeadersEncoding setting which now optionally passes propagated headers and query parameters as strings to strongly typed functions.
* Connect (4.1.103.0)
	* Amazon Connect custom metrics can now read data from related event sources via RelatedEventSources and PrimaryEventSource in CreateMetric and UpdateMetricContent. DescribeMetric and SearchMetrics return them. GetMetricDataV2 adds SnapshotTimes to return select metrics at specific instants.
* DSQL (4.1.103.0)
	* Adds support for major version upgrades in Amazon Aurora DSQL with UpdateCluster
* MediaPackageV2 (4.1.101.0)
	* This feature adds an option to MediaPackage v2 TS origin endpoints to write the SAMPLE-AES audio setup information and transport stream timestamp in a single ID3 tag in packed audio segments
* Mgn (4.1.101.0)
	* AWS Transform for migrations now returns the Availability Zone ID of each subnet in network migration mapper segment constructs, so you can see the zone that a subnet is placed in.
* NeptuneGraph (4.1.101.0)
	* Adds support for updating replicaCount on provisioned graphs and updates validations for new fields introduced with Graph Sessions.
* S3 (4.1.100.3)
	* Fixed an issue where TransferUtility's OpenStreamWithResponse returned corrupted data without an error, because the checksum of a part streamed directly to the caller was never validated.
	* Fixed an issue where reading the stream from TransferUtility's OpenStreamWithResponse never returned if a part failed while later parts were waiting for buffer space, and made DownloadWithResponse and DownloadDirectoryWithResponse stop requesting the parts of a file once one of them has failed.

### 4.1.31.0 (2026-12-28 19:12 UTC)
* AgentRegistryControl (4.1.101.0)
	* Update API parameter public documentation.
* Connect (4.1.102.0)
	* This release makes AfterContactWorkTimeLimit optional and adds AfterContactWorkMode to AfterContactWorkConfig, letting agents enter after contact work always, never, or on demand per channel. Also adds AgentContactHandlingConfig to UpdateContact and DescribeContact .
* KiroAdmin (4.1.100.0)
	* Initial release of the Kiro Admin API, which lets administrators subscribe users and groups to Kiro subscription tiers, and manage credit pools and credit usage limits for their organization.
* MediaConvert (4.1.101.0)
	* This release adds final segment fill for HLS, DASH ISO, and CMAF outputs, border width for Dynamic Multiview, Duration and EndTime settings for motion image overlays, and support for the AS-10 MXF profile.
* MediaLive (4.1.102.0)
	* Adds support for switching set IDs for CMAF ingest Outputs and AC4 Encode.
* SageMaker (4.1.104.0)
	* This release adds t3 instance types for SageMaker inference endpoints.
* SQS (4.1.100.2)
	* Reduced memory allocations when validating the MD5 of SQS message bodies and attributes.
* WorkSpaces (4.1.102.0)
	* This release adds support for IAM roles for WorkSpaces. Use the new ModifyWorkspaceIamProperties API to set the IAM role for a WorkSpace or the default role for a directory, and the new IamProperties member to set a role when you create a WorkSpace.
* Core 4.1.100.4
	* Fixed the feature ID list in the User-Agent header dropping an ID that fits the 1024-byte limit, and throwing when the first ID exceeds it.
	* Reduced the time and memory used to build the User-Agent header on each request.

### 4.1.30.0 (2026-12-23 19:07 UTC)
* CognitoIdentityProvider (4.1.101.0)
	* This release adds APIs that associate managed login branding and terms with multiple user pool clients and a MessageAction parameter on AdminResetUserPassword that lets administrators suppress the password-reset message so users receive a reset code only when they start password recovery themselves.
* ConnectCampaignsV2 (4.1.101.0)
	* Amazon Connect Campaigns SDK update for task campaigns
* EC2 (4.1.103.0)
	* Adds new instance types to the InstanceType enum. T9g are burstable general-purpose instances. I9g and I9ge are storage-optimized and X9g and X9gd are memory-optimized. G7, Trn3, and P7 are accelerated computing instances. All are built on the AWS Nitro System.
* Lightsail (4.1.101.0)
	* This release adds the fullSnapshotSizeInBytes field to the GetDiskSnapshot, GetDiskSnapshots, GetInstanceSnapshot, and GetInstanceSnapshots API responses, which reports the full stored size of a snapshot in bytes.
* MediaLive (4.1.101.0)
	* This release adds the AribDynamicAudioTrack setting to AWS Elemental MediaLive audio descriptions, which updates input audio channel selection and AAC settings dynamically based on the audio mode signaled in ARIB STD-B39 VANC.
* MediaTailor (4.1.101.0)
	* Add DASH tag processor function
* Resiliencehubv2 (4.1.101.0)
	* AWS Resilience Hub adds attributed resources to ListDependencies, the busiest resources whose DNS queries are attributed to each dependency, with the number of attributed resources per dependency and per data point.
* SageMaker (4.1.103.0)
	* Amazon SageMaker Batch Transform now supports G7 instances, powered by NVIDIA RTX PRO 4500 Blackwell Server Edition GPUs. They deliver highly cost-effective and powerful performance for generative AI inference.

### 4.1.29.0 (2026-12-22 19:08 UTC)
* Account (4.1.101.0)
	* This release adds three new API operations (GetMpaConfiguration, PutMpaConfiguration, and DeleteMpaConfiguration) to manage multi-party approval for an AWS Organizations management account. It also makes AccountId optional in the primary email operations when multi-party approval is enabled.
* BedrockAgentCore (4.1.101.0)
	* Deprecates the legacy Amazon Bedrock AgentCore Registry SearchRegistryRecords operation, which reached end of support on 2026-10-30. Use AWS Agent Registry instead.
* BedrockAgentCoreControl (4.1.102.0)
	* Deprecates the legacy Amazon Bedrock AgentCore Registry operations for registries and registry records, which reached end of support on 2026-10-30. Use AWS Agent Registry instead.
* Connect (4.1.101.0)
	* Amazon Connect Customer now offers 14 public APIs to create, manage, and search analytics dashboards and widgets. You can use these APIs to create dashboards and widgets in bulk, keep their definitions consistent across instances, and manage them in your existing CI-CD workflows.
* DSQL (4.1.102.0)
	* Adds support for ephemeral clusters and early-access features in Amazon Aurora DSQL, including creating a cluster on a preview major version. Adds ephemeral, earlyAccess, and versions to CreateCluster requests and to CreateCluster and GetCluster responses.
* EC2 (4.1.102.0)
	* Add nlb to IpamPolicyResourceType.
* KeyManagementService (4.1.101.0)
	* This release adds support for ML-DSA (Module-Lattice-Based Digital Signature Algorithm) data key pairs with the GenerateDataKeyPair and GenerateDataKeyPairWithoutPlaintext APIs in AWS KMS. ML-DSA, as specified in NIST FIPS 204, is a post-quantum digital signature algorithm.
* MPA (4.1.101.0)
	* Multi-party approval now blocks deletion of an approval team while an integrated AWS service still depends on it, and reports which service blocked the request to end customers.
* Extensions.Logging.Log4NetAdaptor (4.1.100.2)
	* Update the minimum version of log4net to 3.6.0 to address GHSA-g956-ph29-3vq5, GHSA-r5vq-477m-wcfc, GHSA-r886-mf8r-26c7, GHSA-j8mm-w573-8v6c, GHSA-wf3f-44xg-jxj3, GHSA-834f-w75c-wxm6, GHSA-jqh7-qm7m-vcgg, and GHSA-qwr2-h49j-j5m8.

### 4.1.28.0 (2026-12-21 19:09 UTC)
* ConnectHealth (4.1.101.0)
	* Amazon Connect Health adds baseSectionsToInclude to CustomTemplate. A custom note template can now keep some or all standard sections of its base template and only give instructions for sections it rewrites or adds.
* Continuum (4.1.102.0)
	* Adds optional accessToken to GitHubConfiguration in CreateIntegration for GitHub fine-grained access tokens. Adds optional sourceRepository to GetCodeFinding, ListCodeFindings, GetCodeIssue and ListCodeIssues. Enables tagging for Continuum environments and collectors.
* Omics (4.1.101.0)
	* Adds the resourceDigestsUri field to GetRun, a presigned URL to a file that lists the digest of every input of a run started with parametersUri. Adds the parametersUri field to the per-run settings of StartRunBatch, so each run in a batch can read its parameters from a file in Amazon S3.
* Route53Resolver (4.1.100.2)
	* Documentation updates for Route 53 Resolver on Outposts and DNS Firewall AutoAllowlist.
* SecurityHub (4.1.101.0)
	* Introducing AWS Security Hub Extended Auto Deployment, which lets you set up an Extended plan partner product and deploy its security capabilities to the accounts in your organization from Security Hub, with deployment status in one place.
* SecurityIR (4.1.101.0)
	* Update public SDK docs to remove internal comments.
* WorkSpaces (4.1.101.0)
	* Adds SelectedSnapshotTimestamp to RestoreWorkspace and RebuildWorkspaces, so customers can restore or rebuild a WorkSpace from a specific snapshot. DescribeWorkspaceSnapshots now returns when each snapshot expires and how it differs from the current WorkSpace.
* Core 4.1.100.3
	* Fixed concurrent Login credential refreshes for the same session failing with ObjectDisposedException, or calling Sign-In at the same time, after another refresh of an expired token failed.
	* Fixed SdkCache.Clear(cacheType), used by DynamoDB's Table.ClearTableCache, throwing InvalidOperationException when a matching cache had expired or was removed by a concurrent SdkCache.Clear().

### 4.1.27.0 (2026-12-18 19:18 UTC)
* CloudFormation (4.1.101.0)
	* AWS CloudFormation ListStacks now returns AliasName in each StackSummary, so you can identify the alias associated with each stack directly from the list results.
* CODA (4.1.101.0)
	* This release removes the optional Message and StatusReason members from AWS IAM CODA delegation operations and responses. It also removes ExpiresAt from capability grant responses. Use the delegation's ExpiresAt instead.
* Polly (4.1.101.0)
	* Added support for the new voices - Gergely (hu-HU), Kieran (en-GB), Lubomir (sk-SK), Maitane (eu-ES), Nick (en-GB), Sadie (en-GB), Spencer (en-GB) and Tereixa (gl-ES). They are available as a Generative voices only.
* S3 (4.1.100.2)
	* Fixed a bug where GetPreSignedURL could generate a presigned URL with a zero or negative expiry when Expires is not at least one second in the future. An ArgumentException is now thrown instead.
* SageMaker (4.1.102.0)
	* Adds ClusterConfig to ComputeSpec in CreateAIRecommendationJob, so recommendations can be benchmarked on an existing SageMaker HyperPod cluster.
* Core 4.1.100.2
	* Assume role profiles (`source_profile` or `credential_source`) that set `region` now make the STS `AssumeRole` call in that region. Previously the call was made in the region from `AWS_REGION` or the default profile (us-east-1 if none was set), which could result in an unintended cross-region call.
	* Fix SigV4a signing (for example S3 Multi-Region Access Point requests) failing with `CryptographicException` "Q.X and Q.Y are required fields" when the netstandard2.0 build of AWSSDK.Core runs on .NET Framework, such as AWS.Tools in Windows PowerShell 5.1.
	* Fixed GenericContainerCredentials retrying errors that occur while reading the container authorization token. A missing AWS_CONTAINER_AUTHORIZATION_TOKEN_FILE or a token containing a newline sequence now fails immediately instead of being retried.
	* Fixed the profile-level `endpoint_url` being ignored when the profile also sets `services`. Services not listed in the `services` section (including STS and SSO, when the profile uses them to resolve credentials) now use the profile's `endpoint_url`, the same as profiles without a `services` section.
	* All service and extension packages updated to require new Core

### 4.1.26.0 (2026-12-17 19:12 UTC)
* CloudFront (4.1.101.0)
	* CloudFront now returns StatusReasonCode and StatusReason on the domains of a distribution tenant, which explain why a domain is active or inactive and which certificate, if any, CloudFront uses to serve it over HTTPS.
* CloudWatchLogs (4.1.102.0)
	* Adds OTLP endpoint support for CloudWatch Logs subscription filters which enables users to deliver Logs and Traces stored in CloudWatch to OTLP compatible endpoints.
* CodeDeploy (4.1.101.0)
	* Adds support for queuing CodeDeploy deployments when a deployment group already has a deployment in progress.
* ConnectCases (4.1.101.0)
	* This release lets you use names in place of IDs for fields, templates, layouts, and case rules, and reference IDs in place of case IDs. CreateCase and UpdateCase now accept top-level title, status, and customerId, GetCase can return all fields, and SLAs can have up to 50 target values.
* Continuum (4.1.101.0)
	* Minor model reformatting, no functional change
* DevOpsAgent (4.1.101.0)
	* AWS DevOps Agent is now AWS Ops Agent. This release updates the service name in the SDK and API documentation. Service identifiers, endpoints, and SDK client names are unchanged.
* DSQL (4.1.101.0)
	* Added support for Amazon Aurora DSQL multi-Region clusters across three Regions, with no witness Region. Adds the multiRegionEnabled parameter to multiRegionProperties in CreateCluster and UpdateCluster.
* GameLift (4.1.100.1)
	* Amazon GameLift Servers now adds support for server SDK 5 and managed container fleets in the Amazon Web Services China Regions.
* IAMToolbox (4.1.101.0)
	* AWS IAM adds the TestRequestAuthorizationPolicies operation to test the effect of IAM policy updates in Access Troubleshooter.
* IdentityManagement (4.1.100.1)
	* Documentation update - AcquireRole returns an existing role created from the same template, or creates one if none exists.
* Invoicing (4.1.101.0)
	* Add Jaggaer as an AWS-supported 3rd party procurement portal.
* S3 (4.1.100.1)
	* Fix `Amazon.S3.IO` operations that could delete or relocate data when the destination is the source. `S3DirectoryInfo.MoveTo` now throws `ArgumentException` when the destination is the source directory or inside it. `S3FileInfo.Replace` now throws `ArgumentException` when the destination or backup file is the source file, including when the key is written with `/` instead of `\`.
* SSOAdmin (4.1.101.0)
	* AWS IAM Identity Center now returns DelegatedAdministrator information in the DescribeInstance response, providing the account ID of the delegated administrator registered for an organization instance.
* Core 4.1.100.1
	* Fixed adaptive retry mode stalling requests after the system clock is set back. The client-side rate limiter now measures elapsed time with a monotonic clock (Stopwatch) instead of DateTime.UtcNow.
	* Improved the performance of building the request URL for REST requests: AWSSDKUtils.ResolveResourcePathV2 resolves and encodes the resource path in one pass instead of building intermediate segment lists and strings.
	* Reduced allocations and CPU time in SigV4 signing by hashing the canonical request and the string to sign without building strings for them when request metrics are disabled, and fixed the signing-key cache so that secret key, region and service combinations that are equal when joined with '/' no longer share a cached signing key.
	* Reduced CPU time and allocations for failed requests when tracing is not configured, by not building exception details (including the stack trace string) for the no-op trace span.
	* Reduced CPU time and allocations in SigV4 signing by building the canonical resource path in one pass in AWSSDKUtils.CanonicalizeResourcePathV2.
	* Reduced CPU time in SigV4 signing by using a vectorized search in AWSSDKUtils.CompressSpaces to check header values that need no changes.

### 4.1.25.0 (2026-12-16 19:12 UTC)
* BedrockAgentCoreControl (4.1.101.0)
	* You can now configure when AgentCore Identity refreshes access tokens for custom OAuth2 credential providers based on the configured refreshBeforeExpirySeconds value.
* Billing (4.1.101.0)
	* Adds ServiceQuotaExceededException to TagResource, returned when a resource has too many tags. Updates the ListBillingViewSegments documentation to list the supported billing view types.
* CertificateManager (4.1.101.0)
	* AWS Certificate Manager now supports the Automatic Certificate Management Environment (ACME) protocol in the AWS China (Beijing) and AWS China (Ningxia) Regions.
* CleanRooms (4.1.101.0)
	* This release adds support for the CR.8X worker type for PySpark jobs (32 vCPU).
* CloudWatchLogs (4.1.101.0)
	* Adds OTLP endpoint support for CloudWatch Logs subscription filters which enables users to deliver Logs and Traces stored in CloudWatch to OTLP compatible endpoints
* CodeBuild (4.1.101.0)
	* Adding Lambda MicroVM as a new compute Option in AWS CodeBuild
* Deadline (4.1.101.0)
	* AWS Deadline Cloud now tracks worker compute costs that accrue outside of job sessions, including worker startup, shutdown, and idle time between sessions. Customer can see idle worker costs shown separately from in-session costs in Usage Explorer.
* EC2 (4.1.101.0)
	* Amazon EC2 adds support for setting the maximum number of inbound or outbound rules for each security group, overriding the account-level quota. Set the MaxRules parameter with CreateSecurityGroup or the new ModifySecurityGroupAttribute API, and use ResetSecurityGroupAttribute to remove it.
* ECS (4.1.101.0)
	* Managed Instances now lets you configure the volume type, IOPS, and throughput of the Amazon EBS data volume on each instance. Match storage performance to your containerized workloads, speeding up I-O-intensive apps while avoiding paying for performance you don't need.
* Lambda (4.1.101.0)
	* AWS Lambda durable functions now supports stopping durable executions in bulk. The new StopDurableExecutionsByFunction API starts a background job that you can track with GetDurableExecutionJob and ListDurableExecutionJobs and cancel with CancelDurableExecutionJob.
* PaymentCryptographyData (4.1.101.0)
	* Adds a stored PIN block comparison method to VerifyPinData, which verifies a PIN by comparing the incoming encrypted PIN block with a stored encrypted PIN block. Supports ISO Format 0, 3, and 4 PIN blocks, including mixed formats.
* Route53 (4.1.101.0)
	* Amazon Route 53 now supports the South America (Chile) Region (sa-west-1) for latency records, geoproximity records, and private DNS for Amazon VPCs in that region.
* SageMaker (4.1.101.0)
	* Adds numeric performance targets to SageMaker AI recommendation jobs. In CreateAIRecommendationJob, set a target for latency, throughput or cost per million tokens and cap accelerators per instance type. Each recommendation reports whether it meets the target, its estimated cost and routing.
* SimpleEmailV2 (4.1.101.0)
	* Adds the GetHealth, GetRecommendation, UpdateRecommendation, ListRecommendationEvents and CreateDnsSetupUrl APIs, adds contact attribute schemas to the CreateContactList and UpdateContactList APIs, and adds contact attribute filters to the ListContacts API.

### 4.1.24.0 (2026-12-15 19:11 UTC)
* AppStream (4.1.100.0)
	* Adds WNO (Workspace Network Optimizer) Stack Level Setting to Workspaces Applications
* BedrockAgentCore (4.1.100.0)
	* Adds enableScopeDiscovery to the shared OAuth credential provider configuration. Scope discovery isn't supported for outbound authentication from a harness to a gateway.
* BedrockAgentCoreControl (4.1.100.0)
	* Adds listingFailureMode to gateway MCP configurations to skip targets that fail during list operations. Adds enableScopeDiscovery to discover the OAuth scopes that an MCP server target requires.
* CODA (4.1.100.0)
	* Introducing AWS IAM CODA, a multi-account access service that lets service providers operate across customer accounts and AWS Organizations through customer-approved delegations.
* CODAAccess (4.1.100.0)
	* Introducing AWS IAM CODA Access, which gives service providers scoped, short-term access to the customer accounts delegated to them, with CloudTrail audit visibility.
* Connect (4.1.100.0)
	* This release adds ChannelsConfig to UpdateTrafficDistribution and GetTrafficDistribution, and CaseReferenceId, a unique identifier for a case, to the CaseEntry object in the Cases field of the Contact object returned by DescribeContact.
* DevOpsAgent (4.1.100.0)
	* Adds notification policies. Set notificationPolicy on AssociateService or UpdateAssociation to turn off an integration's notifications or filter them by priority, triage outcome and source.
* Glue (4.1.100.0)
	* Adds NullCount and TailCount to DistributionData in AWS Glue Data Quality results. NullCount reports the number of null values in the column, and TailCount reports the number of values outside the listed categories of a categorical distribution.
* MarketplaceAgreement (4.1.100.0)
	* Support for PrincipalPurchaseAgreement type and Commitment term
* MarketplaceCatalog (4.1.100.0)
	* This release enhances the ListEntities API to support  EntityId, Name, ReleaseDate, AvailabilityEndDate, BuyerAccounts, State, LastModifiedDate, TargetAgreementId, TargetAgreementIntent, AcceptanceStrategy  filters for the Principal Offer entity type.
* MarketplaceDiscovery (4.1.100.0)
	* Added GetPrincipalOffer and GetPrincipalOfferTerms APIs to retrieve principal offers and their terms, and BatchGetProduct and BatchGetOffer APIs for batch retrieval.ListPurchaseOptions now returns principal offers, GetOfferTerms added commitment terms, and ListFulfillmentOptions added access models.
* ObservabilityAdmin (4.1.100.0)
	* Enablement for AWS Config Configuration Recorder via Observability Admin Telemetry Rule for account and organization level.
* PinpointSMSVoiceV2 (4.1.100.0)
	* Added the PartiallyApproved value to RegistrationVersionStatus, which indicates that some, but not all, carriers approved the registration. Added the Archived value to RegistrationStatus, which is used to mark a registration which has not had any activity for a long period of time.
* RDS (4.1.100.0)
	* Adds the KmsKeyId parameter to RestoreDbInstanceFromDbSnapshot and RestoreDbInstanceToPointInTime RDS APIs. This will allow for applicable source snapshot resources to specify a different encryption context onto the restoring target instance, independent of the original encryption context and key.
* SageMaker (4.1.100.0)
	* Adds EventBridgeConfiguration to the ApplicationConfig of SageMaker Partner AI Apps, so customers can choose the Amazon EventBridge event bus that a Comet app publishes alert events to.
* SecurityHub (4.1.100.0)
	* This release adds the UpdateSecurityHubV2 operation to change a  Security Hub plan, and adds the SecurityHubPlan parameter to the EnableSecurityHubV2 and DescribeSecurityHubV2 operations.
* SsmSap (4.1.100.0)
	* Deprecated the AppRegistryArn field in the GetApplication request and in the Application object. Use ApplicationId or ApplicationArn in requests, and Id or Arn in responses.
* Core 4.1.100.0
	* Generate endpoint providers from the Smithy `endpointBdd` trait, which resolve endpoints faster and with fewer allocations.
	* All service and extension packages updated to require new Core

### 4.1.23.0 (2026-12-14 19:16 UTC)
* CognitoIdentity (4.1.1.0)
	* CognitoAWSCredentials now uses the credential refresh lifecycle in AWSSDK.Core: it refreshes in the background before the credentials expire, and keeps using the cached credentials after a transient refresh failure, trying again after the refresh backoff. NotAuthorizedException, ResourceNotFoundException and InvalidIdentityPoolConfigurationException are non-recoverable and are thrown immediately. A class that overrides only RefreshIdentity, as developer authenticated identities do, now has that override used by the asynchronous methods and the background refresh as well.
* Continuum (4.1.2.0)
	* Adds support for Continuum for penetration testing in the Continuum SDK
* CostExplorer (4.1.2.4)
	* Adds the SERVICE dimension and product attributes to Cost Category rules, for categorizing costs by service name and by Amazon Bedrock model, provider, inference type, and feature.
* Deadline (4.1.2.0)
	* Adds support for multi-Region fleets. Service-managed fleets can launch workers in additional AWS Regions when Amazon EC2 capacity is unavailable, queues can store job attachments in those Regions, and usage statistics can be grouped by Region.
* Detective (4.1.1.0)
	* Documentation update release for AWS service
* DSQL (4.1.2.1)
	* Update the documentation of the point-in-time recover feature.
* EKS (4.1.3.0)
	* Adds the PlatformVersionUpdate update type and the PreviousPlatformVersion update parameter to the Amazon EKS ListUpdates and DescribeUpdate APIs.
* InspectorScan (4.1.1.0)
	* Adds optional scanDuplicates, truncated, and useVendorAdvisories parameters to the ScanSbom request.
* Ivschat (4.1.1.0)
	* Documentation update release for AWS service
* KinesisAnalyticsV2 (4.1.1.0)
	* Documentation update release for AWS service
* LicenseManager (4.1.1.0)
	* Documentation update release for AWS service
* LicenseManagerLinuxSubscriptions (4.1.1.0)
	* Documentation update release for AWS service
* NetworkFirewall (4.1.4.0)
	* Adds support for Logical Operators in Container Associations. Customer can now combine conditions with AND, OR and NOT to build more precise filters and rules.
* ObservabilityAdmin (4.1.3.0)
	* Added new TagFieldSpecifications field support in VPCFlowLogParameters for Observability Admin Telemetry Rule for account and organization level
* Omics (4.1.3.0)
	* Amazon HealthOmics adds support for task level VPC Configurations
* PaymentCryptography (4.1.1.0)
	* Adds new TR-31 key usage 11 to CreateKey and ImportKey, for keys used to derive DK (ZKA) PIN, MAC and data session keys.
* PaymentCryptographyData (4.1.1.0)
	* Adds support for DK (ZKA) session key derivation to the GenerateMac, VerifyMac, EncryptData and DecryptData APIs, and DK (ZKA) PAC session key derivation to the TranslatePinData API.
* Resiliencehubv2 (4.1.3.0)
	* Adding support for custom test templates and on-demand test reports in AWS Resilience Hub.
* Route53 (4.1.4.0)
	* Add paginator for ListHostedZonesByVPC API
* S3 (4.1.4.4)
	* Update the GetPart API reference, that objects in Archive Access tier or Deep Archive Access tier of the Intelligent Tiering storage class specifically are not supported.
	* Fixed `BucketName` being null on the entries of `ListVersionsResponse`, `ListObjectsResponse` and `ListObjectsV2Response` when `<Name>` comes after them in the response. https://github.com/aws/aws-sdk-net/issues/4627
* SageMaker (4.1.9.0)
	* Add support for DetailedObservabilityConfig in SageMaker AI Training Jobs to publish detailed GPU (DCGM), host, network, and NCCL OpenTelemetry metrics from training instances to Amazon CloudWatch
* Signin (4.1.1.5)
	* AccessDeniedException now reports its OAuth2 error to the Login credential provider in AWSSDK.Core, which treats a refresh rejected with TOKEN_EXPIRED, USER_CREDENTIALS_CHANGED or INSUFFICIENT_PERMISSIONS as non-recoverable. It implements the new Amazon.Runtime.Internal.ICredentialRefreshErrorCode interface from AWSSDK.Core explicitly, so AccessDeniedException gains no public member.
* VPCLattice (4.1.2.0)
	* Amazon VPC Lattice now supports mutable max request duration on VPC Lattice Services
* Core 4.1.4.0
	* Supported AWS credential providers now continue using cached credentials after refresh failures and retry refresh with backoff. Requests rejected with `ExpiredToken` or `ExpiredTokenException` now invalidate cached credentials and are retried, with credentials resolved again for each retry attempt. This improves resilience to temporary credential source outages. Credential refresh also uses standard refresh windows. During an outage, requests may reach the service and return authentication errors instead of failing client-side during credential refresh. See https://docs.aws.amazon.com/sdkref/latest/guide/feature-credential-refresh.html for details and the full list of providers.
	* All service and extension packages updated to require new Core

### 4.1.22.0 (2026-12-10 19:10 UTC)
* Athena (4.1.3.0)
	* Marks the AuthToken fields returned by GetSessionEndpoint and CreatePresignedNotebookUrl as sensitive, so SDKs and the AWS CLI no longer print the session token in logs or default output.
* DSQL (4.1.2.0)
	* Adds support for point-in-time recovery (PITR) in Amazon Aurora DSQL. Create a new cluster from an existing or deleted cluster at a chosen point in time within the configured retention window of 1-35 days.
* EC2 (4.1.9.0)
	* Adding new reserved volume parameters
* ElasticLoadBalancingV2 (4.1.2.0)
	* This release adds support for QUIC connection ID encryption on Network Load Balancer target groups. When you create a QUIC target group, you can have your targets encrypt the server ID in QUIC connection IDs using keys that Elastic Load Balancing manages in AWS Secrets Manager.
* EndUserMessaging (4.1.1.0)
	* AWS End User Messaging now supports agreements. Use ListAgreements and GetAgreement to view terms, and CreateAgreementAcceptance, GetAgreementAcceptance, ListAgreementAcceptances, UpdateAgreementAcceptance, and DeleteAgreementAcceptance to manage your acceptance.
* Inspector2 (4.1.4.0)
	* Amazon Inspector adds support for AWS Lambda package and code scanning for Node.js 26.x, and code scanning for Node.js 24.x.
* Interconnect (4.1.1.0)
	* Adds the StartPartnerAvailabilitySearch, GetPartnerAvailabilitySearch, and ListPartnerAvailabilitySearches APIs, which let you find Last Mile partners that offer connectivity at a given address.
* LookoutEquipment (Removed)
	* Amazon Lookout for Equipment has been removed from the SDK because it has been discontinued.
* MarketplaceAgreement (4.1.3.0)
	* This release adds invoiceDescription and invoiceId to the AWS Marketplace payment request APIs. Variable payment terms now return paymentRequestApprovalStrategies. GetAgreementRequestApprovalPlans returns the policySource of each buyer approval plan, and organization admins can now call it.
* MarketplaceDiscovery (4.1.2.0)
	* GetOffer API now returns seller compliance documents by country, GetOfferTerms API adds payment request approval strategies to variable payment terms, and ListFulfillmentOptions API adds RTB Fabric Module, ECR Public, Data as a Service, and VPC SSE Connect fulfillment options.
* Omics (4.1.2.0)
	* Adds the manifestLogStream field to the logLocation returned by GetRun. It names the CloudWatch Logs log stream that holds the run manifest.
* OpenSearchService (4.1.2.0)
	* Adds APIs to create, get, list, and cancel ingestion jobs, and to create, get, list, and delete ingestion streams, for ingesting data from Amazon S3 into Amazon OpenSearch Service.
* PcaConnectorAd (4.1.1.0)
	* AWS Private CA Connector for Active Directory now supports FIPS endpoints in the AWS GovCloud (US-East) and AWS GovCloud (US-West) Regions.
* Proton (Removed)
	* AWS Proton has been removed from the SDK because it has been discontinued.
* S3 (4.1.4.3)
	* Add a `CancellationToken` overload to `AmazonS3Util.DoesS3BucketExistV2Async` (https://github.com/aws/aws-sdk-net/issues/4622).
* S3Vectors (4.1.2.0)
	* Amazon S3 Vectors now supports server access logging, providing you detailed records of the requests made to your vector buckets.
* SimpleEmailV2 (4.1.2.1)
	* Fixes the CreateExportJob and ListExportJobs examples, adds a UTC time zone to the StartDate and EndDate values, and corrects the CreatedTimestamp value.
* SocialMessaging (4.1.1.0)
	* AWS End User Messaging Social now supports WhatsApp business usernames. Use UpdateWhatsAppUsername, ListWhatsAppUsernameSuggestions, and DeleteWhatsAppUsername to set, suggest, and remove a username. GetLinkedWhatsAppBusinessAccountPhoneNumber now returns the phone number's username.
* Extensions.CborProtocol (4.1.0.6)
	* Update System.Formats.Cbor to 11.0.1 to address CVE-2026-128145.
* Core 4.1.3.1
	* Update all service packages to pick up the AWSSDK.Extensions.CborProtocol fix for CVE-2026-128145.
	* All service and extension packages updated to require new Core

### 4.1.21.0 (2026-12-09 19:09 UTC)
* AgentRegistry (4.1.3.0)
	* Minor formatting changes, no functional change
* AgentRegistryControl (4.1.4.0)
	* Minor formatting changes, no functional difference
* CloudFormation (4.1.5.0)
	* Adds the PutTypePolicy, GetTypePolicy, and DeleteTypePolicy APIs. An AWS Organizations management account can use them to share a private CloudFormation resource type with accounts and organizational units in its organization.
* Connect (4.1.7.0)
	* This release updates the UpdateInstanceAttribute, DescribeInstanceAttribute, and ListInstanceAttributes APIs. You can use them to programmatically enable or disable recording of live screen monitoring sessions on the specified Amazon Connect Customer instance.
* DataZone (4.1.2.0)
	* Adds subscribedLocation (account ID and Region) support for identity-based subscriptions. Adds defaultSubscribedLocation to CreateSubscriptionRequest and subscribedLocation to CreateSubscriptionGrant, and returns them in the subscription, subscription request, and subscription grant APIs.
* EC2 (4.1.8.0)
	* Adds support for applying your organization path as a stamp on your EC2 images (AMIs) and configuring organization paths as ImageProviders in Allowed AMIs
* EKS (4.1.2.0)
	* Adds support for worker node Certificate Authorities (CA) cluster insights.
* ElasticLoadBalancingV2 (4.1.1.3)
	* Update documentation for ELB SslPolicies
* ElementalInference (4.1.3.0)
	* Adds soccer and ice hockey as supported sports for play-by-play event clipping and fixture search. DeleteFeedPolicy can now return ConflictException.
* HealthLake (4.1.1.0)
	* Updates documentation for AWS HealthLake backup and restore operations, adds a length constraint to the ProfileName parameter, and adds warnings to the TransformData documentation
* IoTSiteWise (4.1.1.0)
	* Adds RedrivePipelineExecution to resume a failed Scenario Discovery pipeline execution by re-running only failed compute nodes, DeletePipelineExecutionArtifacts to delete retained artifacts, and artifact retention configuration on pipelines and executions.
* Lambda (4.1.6.0)
	* Adds the CreateLayer, GetLayer, UpdateLayer, and DeleteLayer APIs to manage Lambda layers as resources. You can tag layers and use tags for attribute-based access control (ABAC) on layers and layer versions. ListLayers now supports filtering by layer state.
* MailManager (4.1.1.0)
	* Amazon SES Mail Manager now supports the Reply rule action. Use it in a rule set to send replies that an AWS Lambda function or an Amazon Bedrock AgentCore Harness generates. GetArchiveMessage now also returns the conversation thread of an archived message.
* MediaTailor (4.1.2.0)
	* AWS Elemental MediaTailor - Channel assembly programs can now optionally emit SCTE-35 program start (0x10) and program end (0x11) markers in HLS and DASH output. Set Scte35Markers with ProgramStartEndMarkers on CreateProgram, UpdateProgram, or an AlternateMedia item to turn the markers on.
* SecurityIR (4.1.1.0)
	* Adds additional response fields to GetFindingMetrics API to support more accurate lifecycle metrics.
* SimpleEmailV2 (4.1.2.0)
	* Amazon SES now supports message threading for conversational email. Use the new MessageThreading option in TrackingOptions of CreateConfigurationSet and UpdateConfigurationSet to add a unique Reply-To address to your emails and route replies to a Mail Manager rule set.
* Core 4.1.3.0
	* Added the `System.Formats.Asn1` dependency the managed SigV4a signer needs to the `AWSSDK.Core` NuGet package for .NET Framework 4.7.2 and .NET Standard 2.0.
	* Fixed `SigV4SigningHandler` throwing `InvalidOperationException` when added to an `IHttpClientFactory` client with `AddHttpMessageHandler`. The default transport handler is now created on first send instead of in the constructor. Fixes #4619.
	* Fixed the `AWSSDK.Core` NuGet package missing its `System.IO.Hashing` dependency for .NET 11 (https://github.com/aws/aws-sdk-net/issues/4621).
	* All service and extension packages updated to require new Core

### 4.1.20.0 (2026-12-08 19:08 UTC)
* ConnectContactLens (4.1.2.0)
	* Amazon Connect Contact Lens real-time analysis now returns automated interaction summaries, interaction stage, and DTMF or voice input type for self-service IVR segments.
* Evs (4.1.1.0)
	* Amazon EVS adds support for the i7ie.metal-24xl EC2 bare metal instance type for self-deployed VMware Cloud Foundation environments. This instance type uses local NVMe instance storage with vSAN, like i7i.metal-24xl.
* Invoicing (4.1.2.0)
	* Adds the GetEinvoiceDocument operation, which returns one of your e-invoices as a document in a standard e-invoicing format, and adds the CUSTOM procurement portal option with optional contacts for procurement portal preferences.
* Lambda (4.1.5.0)
	* Added ResourceConflictException to the RemovePermission API error list, returned when concurrent policy updates conflict. Added InvalidParameterValueException to the GetAccountSettings API error list, returned when a request is malformed.
* MediaLive (4.1.5.0)
	* AWS Elemental MediaLive adds motion graphics overlays for Smart crop outputs, letting you render separate HTML graphics on smart-cropped video descriptions.
* Resiliencehubv2 (4.1.2.0)
	* AWS Resilience Hub adds resilience scores for services, with configurable weights and thresholds, score history, and the score on each service. It also adds the "Failed to complete" test run status and a reasonCode field explaining why a test run did not pass.
* S3 (4.1.4.1)
	* The NuGet package README now includes TransferUtility and presigned URL examples.
	* Added null-safety guards to internal endpoint attribute handling in preparation for BDD.
* S3Tables (4.1.3.0)
	* Adds support for Amazon CloudWatch metrics for S3 Tables replication. PutTableBucketReplication and PutTableReplication now support a metrics configuration for each replication destination, and GetTableBucketReplication and GetTableReplication return it.
* SageMaker (4.1.8.0)
	* Adds HiddenSpaceFeatures to StudioWebPortalSettings, letting administrators hide the remote access, space templates, and share-with-domain options in SageMaker Studio.
* Startups (4.1.0.0)
	* Initial release of the AWS Startups service
* Core 4.1.2.0
	* Added internal runtime support for BDD-based endpoint resolution, including new endpoint standard library functions.
	* All service and extension packages updated to require new Core

### 4.1.19.0 (2026-12-07 19:12 UTC)
* Assurance (4.1.1.0)
	* Minor formatting updates - no functional change
* ChimeSDKVoice (4.1.1.0)
	* Amazon Chime SDK Voice Connector write operations now list ConflictException as a possible error when concurrent updates to the same Voice Connector conflict.
* CloudHSMV2 (4.1.1.0)
	* Add PENDING ROLLBACK as a possible CloudHSM Cluster state
* Connect (4.1.6.0)
	* Adds RegionalAccessUrl to DescribeInstance replication status summaries for Amazon Connect Global Resiliency instances.
* GroundStation (4.1.2.0)
	* Provides ability for customers to specify signal bandwidth in their UplinkSpectrumConfig for their AntennaUplinkConfig. Added dataflowId to DescribeContact, and DescribeContactVersion API calls.
* IdentityManagement (4.1.5.0)
	* Updates length limits for IdentityCenterInstanceArn and IdentityStoreArn, and AWS service reference information for identity provider deletion, delegation requests, and agent and workload identity.
* Organizations (4.1.2.0)
	* This release adds one-time passcode verification for organization invitations. It introduces the ResendOneTimePasscode API and an optional OneTimePasscode parameter for AcceptHandshake.
* PartnerCentralAccount (4.1.1.0)
	* Adds business plan APIs to AWS Partner Central. Partners can create and manage business plans with plan items and attachments, link plan items to opportunities and Demand Generator campaigns, submit plans for AWS review, and choose whether AWS can make changes to their plans.
* PCS (4.1.3.0)
	* Change API Reference Documentation for JobSubmitPlugin name
* RedshiftDataAPIService (4.1.0.4)
	* Documentation updates for using the Amazon Redshift Data API on Amazon Redshift Serverless with express configuration
* SageMaker (4.1.7.0)
	* SageMaker Training Plans can now be used with multiple SageMaker resource types
* SecurityToken (4.1.3.0)
	* AssumeRoleWithWebIdentity no longer requires the RoleSessionName parameter, and now reads optional RoleSessionName and SessionDuration claims from the OpenID Connect identity token, letting an identity provider name and time-limit the session it issues.
* StorageGateway (4.1.1.0)
	* Adds LDAPS support for S3 File Gateway connections to Active Directory. Use the new UpdateSMBLdapsSettings API to switch directory traffic to LDAPS and upload your CA certificate bundle. DescribeSMBSettings now returns the LDAP transport and each stored certificate's common name, issuer and expiry.
* WorkSpaces (4.1.4.0)
	* Adds an optional AgenticManagementMode to agentic persona configurations, so customers can choose whether Amazon or the customer manages the agent on WorkSpaces created from them. If omitted, the persona configuration is Amazon managed.

### 4.1.18.0 (2026-12-04 19:09 UTC)
* AppFabric (4.1.1.0)
	* Documentation update release for AWS service
* ApplicationInsights (4.1.1.0)
	* Documentation update release for AWS service
* Connect (4.1.5.2)
	* Updating workspace visibility in docs for end customer workspace launch
* ConnectHealth (4.1.1.3)
	* Documentation update for EncounterContext.unstructuredContext. The description now covers its two uses, background context the service uses to generate the clinical documentation after the session, and the optional periodontal exam setup block for real-time periodontal chart events (preview).
* ControlCatalog (4.1.1.0)
	* Documentation update release for AWS service
* CustomerProfiles (4.1.2.0)
	* Amazon Connect Customer Profiles now supports domain replication for Amazon Connect Global Resiliency. Use CreateDomainReplicaDefinition, GetDomainReplicaDefinition, UpdateDomainReplicaDefinition, and ListDomainReplicaDefinitions to replicate a domain's configuration to the paired Region.
* ElasticFileSystem (4.1.2.0)
	* We are changing the encryption controls for new file systems to always create encrypted file systems. Starting in December 2026, all new file systems created will be encrypted.
* GroundStation (4.1.1.0)
	* Documentation update release for AWS service
* Invoicing (4.1.1.0)
	* Add Zip as an AWS-supported 3rd party procurement portal.
* MarketplaceCatalog (4.1.2.0)
	* This release enhances the ListEntities API to support new filter value of Amend for TargetAgreementIntent for the Offer entity type.
* MarketplaceReporting (4.1.1.0)
	* This release adds data subscription APIs to Marketplace Reporting. Sellers can create and manage subscriptions that deliver their marketplace reporting datasets to an Amazon S3 bucket they own.
* MediaLive (4.1.4.0)
	* AWS Elemental MediaLive adds a visibility mask (Vmask) profile with presets for Irdeto AB watermarking on CMAF Ingest and MediaPackage v2 outputs, adds frequency mode and initial offset controls to the Custom profile, and adds support for Dolby Vision profile 8.4 (HLG) in H.265 outputs.
* MedicalImaging (4.1.1.0)
	* Documentation update release for AWS service
* PartnerCentralAnalytics (4.1.0.0)
	* This release adds the Partner Central Analytics API. AWS Partners can create and manage data subscriptions that deliver Partner Central analytics datasets to an Amazon S3 bucket they own.
* QuickSight (4.1.3.0)
	* Adds support for new capability configurations.
* S3 (4.1.4.0)
	* S3 is now generated from its Smithy model.
* Wickr (4.1.1.0)
	* Adds support for tagging AWS Wickr networks through the Wickr Admin SDK, including tag-on-create and operations to add, remove, and list resource tags.

### 4.1.17.0 (2026-12-02 16:26 UTC)
* DevOpsAgent (4.1.4.0)
	* AWS DevOps Agent adds Agent Space constellations, letting you link Agent Spaces as lead, member, dependency, or consumer so their agents can coordinate investigations across teams.
* NetworkManager (4.1.4.0)
	* Add new API operations for AWS Ops Agent for Networking, a networking specialist that runs inside AWS DevOps Agent to help you investigate and troubleshoot AWS networking issues. The new operations surface network security findings, look into network resources, manage network scope, and more.
* RDS (4.1.3.0)
	* Adding support for AuroraPostgreSQL Integrations with S3Tables, Aurora Branching, Aurora DB Cluster Groups, and Aurora Data groups.

### 4.1.16.0 (2026-12-01 16:07 UTC)
* ACMPCA (4.1.1.0)
	* AWS Private CA adds a service-affiliated usage mode for CAs that only issues certificates to an affiliated AWS service. Today, we support AWS IAM for agents and workloads (in preview), which includes APIs to replicate a CA to multiple Regions and list CA replicas.
* AgentRegistryControl (4.1.3.0)
	* Adds QuarantineRegisteredWorkload and UnquarantineRegisteredWorkload, registry record visibility, account-scoped auto-detection, auto-detection of Amazon Quick agents, AWS DevOps Agent agent spaces and Amazon EKS deployments with workload identity template ARN, and publisher associations on records.
* Assurance (4.1.0.0)
	* Released on December 1, 2026, this SDK introduces AWS Assurance, a new continuous compliance and audit readiness service
* Athena (4.1.2.0)
	* Amazon Athena, powered by DuckDB, is now in preview. Applications can submit DuckDB queries to new or existing workgroups and get results in Apache Arrow format with the new GetQueryResultStream API. The AWS SDKs for Athena now use the REST-JSON format.
* BedrockAgentCoreControl (4.1.6.0)
	* Amazon Bedrock AgentCore adds IAM for agents support in Gateway and Runtime, third-party guardrail providers in Policy, and a quarantineStatus field in Runtime.
* Budgets (4.1.1.0)
	* AI Cost Governance - Account-level and user-based cost budgets
* CognitoIdentity (4.1.0.4)
	* Fully qualified the `ResourceNotFoundException` reference in `CognitoAWSCredentials`.
* Context (4.1.0.0)
	* Initial release of AWS Context. AWS Context helps agents understand how your business works. It connects to your data where it lives, maps what it means, and gets smarter every time agents and experts use it.
* Continuum (4.1.1.0)
	* Adds Continuum for Software Supply Chain APIs to check open source packages against known malicious packages and your own policies, and to manage those policies and their exceptions.
* CostExplorer (4.1.2.0)
	* Cost Explorer adds dimensions for, IAM center user, IAM principal and IAM Identity Center group, and an estimated contracted cost metric.
* EKS (4.1.1.0)
	* Adds workload identity support for EKS Pod Identity associations. Use the new workloadIdentityConfig field to give each workload a SPIFFE ID in addition to its IAM role permissions. The SPIFFE ID is delivered in the workload's AWS credentials, or as an X.509 certificate or JWT.
* IdentityManagement (4.1.4.0)
	* Adds support for agent and workload identity (preview). New APIs let you create and manage workload identity providers, workload identity templates and their attestation policies, outbound signers, and tags, and turn on organization-level resources.
* RedshiftServerless (4.1.2.0)
	* Added support for Amazon Redshift Serverless with express configuration. Use GetExpressConfiguration and UpdateExpressConfiguration to manage its settings, and CreateRoleAssociation, DeleteRoleAssociation, and ListRoleAssociations to grant system-defined roles.
* SecurityToken (4.1.2.0)
	* Adds support for agent and workload identity (preview). AWS services can attest workloads and obtain verified identities for them from AWS STS. These identities are carried into role sessions, can be used to request JWT-SVIDs and X.509-SVIDs, and can be referenced in IAM policy conditions.

### 4.1.15.0 (2026-12-01 02:27 UTC)
* AmplifyGen3 (4.1.0.0)
	* Release of AWS Amplify - reimagined service provides webapp hosting, database, and user sign-in.
* BedrockAgent (4.1.1.0)
	* Adds support for identity-enhanced retrieval in Amazon Bedrock Knowledge Bases. CreateKnowledgeBase and UpdateKnowledgeBase now accept userContextModeForRetrieval and trustedIdentitySources to control which end-user identity is used for document access filtering.
* ComputeOptimizer (4.1.1.0)
	* This release adds Amazon EBS gp3a and io2a volume types to Compute Optimizer EBS volume and idle recommendations, and adds the VolumeConsumedBytes utilization metric to EBS recommendation and export APIs.
* DLM (4.1.1.0)
	* Amazon Data Lifecycle Manager now supports MultiAvailabilityZone policies for Amazon EBS Multi-AZ volumes. One policy per Region automatically snapshots every Multi-AZ volume every 15 minutes and keeps the latest snapshot, with optional cross-Region copy for disaster recovery.
* Drs (4.1.1.0)
	* AWS Elastic Disaster Recovery now supports Amazon EC2 source servers with Amazon EBS Multi-AZ volumes. After the volumes fail over to a standby instance in another Availability Zone, the same source server keeps replicating. DescribeSourceServers returns the new multiAzEnabledType field.
* EC2 (4.1.7.0)
	* Amazon EBS now supports multi-AZ volumes that synchronously replicate writes across two AZs, with RPO 0 and sub-10-second failover. New Adaptive Volumes (gp3a, io2a) charge only for data stored, not provisioned size, so you can size for growth. Adds TRIM support for all volume types.
* LakeFormation (4.1.2.0)
	* AWS Lake Formation introduces AnalyzeAccess to inspect effective permissions, contributing grants, and restrictions on rows, columns, and cells. PutDataLakeSettings now support identity provider settings to configure trusted external accounts, organizations, and organizational units.
* Mgn (4.1.2.0)
	* Adds support for the gp3a and io2a EBS volume types in launch configuration templates and launch configuration defaults.
* S3 (4.1.3.1)
	* Fixed `DeleteBucket` requests not being signed with the `AuthenticationRegion` set in the client config. It now takes precedence over the client region unless `DeleteBucketRequest.BucketRegion` is set (https://github.com/aws/aws-sdk-net/issues/4608).
* WAFV2 (4.1.4.0)
	* AWS WAFv2 added support for associating AWS WAFv2 web ACLs with AWS Amplify Gen 3 apps. You can now use AssociateWebACL, DisassociateWebACL, GetWebACLForResource, and ListResourcesForWebACL to protect your Amplify Gen 3 apps with AWS WAFv2.
* Core 4.1.1.3
	* Fixed service-specific endpoint settings (such as `AWS_ENDPOINT_URL_KINESIS`) not being found when the current culture is Turkish or Azerbaijani (https://github.com/aws/aws-sdk-net/issues/4607).
	* Fixed the `DISABLED` and `REQUIRED` values of `AccountIdEndpointMode` being ignored when the current culture is Turkish or Azerbaijani.
	* All service and extension packages updated to require new Core

### 4.1.14.0 (2026-11-30 06:24 UTC)
* BedrockAgentCore (4.1.4.0)
	* Amazon Bedrock AgentCore payments now supports traditional commerce. Your shopping agent or app can take buyer-approved payments through your own Payment Service Provider, with AgentCore handling credentials, buyer approval, and the audit trail.
* BedrockAgentCoreControl (4.1.5.0)
	* Amazon Bedrock AgentCore payments now supports traditional commerce. Your shopping agent or app can take buyer-approved payments through your own Payment Service Provider, with AgentCore handling credentials, buyer approval, and the audit trail. The CPU configurations for Runtime now have x86
* CloudFormation (4.1.4.0)
	* AWS CloudFormation ListHookResults adds a HookCategory filter. MANAGED for results from Hooks managed by AWS, CUSTOM for all other Hooks. ListTypes adds the AWS MANAGED category to list Hooks managed by Amazon (Type HOOK, Visibility PUBLIC).
* Connect (4.1.5.0)
	* This is the combined reInvent release for Amazon Connect.
* CustomerProfiles (4.1.1.0)
	* Amazon Connect Customer Profiles now supports PredictiveIntent, AI-powered model delivering four real-time customer intent Web Session Summary, Price Sensitivity, Upgrade,Upsell Propensity, and Last Search Intent enabling personalized customer interactions.
* ECR (4.1.3.0)
	* ECR Pull Through Cache Support for ECR Public release
* ECRPublic (4.1.1.0)
	* ECR Public now supports premium content.
* QConnect (4.1.2.0)
	* Adding support for Context reuse
* QuickSight (4.1.2.0)
	* This release adds Kiro identity propagation support for AWS Quick customers using IAM Identity Center
* SageMaker (4.1.6.0)
	* Amazon SageMaker Studio - UI-based, evaluation-driven model optimization platform

### 4.1.13.0 (2026-11-29 21:29 UTC)
* AppConfigCloudExtension (4.1.0.0)
	* Initial release of SDK for Cloud Extension support
* AppMonetization (4.1.0.0)
	* Initial release of AWS AppMonetization, a service that helps developers charge for applications built on AWS. Define pricing plans and usage metrics, record usage, check entitlements, manage subscriptions and checkout, and view revenue, usage, and infrastructure cost analytics.
* Backup (4.1.3.0)
	* AWS Backup adds support for on-premises and self-managed workloads.
* BackupExternal (4.1.0.0)
	* AWS Backup adds support for on-premises and self-managed workloads.
* CertificateManager (4.1.2.0)
	* AWS Certificate Manager (ACM) now offers ACM plans, Essentials and Pro. With Certificate inventory for organizations and Certificate actions for organizations, you can view and manage certificates across your AWS organization.
* CloudExtensions (4.1.0.0)
	* Initial release of Cloud Extensions. Cloud Extensions extends AWS service capabilities by running logic that AWS builds and maintains directly in your compute environments. See documentation for more information.
* CloudWatchOmni (4.1.3.0)
	* Amazon CloudWatch Omni adds SLOs, agent and application evaluation experiments, and lookup tables. It also introduces a preview of Observations for anomaly monitoring, in-service feedback, and an operation to create the IAM roles required before setting up a space in an organization member account.
* CredentialBroker (4.1.0.0)
	* Initial release of AWS IAM CredentialBroker Data Plane API reference, which enables your applications and agents on AWS to securely access external systems through OAuth access tokens and API keys, including on behalf of users, without storing long-lived secrets in code.
* CredentialBrokerControl (4.1.0.0)
	* Initial release of AWS IAM CredentialBroker API reference, which enables you to create and configure credential broker resources that enable your applications and agents on AWS to securely access external systems through OAuth access tokens and API keys, without storing long-lived secrets in code.
* EC2 (4.1.6.0)
	* This release adds APIs to support Virtual Edge Network and Transit Gateway SSE connect attachment integration
* ElasticFileSystem (4.1.1.0)
	* Amazon EFS file systems supports mounting from outside your virtual private cloud (VPC).
* ElasticMapReduce (4.1.1.0)
	* Added support for EMR system tables, which automatically capture your usage data in Amazon S3 Tables, making it available for observability, usage analysis, and audit use cases.
* EMRContainers (4.1.2.0)
	* This feature adds more states to the virtual cluster as well as stateDetails and failureReason fields to communicate errors
* Glue (4.1.3.0)
	* This release adds support for data lineage in AWS Glue, support for managing operational system tables for Glue ETL, support for synchronizing federated catalog metadata with AWS Glue Data Catalog using the configured connection and support for the new auto-discovery APIs for the Glue Data Catalog.
* MWAAServerless (4.1.2.0)
	* Add support of Onbehalf of scheduling
* NetworkManager (4.1.3.0)
	* This release adds Amazon VPC SSE connect, which connects your AWS Transit Gateway or AWS Cloud WAN network to a Security Service Edge (SSE) provider. Use the new SSE connect operations to create and manage SSE connects and their attachments.
* Redshift (4.1.1.0)
	* Added support for trusted identity propagation for IAM federation and AWS IAM Identity Center federation access path.
* RedshiftServerless (4.1.1.0)
	* Added support for trusted identity propagation for IAM federation and AWS IAM Identity Center federation access path.
* S3 (4.1.3.0)
	* Added S3 API GetPart allowing users to retrieve individual parts of in-progress and complete multipart uploads. Also introduced bucket default storage classes for users to change bucket default to intelligent tiering, and apply to all new objects stored in the bucket.
	* GetPreSignedURL now supports the GetPart operation. Setting both UploadId and PartNumber on GetPreSignedUrlRequest with a Verb of GET produces a url that reads a part of an in-progress multipart upload, by adding the part query marker that S3 routes GetPart on. Other verbs with the same pair of properties are unaffected, so existing UploadPart urls are unchanged.
* S3Control (4.1.2.0)
	* DIRECTORY USER and DIRECTORY GROUP grantees in S3 Access Grants now accept usernames and group names in addition to the user and group IDs provided by AWS IAM Identity Center. This release also adds the ATTRIBUTE grantee type, so you can grant access based on identity provider runtime claims.
* S3Files (4.1.1.0)
	* Amazon S3 file systems supports mounting from outside your virtual private cloud (VPC).
* S3Tables (4.1.2.0)
	* Adds support for S3 Tables metrics in S3 Storage Lens and adds support for direct streaming ingestion with PutRows
* WorkSpaces (4.1.3.0)
	* Amazon WorkSpaces adds agentic WorkSpaces - WorkSpaces with a built-in AI agent that you configure with models, MCP connectors, contexts, and enforced policies

### 4.1.12.0 (2026-11-27 19:12 UTC)
* CloudWatch (4.1.2.0)
	* CloudWatch OTel enrichment supports a free basic option and a paid tag enrichment option, using the EnableTagEnrichment flag. Set it to true (default) to enrich vended metrics with resource ARN and tag labels for PromQL queries. Set it to false to get the free basic option without resource tags.
* Elasticsearch (4.1.1.0)
	* Catalog APIs for Optimized engine domains
* MarketplaceAgreement (4.1.2.0)
	* This release adds per-Region pricing to AWS Marketplace usage-based pricing terms. Rate card items can now include Region-specific price overrides. When a Regional price is present for an AWS Region, it replaces the default price for that dimension.
* NeptuneGraph (4.1.1.0)
	* Adds support for Graph Sessions, a new offering backed by on-demand ephemeral compute.
* OpenSearchService (4.1.1.0)
	* Catalog APIs for Optimized engine domains
* RDS (4.1.2.0)
	* Aurora PostgreSQL and Aurora MySQL now let you delete a DB cluster and all its instances in a single API call or console action, without deleting each instance first. Cluster deletion also completes faster.

### 4.1.11.0 (2026-11-25 19:14 UTC)
* ELBProxy (4.1.0.0)
	* Introducing Elastic Load Balancing for Envoy. Run your existing Envoy configurations with AWS integrations, managed scaling, and automatic patching.
* WAFV2 (4.1.3.0)
	* AWS WAF added support for associating AWS WAF web ACLs with Elastic Load Balancing proxies. You can now use AssociateWebACL, DisassociateWebACL, GetWebACLForResource, and ListResourcesForWebACL with the ELB PROXY resource type to protect your proxies with AWS WAF

### 4.1.10.0 (2026-11-24 19:11 UTC)
* BedrockAgentCore (4.1.3.0)
	* Adds the optional userLocation parameter to InvokeWebSearch. Specify a two-letter ISO 3166-1 alpha-2 country code to refine web search results for that country. InvokeWebSearch also accepts search queries in languages other than English.
* GlobalAccelerator (4.1.0.3)
	* AWS Global Accelerator supports Client IP Preservation for NLBs with TLS Listener endpoints.
* S3 (4.1.2.1)
	* Fixed `GetPreSignedURL` intermittently rejecting a 7 day expiry as over the SigV4 limit (https://github.com/aws/aws-sdk-net/issues/4604)

### 4.1.9.0 (2026-11-23 20:19 UTC)
* CloudFront (4.1.3.0)
	* Launch CloudFront in AWS European Sovereign Cloud.
* CloudFrontKeyValueStore (4.1.1.0)
	* This release adds support for KVSHQ API in the AWS European Sovereign Cloud. Requests for key value stores in the aws-eusc partition are now routed to account-based endpoints under cloudfront-kvs.global.api.amazonwebservices.eu.
* CloudWatchOmni (4.1.2.0)
	* Release of the new integration type in CreateIntegration API - Used to add Microsoft Azure resources to the Amazon CloudWatch Omni context graph through an AWS Config connector for your Azure tenant.
* FSx (4.1.2.0)
	* Adds support for new FSx for NetApp ONTAP resources

### 4.1.8.0 (2026-11-21 00:26 UTC)
* QuickSight (4.1.1.0)
	* Quicksight public SDK release for November 20
* SageMaker (4.1.5.0)
	* Amazon SageMaker AI adds APIs to view capacity reservations and their usage.

### 4.1.7.0 (2026-11-20 20:02 UTC)
* AgentDiscovery (4.1.0.0)
	* Adds the SearchPublicRecords API, which searches public registry records for AI agents, tools, and skills that their publishers have made discoverable.
* AgentRegistry (4.1.2.0)
	* Adds support for the WEBBOT registry record type
* AgentRegistryControl (4.1.2.0)
	* Adds APIs to create publishers, verify that a publisher owns a domain, and associate registry records with a publisher. Publishers can approve or reject each association.
* APIPortal (4.1.0.0)
	* Adds support for API Portal, a new Amazon API Gateway feature that discovers the APIs running behind API Gateway, Application Load Balancer, and CloudFront across an AWS Organization, evaluates their security posture, and publishes documentation portals for them.
* Backup (4.1.2.0)
	* This release adds ResourceTypeOptInIncremental to the UpdateRegionSettings request and the DescribeRegionSettings response, so customers can opt in to or out of incremental backups. It currently applies only to Amazon DynamoDB table backups.
* Bedrock (4.1.1.0)
	* Amazon Bedrock adds APIs to manage projects, discover and apply to Trusted Access Programs, manage enrollments, and configure data retention storage for accounts, organizations, and projects. Model and inference profile discovery now supports project context.
* BedrockAgentCoreControl (4.1.4.0)
	* Adds responseInterceptionMode and responseStreamingConfiguration to gateway interceptor configurations. Set responseInterceptionMode to STREAM to have the response interceptor process streaming responses from HTTP and inference targets in batches of events.
* BedrockRuntime (4.1.1.0)
	* Amazon Bedrock Runtime adds an optional projectIdentifier parameter to InvokeModel, InvokeModelWithResponseStream, Converse, and ConverseStream, allowing requests to specify a project by ID or ARN.
	* The NuGet package README now includes an example of the bidirectional streaming operation and a pointer to the AWS.Bedrock.MEAI package.
* CloudFront (4.1.2.0)
	* Amazon CloudFront now supports HTTP2 connections to custom and VPC origins, so you can multiplex many requests over fewer origin connections, including WebSocket connections to HTTP2 origins that support extended CONNECT.
* ComputeOptimizerAutomation (4.1.1.0)
	* Adds organization enrollment configurations, which enable Automation and set the organization rule mode for the organization root, organizational units (OUs), and accounts. Organization rules can include and exclude OUs, and recommended actions and automation events can be filtered by OU.
* DataZone (4.1.1.0)
	* Amazon DataZone now supports detaching a project from its project profile via UpdateProject, specifying the environment blueprint ID in environment configuration user parameters, and transferring asset ownership from a source project to a target project via UpdateAssetOwner.
* DeviceFarm (4.1.1.0)
	* Add support for the use of virtual devices on Device Farm.
* DSQL (4.1.1.2)
	* The NuGet package README now includes an example of generating an authentication token.
* EC2 (4.1.5.0)
	* This release adds documentation for the T9g instance family to the EC2 ModifyDefaultCreditSpecification and GetDefaultCreditSpecification APIs, adds the disable-complete state for IPAM routing policy registrations, and adds Network Firewall automated Internet firewall API changes.
* ElementalInference (4.1.2.0)
	* Adds Arabic (ara) as a supported language for subtitling transcription and custom vocabulary dictionaries.
* FSx (4.1.1.0)
	* Adds support for FSx for NetApp ONTAP 3rd Generation file systems and API operations for new FSx for NetApp ONTAP resources
* Glue (4.1.2.0)
	* Minor updates to the Glue Business Context APIs
* Inspector2 (4.1.3.0)
	* This release adds runtimeReachability, runtimeReachabilityReason, and purl fields to vulnerable packages in the finding model. It also adds runtimeReachability, runtimeReachabilityReason and purlQualifier package filters for listing findings, suppression rules, and findings reports.
* LambdaMicrovms (4.1.1.0)
	* AWS Lambda MicroVMs now supports customer managed keys (CMK) in AWS Key Management Service (AWS KMS), enabling you to encrypt Lambda MicroVM data at rest using keys you control.
* MarketplaceDiscovery (4.1.1.0)
	* AWS Marketplace Discovery adds ListListingAttributes, an API for trust center, case study, and specialization details. SearchListings adds summaries, seller engagements and filters. GetListing and GetProduct return purchase indicators when products cannot be subscribed to or require no subscription.
* MediaConvert (4.1.1.0)
	* This release adds support for the DTS-X and DTS audio codecs, AV1 encoding improvements including Fast decode, GOP size in seconds, and temporal adaptive quantization, and Dynamic Multiview for H.264 and H.265 outputs.
* MediaLive (4.1.3.0)
	* AWS Elemental MediaLive now supports converting captions from non-embedded sources, such as Teletext and Smart Subtitles, into CEA-608 and CEA-708 embedded captions, and supports WebVTT subtitle renditions from HLS inputs as a caption source.
* NetworkFirewall (4.1.3.0)
	* Adds read-only support for internet gateway firewalls, which are created and managed by AWS Network Security Manager. Adds FirewallType to firewall operations and IgwFirewallConfiguration to Firewall.
* NetworkSecurityManager (4.1.1.0)
	* Adds support for Network Firewall automated internet firewall to Network Security Manager
* ObservabilityAdmin (4.1.2.0)
	* Enablement for Network Firewall and Omni Events via Observability Admin Telemetry Rule for account and organization level
* Odb (4.1.2.0)
	* Adds the ListAutonomousDatabaseRefreshableClones and StartAutonomousDatabaseRefresh APIs for listing and refreshing refreshable clones of Autonomous Database Serverless.
* Omics (4.1.1.0)
	* Adds the parametersUri field to StartRun, which lets you provide run parameters in a JSON file in Amazon S3 instead of inline. GetRun returns parametersUri for runs started this way.
* PartnerCentralChannel (4.1.1.0)
	* Adds MSP program relationships support in AWS Partner Central. Partners can now create, update, list, and delete MSP relationships using the new MSP program type on the CreateProgramManagementAccount, CreateRelationship, UpdateRelationship, and ListRelationships operations.
* Payments (4.1.0.0)
	* Initial release of AWS Payments API, which lets you view your account balance, invoices, credit memos, and payment instruments.
* PCS (4.1.2.0)
	* Added support for Instance Health Checks in AWS PCS.
* RDS (4.1.1.1)
	* The NuGet package README now includes an example of generating an IAM database authentication token.
* Route53 (4.1.3.0)
	* Amazon Route 53 support for advanced hosted zones. Including change guardrails, public dns fallback, change history. Also support for AZAffinityRouting.
* SageMaker (4.1.4.0)
	* Adds HyperPod Global Inference Gateway APIs to route inference across HyperPod clusters in multiple Regions. Adds the MoveClusterNodes API, which moves running nodes between instance groups, within a cluster or between clusters in the same region, account and subnet, without releasing the instances.
* SageMakerGatewayRuntime (4.1.0.0)
	* Adds the InvokeGlobalInferenceGateway and InvokeGlobalInferenceGatewayWithResponseStream APIs for sending inference requests to a SageMaker HyperPod Global Inference Gateway.
* SecurityToken (4.1.1.1)
	* The NuGet package README now shows how to use temporary credentials and lists the credential sources that need this package.
* SimpleSystemsManagement (4.1.2.0)
	* This release adds a CloudProviders field to SSM documents. Specify the cloud providers (AWS, Azure, GCP) a document can run on in CreateDocument and UpdateDocument, view it in DescribeDocument, ListDocuments and ListDocumentVersions, and filter ListDocuments by cloud provider.
* SSO (4.1.0.3)
	* The NuGet package README now explains when the SDK needs this package.
* SSOOIDC (4.1.0.3)
	* The NuGet package README now explains when the SDK needs this package.
* TaxSettings (4.1.1.0)
	* Adds support for Norway, New Zealand and United Arab Emirates additional tax information, and the Vietnam VAT credit method and 20-digit payment voucher number.
* Textract (4.1.1.0)
	* Amazon Textract Insights uses generative AI to split, classify, and extract data from documents with one asynchronous API. Get text, layout, and tables as Markdown, HTML, or CSV, plus summaries and figure captions, and extract the fields you define in a blueprint with confidence scores and locations
* TranscribeService (4.1.1.0)
	* This release adds the TranscribeAudio API for synchronous transcription. Send a media file inline or from Amazon S3 and receive the transcript in the same response, with support for speaker, channel identification, language identification, custom vocabularies, vocabulary filters, and PII redaction.
* WAFV2 (4.1.2.0)
	* This release adds AI Security AMR configuration and five read-only APIs for AWS WAF API Security events. Use ListEvents and ListEventsByWebACL to list events, GetEvent to get event details including the timeline, and ListEventActors and GetEventActor to view the clients attributed to events

### 4.1.6.0 (2026-11-19 19:26 UTC)
* AgentRegistry (4.1.1.0)
	* BatchGetDiscoverableRegistryRecord returns a short-lived download URL and SHA-256 checksum for approved skill packages. SearchDiscoverableRegistryRecords adds searchType (KEYWORD, SEMANTIC, HYBRID) and pagination. Adds bearer token authentication for registries that use JWT authorization.
* AgentRegistryControl (4.1.1.0)
	* Adds skill packages and skill source sync for agent skill records. Upload a skill package (ZIP) or sync SKILL.md or the full package from Amazon S3 or GitHub. GetRegistryRecord returns a short-lived download URL and SHA-256 checksum. GitHub sources use OAuth 2.0 user authorization.
* AppStream (4.1.3.0)
	* Enable stack-level WebAuthn redirection to relay passkey and security-key authentication from a WorkSpaces Applications streaming session to the user's local device.
* BCMPricingCalculator (4.1.1.0)
	* Adding new API, GetUsageLinesEstimatedCost which can be used to estimate the cost of usage lines.
* BedrockAgentCore (4.1.2.0)
	* Adds the AWS Billing x402 payment type to ProcessPayment. Agents can purchase x402-enabled AWS Marketplace products and have the charges billed to the AWS account, without a wallet. Requests use the service-managed payment instrument ID aws.agentcorepayments.awsbilling.v1.
* BedrockAgentCoreControl (4.1.3.0)
	* Adds AWS Billing payments to ProcessPayment. Agents can pay x402 sellers that accept AWS Marketplace billing, and the charge goes on the buyer's AWS bill. Adds support for nested virtualization in Runtime Instances. When you turn on nested virtualization, Runtime launches instances with KVM enabled.
* CertificateManager (4.1.1.0)
	* AWS Certificate Manager now supports the ability to issue certificates from the Amazon N2 certificate authorities (CAs), an Amazon-operated CA hierarchy.
* CloudFormation (4.1.3.0)
	* Adds parameters to support custom execution roles for service-managed stack sets to CreateStackSet, UpdateStackSet, and DescribeStackSet, enabling the use of Macros, Transforms, and Nested Stacks.
* CloudFront (4.1.1.0)
	* Amazon CloudFront adds configuration for SNI-less clients on Anycast static IPs, introduces Anycast IP based domain routing for Distribution Tenants, provides automatic domain ownership validation when creating or updating Distribution Tenants, and enables HTTP traffic via DNS validation.
* CodeConnections (4.1.1.0)
	* AWS CodeConnections now supports GitHub Enterprise Cloud with data residency (GHEC-DR) via the new GitHubEnterpriseCloudDataResidency provider type and ProviderEndpoint parameter in CreateConnection. This release also tightens connection ARN validation to enforce the expected ARN format.
* CognitoIdentityProvider (4.1.4.0)
	* Adds support for storing user pool app client secrets in AWS Secrets Manager and adds support OAuth Client ID Metadata Document (CIMD) which lets a client use an HTTPS URL as its client ID instead of registering in advance.
* Connect (4.1.4.0)
	* Amazon Connect adds voicemail support, with new reference types, file use case types, contact details, and a voicemail task contact subtype for managing voicemail recordings and transcripts.
* ConnectCases (4.1.2.0)
	* This release adds support for SLAs that track any single-select field, including custom fields, and for updating the target duration of an SLA with the UpdateRelatedItem API.
* CostExplorer (4.1.1.0)
	* This release adds five standardized cost metrics to the Cost Explorer API BilledCost, ListCost, ContractedCost, PublicEquivalentBilledCost and PublicOnDemandCost. Use these metrics with GetCostAndUsage and GetCostAndUsageWithResources. The metrics return values for usage from November 2026 onwards.
* DevOpsAgent (4.1.3.0)
	* AWS DevOps Agent adds AWS Organizations support so that agent spaces can monitor member accounts across an organizational unit.
* DynamoDBv2 (4.1.0.3)
	* The NuGet package README now includes an overview of the object persistence model and the document model.
* ElasticLoadBalancingV2 (4.1.1.0)
	* Network Load Balancer now supports mutual TLS (mTLS), letting you authenticate client certificates before granting access. You can configure a trust store of certificate authorities on your Network Load Balancer, which will then verify the client certificate on each inbound connection.
* EventBridgeV2 (4.1.1.0)
	* This release adds Webhook event sources, which receive events from third-party providers over HTTPS and authenticate them with a static token, HTTP Basic authentication, or an HMAC signature, and Amazon MSK subscribers, which deliver events to a topic in an Amazon MSK and MSK Serverless cluster.
* IAMRolesAnywhere (4.1.2.0)
	* Adds the tipConfiguration field to profiles to turn on trusted identity propagation, which adds the identity from an X.509 certificate to sessions as origin identity condition keys.
* IdentityManagement (4.1.3.0)
	* This release adds API support for configuring trusted identity propagation for IAM SAML and OpenIDConnect providers.
* Inspector2 (4.1.2.0)
	* Amazon Inspector Code Security now supports GitHub Enterprise Server integrations. For GitHub Enterprise Server and GitLab Self-Managed, you can connect over a private network by adding a VPC configuration when you create an integration.
* Kafka (4.1.1.0)
	* Amazon MSK now supports in-place migration of provisioned clusters from Standard to Express brokers. This release adds APIs to assess a cluster before migration and to reassign topics, and returns broker type upgrade details in cluster operations.
* LakeFormation (4.1.1.0)
	* Adds Status and StatusReason to RLSPolicy in GetRLSPolicy and ListRLSPolicies, indicating whether a row-level security policy is valid or references a deleted lookup table or user-defined function
* Lambda (4.1.4.0)
	* Increase function timeout limit to 30 minutes for Lambda Event Functions.
* MarketplaceCatalog (4.1.1.0)
	* AI Listing Experience that provides listing quality, content and feature recommendations through ListAssessments and DescribeAssessment APIs. Adds a new API StartAssessment to trigger Seller testing for Metering and Entitlement integration for products.
* MarketplaceDeployment (4.1.1.0)
	* Add support for deployment configurations for Data as a Service products in AWS Marketplace
* MediaLive (4.1.2.0)
	* This feature adds a new codec "JPEGXS" to the Input Specification Codec field. It adds a new "MAX 500 MBPS" maximum bitrate to the maximum bitrate Input Specification field. These input spec changes are used to enable TR-07 inputs and are also tied to metering of JPEGXS inputs.
* PartnerCentralMarketing (4.1.0.0)
	* Initial release of AWS Partner Central Marketing, which AWS Partners use to create co-branded marketing campaigns from AWS-authored templates, tailor and activate their emails, landing pages, documents and social posts, and export campaign assets.
* PartnerCentralRevenueMeasurement (4.1.1.0)
	* Marketplace revenue shares are now identified by a marketplace revenue share ID. Adds the UpdateMarketplaceRevenueShare API, optional grouping of AWS Marketplace products that run on the same backend AWS infrastructure, and context attributes for revenue attributions.
* PartnerCentralSelling (4.1.1.0)
	* Adds the Leads APIs (SearchEngagements, ListEngagementGroups), customer account APIs with statistics and bulk jobs, SearchOpportunities, opportunity bulk jobs, account planning invitations, co-sell motion reason on AWS opportunity summaries, and channel recommendations on lead insights.
* PCS (4.1.1.0)
	* Added support for Job Submit Plugins in AWS PCS.
* Polly (4.1.1.0)
	* Adds voice cloning to Amazon Polly. The new CreateVoice, GetVoice and DeleteVoice operations create and manage a custom voice from a speaker's recording, usable with the generative engine in all synthesis operations.
* RDS (4.1.1.0)
	* Adds the PrimaryEndpoint structure to DBInstance. It returns the connection endpoint for the current primary instance, so no need to reconnect to a different DNS name after the switchover. Create Aurora clusters with express configuration in a VPC, and move clusters into, out of, or between VPCs.
* Route53 (4.1.2.0)
	* Route 53 Private Endpoint Health Checks support
* Route53Resolver (4.1.1.0)
	* Route 53 Resolver DNS Firewall adds the AutoAllowlist firewall rule type, which observes the domains your VPCs resolve and allows the ones you approve, and the ListFirewallRuleDomains API.
* RTBFabric (4.1.1.0)
	* AWS RTB Fabric now lets you discover modules and attach them to your links. Find modules and their versions with ListAvailableModules, GetAvailableModule, ListAvailableModuleVersions and GetAvailableModuleVersion, attach them with PutLinkFlows and track each change with GetUpdate and ListUpdates.
* S3Tables (4.1.1.0)
	* Adds support for disassociating replica tables in S3 Tables replication with the new DisassociateTableReplication API, which promotes a read-only replica table to a standalone table.
* SecurityAgent (4.1.3.0)
	* This release exposes additional per-job metadata within code remediation tasks.
* SecurityToken (4.1.1.0)
	* AWS STS adds GetScopedCredentials and expands Trusted Identity Propagation (TIP) to IAM federation and IAM Roles Anywhere. GetScopedCredentials reduces an existing session's permissions and duration. TIP carries verified user or workload identity for authorization and CloudTrail auditing.
* Extensions.NETCore.Setup (4.1.0.3)
	* Added a README to the NuGet package.
* Core 4.1.1.2
	* Added a README to the NuGet package.

### 4.1.5.0 (2026-11-18 19:36 UTC)
* AbuseSignal (4.1.0.0)
	* This release introduces the AWS Abuse Signal API, enabling customers to programmatically submit and track AWS abuse reports.
* AWSHealth (4.1.2.0)
	* Adds resource tags functionality to the AWS Health service
* AWSSupport (4.1.1.0)
	* Updated endpoint resolution for AWS Support, including FIPS and dual-stack endpoints.
* BedrockAgentCoreControl (4.1.2.0)
	* Adds s3BucketMount to mount an Amazon S3 bucket as a file system in AgentCore Runtime, with an optional per-session key prefix and adds operatingSystemConfiguration with a Linux privilegeMode (STANDARD or PRIVILEGED) to the capacity provider configuration
* Braket (4.1.1.0)
	* Supporting a new PAUSED device status and a DeviceStatusReason.
* CleanRooms (4.1.2.0)
	* Adds support for populating intermediate tables with results from PySpark analysis templates.
* CloudFormation (4.1.2.0)
	* AWS CloudFormation StackSets now provides stage-by-stage progress for deployments that span thousands of accounts and AWS Regions, which enables you to see where each deployment stands while it runs
* CognitoIdentityProvider (4.1.3.0)
	* Add support for restoring user pool's user data to point in time.
* ElasticLoadBalancingV2 (4.1.0.3)
	* This release adds support for the keyExchange field in CloudTrail tlsDetails, enabling customers to distinguish classical from post-quantum hybrid key exchange for TLS connections on Application Load Balancers.
* IdentityManagement (4.1.2.0)
	* Adds MaxSignInSessionDuration to IAM Roles and Login Profiles, allowing customers to configure the maximum Console sign-in session duration per principal. Affects CreateRole, UpdateRole, GetRole and LoginProfile APIs.
* Neptune (4.1.1.0)
	* Neptune Database Serverless support for graviton3 based r8g instances.
* Resiliencehubv2 (4.1.1.0)
	* This release includes support for adding new field for the effective policy used in test runs and documentation updates.
* S3 (4.1.2.0)
	* Adds exclusions and Multi-Region key resolution to S3 Replication. Rule filters support a Not element to exclude prefixes and object tags. Destination EncryptionConfiguration supports UseSourceMultiRegionKey to encrypt replicas with the related replica KMS multi-Region key in the destination Region.
* SecurityAgent (4.1.2.0)
	* This release adds support for resuming a paused penetration test job from its last saved checkpoint.
* Signin (4.1.1.0)
	* These APIs enable customers and administrators to list, view, and revoke AWS Sign-In Sessions programmatically using the AWS CLI and SDKs, providing greater visibility and control over authenticated access.
* SimpleEmailV2 (4.1.1.0)
	* This release adds support for Spillover Routing in Amazon SES.
* WAFV2 (4.1.1.0)
	* Adds the AnalyticsConfig parameter to CreateWebACL and UpdateWebACL to enable or disable cross-Region security analytics for a WebACL. When you enable security analytics, you authorize AWS to transfer and store full request logs outside the AWS Region where the WebACL is hosted.

### 4.1.4.0 (2026-11-17 19:18 UTC)
* APIGateway (4.1.1.0)
	* API Gateway now adds support for JWT authorizers on REST APIs.
* AppStream (4.1.2.0)
	* Adds support for In-Session SmartCard Redirection for Windows Multi-Session fleets
* BedrockAgentCore (4.1.1.0)
	* Adds support for continuous insights and automatic dataset generation
* BedrockAgentCoreControl (4.1.1.0)
	* Adds support for agent insight stores that help frame insight evaluators, and dataset source support for batch evaluation
* Billing (4.1.1.0)
	* Adds the SplitCredit and TransferCredit APIs to split or transfer credits, and adds benefit level sharing for Reserved Instances and Savings Plans to GetBillingPreferences and UpdateBillingPreferences.
* CloudWatchRUM (4.1.1.0)
	* Add SessionMetadata to PutRumEvents for attributes that apply to every event in a batch, such as browser, device, and operating system.
* ConfigService (4.1.1.0)
	* Adds support for AWS Config managed conformance packs, with new Source and Scope parameters on PutConformancePack, a new Type field and type Filters on DescribeConformancePacks and DescribeConformancePackStatus, and an optional StackArn in DescribeConformancePackStatus.
* Connect (4.1.3.0)
	* Evaluation forms can now adapt to each contact. Questions and sections can be shown or hidden, and single-select answers can be set automatically, based on answers to other questions, contact data (Contact Lens categories, sentiment, agent, queue, contact attributes and more).
* ConnectCases (4.1.1.0)
	* PutCaseEventConfiguration now supports an optional autoIncludeFields attribute on case event included data. Set it to All, System, or Custom to automatically include a category of case fields in case event data, combined as a union with any fields you list explicitly.
* ConnectContactLens (4.1.1.0)
	* Amazon Connect Customer now allows conversational analytics for voice contacts to be analyzed in more than one language. The languages detected will be present in the output.
* ControlTower (4.1.1.0)
	* AWS Control Tower now reports source drift when an enabled baseline no longer matches the landing zone's configuration.
* DevOpsAgent (4.1.2.0)
	* AWS DevOps Agent adds Code Change Risk Analysis capability and task types, and GetChat and UpdateChat operations to rename, archive, and unarchive chats and filter ListChats by archive status.
* EC2 (4.1.4.0)
	* Adds multipath resilience for inter-Region VPC peering connections and Transit Gateway peering attachments. Adds support for quantum-resistant key exchanges to Site-to-Site VPN. Allows querying multiple instance types in a single DescribeCapacityBlockOfferings request.
* ECR (4.1.2.0)
	* Adds a new image scan status for images that exceed the maximum size supported by Amazon ECR enhanced scanning.
* ElastiCache (4.1.1.0)
	* Enables creation of a serverless Valkey cache that supports write-through caching for DynamoDB table data.
* ElementalInference (4.1.1.0)
	* AWS Elemental Inference now supports functions, for running your own analysis on feed media, and question sets, for custom decisions on contextual metadata shots and scenes.
* Inspector2 (4.1.1.0)
	* This release extends vulnerability management to Google Cloud Platform (GCP) Compute Engine virtual machine (VM) instances, container images in Google Artifact Registry (GAR), and Cloud Run functions.
* Kinesis (4.1.1.0)
	* Adds support for queues on on-demand streams with new CreateQueue, UpdateQueue, DeleteQueue, DescribeQueue, ListQueues, ReceiveQueueRecords, AcknowledgeQueueRecords, and UpdateQueueRecordsVisibility APIs, plus four dead-letter APIs, for Amazon Kinesis Data Streams.
* Lambda (4.1.3.0)
	* AWS Lambda durable functions now supports pausing, resuming, and deleting durable executions with the new PauseDurableExecution, ResumeDurableExecution, and DeleteDurableExecution APIs.
* MarketplaceAgreement (4.1.1.0)
	* Adds buyer agreement request and approval APIs. Buyers can get, list and cancel agreement requests and start approvals, which organization administrators approve or reject. Buyers can share a contact when they create an agreement request, and sellers can retrieve it with GetAgreementContacts.
* Mgn (4.1.1.0)
	* AWS Transform adds Express Migration for MAP, remote source actions, per-server default launch settings, F5 BIG-IP to Elastic Load Balancing migration, AWS Outposts support, greenfield network design, and replication of volumes up to 64 TB.
* NetworkManager (4.1.2.0)
	* Adds support for Multipath Resilience change values to be delivered when reviewing a core network change set.
* ObservabilityAdmin (4.1.1.0)
	* This release adds Microsoft Azure connectors, third-party telemetry enrichment and StartTelemetryPipelineRefresh, to discover Azure resources, enrich their telemetry and refresh external-cloud pipelines.
* Route53GlobalResolver (4.1.1.0)
	* Adds AWS Cloud WAN support to Route 53 Global Resolver via new core network endpoint APIs to connect a global resolver to a core network, segment-based access sources, and a publicIpStatus setting to disable public IPs so a resolver is reachable only over Cloud WAN.
* S3 (4.1.1.0)
	* For the S3 operations AbortMultipartUpload, CreateMultipartUpload, ListParts, UploadPart, UploadPartCopy, the Object Version ID is returned as a response header, if the bucket has versioning enabled. For ListMultipartUploads, it will be returned in the response body.
* S3Control (4.1.1.0)
	* Adds support for S3 Intelligent Tiering Access Tier and publishing to AWS Billing and Cost Management in S3 Storage Lens
* SecurityHub (4.1.2.0)
	* Security Hub now supports Google Cloud. Use connector APIs to connect GCP organizations or projects and monitor their security posture. It also infers resource criticality from tags, CloudWatch metrics, and SBOM data to help you prioritize findings
* WorkSpaces (4.1.2.0)
	* Added the NestedVirtualization and EnableEndUserAdvisor self-service permissions. Use them with ModifySelfservicePermissions to turn nested virtualization and End User Advisor on or off for a directory, and view the settings with DescribeWorkspaceDirectories. End User Advisor is on by default.
* Core 4.1.1.1
	* Back off on retries of the Kinesis `ReceiveQueueRecords` and `ReceiveDeadLetterQueueRecords` long polling operations even when the retry quota is depleted.
	* Pass the caller's cancellation token to the inner stream read of CompressionWrapperStream.ReadAsync.
	* All service and extension packages updated to require new Core

### 4.1.3.0 (2026-11-16 19:38 UTC)
* Athena (4.1.1.0)
	* Adds an optional AttributesToGet parameter to ListDatabases and ListTableMetadata to return only requested database or table names (and table types) from the AWS Glue Data Catalog, reducing response time for large catalogs.
* AWSHealth (4.1.1.0)
	* Adds resource tags functionality to the AWS Health service
* CognitoIdentityProvider (4.1.2.0)
	* Implement OAuth 2.0 Token Exchange (RFC 8693) for Cognito User Pools, enabling services to exchange a user's existing token for a new token that is appropriately scoped and audience-bound for a specific downstream service.
* Connect (4.1.2.0)
	* Adds the DeleteAllEntitySessions API, which signs a user out of all of their active sessions in an Amazon Connect instance.
* ConnectHealth (4.1.1.0)
	* Adds dataset APIs and async medical coding jobs that can use a customer dataset (preview). Ambient listening sessions add medical coding job details and real-time periodontal chart and checklist events (preview). SubmitFeedback compares human-approved and AI-generated artifacts (preview).
* ConnectScheduling (4.1.0.0)
	* This release adds APIs for Amazon Connect Scheduling. Use them to create, get, approve, reject, and cancel agent time off requests, and to set agent time off balances.
* DevOpsAgent (4.1.1.1)
	* A SendMessageHeartbeatEvent that arrives with an empty payload is now returned as an event instead of failing the event stream.
* DSQL (4.1.1.0)
	* Added support for Amazon Aurora DSQL advanced monitoring metric groups, which publish detailed database metrics and logs to Amazon CloudWatch Database Insights. Adds the metricGroups parameter to CreateCluster, UpdateCluster, and GetCluster.
* DynamoDBStreams (4.1.1.0)
	* Generate account-based endpoints for DynamoDB Streams requests when the account ID is available
* EC2 (4.1.3.0)
	* Adds a new Transit Gateway Attachment type called Network Function. Launches associated KMS Keys for EBS Snapshots - associated KMS keys enable customers to share and copy snapshots encrypted with AWS Managed Keys across AWS accounts.
* ECR (4.1.1.0)
	* ECR feature support for replicating image deletion and untagging.
* ECS (4.1.1.0)
	* Amazon ECS gateway connectors now support a configurable deregistration delay (0-3600 seconds, default 300 seconds).
* EMRServerless (4.1.1.0)
	* Amazon EMR Serverless now supports Flex, a new execution option for running data processing jobs on spare compute capacity at a discount.
* HealthLake (4.1.0.1)
	* A HeartbeatEvent that arrives with an empty payload is now returned as an event instead of failing the event stream.
* IAMToolbox (4.1.1.0)
	* AWS IAM adds the GetRequestAuthorizationPolicy operation, per-check authorization results (checks) and extra policy metadata for resource-based policies (policySource) in GetRequestAuthorizationDetails for Access Troubleshooter.
* IoTWireless (4.1.1.0)
	* Updated CreateDeviceProfile to accept MaxEirp values up to 36 dBm in LoRaWANDeviceProfile. Previously the maximum value was 15.
* KeyManagementService (4.1.1.0)
	* AWS KMS now supports sharing KMS keys across AWS accounts using AWS Resource Access Manager (AWS RAM). This release adds the optional ResourceOwners parameter to ListKeys, which lists keys owned by the caller's account (SELF), keys shared with the account through AWS RAM, or both.
* Lambda (4.1.2.0)
	* Adds support for GPU instances on Lambda Managed Instances in the CreateFunction and UpdateFunctionConfiguration APIs. Lambda Event Functions on Lambda Managed Instances can now set the accelerator memory using the new AcceleratorConfig parameter and run on capacity providers with GPU instances.
* LambdaCore (4.1.2.0)
	* Lambda network connectors now support service-managed Elastic IP addresses. This enables traffic routed through a connector to reach the public internet without a NAT gateway.
* NetworkFirewall (4.1.2.0)
	* Adds support for context-aware stateful rule groups, letting rules reference AWS resource IDs through ContextSets sourced from a Network Manager context store.
* NetworkFlowMonitor (4.1.1.0)
	* This release adds Performance Monitors to Amazon CloudWatch Network Monitoring. Without installing an agent, they track traffic in the VPCs you select and report an impact score (None, Low, Medium, or High) showing whether the AWS network is degrading your workloads.
* NetworkManager (4.1.1.0)
	* Context Sharing with Firewalls
* OpenSearchMemory (4.1.0.0)
	* Initial release of Amazon OpenSearch Memory, which gives AI agents persistent memory. Store conversation and document events in a Space, have memories extracted from them automatically, and retrieve them with semantic, lexical, or hybrid search.
* Polly (4.1.0.1)
	* The CloseStreamEvent sent on the StartSpeechSynthesisStream input stream now has an empty payload and no :content-type header instead of an empty JSON object, per the event stream specification for events with no members.
* QBusiness (4.1.0.1)
	* The EndOfInputEvent sent on the Chat input stream now has an empty payload and no :content-type header instead of an empty JSON object, per the event stream specification for events with no members.
* S3Vectors (4.1.1.0)
	* Amazon S3 Vectors now supports hybrid search, providing metadata text search along with vector search.
* SageMaker (4.1.3.0)
	* Amazon SageMaker adds Synthetic Data Generation, Auto-labeling, Data Quality Evaluation, and Data Transformation capabilities, Cross-Region Inference Routing, KV Aware routing for realtime inference endpoints.
* SageMakerInferenceRouterRuntime (4.1.0.0)
	* Amazon SageMaker adds cross-region inference routing with new runtime APIs that intelligently route inference requests across endpoints in multiple AWS regions.
* WellArchitected (4.1.1.0)
	* This release adds AWS Organizations integration, on-demand reports, recommendation and profile sharing, and automated basic profiles to the Well-Architected Agent.
* WorkSpaces (4.1.1.0)
	* Adds the WorkspaceOsUserMode parameter to RegisterWorkspaceDirectory and DescribeWorkspaceDirectories, so customers can register an IAM Identity Center directory whose WorkSpaces use local operating system users instead of joining a domain.
* Core 4.1.1.0
	* Added EventStreamUtils.ConvertMessageToResponseData so an event unmarshaller context built over a message payload can read the event's headers; used by rpcv2Cbor event streams whose events carry eventHeader members.
	* Added support for the AWS_CA_BUNDLE environment variable. When set to the path of a PEM file, HTTP clients created by the SDK, including container credentials and SSO start URL resolution, trust only the CA certificates in that file when validating server certificates. A custom HttpClientFactory is not affected.
	* Enumerating an event stream now returns the events that were decoded before a message that fails to convert, and then throws. Previously, events decoded in the same network read as the failing message were discarded.
	* Event stream events with no payload (every member is an event header, or the event has no members) no longer carry a :content-type header, per the event stream specification.
	* Reduce SigV4 signing allocations on .NET 8+ by hashing the canonical request and string to sign from pooled buffers, and read AWS_LAMBDA_MAX_CONCURRENCY once for recursion detection. Signatures and headers are unchanged.
	* Stopped adding a Content-Length: 0 entry to the internal request headers of event stream requests. The header was never sent on the wire (the streamed body has no length), so only code that inspects the request headers sees the difference.
	* All service and extension packages updated to require new Core

### 4.1.2.0 (2026-11-13 19:12 UTC)
* AppStream (4.1.1.0)
	* Amazon WorkSpaces Agent Access now supports image builders, so AI agents can install, configure, and test applications before you create an image. New Replay Session delivers a video of screenshots, a transcript, and a report for each agent session, optionally encrypted with your own KMS key.
* CloudFormation (4.1.1.0)
	* AWS CloudFormation introduces stack aliases, which let you refer to an existing stack by a new name without deleting and recreating it. Manage aliases with SetAlias and RemoveAlias, and use an alias in place of the stack name in operations such as UpdateStack.
* CognitoIdentityProvider (4.1.1.0)
	* Adding support for dynamic client registration.
* ConnectCampaignsV2 (4.1.1.0)
	* Adds LastModifiedTime to DescribeCampaign and ListCampaigns responses.
* Deadline (4.1.1.0)
	* AWS Deadline Cloud now supports the NVIDIA RTX PRO 4500 GPU accelerator (rtx-pro-4500) for service-managed fleets running Amazon EC2 G7 instances.
* DevOpsAgent (4.1.1.0)
	* AWS DevOps Agent adds bidirectional communication for Microsoft Teams associations. Set msteams.bidirectional with an IAM role so the agent answers mentions in your Teams channels.
* DocDB (4.1.0.1)
	* Update the documentation for the --engine-version flag for cluster creation
* EC2 (4.1.2.0)
	* Adds support for Networking Flexible Cost Allocation APIs, enabling Network Admin, Architect, and Engineers to break down shared networking costs by the resources that generated the traffic.
* Glue (4.1.1.0)
	* Field description update for auto upgrade summaries
* IAMRolesAnywhere (4.1.1.0)
	* This release adds resource aliases for IAM Roles Anywhere trust anchors, profiles, and certificate revocation lists (CRLs). Assign an optional, unique alias name to a resource and use its alias ARN wherever an identifier is accepted, including CreateSession.
* IdentityManagement (4.1.1.0)
	* Minor documentation updates only
* Imagebuilder (4.1.1.0)
	* Add documentation clarification around List API behavior, and add image available waiter
* Lambda (4.1.1.0)
	* Adds support for customer-managed runtimes in the CreateFunction and UpdateFunctionConfiguration APIs. Functions can now use a customer-managed runtime and receive its updates automatically, or pin to a specific runtime version using the existing runtime controls.
* LambdaCore (4.1.1.0)
	* Initial release of the customer-managed runtime APIs. Runtime publishers can now create, version, and manage custom runtimes, and use aliases to roll out new runtime versions to the functions that use them.
* NetworkFirewall (4.1.1.0)
	* Releasing Firewall Proxy API and deprecating Egress Proxy API.
* Organizations (4.1.1.0)
	* Add support for policy operations on the SECURITYHUB CSPM POLICY policy type.
* QConnect (4.1.1.0)
	* Amazon Q in Connect now supports additional message template attributes. You can personalize message templates using case fields, Amazon Connect Customer Profiles calculated attributes, and product recommendations.
* SageMaker (4.1.2.0)
	* New feature for Sagemaker Hyperpod Slurm clusters to install Extensions and view cluster operations.
* Scheduler (4.1.1.0)
	* Adds EventBridgePutEventsV2Parameters and EventBridgePutRawEventsParameters to Target so schedules can publish to Amazon EventBridge event bus v2 with PutEvents or PutRawEvents.
* SecurityHub (4.1.1.0)
	* New DISABLED status for Security Hub CSPM Central Configuration.
* SimpleSystemsManagement (4.1.1.0)
	* Adding Google Cloud Platform (GCP) support to SSM Cloud Connector to enable onboarding of GCP Compute Engine instances to AWS Systems Manager. Customers can now optionally create an SSM Cloud Connector without an AWS Config connector.
* VPCLattice (4.1.1.0)
	* Amazon VPC Lattice now supports modification of resource configuration DNS resolution on Resource Gateways
* Core 4.1.0.1
	* Reduce per-request overhead in the HttpClient adapter: cheaper response header copy, reuse of the generated User-Agent string, request Uri and standard HttpMethod instances, and skipped attribute building for no-op telemetry providers.
	* Reduce SigV4 signing CPU and allocations: reuse keyed HMAC instances on .NET 8, build the scope, string to sign and Authorization header with interpolated strings, and use the known hash for empty payloads. Signatures and headers are unchanged.

### 4.1.1.0 (2026-11-12 19:48 UTC)
* ACMPCA (4.1.0.1)
	* ACMPCA is now generated from its Smithy model. There are no changes to the public API.
* AutoScaling (4.1.1.0)
	* Amazon EC2 Auto Scaling now supports ASGAverageCPUUtilizationHighResolution as a predefined metric type for target tracking scaling policies.
* Backup (4.1.1.0)
	* Adding new notification types for SNS notifications
* CleanRooms (4.1.1.0)
	* Adds a retry signal to protected query and protected job errors that indicates whether running the same request again might succeed, and defines error codes that identify the category of the failure.
* CloudWatch (4.1.1.0)
	* Adds support for saving, retrieving, listing, and deleting CloudWatch metric data query definitions.
* CloudWatchOmni (4.1.1.0)
	* Add aggregationTemporality and monotonicity to GetContextGraph MetricMetadata
* Connect (4.1.1.0)
	* This release adds a LastModifiedTime and LastModifiedRegion field to ListIntegrationAssociations so customers can see at what time and in which Region an IntegrationAssociation was last modified in.
* EC2 (4.1.1.0)
	* This release adds support for multiple features, including EC2 Image Builder image recipes and container recipes in AMI usage reports, Amazon EC2 Detailed Monitoring adds opt-in metrics, and Global Accelerator and API Gateway V2 as resource exclusions for VPC Encryption Control.
* EMRContainers (4.1.1.0)
	* This release updates range of maxInQueueDepth and maxConcurrency limit from 10000 to 1000.
* GameLiftStreams (4.1.1.0)
	* Adds support for ApplicationStartedAt on stream sessions, a timestamp that indicates when the application launched for the stream session, returned by GetStreamSession and StartStreamSession. Also added streamingStartedAt and streamingEndedAt.
* GuardDuty (4.1.1.0)
	* Adds the ListInvestigationRecords API, which returns the step-by-step records of a completed investigation. Adds investigation scope details and an optional structured summary to GetInvestigation. Adds filter criteria and investigation type to ListInvestigations.
* ImportExport (Removed)
	* AWS Import/Export has been removed from the SDK because it has been discontinued.
* Lightsail (4.1.1.0)
	* Amazon Lightsail now offers web addresses, so you can quickly make a website or application reachable at a name like mysite.amazonlightsail.com. A web address is free while attached to a Lightsail CDN, with no domain to register and no SSL TLS certificate to create or renew.
* MediaConnect (4.1.1.0)
	* MediaConnect adds four features. (1) RTMP Push on Router Input and Flows (RTMP, RTMPS, eRTMP). (2) PID Remapping on Router rewrites PIDs inline without transcoding. (3) Key Frame Switching transitions router inputs on video boundaries. (4) SRT Merge Input bonds redundant SRT streams.
* MediaLive (4.1.1.0)
	* AWS Elemental MediaLive now adds a caption language setting for MediaPackage V2 output groups that signals a stream carries no closed captions.
* MediaTailor (4.1.1.0)
	* Add post origin manifest hook, add HLS tag processor
* MobileAnalytics (Removed)
	* Amazon Mobile Analytics has been removed from the SDK because it has been discontinued.
* MWAA (4.1.1.0)
	* Amazon MWAA now supports Airflow environments with IAM Identity Center (IDC) integration and exposes OSS Airflow Multi-Team feature. Users can configure individual IDC-backed identities and fine-grained authorization, and define Dags on per-team basis.
* MWAAServerless (4.1.1.0)
	* Adds support for Airflow UI in MWAA Serverless
* Odb (4.1.1.0)
	* ODB now supports scaling for Exadata Dedicated offerings. Customers can scale database and storage servers on Exadata infrastructure, resize VM clusters and Autonomous VM clusters, and add or remove virtual machines in a VM cluster.
* Route53 (4.1.1.0)
	* Amazon Route 53 now supports Record Set Protection, which blocks changes to protected records in a hosted zone.
* SageMaker (4.1.1.0)
	* Adds CreatedBy and LastModifiedBy to the DescribeHub and DescribeHubContent responses and to HubContent records returned by the Search API, identifying the IAM identity or SageMaker Studio user profile that created or last modified a hub or hub content.
* SecretsManager (4.1.1.0)
	* Adds support for cross-account replication with the new AssociateCrossAccountReplica, DisassociateCrossAccountReplica, and ListResourcePolicies APIs, CrossAccountPrimaryARN in CreateSecret, cross-account replication status in DescribeSecret, and PolicyName in the resource policy APIs.
* SecurityAgent (4.1.1.0)
	* Adds support for cleanup strategy in CreatePentestInput and UpdatePentestInput.
* SSOAdmin (4.1.1.0)
	* Adds support for Network Controls on IAM Identity Center instances. You can now require that access to your instance and AWS managed applications originate from VPC endpoints in your organization, and optionally narrow that perimeter to specific VPCs, IP ranges, or application exceptions.

### 4.1.0.0 (2026-11-11 23:14 UTC)
* S3 (4.1.0.0)
	* Fixed a bug where TransferUtility.Download/DownloadAsync (the non-multipart path) always waited 100ms after a successful download. The backoff delay now only applies before an actual retry, and the async path uses a non-blocking await instead of a blocking Thread.Sleep.
* Extensions.CborProtocol (4.1.0.0)
	* Added Smithy RPC v2 CBOR support for the byte, short, bigInteger and bigDecimal types (Full Numeric Type Support specification): byte and short as CBOR integers, bigInteger as a bignum (tags 2/3) and bigDecimal as a decimal fraction (tag 4) via the new CborWriterExtensions.WriteBigDecimal.
* Extensions.Numerics (4.1.0.0)
	* Breaking Change: The assembly now has AssemblyVersion 4.0.0.0 and AssemblyFileVersion 4.0.0.x. Version 4.0.0.2 shipped with 0.0.0.0 because the project was missing Properties/AssemblyInfo.cs, so the version from _sdk-versions.json was never applied.
* Core 4.1.0.0
	* Added AWS4aSigner class that implements SigV4a signing in managed code. AWS CRT is no longer used by the SDK for this purpose, and the related APIs were deprecated.
	* Added build targets for .NET 10 and .NET 11
	* Added support for the byte, short, bigInteger and bigDecimal model types (Full Numeric Type Support specification): byte maps to sbyte, short to short, bigInteger to System.Numerics.BigInteger and bigDecimal to Amazon.Extensions.Numerics.BigDecimal, serialized without losing digits or scale.
	* AWSSDK.Core now depends on AWSSDK.Extensions.Numerics, which provides BigDecimal.
	* Breaking Change: Removed support .NET Core 3.1
	* Fixed a buffer overflow in ChunkedUploadWrapperStream when an encrypting stream is uploaded with a buffer size that does not divide the chunk size, and reduced the per-chunk allocations of chunked uploads.
	* Reduce CPU and memory used by checksums and chunked uploads: stop allocating per 64-byte block in the managed MD5 used to validate GetObject responses, size aws-chunked upload buffers to small payloads, stop allocating a temporary buffer per read when sending trailing checksums, and compute CRC32 with a faster slicing-by-16 implementation on targets where System.IO.Hashing is not vectorized (.NET 8, .NET Standard and .NET Framework).
	* Replace checksum provider from the native Amazon Common Runtime to System.IO.Hashing
	* All service and extension packages updated to require new Core

### 4.0.368.0 (2026-11-11 19:09 UTC)
* ACMPCA (4.0.102.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* AWSMarketplaceMetering (4.0.102.0)
	* AWS Marketplace Metering Service adds decimal quantity support to the MeterUsage and BatchMeterUsage APIs. This includes new request fields UsageQuantityAsDecimal (MeterUsage), QuantityAsDecimal (BatchMeterUsage), and AllocatedUsageQuantityAsDecimal (UsageAllocation for both APIs).
* BedrockAgentCore (4.0.118.0)
	* Support SigV4 request signing (cryptographically signed) in the Bedrock AgentCore Harness MCP connector tool.
* BedrockAgentCoreControl (4.0.128.0)
	* Adds private certificate authority (CA) support for AgentCore Identity custom OAuth2.0 credential providers and custom JWT authorizers, enabling connections to IdPs with private CAs. Support SigV4 request signing (cryptographically signed) in the Bedrock AgentCore Harness MCP connector tool.
* CloudHSMV2 (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* CodeBuild (4.0.102.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* CodeDeploy (4.0.104.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* CodePipeline (4.0.102.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* CognitoIdentityProvider (4.0.107.0)
	* This release adds session management operations that let user pool administrators and users list and revoke active sessions, and configure session tracking, per-user session limits, and SSO session validity per app client.
* Comprehend (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* ConfigService (4.0.103.0)
	* AWS Config now supports connectors for Google Cloud. PutConnector accepts a Google Cloud connector configuration, and ListConnectors returns Google Cloud connector details.
* Connect (4.0.133.0)
	* Added support for 96 new languages for AI-powered automated evaluations. Chat interactions support all 96 languages. Voice interactions support 57 languages, those with transcription available through post-call conversational analytics.
* ConnectCases (4.0.102.0)
	* This release adds APIs that allow customers to merge cases to consolidate case history, and get the status of an ongoing case merge operation.
* DataSync (4.0.103.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* DirectConnect (4.0.104.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* DirectoryService (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* EC2 (4.0.133.0)
	* Adds support for AWS Cloud WAN Flow Logs. The CreateFlowLogs API now accepts CoreNetwork, CoreNetworkEdge, and CoreNetworkAttachment resource types, enabling customers to capture information about IP traffic traversing their Cloud WAN core networks.
* IdentityStore (4.0.102.0)
	* Updated ApiRestrictSourceVpcs in NetworkConfiguration to accept VPC ARNs in addition to VPC IDs.
* Imagebuilder (4.0.105.0)
	* Update list operations to support wildcard name filtering and page sizes up to 100 results via MaxResults
* KinesisAnalyticsV2 (4.0.102.0)
	* This release adds support for Enhanced Snapshots in Amazon Managed Service for Apache Flink, enabling application state to be managed as a standalone resource that customers can export, import, and reuse across applications.
* MediaPackageV2 (4.0.106.0)
	* This release adds the BandwidthReportingMode setting to DASH manifest configurations, which lets you choose whether the bandwidth attribute of video Representations in the DASH manifest reports the average (default) or peak bitrate of the video track.
* MemoryDB (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* NetworkFirewall (4.0.108.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.0. The SDK will prioritize its most performant protocol.
* ResourceGroupsTaggingAPI (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* Route53Domains (4.0.103.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* ServiceCatalog (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* ServiceDiscovery (4.0.102.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* Shield (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* Textract (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* TranscribeService (4.0.103.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* WorkSpaces (4.0.106.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.

### 4.0.367.0 (2026-11-10 19:10 UTC)
* ARCRegionswitch (4.0.106.0)
	* Adds RetryableConflictException to UpdatePlan so AWS SDKs automatically retry updates that conflict with a concurrent change.
* BedrockAgentCoreControl (4.0.127.0)
	* Amazon Bedrock AgentCore Gateway now supports domainOverride so JWT-authorized gateways can advertise your public domain in OAuth discovery behind a proxy or custom domain. AgentCore Runtime adds warmup lifecycle hooks and specifying runtime memory via hooksConfiguration and resourceConfigurations.
* CloudWatchOmni (4.0.103.0)
	* Release of GetSpaceDataAccess API - Used to get temporary credentials, limited to the requested actions, for working with data in a space.
* Connect (4.0.132.0)
	* Amazon Connect now returns Contact Lens conversational analytics configuration in the DescribeContact API. Customers can retrieve a contact's analytics, redaction, summarization, and sentiment settings, consistent with the configuration already available in contact trace records and contact events.
* DeviceFarm (4.0.103.0)
	* Adds the NONE insights type to disable insights generation for a run, a testPackageArn field in run details, and a new artifact type for device connect command logs.
* EC2 (4.0.132.3)
	* EC2 is now generated from its Smithy model. There are no changes to the public API.
* GameLift (4.0.105.0)
	* Amazon GameLift Servers adds game session placement insights. Logs show how the queue's priority configuration, along with player latency and cost data, are applied to each placement request. Use game session placement insights to diagnose why game session placements succeed, fail, or time out.
* LakeFormation (4.0.102.0)
	* Adds support for governing AWS Glue user-defined functions with Lake Formation permissions. This release adds the UserDefinedFunction and AnyResource resources, the EXECUTE permission, and the GetTemporaryGlueFunctionCredentials and GetGlueFunctionSessionContext APIs.
* MarketplaceAgreement (4.0.104.0)
	* This release adds the freeTrialSummary.trialEndTime field to DescribeAgreement and the freeTrialEndTime field to SearchAgreements results, so you can see when an agreement's free trial ends.
* NetworkFirewall (4.0.107.0)
	* Firewall Policy V2 for Network Firewall
* PCS (4.0.104.0)
	* Added support for configuring AMIs, Amazon EC2 security groups, SSH key pairs, and launch template modes when creating or updating AWS PCS compute node groups.
* Route53Profiles (4.0.101.0)
	* Adds support for having multiple profiles on one VPC. This is done using a priority system to handle conflicts on the dataplane.
* S3Tables (4.0.102.0)
	* Adds support for server access logging for Amazon S3 table buckets with the new PutTableBucketLogging and GetTableBucketLogging APIs.
* SimpleNotificationService (4.0.100.26)
	* Fixed `FindTopic` throwing `ArgumentNullException` when `ListTopics` returns no topics (https://github.com/aws/aws-sdk-net/issues/4586)
* VerifiedPermissions (4.0.101.0)
	* Inconsequential changes to model formatting
* Core 4.0.103.0
	* Fixed epoch-seconds timestamps in responses picking up sub-millisecond floating-point error (for example `1762594202.123` unmarshalled as `.1229999`). Epoch-seconds values are now truncated to millisecond precision, per the Smithy timestamp format.
	* Reduce per-request overhead of disabled request metrics and the no-op tracer provider by avoiding allocations and locks when they are not collected.
	* The updated Standard retry behavior is now the default: transient errors are retried with shorter backoff, and throttling errors consume less retry quota. HTTP 429 responses without a recognized error code are now retried as throttling errors. DynamoDB and DynamoDB Streams clients now default to 3 retries (previously 10) unless AWS_MAX_ATTEMPTS, max_attempts or MaxErrorRetry is set. The AWS_NEW_RETRIES_2026 environment variable is no longer used.
	* All service and extension packages updated to require new Core

### 4.0.366.0 (2026-11-09 19:43 UTC)
* Batch (4.0.105.0)
	* Adds support for additional Amazon EKS security context settings in AWS Batch. Pod-level settings include fsGroup, runAsUser, runAsGroup, runAsNonRoot, and seccompProfile. Container-level settings add Linux capabilities and seccompProfile to existing runAsUser, runAsGroup, and runAsNonRoot support.
* BedrockAgentCore (4.0.117.0)
	* Adds the InvokeWebSearch API, which searches the web using the AWS-managed web search and returns ranked results with a text extract from each page. Results can be filtered by domain and by publication time.
* DataZone (4.0.113.0)
	* Adds support for Workday Data Connect and Workday Live Data Query connection types in Amazon DataZone connection APIs.
* ECS (4.0.111.0)
	* Amazon ECS Managed Instances now supports isolated and confidential tasks, which run in AWS Nitro Sandboxes. Configure them with trustedExecutionConfiguration in task definitions and nitroEnclavesEnabled in capacity providers.
* Elasticsearch (4.0.102.0)
	* Adds cloned blue-green upgrades for Amazon OpenSearch Service domains. UpgradeElasticsearchDomain accepts DeploymentStrategyOptions to upgrade on a cloned cluster, the new UpdateClone API shifts search traffic, cuts over and sets retention, and DescribeDomainChangeProgress reports upgrade details.
* Evs (4.0.103.0)
	* Amazon EVS adds support for r7i.metal-24xl and r7i.metal-48xl EC2 bare metal instance types for self-deployed VMware Cloud Foundation environments. These diskless instance types use customer-connected external NFS storage, such as Amazon FSx for NetApp ONTAP, instead of local NVMe and vSAN.
* Glue (4.0.119.0)
	* We are releasing five new APIs to allow customers to enable Catalog-level data quality monitoring in AWS Glue Data Catalog, a new feature to perform data quality evaluation on collections of GDC tables selected by the customer, on a schedule or event-driven basis, using a custom or managed ruleset.
* OpenSearchService (4.0.107.0)
	* Adds cloned blue-green upgrades for Amazon OpenSearch Service domains. UpgradeDomain accepts DeploymentStrategyOptions to upgrade on a cloned cluster, the new UpdateClone API shifts search traffic, cuts over and sets retention, and DescribeDomainChangeProgress reports the upgrade details.
* S3Control (4.0.102.0)
	* Adds support for cross-account access grants with InstanceScope parameter for GetDataAccess and ListCallerAccessGrants operations in S3 Access Grants.
* SageMaker (4.0.126.0)
	* Adds support for pipelines that AWS manages, filter ListPipelines by ManagedBy and run them with your own role via RoleArn on StartPipelineExecution. Adds pipeline version aliases to reference versions by name. Adds HubContent step metadata to ListPipelineExecutionSteps.
* Signin (4.0.103.0)
	* Adds the CreateBearerToken API, which exchanges your IAM credentials for a bearer token that can be used to access supported AWS services.
* Core 4.0.102.20
	* Fixed a memory leak on .NET 11 where instance metadata and container credential requests created a new HttpClientHandler per request (https://github.com/dotnet/runtime/issues/136418)

### 4.0.365.0 (2026-11-06 19:40 UTC)
* Athena (4.0.101.0)
	* Added support for Athena System Tables which writes Athena usage data to AWS S3 managed tables in Apache Iceberg format. Adds CreateSystemTableConfiguration, UpdateSystemTableConfiguration, DeleteSystemTableConfiguration, GetSystemTableConfiguration, and ListSystemTableStatuses.
* AutoScaling (4.0.106.0)
	* Amazon EC2 Auto Scaling now lets you exclude managed resources from describe API responses using the new optional IncludeManagedResources parameter. Set this parameter to false to exclude managed resources from the response. By default, managed resources are included.
* BedrockAgent (4.0.106.0)
	* Add support for configuring searchability for metadata fields via UpdateKnowledgeBase request for Managed Knowledge Base. Once a field is marked as searchable it can be queried via query text and is factored into Managed Knowledge Base's ranking algorithm.
* CloudFront (4.0.103.6)
	* CloudFront is now generated from its Smithy model. There are no changes to the public API.
* CloudSearchDomain (4.0.100.24)
	* Replaced legacy BCL preprocessor guards in hand-written code with NETFRAMEWORK. There are no changes to the public API.
* Connect (4.0.131.0)
	* Rules in Amazon Connect now support ending email contacts associated to a case based on case events.
* ConnectCases (4.0.101.0)
	* Amazon Connect Cases adds two Bulk Case Actions operations. BatchCreateRelatedItem adds a Comment-type related item to up to 100 cases per request, BatchUpdateCase updates fields (title, status, customer ID, custom) on up to 100 cases. Same domain, per-case success and failure results returned.
* DataZone (4.0.112.0)
	* Adds support for updating OAuth 2.0 connection settings with UpdateConnection.
* EKSAuth (4.0.102.0)
	* Added workloadIdentityProviderArn to the AssumeRoleForPodIdentity API response.
* Glue (4.0.118.0)
	* Adds support for user-defined functions governed by AWS Lake Formation.
* Lightsail (4.0.107.0)
	* Marking fields as sensitive in GetInstanceAccessDetails, CreateKeyPair, DownloadDefaultKeyPair, CreateBucketAccessKey, CreateContainerServiceRegistryLogin, and GetRelationalDatabase responses.
* MediaConvert (4.0.107.0)
	* Smart subtitling uses AWS Elemental Inference to generate captions from your content's audio, in embedded, burn-in, DVB-Sub, IMSC, SMI, SRT, teletext, TTML, or WebVTT outputs. Also fixes HEVC passthrough writing an incomplete codecs string to DASH and HLS manifests.
* RAM (4.0.101.0)
	* Adds support for using managed permission template parameters, discovering shared customer-managed permissions, and managing customer-managed permission deprecation.
* Route53 (4.0.100.24)
	* Route53 is now generated from its Smithy model. There are no changes to the public API.
* S3Control (4.0.101.12)
	* S3Control is now generated from its Smithy model. There are no changes to the public API.
* SecurityToken (4.0.101.10)
	* Replaced legacy NETSTANDARD preprocessor guards in hand-written code with !NETFRAMEWORK. There are no changes to the public API.
* SimpleDB (4.0.100.24)
	* SimpleDB is now generated from its Smithy model.
	* Added paginators for the ListDomains and Select operations.
* SimpleNotificationService (4.0.100.25)
	* Flattened the hand-written platform-specific folders into the Custom folder. There are no changes to the public API.
* SimpleSystemsManagement (4.0.105.0)
	* AWS Systems Manager now provides two new APIs - RegisterDefaultHostManagementConfiguration and DeregisterDefaultHostManagementConfiguration - along with a new DefaultHostManagementConfiguration CloudFormation resource type.
* Core 4.0.102.19
	* Updating partitions.json file.
	* All service and extension packages updated to require new Core

### 4.0.364.0 (2026-11-05 19:17 UTC)
* AccountAccessRuntime (4.0.100.0)
	* Adds SDK support for Account Access user portal operations, enabling users to list out and get credentials for role assignments configured in AWS IAM Account Access Manager.
* AgentRegistryControl (4.0.104.0)
	* Adds support for OAuth2 Authorization Server Metadata (RFC 8414) discovery URLs in custom JWT authorizer.
* AppIntegrationsService (4.0.104.0)
	* This release adds a LastModifiedRegion field to GetApplication and ListApplications so customers can see which Region an application was last modified in.
* BedrockAgentCoreControl (4.0.126.0)
	* Adds support for OAuth2 Authorization Server Metadata (RFC 8414) discovery URLs in custom JWT authorizer and OAuth2 credential provider configurations.
* BedrockAgentRuntime (4.0.106.0)
	* Amazon Bedrock Managed Knowledge Base now supports an optional mediaId parameter in GetDocumentContent that you can use to retrieve images embedded in source documents.
* CloudWatchLogs (4.0.108.0)
	* Adds account-level retention policies with dry run preview and the Essentials log group class to Amazon CloudWatch Logs
* DataSync (4.0.102.0)
	* Adds support for federated identity on Azure Blob Storage and object storage locations, enabling DataSync to authenticate to Azure and Google Cloud Storage using Workload Identity Federation (WIF) over OpenID Connect (OIDC) instead of stored long-lived credentials.
* Glue (4.0.117.0)
	* AWS Glue Spark ETL jobs can now auto-upgrade to the latest version. Set GlueVersion to Auto, then track progress with the AutoVersionStatus field in GetJob. Use StartJobUpgradeAnalysis to approve or decline an upgrade, GetJobUpgradeAnalysis to view details, and StopJobUpgradeAnalysis to stop it.
* LambdaMicrovms (4.0.102.0)
	* AWS Lambda MicroVMs now support the x86-64 CPU architecture, which you can select in addition to ARM64 (Graviton) when launching a MicroVM.
* QConnect (4.0.103.0)
	* Adds support for real-time agent assistance and self-service with Amazon Connect Global Resiliency, including cross-Region replication of supported AI agent resources and configurations.
* QuickSight (4.0.113.0)
	* Amazon QuickSight adds APIs to view account service role settings and switch to or replace a customer-managed IAM role.
* Route53Domains (4.0.102.0)
	* Route 53 Domains now supports restoring domains. This release adds the RestoreDomain API to self-serve domain restoration.
* SageMaker (4.0.125.0)
	* Fixed the ImageDeleted and ImageVersionDeleted waiters to succeed on the ResourceNotFound error returned by DescribeImage and DescribeImageVersion
* SecurityAgent (4.0.115.0)
	* Adds support for IAM Identity Center groups as Agent Space members. CreateMembership, DeleteMembership, and ListMemberships now accept the GROUP member type. ListMemberships can filter by USER, GROUP, or ALL, and returns group display name and description.
* WAFV2 (4.0.103.0)
	* AWS WAF customers who monetize AI traffic on Web ACLs can now configure payments through connected accounts (Stripe).
* Core 4.0.102.18
	* Documented that LogMetrics output includes the signed request and LogResponses output includes the raw response body.
	* EC2InstanceMetadata returns null instead of sending a request when an absolute path is not on the configured metadata service endpoint.
	* On Linux and macOS, the shared credentials and config files and the SSO and login token cache files are created with owner-only permissions in the create call instead of being created and then restricted.
	* Writes to the shared credentials and config files are rejected when a section name, property name or value contains a line break, or when a property name would not read back as the same property.
	* All service and extension packages updated to require new Core

### 4.0.363.0 (2026-11-04 20:18 UTC)
* AutoScaling (4.0.105.2)
	* AutoScaling is now generated from its Smithy model. There are no changes to the public API.
* CloudFormation (4.0.103.6)
	* CloudFormation is now generated from its Smithy model. There are no changes to the public API.
* CloudSearch (4.0.100.22)
	* CloudSearch is now generated from its Smithy model.
	* Added the Code property to DisabledOperationException, InternalException, InvalidTypeException, LimitExceededException, ResourceAlreadyExistsException, ResourceNotFoundException and ValidationException. It is populated from the Code element of the error response.
* CloudWatch (4.0.107.3)
	* CloudWatch is now generated from its Smithy model. There are no changes to the public API.
* CognitoIdentity (4.0.100.22)
	* CognitoIdentity is now generated from its Smithy model. There are no changes to the public API.
* Connect (4.0.130.0)
	* Adds support for retrieving associated cases in contact responses. The Contact object now includes a Cases field containing case IDs and reference numbers linked to the contact.
* ConnectContactLens (4.0.102.0)
	* Rules TBAC GA (Contact Lens V1) - Adds an optional ListFilter (CategoriesAttributeFilter with OrConditions, AndCondition and TagCondition) to ListRealtimeContactAnalysisSegments. This filters matched categories by rule tags. It also adds an optional RuleId to CategoryDetails in the response.
* DocDB (4.0.102.1)
	* DocDB is now generated from its Smithy model. There are no changes to the public API.
* DynamoDBv2 (4.0.110.0)
	* Adds StartBulkPutItems, DescribeBulkOperation, ListBulkOperations, and CancelBulkOperation for asynchronously loading Amazon S3 datasets into existing DynamoDB tables.
* EC2 (4.0.132.0)
	* Add the Unsupported SupportabilityScore to GetCapacityManagerSupportabilityScores.
* ECS (4.0.110.0)
	* Amazon ECS Managed Instances now supports the json-file log driver in task definitions. Daemon task definition volumes also support logDriverVolumeConfiguration, letting managed daemons read those logs.
* ElastiCache (4.0.103.3)
	* ElastiCache is now generated from its Smithy model. There are no changes to the public API.
* ElasticBeanstalk (4.0.102.0)
	* Adds DefaultAmiList to DescribePlatformVersion to return the default AMI for each processor architecture that a platform version supports.
	* ElasticBeanstalk is now generated from its Smithy model. There are no changes to the public API.
* ElasticLoadBalancing (4.0.100.22)
	* ElasticLoadBalancing is now generated from its Smithy model. There are no changes to the public API.
* ElasticLoadBalancingV2 (4.0.101.19)
	* ElasticLoadBalancingV2 is now generated from its Smithy model. There are no changes to the public API.
* ElasticMapReduce (4.0.102.0)
	* Added StepAdditionalInfo on DescribeStep and ListSteps to surface YARN application IDs for steps.
* IAMRolesAnywhere (4.0.102.0)
	* Adds the crlDpRevocationEnabled field to enable automatic revocation checking using CRL distribution points in X.509 certificates.
* IdentityManagement (4.0.103.14)
	* IdentityManagement is now generated from its Smithy model. There are no changes to the public API.
* IoTSiteWise (4.0.103.0)
	* Adds support for an optional jobName on CreateDatasetExportJob. The jobName is returned by DescribeDatasetExportJob and ListDatasetExportJobs, making dataset export jobs easier to identify and track. If jobName is omitted, a default name is generated automatically.
* LexRuntimeV2 (4.0.100.22)
	* LexRuntimeV2 is now generated from its Smithy model.
	* Marked PutSessionRequest.SessionStateValue as required ([AWSProperty(Required = true)]), matching the service model. The previous generator omitted it because of a bug; the service already rejected requests without it.
* LookoutEquipment (4.0.101.0)
	* Amazon Lookout for Equipment reached end of support on October 7, 2026. All Lookout for Equipment APIs are now marked as deprecated.
* MarketplaceDiscovery (4.0.104.0)
	* GetListing and SearchListings APIs now return G2 and PeerSpot review sources in review summaries.
* Mgn (4.0.103.0)
	* This release adds Migration Planning artifacts as a source environment for network migration definitions, and an optional clientToken on CreateNetworkMigrationDefinition so that retried requests don't create duplicate definitions.
* MWAAServerless (4.0.102.0)
	* Adding support to Environment Variables in MWAA Serverless
* Neptune (4.0.100.22)
	* Neptune is now generated from its Smithy model. There are no changes to the public API.
* Polly (4.0.102.0)
	* Amazon Polly now supports tagging lexicons. Use the new TagResource, UntagResource and ListTagsForResource APIs, or add tags when creating a lexicon with PutLexicon, to organize lexicons and control access with tag-based (ABAC) IAM policies.
* RDS (4.0.108.0)
	* Adding support for copying and tagging option groups with cross-Region DB snapshot copies, in the same account or across accounts.
	* RDS is now generated from its Smithy model. There are no changes to the public API.
* Redshift (4.0.102.13)
	* Redshift is now generated from its Smithy model. There are no changes to the public API.
* S3Tables (4.0.101.0)
	* Amazon S3 Tables now supports migrating AWS Glue Data Catalog tables into S3 Table buckets. This release adds the StartTableMigration, SyncTableMigration, UpdateTableMigration, CompleteTableMigration, GetTableMigration, and ListTableMigrations APIs.
* SecurityHub (4.0.107.0)
	* Release Software APIs- GetSoftwareV2, GetSoftwareStatisticsV2 and GetSoftwareResourcesV2 to list software packages with aggregated resource count, get aggregated software statistics, and find the resources that contain a specific software package.
* SecurityToken (4.0.101.8)
	* SecurityToken is now generated from its Smithy model. There are no changes to the public API.
* SimpleEmail (4.0.100.22)
	* SimpleEmail is now generated from its Smithy model. There are no changes to the public API.
* SimpleNotificationService (4.0.100.23)
	* SimpleNotificationService is now generated from its Smithy model. There are no changes to the public API.
* SimpleWorkflow (4.0.100.22)
	* SimpleWorkflow is now generated from its Smithy model. There are no changes to the public API.
* TaxSettings (4.0.103.0)
	* Adds Colombia additional information (responsibility codes, taxpayer type code, and RUT issue date) and a rejection reason (statusReason) to tax registration responses, and adds Argentina and Uruguay tax registration types.
* WorkSpaces (4.0.105.0)
	* Add Ubuntu 24.04, Ubuntu 26.04, RHEL 9, RHEL10, Rocky 9 and Rocky 10 to OperatingSystemName and documentation update for WorkspaceProperties Protocols.
* Core 4.0.102.17
	* Fixed clock skew correction recording a false offset after long-running requests. The skew is now the response Date header minus the time the response headers were received, instead of being measured from the midpoint of the request round trip.
	* Generated doc comments, assembly descriptions and NuGet package descriptions now use the service name from the service model. No API changes.
	* Reuse the endpoint resolved during auth scheme resolution instead of evaluating the endpoint ruleset twice per request, and build partition property bags from a per-partition prototype.
	* Stop the streaming JSON reader from exposing its pooled buffer after it has been returned to the pool, and read the whole body of a JSON error response so the response body in the exception message is complete.
	* All service and extension packages updated to require new Core

### 4.0.362.0 (2026-10-30 18:10 UTC)
* BedrockAgentRuntime (4.0.105.0)
	* Adds the CodeExecution step and codeExecution action to AgenticRetrieveStream trace events, showing when the agent runs code and which documents it reads.
* CloudWatchLogs (4.0.107.0)
	* Adds support for account-level retention policies in Amazon CloudWatch Logs. Customers can now use PutAccountPolicy with the new RETENTION POLICY type to set default log retention across all log groups in an account. Includes dry-run mode to preview the impact of policy changes before applying them.
* Connect (4.0.129.0)
	* Amazon Connect adds tag-based access control for Contact Lens rules. ListRealtimeContactAnalysisSegmentsV2 adds a ListFilter to return only category segments whose rules match given tags. PreEvaluationFilter now supports contact evaluation resources for OnContactEvaluationSubmit rules.
* CustomerProfiles (4.0.104.0)
	* Adds support for template ingestion controls in the GetProfileObjectTypeTemplate API response.
* DocDB (4.0.102.0)
	* Amazon DocumentDB now returns ServerlessV2PlatformVersion in DBCluster API responses and adds the DescribeServerlessV2PlatformVersions API to discover available platform versions and their capabilities.
* Lambda (4.0.111.0)
	* Adds ConsumptionMode to SelfManagedKafkaEventSourceConfig, letting Lambda event source mappings consume self-managed Apache Kafka topics as a queue. Set ConsumptionMode to Queue when creating an event source mapping.
* Omics (4.0.105.0)
	* Adds the outputUriPrefixMode parameter to StartRun and GetRun. You can now write run outputs directly under outputUri, without the prefixes the service adds by default. When you opt in, outputs overwrite existing objects at the same keys.
* PrometheusService (4.0.103.0)
	* Managed Prometheus collectors now support Amazon MSK consumer-group metrics for Amazon Managed Service for Prometheus and CloudWatch.
* SageMaker (4.0.124.0)
	* Create endpoints with AcceleratorPartitionLayouts on ProductionVariant and deploy inference components with AcceleratorPartitionType in ComputeResourceRequirements to divide accelerators into hardware-isolated NVIDIA MIG partitions, running multiple models per GPU. P4d, P5, G7, G7e.
* TimestreamInfluxDB (4.0.105.0)
	* Add DeploymentConfiguration field to CreateDbCluster and UpdateDbCluster APIs to support creation of heterogenous InfluxDB v3 Enterprise clusters.
* Core 4.0.102.16
	* Return the streaming JSON reader's pooled buffer once the root value has been read, and dispose the unmarshaller context for non-streaming responses, so JSON responses no longer allocate a fresh buffer per request.

### 4.0.361.0 (2026-10-29 18:09 UTC)
* AppMesh (4.0.100.22)
	* AppMesh is now generated from its Smithy model. There are no changes to the public API.
* AWSSupport (4.0.101.11)
	* AWSSupport is now generated from its Smithy model. There are no changes to the public API.
* BedrockAgentCore (4.0.116.0)
	* Adds AgentCore Runtime session endpoint support, including sessionEndpointUrl on the InvokeAgentRuntime response
* BedrockAgentCoreControl (4.0.125.0)
	* Adds Session Endpoint Feature on AgentCore Runtime
* CleanRooms (4.0.106.0)
	* Adds support for the PySpark 2.0 analysis template format and for choosing the file format (CSV or Parquet) of protected job results written to Amazon S3, including in a membership's default job result configuration.
* CloudHSM (4.0.100.22)
	* CloudHSM is now generated from its Smithy model. CloudHsmInternalException and InvalidRequestException now expose the Retryable flag (bool?) that the service returns, hiding the base RetryableDetails property as CloudHsmServiceException already does.
* CloudTrail (4.0.101.10)
	* CloudTrail is now generated from its Smithy model. There are no changes to the public API.
	* The X-Amz-Target request header now uses the service shape name (CloudTrail_20131101.{Operation}) instead of the legacy namespaced prefix; the service accepts both and other AWS SDKs already send the new form.
* CloudWatchLogs (4.0.106.3)
	* CloudWatchLogs is now generated from its Smithy model. There are no changes to the public API.
* CodeDeploy (4.0.103.3)
	* CodeDeploy is now generated from its Smithy model. There are no changes to the public API.
* CodePipeline (4.0.101.3)
	* CodePipeline is now generated from its Smithy model. There are no changes to the public API.
* CognitoSync (4.0.100.22)
	* CognitoSync is now generated from its Smithy model. There are no changes to the public API.
* ConfigService (4.0.102.20)
	* ConfigService is now generated from its Smithy model. There are no changes to the public API.
* Connect (4.0.128.1)
	* Connect is now generated from its Smithy model. There are no changes to the public API.
* DataPipeline (4.0.100.22)
	* DataPipeline is now generated from its Smithy model. There are no changes to the public API.
	* The DescribeObjects, ListPipelines and QueryObjects paginators now stop when the response carries no marker instead of checking the HasMoreResults flag; the service omits the marker on the last page.
* DeviceFarm (4.0.102.12)
	* DeviceFarm is now generated from its Smithy model. There are no changes to the public API.
* DirectConnect (4.0.103.8)
	* DirectConnect is now generated from its Smithy model. There are no changes to the public API.
* DirectoryService (4.0.100.22)
	* DirectoryService is now generated from its Smithy model. There are no changes to the public API.
* DynamoDBStreams (4.0.101.4)
	* DynamoDBStreams is now generated from its Smithy model. There are no changes to the public API.
* ElasticFileSystem (4.0.100.22)
	* ElasticFileSystem is now generated from its Smithy model. There are no changes to the public API.
* ElasticMapReduce (4.0.101.18)
	* ElasticMapReduce is now generated from its Smithy model. BlockPublicAccessConfiguration now exposes the Classification, Configurations and Properties members that the service returns.
* GameLift (4.0.104.5)
	* GameLift is now generated from its Smithy model. There are no changes to the public API.
* Glacier (4.0.100.22)
	* Glacier is now generated from its Smithy model.
	* Added the ListMultipartUploads paginator (IGlacierPaginatorFactory.ListMultipartUploads). The operation was always declared as paginated, but the previous generator skipped it.
* Imagebuilder (4.0.104.0)
	* This release adds support for on-demand AMI scanning with Amazon Inspector.
* IoT (4.0.101.12)
	* IoT is now generated from its Smithy model.
	* Added the ListPrincipalThings, ListThings and ListTopicRules paginators (IIoTPaginatorFactory). The operations were always declared as paginated, but the previous generator skipped them.
* KeyManagementService (4.0.101.1)
	* KeyManagementService is now generated from its Smithy model. There are no changes to the public API.
	* The DescribeCustomKeyStores, ListAliases, ListGrants, ListKeyPolicies, ListKeyRotations, ListKeys, ListResourceTags and ListRetirableGrants paginators now stop when the response carries no NextMarker instead of checking the Truncated flag; the service omits NextMarker on the last page.
* Kinesis (4.0.104.8)
	* Kinesis is now generated from its Smithy model. There are no changes to the public API.
	* The ListStreams paginator now stops when the response carries no NextToken instead of checking the HasMoreStreams flag; the service omits NextToken on the last page, which is how the other Smithy-based SDKs already paginate it.
* KinesisFirehose (4.0.100.22)
	* KinesisFirehose is now generated from its Smithy model. There are no changes to the public API.
* Lightsail (4.0.106.0)
	* This release adds support for instance health status checks and system status checks.
* MachineLearning (4.0.100.22)
	* MachineLearning is now generated from its Smithy model. There are no changes to the public API.
* Route53Domains (4.0.101.5)
	* Route53Domains is now generated from its Smithy model. There are no changes to the public API.
* S3 (4.0.104.8)
	* Fix S3 Express sessions being shared between clients that use different credentials with the same AmazonS3Config. Each client now creates and caches its own sessions, keyed by bucket and credentials, and clients no longer dispose an S3ExpressCredentialProvider set on the config.
* SimpleSystemsManagement (4.0.104.8)
	* SimpleSystemsManagement is now generated from its Smithy model. There are no changes to the public API.
* SQS (4.0.100.22)
	* SQS is now generated from its Smithy model. There are no changes to the public API.
* StorageGateway (4.0.100.22)
	* StorageGateway is now generated from its Smithy model. There are no changes to the public API.
* TimestreamQuery (4.0.100.22)
	* TimestreamQuery is now generated from its Smithy model. There are no changes to the public API.
* TimestreamWrite (4.0.100.22)
	* TimestreamWrite is now generated from its Smithy model. There are no changes to the public API.
* WAF (4.0.100.22)
	* WAF is now generated from its Smithy model. There are no changes to the public API.
* WAFRegional (4.0.100.22)
	* WAFRegional is now generated from its Smithy model. There are no changes to the public API.
* WAFV2 (4.0.102.0)
	* AWS WAF customers using Targeted Bot Control, ATP, or ACFP managed rule groups can now enable automatic Challenge JavaScript SDK injection. When enabled, Amazon CloudFront injects the script tag into HTML responses on your behalf, removing the need for manual integration.
* WorkSpaces (4.0.104.3)
	* WorkSpaces is now generated from its Smithy model. There are no changes to the public API.
* Core 4.0.102.15
	* Read the AWS_LAMBDA_FUNCTION_NAME environment variable once per process instead of on every request when setting the recursion detection header.
	* Removed a lock from the cached logger lookup and avoided building debug log arguments during request path canonicalization unless a debug logger is attached.

### 4.0.360.0 (2026-10-28 18:11 UTC)
* Artifact (4.0.103.0)
	* Update support mode for Assurance Assistance
* CertificateManager (4.0.103.0)
	* AWS Certificate Manager now supports the Automatic Certificate Management Environment (ACME) protocol in the AWS GovCloud (US-East) and AWS GovCloud (US-West) Regions.
* Connect (4.0.128.0)
	* Amazon Connect APIs - CreateTaskTemplate and UpdateTaskTemplate accept a new ContactHooks parameter called WrapUpFlowId to identify the flow module that runs when an agent attempts to disconnect from a task created with the template. Use this to verify an agent's work or update external case repos.
* ConnectParticipant (4.0.101.0)
	* Amazon Connect Participant Service now supports the optional UrlContentDisposition parameter on GetAttachment, which returns a pre-signed URL that renders a chat attachment inline in the browser instead of forcing a download.
* EC2 (4.0.131.0)
	* Amazon EC2 Capacity Manager adds supportability checks and capacity fulfillment metrics. Use GetCapacityManagerSupportabilityScores to score how well instance types and Availability Zones can support a capacity request, and GetCapacityManagerMetricData to retrieve fulfillment metrics.
* IVS (4.0.103.0)
	* InsertAdBreak now allows setting a customized adBreakId on a request and also adds a new field targetStartAt for a delayed ad insertion
* KafkaConnect (4.0.103.0)
	* Amazon MSK Connect now supports updating a connector's custom plugin and worker configuration via the UpdateConnector API. MSK Connect checks connector and task health after the update and rolls back on failure. Each call returns an operation ARN to track with DescribeConnectorOperation.
* MediaLive (4.0.108.0)
	* AWS Elemental MediaLive now supports SMPTE 2022-7 seamless protection switching for multicast inputs on MediaLive Anywhere. Support for MulticastSettings sources to add a redundant copy of the stream received on a second network interface.
* Neptunedata (4.0.101.0)
	* Get Storage API analyzes storage usage to identify database bloat and your storage footprint. Index Rebuild API triggers on-demand index reconstruction to eliminate bloat and restore query performance.
* OpenSearchService (4.0.106.0)
	* This release adds APIs to simplify setting up a replication relationship between OpenSearch clusters. The APIs include new Switchover and Failover actions for planned switchovers and unplanned failovers to ensure high availability for OpenSearch in the event of disaster in a single region.
* SecurityAgent (4.0.114.0)
	* Adds support for attaching client certificates for mutual TLS (mTLS) authentication to penetration test target endpoints via the new ClientCertificates field on Assets, enabling pentesting of endpoints that require client certificate authentication.

### 4.0.359.0 (2026-10-27 18:12 UTC)
* BedrockAgentCoreControl (4.0.124.0)
	* Adds the ResetTokenVaultKeyMaterial API, which restores a token vault whose customer managed key was deleted by moving it to an AWS owned key. The reset permanently deletes the stored OAuth 2.0 tokens, users must consent again. Adds on-behalf-of token exchange client authentication override option.
* DynamoDBv2 (4.0.109.3)
	* DynamoDBv2 is now generated from its Smithy model. There are no changes to the public API.
	* Added the InvalidEndpointException type. Operations that return HTTP 421 now throw InvalidEndpointException, a subclass of AmazonDynamoDBException, instead of the base exception.
* EC2 (4.0.130.0)
	* EC2 AMIs can now show vulnerability data and be targeted directly for scanning.
* ECS (4.0.109.0)
	* ECS now supports GPU sharing via NVIDIA Multi-Process Service (MPS) on ECS Managed Instances and ECS EC2, allowing multiple ECS tasks to share a single Nvidia GPU for improved utilization.
* Inspector2 (4.0.107.0)
	* Adding support for Machine Image scan
* LicenseManager (4.0.102.0)
	* AWS License Manager now supports delegate grants for read-only visibility into license distributions. CreateGrant accepts a new GrantType (BuyerGrant or DelegateGrant) and a desired status at distribution time.
* Lightsail (4.0.105.0)
	* Added the attributeUpdates parameter to the Lightsail StartInstance API, which allows customers to update the attributes of a stopped instance when starting it.

### 4.0.358.0 (2026-10-26 18:11 UTC)
* APIGateway (4.0.101.7)
	* APIGateway is now generated from its Smithy model. The RetryAfterSeconds property on LimitExceededException, ServiceUnavailableException and TooManyRequestsException is now populated from the Retry-After response header.
* AppStream (4.0.104.0)
	* Add Windows 11 to PlatformType enum
* BedrockAgentCoreControl (4.0.123.1)
	* BedrockAgentCoreControl is now generated from its Smithy model. There are no changes to the public API.
* Billing (4.0.106.0)
	* Adds support for managing private pricing contracts and contractual investments including listing and associating contracts, retrieving contractual investments and their summaries, and creating, listing, and canceling contractual investment attestations
* CertificateManager (4.0.102.13)
	* CertificateManager is now generated from its Smithy model. There are no changes to the public API.
* CloudWatchEvents (4.0.100.21)
	* CloudWatchEvents is now generated from its Smithy model. There are no changes to the public API.
* Connect (4.0.127.0)
	* Amazon Connect now automatically saves agents' in-progress email drafts preserving the message, recipients, and subject during browser or network interruptions so agents can return to the mail and continue instead of starting over.
* Deadline (4.0.103.6)
	* fix the sdk documenation issue only
* ECR (4.0.102.0)
	* Add support for ECR replication backfill
* EKS (4.0.108.0)
	* This release adds support for EKS management of Gateway API CRDs (Custom Resource Definitions)
* IVS (4.0.102.0)
	* The release adds failover slate configurations, which show viewers a slate during temporary broadcaster network disruptions to reduce viewer drop-off and refresh storms.
* KeyManagementService (4.0.101.0)
	* This release adds support for ML-KEM (Module-Lattice-Based Key-Encapsulation Mechanism) keys in AWS KMS. ML-KEM, as specified in NIST FIPS 203, is a post-quantum key encapsulation mechanism that can be used to establish a shared secret between two parties.
* Lambda (4.0.110.4)
	* Lambda is now generated from its Smithy model. The RetryAfterSeconds property on TooManyRequestsException is now populated from the Retry-After response header.
* Lightsail (4.0.104.0)
	* This release adds Web Application Firewall (WAF) support for Lightsail distribution.
* MarketplaceCatalog (4.0.106.0)
	* This release adds support for the SubsidiaryAuthorization entity type in the ListEntities operation, including entity-type filters with partial name search, sort options, and a summary returned for each subsidiary authorization.
* MediaConnect (4.0.104.0)
	* This release adds support for managing and sharing endpoint across accounts in AWS Elemental MediaConnect. You can now register endpoints to represent external or service-managed sources and destinations, and share them across AWS accounts.
* MediaLive (4.0.107.0)
	* AWS Elemental MediaLive now lets you control whether explicit weighted prediction is applied to H.264 outputs. It also introduces Perceptual Filter, a new noise reduction filter designed to improve video quality by increasing VMAF scores, now with Auto, None, and strength options.
	* MediaLive is now generated from its Smithy model. There are no changes to the public API.
* Odb (4.0.104.0)
	* Adds support for Exascale storage with Oracle Exadata Database Service on Dedicated Infrastructure
* Pinpoint (4.0.100.21)
	* Pinpoint is now generated from its Smithy model. There are no changes to the public API.
* SageMaker (4.0.123.0)
	* Amazon SageMaker HyperPod adds the MultiNodeTrainingValidation deep health check for clusters orchestrated by Amazon EKS. It validates NVIDIA GPU instances by running a short multi-node training workload and flags instances that produce numerical errors or fall behind expected training time.
* Signin (4.0.102.0)
	* Adds support for the OAuth 2.0 Token Exchange grant (RFC 8693), enabling applications to exchange identity provider issued JSON Web Tokens (JWTs) for short-lived OAuth access tokens to access supported AWS services without managing separate AWS credentials.
	* Fixed the cached login token not recording the region the login was performed in. It is now saved as `signInRegion`, except when the Sign-In endpoint is overridden, and kept when the token is refreshed.
* SSOAdmin (4.0.104.0)
	* Added support for the RegionScope parameter on ListInstances, allowing you to list IAM Identity Center instances in the current Region or across all Regions.
* TaxSettings (4.0.102.0)
	* Add Mexico Additional Info changes
* Core 4.0.102.14
	* Aligned the layout of Core's generated `AssemblyInfo.cs` with the service assemblies. No functional changes.
	* Fixed login credentials refreshing in the profile or default region instead of the region the login was performed in. Refresh is now sent to the `signInRegion` recorded in the cached login token, and tokens without it keep using the existing region resolution.
	* All service and extension packages updated to require new Core

### 4.0.357.0 (2026-10-22 18:12 UTC)
* AccountAccess (4.0.101.12)
	* AccountAccess is now generated from its Smithy model. There are no changes to the public API.
* ApiGatewayV2 (4.0.100.21)
	* ApiGatewayV2 is now generated from its Smithy model. There are no changes to the public API.
* ApplicationDiscoveryService (4.0.100.21)
	* ApplicationDiscoveryService is now generated from its Smithy model. There are no changes to the public API.
* AppStream (4.0.103.4)
	* AppStream is now generated from its Smithy model. There are no changes to the public API.
* AWSHealth (4.0.102.5)
	* AWSHealth is now generated from its Smithy model. There are no changes to the public API.
* AWSMarketplaceCommerceAnalytics (4.0.100.21)
	* AWSMarketplaceCommerceAnalytics is now generated from its Smithy model. There are no changes to the public API.
* BedrockAgentCore (4.0.115.0)
	* Adds the dimension name to evaluation results and batch evaluation summaries. For multi-dimensional LLM-as-a-Judge evaluators, each result and summary now identifies which dimension it corresponds to.
* BedrockAgentCoreControl (4.0.123.0)
	* Adds model-based routing and fallback to AgentCore Gateway rules. Rules can match the requested model, route to a specific model, and fall back across inference targets with an optional circuit breaker. Adds multi-dimensional rating scales for AgentCore Evaluations LLM-as-a-Judge evaluators.
* Connect (4.0.126.0)
	* Adds support for customer queryable replication errors.
* Continuum (4.0.100.0)
	* Releasing Continuum for Code Vulnerabilities APIs for SDKs
* DatabaseMigrationService (4.0.100.22)
	* DatabaseMigrationService is now generated from its Smithy model. There are no changes to the public API.
* Deadline (4.0.103.5)
	* Deadline is now generated from its Smithy model. The RetryAfterSeconds property on InternalServerErrorException and ThrottlingException is now populated from the Retry-After response header.
* DevOpsGuru (4.0.100.21)
	* DevOpsGuru is now generated from its Smithy model. The RetryAfterSeconds property on InternalServerException and ThrottlingException is now populated from the Retry-After response header.
* Drs (4.0.104.2)
	* Drs is now generated from its Smithy model. The RetryAfterSeconds property on InternalServerException and ThrottlingException is now populated from the Retry-After response header.
* EC2 (4.0.129.0)
	* AWS Transit Gateway now provides managed one-to-one NAT directly on its attachments, through integration with Regional Private NAT Gateway. Use ModifyTransitGatewayAttachmentNatConfiguration to enable NAT and configure NAT rules, and GetTransitGatewayAttachmentNatConfiguration to view them.
* ElementalInference (4.0.107.0)
	* Elemental Inference now supports feed scheduling, letting you apply feed configuration changes at a time you choose instead of building your own automation.
* GlobalAccelerator (4.0.101.6)
	* GlobalAccelerator is now generated from its Smithy model. There are no changes to the public API.
* Glue (4.0.116.0)
	* Add support for large worker types in AWS Glue
* GuardDuty (4.0.111.2)
	* GuardDuty is now generated from its Smithy model. There are no changes to the public API.
* Inspector2 (4.0.106.7)
	* Inspector2 is now generated from its Smithy model. The RetryAfterSeconds property on InternalServerException and ThrottlingException is now populated from the Retry-After response header.
* IVSRealTime (4.0.102.0)
	* Adds RevokeConnectionToken operation for Amazon IVS Real-Time Streaming.
* KafkaConnect (4.0.102.0)
	* Amazon MSK Connect now supports pausing and resuming connectors via the asynchronous PauseConnector and ResumeConnector APIs. Paused connectors keep their configuration and committed offsets and resume where they left off. Each call returns an operation ARN to track with DescribeConnectorOperation.
* Lambda (4.0.110.3)
	* AWS Lambda durable functions now supports payloads up to 1 MB for checkpoints, callback completion, and error details.
* Lightsail (4.0.103.1)
	* Lightsail is now generated from its Smithy model. There are no changes to the public API.
* MTurk (4.0.100.21)
	* MTurk is now generated from its Smithy model. There are no changes to the public API.
* NetworkManager (4.0.101.0)
	* AWS Cloud WAN now provides managed one-to-one NAT directly on it's core network attachments, through integration with Regional Private NAT Gateway. Use UpdateAttachmentNatConfiguration to enable NAT and configure NAT rules, and ListAttachmentNatConfigurations to view them.
* OpenSearchServerless (4.0.101.0)
	* Adds APIs to create, get, list, and cancel ingestion jobs, and to create, get, list, and delete ingestion streams, for ingesting data from Amazon S3 into OpenSearch Serverless collections.
	* OpenSearchServerless is now generated from its Smithy model. There are no changes to the public API.
* Resiliencehubv2 (4.0.105.4)
	* Resiliencehubv2 is now generated from its Smithy model. There are no changes to the public API.
* ResourceGroups (4.0.100.21)
	* ResourceGroups is now generated from its Smithy model. There are no changes to the public API.
* SageMakerGeospatial (4.0.100.21)
	* SageMakerGeospatial is now generated from its Smithy model. There are no changes to the public API.
* Scheduler (4.0.100.21)
	* Scheduler is now generated from its Smithy model. There are no changes to the public API.
* Shield (4.0.100.21)
	* Shield is now generated from its Smithy model. There are no changes to the public API.

### 4.0.356.0 (2026-10-21 18:15 UTC)
* AmplifyBackend (4.0.100.20)
	* AmplifyBackend is now generated from its Smithy model. There are no changes to the public API.
* AutoScaling (4.0.105.0)
	* EC2 Auto Scaling now supports account settings, letting you manage account-level configuration for Auto Scaling.
* BedrockRuntime (4.0.101.13)
	* BedrockRuntime is now generated from its Smithy model. There are no changes to the public API.
* Budgets (4.0.101.4)
	* Budgets is now generated from its Smithy model. There are no changes to the public API.
* Cloud9 (4.0.100.20)
	* Cloud9 is now generated from its Smithy model. The exception classes now expose the ClassName and Code properties returned by the service.
* CloudSearchDomain (4.0.100.20)
	* CloudSearchDomain is now generated from its Smithy model. There are no changes to the public API.
* Connect (4.0.125.0)
	* Added support for AWS-managed security profiles.
* DataZone (4.0.111.0)
	* Added custom designations support with new CRUD APIs. The designation field in project membership and policy grant APIs supports a new enum for custom designations. These APIs also support a new field for custom designation id.
* DevOpsAgent (4.0.107.0)
	* Adds support for Microsoft Teams as a notification service. Associations can now be created and updated with a Microsoft Teams team and channel configuration using the DevOps Agent API and SDKs.
* EC2 (4.0.128.0)
	* Adds new response fields to DescribeInstanceStatus and Network Insights analysis results.
* HealthLake (4.0.104.0)
	* Update the UpdateProfileWithAgent API to return a streaming response to provide more frequent updates on what the agent is doing.
* Imagebuilder (4.0.103.2)
	* Imagebuilder is now generated from its Smithy model. There are no changes to the public API.
* LexModelsV2 (4.0.102.0)
	* Adds support for Assisted NLU - Dialog Manager mode allowing usage of LLMs as the default NLU system and dialog management
* Lightsail (4.0.103.0)
	* This release adds support for metrics related to system-disk performance.
* MarketplaceDiscovery (4.0.103.6)
	* MarketplaceDiscovery is now generated from its Smithy model. There are no changes to the public API.
* MediaConvert (4.0.106.0)
	* Adds AV1 CBR rate control and scene change detection. New sliding window peak bitrate setting for all codecs. DASH adaptation set grouping update. Option to disable the AV1 perceptual quality filter. Support for vertical (portrait) AV1 encoding.
* NetworkFirewall (4.0.106.0)
	* Adds support for Network Firewall Resolved IP validation.
* Notifications (4.0.101.6)
	* Notifications is now generated from its Smithy model. The RetryAfterSeconds property on ThrottlingException is now populated from the Retry-After response header.
* Polly (4.0.101.0)
	* Added support for the new voices - Kenneth (en-US), Nate (en-US), Tina (de-DE), Carlos (es-US), Carolina (pt-BR), Leo (pt-BR), Curtis (en-AU), Kiara (en-IN), Arjun (en-IN) and Hyunduk (ko-KR). They are available as a Generative voices only.
* QApps (4.0.100.20)
	* QApps is now generated from its Smithy model. The RetryAfterSeconds property on InternalServerException and ThrottlingException is now populated from the Retry-After response header.
* QuickSight (4.0.112.0)
	* Adds support for SharePoint and OneDrive two-legged OAuth certificate credentials and Google Workspace service account credentials when creating data sources
* RedshiftDataAPIService (4.0.104.0)
	* Add Redshift QueryUUID field to DescribeStatement response
* Signin (4.0.101.17)
	* Signin is now generated from its Smithy model. There are no changes to the public API.
* StepFunctions (4.0.101.0)
	* Release minor updates to API model
* Core 4.0.102.13
	* Added validation of event-stream header name and value byte lengths during encoding so that oversized values are rejected rather than having their length field truncated.
	* All service and extension packages updated to require new Core

### 4.0.355.0 (2026-10-20 18:20 UTC)
* Bedrock (4.0.104.0)
	* Amazon Bedrock Guardrails now supports a configurable tier for the contextual grounding policy via a new tier option. Select the Standard tier for grounding that better supports conversations and reasoning, with expanded language coverage.
* CleanRooms (4.0.105.0)
	* This release allows customers and their partners to easily collaborate with data stored in Databricks, without having to move or share their underlying data among collaborators.
* CloudWatch (4.0.107.0)
	* Amazon CloudWatch now supports two new anomaly detector settings. AdaptationSpeed (FAST, NORMAL, SLOW) controls how fast the model adapts to baseline changes, and OutlierFilteringStrength (MINIMAL, MODERATE, STRICT) controls how aggressively outliers are filtered.
* CloudWatchOmni (4.0.102.0)
	* Updating max value for maxResults in SearchPrincipals API
* DynamoDBv2 (4.0.109.0)
	* Adds support for disassociating a replica from an Amazon DynamoDB multi-Region eventual consistency global table, so you can keep it as a single-Region table with its existing data. Also adds disassociation protection, on by default, to help prevent accidental disassociation.
* ECS (4.0.108.0)
	* ECS Service Gateway makes it easier for developers to deploy ECS services without having to worry about complex ingress networking constructs.
	* ECS is now generated from its Smithy model. There are no changes to the public API.
* ElastiCache (4.0.103.0)
	* LiveMigration enables customers to migrate from self-hosted EC2 Redis and Valkey clusters to ElastiCache Serverless with near-zero downtime. Customers control the migration through three API-driven phases (prepare, start, complete) that handle traffic proxying, data replication, and cutover.
* LexModelsV2 (4.0.101.6)
	* LexModelsV2 is now generated from its Smithy model. The RetryAfterSeconds property on ThrottlingException is now populated from the Retry-After response header.
* MarketplaceCatalog (4.0.105.0)
	* Adds ListEntities filter, sort, and summary support for the ExpressPrivateOfferConfiguration entity type, including filtering by ProductId.
* MediaPackage (4.0.100.20)
	* MediaPackage is now generated from its Smithy model. There are no changes to the public API.
* RDS (4.0.107.0)
	* Amazon RDS now supports On-Demand Capacity Reservations for DB instances.
* RDSDataService (4.0.100.20)
	* RDSDataService is now generated from its Smithy model. There are no changes to the public API.
* S3Files (4.0.101.0)
	* S3 Files adds support for the "Misconfigured" file system status.
* WorkspacesInstances (4.0.104.0)
	* Documentation update release for AWS service

### 4.0.354.0 (2026-10-19 18:17 UTC)
* Amplify (4.0.103.0)
	* Documentation update release for AWS service
* BedrockAgent (4.0.105.0)
	* Adds Retrieval Instructions for Amazon Bedrock Knowledge Bases. Create, get, update, delete, list, and version customer-authored instructions that guide how a knowledge base retrieves and answers, with content review before use.
* BedrockAgentCore (4.0.114.0)
	* Adds the Builtin.FailureAnalysis evaluator for batch evaluations. GetBatchEvaluation now returns insightResults that group session failures into insights with root causes and suggested fixes.
* BedrockAgentRuntime (4.0.104.0)
	* Adds support for applying a Retrieval Instruction, optionally by version, to AgenticRetrieveStream requests for Amazon Bedrock Knowledge Bases, and reports the applied instruction and version on the trace.
* CloudWatch (4.0.106.0)
	* This release adds ActionConfiguration to PutMetricAlarm, PutCompositeAlarm and PutLogAlarm. It allows customers to include an alarm's tags in its notifications and alarm state change events
* CloudWatchLogs (4.0.106.0)
	* Amazon CloudWatch Logs now supports filtering DescribeDeliverySources by resourceArns, DescribeDeliveryDestinations by names, and DescribeDeliveries by deliverySourceNames.
* CodeCommit (4.0.102.0)
	* Documentation update release for AWS service
* CodeConnections (4.0.102.0)
	* Documentation update release for AWS service
* CodeDeploy (4.0.103.0)
	* Adds support for suspending Amazon EC2 Auto Scaling processes during CodeDeploy EC2 in-place deployments. Use ec2DeploymentOptions to choose which processes are suspended and resumed.
* CodePipeline (4.0.101.0)
	* Documentation update release for AWS service
* CodeStarNotifications (4.0.101.0)
	* Documentation update release for AWS service
* Connect (4.0.124.0)
	* Amazon Connect GetAttachedFile API now supports an optional UrlContentDisposition parameter. Set it to INLINE to get a pre-signed URL that displays the file in the browser, so agents can preview email attachments without downloading them. ATTACHMENT (download) remains the default.
* ControlTower (4.0.101.0)
	* Documentation update release for AWS service
* DataZone (4.0.110.0)
	* Adds SDK and CLI support for the Iceberg REST catalog connection types already available in Amazon SageMaker Unified Studio - ICEBERGRESTCATALOG, SNOWFLAKEICEBERGRESTCATALOG, and DATABRICKSICEBERGRESTCATALOG.
* DevOpsAgent (4.0.106.0)
	* Documentation update release for AWS service
* Drs (4.0.104.0)
	* Documentation update release for AWS service
* DynamoDBv2 (4.0.108.0)
	* Enable account endpoint generation for existing CN and GovCloud regions
* ECR (4.0.101.11)
	* ECR is now generated from its Smithy model. There are no changes to the public API.
* ECS (4.0.107.0)
	* Adds support for configurable envoy application log levels. Customers can now debug network connectivity issues with their task's sidecar envoys.
* EMRContainers (4.0.104.0)
	* Documentation update release for AWS service
* Finspace (Removed)
	* Amazon FinSpace has been removed from the SDK because it has been discontinued.
* FinSpaceData (Removed)
	* Amazon FinSpace Data has been removed from the SDK because it has been discontinued.
* GlueDataBrew (4.0.101.0)
	* Documentation update release for AWS service
* GuardDuty (4.0.111.0)
	* Adding a new Expected Bucket Owner optional field for GuardDuty publishing destination APIs
* IoTWireless (4.0.103.0)
	* Documentation update release for AWS service
* ManagedGrafana (4.0.101.0)
	* Documentation update release for AWS service
* ObservabilityAdmin (4.0.108.0)
	* Adding support for EKS Container Insights Telemetry Rules
* OpenSearchService (4.0.105.0)
	* Amazon OpenSearch Service adds a new TLS security policy to support FIPS policy and post-quantum cryptography
* S3 (4.0.104.5)
	* Fixed an issue where TransferUtility.DownloadDirectory could report fewer objects in ObjectsDownloaded than were actually downloaded, because the count was updated from a background progress callback.
	* Fixes an issue where empty requests were failing if the request had a string payload.
* SocialMessaging (4.0.104.0)
	* Adding support for WhatsApp Direct Send.
* TimestreamInfluxDB (4.0.104.0)
	* Adds four new parameters to the InfluxDBv3Enterprise parameter group for Amazon Timestream for InfluxDB. The new parameters are upgradePachaTree, walBufferSize, snapshotSize, and snapshotDuration.
* Tnb (Removed)
	* AWS Telco Network Builder has been removed from the SDK because it has been discontinued.
* WAFV2 (4.0.101.14)
	* WAFV2 is now generated from its Smithy model. There are no changes to the public API.
* WorkDocs (4.0.100.19)
	* WorkDocs is now generated from its Smithy model. `DeactivatingLastSystemUserException` and `UnauthorizedOperationException` now expose the `Code` property that the service returns in error responses.
* WorkSpaces (4.0.104.0)
	* Adds optional imageValidationMode enum to ImportCustomWorkspaceImageRequest. This allows customers to opt-in to having prevalidation run in the service account instead of customer account.
* WorkspacesInstances (4.0.103.0)
	* ModifyVolume is a new public API for WorkSpaces Core Managed Instances. Customers can change the size, type, IOPS, or throughput of an existing managed volume online, with no stop required. Customers track progress by calling EC2 DescribeVolumesModifications directly.
* XRay (4.0.101.0)
	* Adds support for encrypting the Transaction Search spans log group with a customer managed AWS KMS key. Pass the key ARN in the new CloudWatchLogsConfiguration.SpansLogGroupKmsKeyId field of UpdateTraceSegmentDestination. X-Ray applies the key when it creates the log group.
* Core 4.0.102.12
	* Fixed SSO token refresh after a failed attempt to retry at most once every 30 seconds, both before and after the token expires, as the SSO token provider specification requires.
	* All service and extension packages updated to require new Core

### 4.0.353.0 (2026-10-14 18:14 UTC)
* ApplicationAutoScaling (4.0.100.18)
	* ApplicationAutoScaling is now generated from its Smithy model. There are no changes to the public API.
* ApplicationInsights (4.0.101.12)
	* ApplicationInsights is now generated from its Smithy model. There are no changes to the public API.
* ARCRegionswitch (4.0.105.0)
	* Features - Adds support for an optional payload to invoke the Lambda function with as part of the Custom action Lambda execution block
* AutoScalingPlans (4.0.100.18)
	* AutoScalingPlans is now generated from its Smithy model. There are no changes to the public API.
* AWSMarketplaceMetering (4.0.101.2)
	* Documentation update - added a Get started pointer to the AWS Marketplace AI Metering Agent Skill in the BatchMeterUsage API reference. No API or behavior change.
* BedrockAgentCoreControl (4.0.122.0)
	* This release supports scoping Amazon Bedrock AgentCore Gateway rate limits by request header or request body field.
* CloudFront (4.0.103.0)
	* This release adds a new "IpAddressType" field to "VPCOriginEndpointConfig", allowing customers to specify whether their VPC origin accepts IPv4-only or dualstack connections.
* CloudHSMV2 (4.0.100.18)
	* CloudHSMV2 is now generated from its Smithy model. There are no changes to the public API.
* CodeBuild (4.0.101.18)
	* CodeBuild is now generated from its Smithy model. There are no changes to the public API.
* CodeConnections (4.0.101.2)
	* CodeConnections is now generated from its Smithy model. Requests now use the rpcv2Cbor operation path derived from the service shape name (service/CodeConnections_20231201/operation/{OperationName}); the service accepts both paths. There are no changes to the public API.
* Comprehend (4.0.100.18)
	* Comprehend is now generated from its Smithy model. There are no changes to the public API.
* ComprehendMedical (4.0.100.18)
	* ComprehendMedical is now generated from its Smithy model. There are no changes to the public API.
* ComputeOptimizerAutomation (4.0.100.18)
	* ComputeOptimizerAutomation is now generated from its Smithy model. There are no changes to the public API.
* DataSync (4.0.101.1)
	* DataSync is now generated from its Smithy model. There are no changes to the public API.
* DynamoDBStreams (4.0.101.0)
	* Add support for a new iterator type (AT TIMESTAMP) for DynamoDB Streams GetShardIterator API that allows reading from a specific point in time from the stream.
* EC2 (4.0.127.0)
	* Adds T8i instance sizes to the InstanceType enum. T8i instances are low-cost burstable instances powered by custom sixth generation Intel Xeon 6 processors, available exclusively on AWS, and built on the latest sixth generation AWS Nitro cards
* EndUserMessaging (4.0.100.3)
	* EndUserMessaging is now generated from its Smithy model. There are no changes to the public API.
* EventBridgeV2 (4.0.100.4)
	* EventBridgeV2 is now generated from its Smithy model. There are no changes to the public API.
* FMS (4.0.101.2)
	* FMS is now generated from its Smithy model. There are no changes to the public API.
* GuardDuty (4.0.110.0)
	* Releasing support for Custom Detection Rule Runtime Monitoring
* Imagebuilder (4.0.103.0)
	* This release adds parentInstance to infrastructure configurations, so builds can use an already-running instance from an Amazon EC2 Auto Scaling group. It also adds terminateInstanceOnCompletion, which keeps build and test instances running after image creation ends.
* Interconnect (4.0.100.18)
	* Interconnect is now generated from its Smithy model. There are no changes to the public API.
* KendraRanking (4.0.101.12)
	* KendraRanking is now generated from its Smithy model. There are no changes to the public API.
* Keyspaces (4.0.101.2)
	* Keyspaces is now generated from its Smithy model. There are no changes to the public API.
* KeyspacesStreams (4.0.100.18)
	* KeyspacesStreams is now generated from its Smithy model. There are no changes to the public API.
* KinesisAnalyticsV2 (4.0.101.13)
	* KinesisAnalyticsV2 is now generated from its Smithy model. There are no changes to the public API.
* Lambda (4.0.110.0)
	* AWS Lambda now supports an optional X-Ray trace header for chained invocations in durable executions, enabling child invocations to be linked to the initiating span.
* LambdaWeb (4.0.102.2)
	* LambdaWeb is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* MailManager (4.0.101.16)
	* MailManager is now generated from its Smithy model. There are no changes to the public API.
* MarketplaceAgreement (4.0.103.2)
	* MarketplaceAgreement is now generated from its Smithy model. There are no changes to the public API.
* MarketplaceEntitlementService (4.0.100.18)
	* MarketplaceEntitlementService is now generated from its Smithy model. There are no changes to the public API.
* MemoryDB (4.0.100.18)
	* MemoryDB is now generated from its Smithy model. There are no changes to the public API.
* NetworkFirewall (4.0.105.7)
	* NetworkFirewall is now generated from its Smithy model. There are no changes to the public API.
* Organizations (4.0.103.0)
	* With dual-stack enabled, all requests now resolve to the endpoint in the partition's primary Region (for example, organizations.us-east-1.api.aws) and are signed for that Region. Previously, requests from other Regions resolved to a nonexistent endpoint. No API changes.
* PI (4.0.101.2)
	* PI is now generated from its Smithy model. There are no changes to the public API.
* RedshiftDataAPIService (4.0.103.4)
	* RedshiftDataAPIService is now generated from its Smithy model. There are no changes to the public API.
* ResourceGroupsTaggingAPI (4.0.100.18)
	* ResourceGroupsTaggingAPI is now generated from its Smithy model. DescribeReportCreationResponse now exposes the StartDate property that the service returns.
* ServiceCatalog (4.0.100.18)
	* ServiceCatalog is now generated from its Smithy model. There are no changes to the public API.
* ServiceDiscovery (4.0.101.14)
	* ServiceDiscovery is now generated from its Smithy model. There are no changes to the public API.
* Textract (4.0.100.18)
	* Textract is now generated from its Smithy model. All exception classes now expose the Code property that the service returns in error responses.
* TranscribeService (4.0.102.4)
	* TranscribeService is now generated from its Smithy model. There are no changes to the public API.
* Transfer (4.0.105.0)
	* AWS Transfer Family now lets you store SFTP server host keys in AWS Secrets Manager in your own AWS account. This gives you greater control over your server identity and helps simplify server migrations and failover.
	* Transfer is now generated from its Smithy model. There are no changes to the public API.
* Translate (4.0.101.2)
	* Translate is now generated from its Smithy model. There are no changes to the public API.
* WorkspacesInstances (4.0.102.7)
	* WorkspacesInstances is now generated from its Smithy model. There are no changes to the public API.
* Core 4.0.102.11
	* Clarified in the `StreamingUtf8JsonReader.Reader` documentation that accessing it copies the underlying `Utf8JsonReader`; per-token reads should use the forwarding members.
	* Fixed a JSON response unmarshalling slowdown introduced in 4.0.102.10 by StreamingUtf8JsonReader deferring its first stream read.
	* All service and extension packages updated to require new Core

### 4.0.352.0 (2026-10-13 18:19 UTC)
* AgentRegistryControl (4.0.103.0)
	* AWS Agent Registry is improving recently launched custom metadata schema feature to make shared attributes easier to manage.
* AppIntegrationsService (4.0.103.0)
	* This release adds the Connect JWT authentication type and the AudienceOverride field to AuthConfig, letting A2A server applications authenticate with JWTs issued by Amazon Connect.
* AppStream (4.0.103.0)
	* Adds support for administrators to require users to re-authenticate OneDrive and Google Drive storage connectors when a streaming session is reused.
* ARCRegionswitch (4.0.104.0)
	* Adds support for SSM Execution Block in Region switch plans
* BackupGateway (4.0.101.12)
	* BackupGateway is now generated from its Smithy model. There are no changes to the public API.
* ComputeOptimizer (4.0.100.18)
	* ComputeOptimizer is now generated from its Smithy model. There are no changes to the public API.
* Connect (4.0.123.0)
	* New APIs to support aliases and versions for ContactFlow.
* CostExplorer (4.0.101.2)
	* CostExplorer is now generated from its Smithy model. There are no changes to the public API.
* DataSync (4.0.101.0)
	* AWS DataSync Enhanced mode now supports FSx for OpenZFS, NFS 4.2, and object metadata controls
* DAX (4.0.100.18)
	* DAX is now generated from its Smithy model. There are no changes to the public API.
* EC2InstanceConnect (4.0.100.18)
	* EC2InstanceConnect is now generated from its Smithy model. There are no changes to the public API.
* ECRPublic (4.0.100.18)
	* ECRPublic is now generated from its Smithy model. There are no changes to the public API.
* EventBridge (4.0.101.4)
	* EventBridge is now generated from its Smithy model. There are no changes to the public API.
* ForecastQueryService (4.0.100.18)
	* ForecastQueryService is now generated from its Smithy model. There are no changes to the public API.
* ForecastService (4.0.100.18)
	* ForecastService is now generated from its Smithy model. There are no changes to the public API.
* FraudDetector (4.0.100.18)
	* FraudDetector is now generated from its Smithy model. There are no changes to the public API.
* FSx (4.0.101.4)
	* FSx is now generated from its Smithy model. There are no changes to the public API.
* GameLift (4.0.104.0)
	* Adds support for new instance types in the C8a, C8i, C9g, M8a, M8i, and M9g families for managed EC2 and container fleets
* Glue (4.0.115.0)
	* Amazon Glue releasing support for adding custom namespace for S3 Tables in Glue zero-ETL integration
	* Glue is now generated from its Smithy model. There are no changes to the public API.
* IdentityStore (4.0.101.4)
	* IdentityStore is now generated from its Smithy model. There are no changes to the public API.
* Inspector (4.0.100.18)
	* Inspector is now generated from its Smithy model. There are no changes to the public API.
* IoTSecureTunneling (4.0.100.18)
	* IoTSecureTunneling is now generated from its Smithy model. There are no changes to the public API.
* IoTThingsGraph (4.0.100.18)
	* IoTThingsGraph is now generated from its Smithy model. There are no changes to the public API.
* Kendra (4.0.100.18)
	* Kendra is now generated from its Smithy model. There are no changes to the public API.
* KinesisAnalytics (4.0.100.18)
	* KinesisAnalytics is now generated from its Smithy model. There are no changes to the public API.
* LakeFormation (4.0.101.0)
	* Added new LakeFormation APIs and documentation updates for Simple Row-level Security (RLS).
* LambdaWeb (4.0.102.1)
	* Documentation update to include common use cases.
* LicenseManager (4.0.101.15)
	* LicenseManager is now generated from its Smithy model. There are no changes to the public API.
* MediaStore (4.0.100.18)
	* MediaStore is now generated from its Smithy model. There are no changes to the public API.
* MigrationHub (4.0.100.18)
	* MigrationHub is now generated from its Smithy model. There are no changes to the public API.
* MigrationHubConfig (4.0.100.18)
	* MigrationHubConfig is now generated from its Smithy model. There are no changes to the public API.
* Omics (4.0.104.0)
	* With Expanded container registry support, you can use container images from registries such as Seqera (Wave), NVIDIA NGC, and Google Artifact Registry with AWS HealthOmics private workflows, without manually migrating images into Amazon ECR or editing your workflow definitions.
* Organizations (4.0.102.3)
	* Organizations is now generated from its Smithy model. There are no changes to the public API.
* PartnerCentralRevenueMeasurement (4.0.100.16)
	* PartnerCentralRevenueMeasurement is now generated from its Smithy model. There are no changes to the public API.
* Personalize (4.0.100.18)
	* Personalize is now generated from its Smithy model. There are no changes to the public API.
* Pricing (4.0.100.18)
	* Pricing is now generated from its Smithy model. There are no changes to the public API.
* RedshiftServerless (4.0.102.9)
	* RedshiftServerless is now generated from its Smithy model. There are no changes to the public API.
* Rekognition (4.0.101.4)
	* Rekognition is now generated from its Smithy model. All exception classes now expose the Code and Logref properties that the service returns in error responses.
* Resiliencehubv2 (4.0.105.0)
	* Adds support for DevOpsAgent integration where users can specify the agent space ARN at service level and launch investigations directly from Resilience Hub v2.
* Route53Domains (4.0.101.0)
	* Route 53 Domains now supports premium domains. This release adds consent objects to operations on premium domains and a new GetDomainPrices API. Also, the Flags and PublicKey fields were deprecated from the DnssecKey response.
* Route53Resolver (4.0.100.19)
	* Route53Resolver is now generated from its Smithy model. There are no changes to the public API.
* SageMaker (4.0.122.0)
	* Adds Amazon Athena, Cleanup, ForEach, and Amazon EMR Serverless step metadata, ForEach iteration context, and the CompletedWithFailures execution status to SageMaker Pipelines.
	* SageMaker is now generated from its Smithy model. There are no changes to the public API.
* SecretsManager (4.0.100.18)
	* SecretsManager is now generated from its Smithy model. There are no changes to the public API.
* SecurityHub (4.0.106.0)
	* Adds and updates APIs to support criticality. This feature allows customers to create automation rules to assign criticality to resources matching a criteria. With this release, resources and exposure findings will include the criticality.
* ServiceQuotas (4.0.101.6)
	* ServiceQuotas is now generated from its Smithy model. There are no changes to the public API.
* SSMContacts (4.0.100.18)
	* SSMContacts is now generated from its Smithy model. There are no changes to the public API.
* SSOAdmin (4.0.103.4)
	* SSOAdmin is now generated from its Smithy model. There are no changes to the public API.
* WorkMail (4.0.100.18)
	* WorkMail is now generated from its Smithy model. There are no changes to the public API.
* Extensions.CborProtocol (4.0.100.18)
	* Reduce CPU and memory used to unmarshall CBOR responses: avoid per-read allocations in CborStreamReader, stop boxing numbers and booleans, and refill the read buffer ahead of values that cross a buffer boundary instead of catching an exception.
	* Avoid copying binary values when marshalling a MemoryStream whose buffer isn't publicly visible.

### 4.0.351.0 (2026-10-12 18:11 UTC)
* AppRunner (4.0.100.17)
	* AppRunner is now generated from its Smithy model. There are no changes to the public API.
* AWSMarketplaceMetering (4.0.101.1)
	* AWSMarketplaceMetering is now generated from its Smithy model. There are no changes to the public API.
* B2bi (4.0.100.17)
	* B2bi is now generated from its Smithy model. There are no changes to the public API.
* BCMDashboards (4.0.100.17)
	* BCMDashboards is now generated from its Smithy model. There are no changes to the public API.
* BCMDataExports (4.0.101.10)
	* BCMDataExports is now generated from its Smithy model. There are no changes to the public API.
* BCMPricingCalculator (4.0.102.10)
	* BCMPricingCalculator is now generated from its Smithy model. There are no changes to the public API.
* BCMRecommendedActions (4.0.102.10)
	* BCMRecommendedActions is now generated from its Smithy model. There are no changes to the public API.
* BedrockAgentCore (4.0.113.0)
	* AgentCore Memory now supports Long-Term Memory Time-to-Live on Batch APIs.
* BedrockAgentCoreControl (4.0.121.0)
	* AgentCore Memory now supports configuring Long-Term Memory Time-to-Live (TTL) on Memory Strategies.
* BedrockDataAutomationRuntime (4.0.100.17)
	* BedrockDataAutomationRuntime is now generated from its Smithy model. There are no changes to the public API.
* Billing (4.0.105.3)
	* Billing is now generated from its Smithy model. There are no changes to the public API.
* CloudControlApi (4.0.100.17)
	* CloudControlApi is now generated from its Smithy model. There are no changes to the public API.
* CloudWatchOmni (4.0.101.0)
	* Adds support for updating agentCoreEvaluationRoleArn in UpdateSpace API
* CodeCommit (4.0.101.9)
	* CodeCommit is now generated from its Smithy model. There are no changes to the public API.
* CodeStarconnections (4.0.100.17)
	* CodeStarconnections is now generated from its Smithy model. There are no changes to the public API.
	* The X-Amz-Target request header now uses the service shape name (CodeStar_connections_20191201.{Operation}) instead of the legacy namespaced prefix; the service accepts both and other AWS SDKs already send the new form.
* CognitoIdentityProvider (4.0.106.2)
	* CognitoIdentityProvider is now generated from its Smithy model. There are no changes to the public API.
* CostAndUsageReport (4.0.100.17)
	* CostAndUsageReport is now generated from its Smithy model. There are no changes to the public API.
* CostOptimizationHub (4.0.100.17)
	* CostOptimizationHub is now generated from its Smithy model. There are no changes to the public API.
* DevOpsAgent (4.0.105.0)
	* Adds support for the includedData field in GetAgentSpace and ListAgentSpaces APIs
* Evs (4.0.102.6)
	* Evs is now generated from its Smithy model. There are no changes to the public API.
* FreeTier (4.0.100.17)
	* FreeTier is now generated from its Smithy model. There are no changes to the public API.
* Glue (4.0.114.0)
	* Adds new AWS Glue Data Quality APIs to retrieve and list data quality evaluation results. The new GetDataQualityResultV2, BatchGetDataQualityResultV2, and ListDataQualityResultsV2 operations return data quality results published from any supported data processing engine.
* HealthLake (4.0.103.6)
	* HealthLake is now generated from its Smithy model. There are no changes to the public API.
* Invoicing (4.0.103.2)
	* Invoicing is now generated from its Smithy model. There are no changes to the public API.
* IoTFleetWise (4.0.100.17)
	* IoTFleetWise is now generated from its Smithy model. There are no changes to the public API.
* Lambda (4.0.109.1)
	* Doc updates to reposition Lambda Functions as Lambda Event Functions
* LambdaCore (4.0.101.0)
	* Lambda Network Connector now supports Lambda Web Functions, letting them reach private VPC resources, and adds versioning, each connector update creates an immutable version that revisions pin to, so customers can roll out and roll back networking changes without affecting running workloads
* LambdaWeb (4.0.102.0)
	* Lambda Web Functions GA launch. Lambda Web Functions enable customers to run web applications and API backends
* LookoutEquipment (4.0.100.17)
	* LookoutEquipment is now generated from its Smithy model. There are no changes to the public API.
* MediaConnect (4.0.103.0)
	* This release adds support for MediaConnect Router high-bitrate tiers. It also adds a configurable audio reference level for NDI flows, and enhanced source metadata that includes color information and transport stream ID.
* MWAAServerless (4.0.101.9)
	* MWAAServerless is now generated from its Smithy model. There are no changes to the public API.
* ObservabilityAdmin (4.0.107.0)
	* Adding support for TransactionSearch telemetry rules.
* Odb (4.0.103.6)
	* Odb is now generated from its Smithy model. There are no changes to the public API.
* Omics (4.0.103.0)
	* AWS HealthOmics now supports private workflow runs using VPC resources shared across accounts via AWS RAM. A new optional vpcOwnerAccountId field in CreateConfiguration's VpcConfig allows customers to specify the account that owns the shared subnets and security groups.
* PartnerCentralAccount (4.0.102.10)
	* PartnerCentralAccount is now generated from its Smithy model. There are no changes to the public API.
* PartnerCentralBenefits (4.0.100.17)
	* PartnerCentralBenefits is now generated from its Smithy model. There are no changes to the public API.
* PartnerCentralChannel (4.0.100.17)
	* PartnerCentralChannel is now generated from its Smithy model. There are no changes to the public API.
* PartnerCentralSelling (4.0.103.6)
	* PartnerCentralSelling is now generated from its Smithy model. There are no changes to the public API.
* PaymentCryptography (4.0.100.17)
	* PaymentCryptography is now generated from its Smithy model. There are no changes to the public API.
* PCS (4.0.103.0)
	* Adding scheduler version to RegisterComputeNodeGroup API. A compute node uses this value to run the matching scheduler version.
	* PCS is now generated from its Smithy model. There are no changes to the public API.
* PinpointSMSVoiceV2 (4.0.104.0)
	* DescribePhoneNumbers and DescribeSenderIds now return an optional PricingTier field that indicates whether a phone number, sender ID, short code, or long code is classified as Domestic or International, enabling customers to identify origination identities eligible for local pricing.
	* PinpointSMSVoiceV2 is now generated from its Smithy model. There are no changes to the public API.
* Proton (4.0.100.17)
	* Proton is now generated from its Smithy model. There are no changes to the public API.
* Route53RecoveryCluster (4.0.100.17)
	* Route53RecoveryCluster is now generated from its Smithy model. There are no changes to the public API.
* SageMaker (4.0.121.0)
	* Amazon SageMaker Training Session is a managed service for training on shared GPU infrastructure. It provides full lifecycle management of training sessions and exposes low-level primitive APIs for operations like forward-backward passes, optimizer steps, and state management.
* SageMakerTrainingSessionRuntime (4.0.100.0)
	* Amazon SageMaker Training Session Runtime provides APIs for executing operations within active training sessions, including asynchronous training operations, sampling and inference requests, and streaming real-time model responses, enabling programmatic control over the training loop.
* SecurityAgent (4.0.113.0)
	* Adds support for Jira integration provider in AWS Security Agent.
* StepFunctions (4.0.100.18)
	* StepFunctions is now generated from its Smithy model. There are no changes to the public API.
* TimestreamInfluxDB (4.0.103.6)
	* TimestreamInfluxDB is now generated from its Smithy model. There are no changes to the public API.
* VerifiedPermissions (4.0.100.17)
	* VerifiedPermissions is now generated from its Smithy model. There are no changes to the public API.
* VoiceID (4.0.100.17)
	* VoiceID is now generated from its Smithy model. There are no changes to the public API.
* Extensions.CborProtocol (4.0.100.17)
	* Fixed CborStreamReader reading from the response stream in its constructor, which consumed the first bytes of an event stream response before the generated event stream class could decode them.
* Core 4.0.102.10
	* Fixed `LoginAWSCredentials` failing at construction when no AWS region could be resolved. Valid cached login credentials are now returned without a region, and the region is resolved only when the credentials need to be refreshed. `LoginAWSCredentialsOptions.Region` is no longer filled from the default region chain at construction.
	* Fixed an issue where an event stream event whose payload is a raw blob or string (for example the `PayloadChunk` event of Lambda's `InvokeWithResponseStream`) was returned with its stream positioned past the first 4 KB. Reading the MemoryStream with Read, CopyTo or StreamReader returned nothing or only the tail; ToArray was unaffected. StreamingUtf8JsonReader no longer reads from the stream until its first Read call.
	* Fixed ChecksumValidationStatus not being set to SUCCESSFUL/INVALID after reading a streamed GetObject response.
	* Fixed login credentials not retrying a failed token refresh after the 30-second cooldown.
	* All service and extension packages updated to require new Core

### 4.0.350.0 (2026-10-09 18:13 UTC)
* ARCRegionswitch (4.0.103.3)
	* ARCRegionswitch is now generated from its Smithy model. There are no changes to the public API.
* Athena (4.0.100.17)
	* Athena is now generated from its Smithy model. There are no changes to the public API.
* AWSMarketplaceMetering (4.0.101.0)
	* AWS Marketplace Metering Service adds AgreementId to ResolveCustomer API response.
* CloudWatchOmni (4.0.100.3)
	* CloudWatchOmni is now generated from its Smithy model. There are no changes to the public API.
* Deadline (4.0.103.0)
	* The new ListMemberships API enables users to discover their memberships across Deadline Cloud resources, enabling scoped users of Deadline resources to discover and interact with the resources they have been provided scoped access to.
* MediaTailor (4.0.108.0)
	* Add caching settings to http functions
* QuickSight (4.0.111.0)
	* Adds granular custom permissions for the Gong action connector (GongAction, CreateAndUpdateGongAction, ShareGongAction, UseGongAction) and for create, update, and share operations on 45 data source connectors, such as Amazon S3 and Snowflake, through the Custom Permissions APIs.
* SecurityAgent (4.0.112.0)
	* Adds a test scope field to specify whether a pentest targets a web application or a generative AI application.
* Snowball (4.0.100.17)
	* Snowball is now generated from its Smithy model. There are no changes to the public API.

### 4.0.349.0 (2026-10-08 18:18 UTC)
* AWSHealth (4.0.102.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* Budgets (4.0.101.0)
	* Adds a product attribute dimension to CreateBudget and UpdateBudget, letting customers filter AWS Budgets costs by structured attributes such as Amazon Bedrock model, provider, inference type, and feature.
* CloudFormation (4.0.103.0)
	* CloudFormation introduces force rollback, a new opt-in capability that lets your stacks complete a rollback even when an individual resource cannot be reverted. Set ForceRollback on ContinueUpdateRollback and CloudFormation records each resource that fails as skipped, completing the rollback.
* CodeConnections (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.0. The SDK will prioritize its most performant protocol.
* CostExplorer (4.0.101.0)
	* Adds a product attribute dimension to GetCostAndUsage, GetCostAndUsageWithResources, and GetDimensionValues, letting customers group, filter, and discover Cost Explorer costs by structured attributes such as Amazon Bedrock model, provider, inference type, and feature.
* DataZone (4.0.109.0)
	* Adds support for multi-file notebook import. StartNotebookImport now accepts an s3Files source location with an ordered list of Amazon S3 objects, creating one notebook cell per file, plus a type field to create either a DATA or SQL notebook.
* DevOpsAgent (4.0.104.0)
	* Adds release management associations with private network access to AWS DevOps Agent, and a releaseManagementAssociationId field on GitHub and GitLab associations. This helps release management agents (Release-readiness review and Release Testing) access customer resources that are behind a VPC.
* EKS (4.0.107.0)
	* Configurations support for EKS ACK Capabilities, including EnableCrossNamespace and DisableServices configuration.
* EMRServerless (4.0.101.0)
	* This release adds support for system profile logs for lakeformation enabled Spark connect sessions .
* FMS (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* GameLift (4.0.103.0)
	* Amazon GameLift Servers container fleets now support CPU bursting for game server container groups. The TotalVcpuLimit property of a game server container group definition is now optional. When you omit it, the group has no CPU cap and its containers can burst into unused CPU on the instance.
* Glue (4.0.113.0)
	* Introduced GetSystemLogsForJobRun and GetSystemLogsForSession APIs, enabling account admins to retrieve system-space logs for FGAC-enabled Glue jobs and sessions.
* GuardDuty (4.0.109.0)
	* Added support for GuardDuty RDS Data Activity Monitoring
* Keyspaces (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.0. The SDK will prioritize its most performant protocol.
* Lambda (4.0.109.0)
	* AWS Lambda now supports OAuth 2.0 (OAUTHBEARER), IAM, and IAM with OAUTHBEARER authentication for self-managed Apache Kafka event source mappings, including optional OAuth scope, audience, logical cluster, and identity pool parameters. OAuth 2.0 is also available for Confluent Schema Registry.
* MarketplaceAgreement (4.0.103.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.0. The SDK will prioritize its most performant protocol.
* MediaLive (4.0.106.0)
	* AWS Elemental MediaLive Workflow Monitor now supports AWS Elemental Inference feeds as a target resource type for CloudWatch alarm templates.
* OpenSearchService (4.0.104.0)
	* This release adds a new EncryptionMode option (DISK or NATIVE) to EncryptionAtRestOptions for the CreateDomain and UpdateDomainConfig operations, enabling selection of engine-native index-level encryption on supported Amazon OpenSearch Service domains.
* PI (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* SecurityAgent (4.0.111.0)
	* Include model field for suggested remediation steps as part of findings
* SecurityHub (4.0.105.0)
	* Release findings export APIs - StartExportJobV2, GetExportJobV2, ListExportJobsV2, and CancelExportJobV2. This supports exporting findings from AWS Security Hub to Amazon S3 bucket.
* SecurityIR (4.0.101.0)
	* Adds support for retrieving finding-lifecycle metrics for an AWS Security Incident Response membership.
* SimpleEmailV2 (4.0.106.2)
	* SESV2 DEED - Documentation Update
* Translate (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* Core 4.0.102.9
	* Cache derived SigV4 signing keys per secret, region, service and UTC date instead of re-deriving them (4 HMAC-SHA256 operations) on every request.
	* Fixed an issue where a cancelled CancellationToken was ignored while reading the response body, causing async calls to hang indefinitely if the connection stalled after headers were received (https://github.com/aws/aws-sdk-net/issues/4534)
	* Skip telemetry metric bookkeeping (attribute and histogram allocations) when no MeterProvider is registered.
	* All service and extension packages updated to require new Core

### 4.0.348.0 (2026-10-06 22:23 UTC)
* LambdaWeb (4.0.101.0)
	* Removes operations that are not yet generally available from the Lambda Web.

### 4.0.347.0 (2026-10-02 18:22 UTC)
* CognitoIdentityProvider (4.0.106.0)
	* Amazon Cognito User Pools now supports the OIDC-standard authentication context class reference (ACR) and authentication methods reference (AMR) claims on issued access and Id tokens. Amazon Cognito User Pools also now supports step-up authentication via our existing authentication APIs.
* DataExchange (4.0.100.17)
	* Check if string / enum payload is set before calling GetBytes to avoid ArgumentNullException
* Glue (4.0.112.0)
	* Added refresh token grant type to Glue Connection supported OAuth 2.0 grant types
* Invoicing (4.0.103.0)
	* API and doc updates related to adding MarketplacePunchOutEnabled and MarketplacePunchOutPreference fields to ProcurementPortalPreferences related APIs
* LambdaWeb (4.0.100.1)
	* Documentation update for AWS Lambda Web Functions, clarifies that the LambdaWeb APIs are experimental and not yet available to external customers.
* MediaPackageV2 (4.0.105.0)
	* Dynamic Multiview enables viewers to watch multiple live video streams in a single combined output. Static filter configuration allows users to configure endpoints with layouts and sources without using query parameters. The number of sources per multiview channel has been increased to 50.
* PinpointSMSVoiceV2 (4.0.103.0)
	* AWS End User Messaging SMS CarrierLookup API now supports phone number cleansing on customer opt-in. when selected, the response includes the additional field "OriginalPhoneNumber". It can also return additional PhoneNumberType enums, VOIP and PREPAID.
* SecurityAgent (4.0.110.0)
	* Adds trigger filters that control which pull request events, target branches, and labels start an automatic code review.

### 4.0.346.0 (2026-10-01 18:20 UTC)
* AWSHealth (4.0.101.0)
	* Adds DescribeServiceLifecycle operation returning lifecycle information for AWS services, including end-of-support dates, version recommendations, and lifecycle events.
* BedrockAgent (4.0.104.0)
	* Adds an optional textReadyAt field to ListIngestionJobs and GetIngestionJob for Managed Knowledge Bases data source sync jobs. The field denotes the timestamp at which all the documents in the scope of a sync job had their text content indexed and are available for retrieval.
* CloudFront (4.0.102.0)
	* Added always-amz-auth as a supported signing behavior for Origin Access Control (OAC), enabling CloudFront to authenticate requests to Lambda-Web origins.
* EC2 (4.0.126.2)
	* This release launches the AMI tag sharing feature, which lets AMI owners share tags alongside their AMIs, eliminating the need to build and maintain custom tag replication workflows.
* EndUserMessaging (4.0.100.0)
	* AWS End User Messaging now supports Brand profiles and Notify code configurations. Brand profiles capture your sender details once to reuse across phone number registrations. Notify code configurations let you define your OTP policy and delivery settings to send passcodes in minutes.
* LambdaWeb (4.0.100.0)
	* Lambda Web Functions GA launch. Lambda Web Functions enable customers to run web applications and API backends
* QuickSight (4.0.110.0)
	* This release adds HierarchyFilter support for Amazon QuickSight analysis and dashboard and 2 legged OAuth for databricks datasources.
* S3 (4.0.104.1)
	* Fixed a bug where TransferUtility.Download/DownloadAsync (the non-multipart path) always waited 100ms after a successful download. The backoff delay now only applies before an actual retry, and the async path uses a non-blocking await instead of a blocking Thread.Sleep.
* SageMaker (4.0.120.0)
	* Release support for c8a.16xlarge and m8a.16xlarge instance types for SageMaker HyperPod
* SecurityHub (4.0.104.0)
	* Adds GetRemediationsV2 and ListExposuresByRemediationV2 APIs. This feature allows customers to see their highest priority remediations for their Exposure findings. Remediations target key changes customers can make to resources to drive finding resolution.
* Transfer (4.0.104.0)
	* AWS Transfer Family Workflows adds support for the structuredLogDestinations option, enabling customers to specify a custom Amazon CloudWatch Logs log group for managed workflow execution logs.

### 4.0.345.0 (2026-09-30 18:30 UTC)
* Account (4.0.102.0)
	* This release adds support for verifying an AWS account's primary contact phone number. SendPhoneNumberVerification sends a one-time code by SMS, VerifyPhoneNumber validates it, and GetContactInformation now returns the verification status.
* AgentRegistry (4.0.103.1)
	* Minor doc update for the AWS Agent Registry Custom metadata SearchDiscoverableRegistryRecords API
* ARCZonalShift (4.0.100.15)
	* ARCZonalShift is now generated from its Smithy model. There are no changes to the public API.
* Batch (4.0.104.0)
	* AWS Batch adds support for Amazon EKS access entries on EKS compute environments through the new accessEntry setting in CreateComputeEnvironment and UpdateComputeEnvironment.
* Bedrock (4.0.103.0)
	* Amazon Bedrock Automated Reasoning policies now accept Unicode letters in identifier names such as type names, type value names, and variable names. You can now author policies in non-English languages using accented or non-Latin characters.
* BedrockAgentCoreControl (4.0.120.0)
	* This release adds support for private certificate authorities on Amazon Bedrock AgentCore Gateway targets. The new certificateConfigurations parameter on CreateGatewayTarget and UpdateGatewayTarget references a PEM-encoded CA certificate in Amazon S3 or AWS Secrets Manager.
* CloudWatchLogs (4.0.105.0)
	* Amazon CloudWatch Logs now supports an optional roleArn parameter on PutDeliveryDestination for X-Ray trace delivery destinations, specifying the IAM role to assume when delivering traces.
* Connect (4.0.122.0)
	* Amazon Connect Rules can now trigger in-app notifications to users as a rule action. Notification character limit was increased to 500 visible characters.
* ConnectCampaignService (4.0.100.15)
	* ConnectCampaignService is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* ConnectCampaignsV2 (4.0.101.8)
	* ConnectCampaignsV2 is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* ConnectCases (4.0.100.15)
	* ConnectCases is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* ConnectParticipant (4.0.100.15)
	* ConnectParticipant is now generated from its Smithy model. There are no changes to the public API.
* ConnectWisdomService (4.0.100.15)
	* ConnectWisdomService is now generated from its Smithy model. There are no changes to the public API.
* CustomerProfiles (4.0.103.1)
	* CustomerProfiles is now generated from its Smithy model. There are no changes to the public API.
* DataZone (4.0.108.0)
	* Support for setting notebook run notification configurations
* DynamoDBv2 (4.0.107.0)
	* Adds support for filtering exported table data using FilterExpression, ProjectionExpression and KeyConditionExpression with ExportTableToPointInTime.
	* Added an opt-in MaxParallelBatches setting on DynamoDBContext BatchGet (and the document-model BatchGet) that allows the individual BatchGetItem service calls of a large request to be made concurrently. The default behavior is unchanged and remains sequential; this setting only applies to the asynchronous execution path.
* ECS (4.0.106.0)
	* Releasing VPCL for BlueGreen ecs deployments.
* Elasticsearch (4.0.101.12)
	* Elasticsearch is now generated from its Smithy model. There are no changes to the public API.
* FIS (4.0.100.15)
	* FIS is now generated from its Smithy model. There are no changes to the public API.
* GlobalAccelerator (4.0.101.0)
	* IpSets now include the Network Zone for each Static IP address.
* Glue (4.0.111.0)
	* Enable Catalog ID for crawler, column statistics and materialized views.
* Greengrass (4.0.100.15)
	* Greengrass is now generated from its Smithy model. There are no changes to the public API.
* GreengrassV2 (4.0.100.15)
	* GreengrassV2 is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* GuardDuty (4.0.108.0)
	* GuardDuty AWS Organizations policy integration. GetDetector and GetMemberDetectors now show whether a GuardDuty policy manages a feature.
* MPA (4.0.100.15)
	* MPA is now generated from its Smithy model. There are no changes to the public API.
* MQ (4.0.101.11)
	* MQ is now generated from its Smithy model. There are no changes to the public API.
* NetworkSecurityManager (4.0.100.1)
	* NetworkSecurityManager is now generated from its Smithy model. There are no changes to the public API.
* NovaAct (4.0.100.15)
	* NovaAct is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* ObservabilityAdmin (4.0.106.0)
	* Enablement for Bedrock PaymentManager logs via Observability Admin Telemetry Rule
* Organizations (4.0.102.0)
	* Add support for policy operations on the GUARDDUTY POLICY policy type.
* PcaConnectorAd (4.0.100.15)
	* PcaConnectorAd is now generated from its Smithy model. There are no changes to the public API.
* PcaConnectorScep (4.0.100.15)
	* PcaConnectorScep is now generated from its Smithy model. There are no changes to the public API.
* PrometheusService (4.0.102.8)
	* PrometheusService is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* RecycleBin (4.0.100.15)
	* RecycleBin is now generated from its Smithy model. There are no changes to the public API.
* S3 (4.0.104.0)
	* Amazon S3 adds a new optional S3 Inventory field, IntelligentTieringReferenceDate, reporting the reference date S3 Intelligent-Tiering uses to evaluate an object's tier-transition eligibility. The value is populated for objects in the Intelligent-Tiering storage class and left blank for others.
* S3Files (4.0.100.15)
	* S3Files is now generated from its Smithy model. There are no changes to the public API.
* S3Outposts (4.0.100.15)
	* S3Outposts is now generated from its Smithy model. There are no changes to the public API.
* S3Tables (4.0.100.15)
	* S3Tables is now generated from its Smithy model. There are no changes to the public API.
* S3Vectors (4.0.101.0)
	* Amazon S3 Vectors now supports metadata prefiltering, providing higher recall on filtered queries.
	* S3Vectors is now generated from its Smithy model. There are no changes to the public API.
* SageMaker (4.0.119.0)
	* This feature enables customers to modify their accounting database via API.
* SagemakerEdgeManager (4.0.100.15)
	* SagemakerEdgeManager is now generated from its Smithy model. There are no changes to the public API.
* Schemas (4.0.100.15)
	* Schemas is now generated from its Smithy model. There are no changes to the public API.
* SecurityIR (4.0.100.15)
	* SecurityIR is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* SecurityLake (4.0.100.15)
	* SecurityLake is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* SupportAuthZ (4.0.100.15)
	* SupportAuthZ is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* Synthetics (4.0.101.12)
	* Synthetics is now generated from its Smithy model. There are no changes to the public API.
* TaxSettings (4.0.101.4)
	* TaxSettings is now generated from its Smithy model. There are no changes to the public API.
* TrustedAdvisor (4.0.101.8)
	* TrustedAdvisor is now generated from its Smithy model. There are no changes to the public API.
* Wickr (4.0.100.15)
	* Wickr is now generated from its Smithy model. There are no changes to the public API.
* Core 4.0.102.8
	* Reduced allocations when unmarshalling numbers, timestamps, and blobs in JSON responses by reading values directly from the JSON reader instead of materializing intermediate strings. Decimal members now also accept JSON numbers in exponent notation (e.g. `1e5`).
	* All service and extension packages updated to require new Core

### 4.0.344.0 (2026-09-29 18:32 UTC)
* AppStream (4.0.102.0)
	* Add support for NVIDIA GRID driver version metadata in Workspace Applications image responses through the new ImageSoftwareMetadata field.
* BedrockAgentCore (4.0.112.1)
	* BedrockAgentCore is now generated from its Smithy model. There are no changes to the public API.
* BedrockAgentRuntime (4.0.103.0)
	* Amazon Bedrock Agentic Retrieve now supports the Bedrock Mantle (OpenAI Responses) endpoint via a new MantleFoundationModel configuration with an optional projectId.
	* BedrockAgentRuntime is now generated from its Smithy model. There are no changes to the public API.
* CodeArtifact (4.0.100.15)
	* CodeArtifact is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* ConnectHealth (4.0.101.1)
	* ConnectHealth is now generated from its Smithy model. There are no changes to the public API.
* Deadline (4.0.102.0)
	* AWS Deadline Cloud now supports Docker software add-ons on service-managed fleets. Adds support for Open Job Description EXPR and Feature Bundle 1 job templates with typed job parameters and job, step, and parameter names up to 512 characters.
* DevOpsAgent (4.0.103.4)
	* DevOpsAgent is now generated from its Smithy model. There are no changes to the public API.
* EBS (4.0.100.15)
	* EBS is now generated from its Smithy model. There are no changes to the public API.
* EC2 (4.0.126.0)
	* Adds the LaunchStatus field to CapacityReservation in the DescribeCapacityReservations response. This field indicates whether you can currently launch instances into an UltraServer.
* ElastiCache (4.0.102.0)
	* Amazon ElastiCache Serverless now supports public endpoints for Valkey caches. With the new Connection Type parameter, you can create a serverless cache accessible over the internet without any VPC configuration. Public endpoint caches require IAM authentication.
* ElementalInference (4.0.106.0)
	* Adds an extendedAnalysis setting to contextual metadata outputs to control detection of people, environments, brands, and on-screen text, and updates the summaryGeneration documentation.
* Glue (4.0.110.0)
	* Add support for Glue system-managed materialized views.
* GlueDataBrew (4.0.100.15)
	* GlueDataBrew is now generated from its Smithy model. There are no changes to the public API.
* IAMRolesAnywhere (4.0.101.8)
	* IAMRolesAnywhere is now generated from its Smithy model. There are no changes to the public API.
* IdentityStore (4.0.101.0)
	* Add support for network access controls to restrict Identity Store API and SCIM access to trusted networks, optimistic locking for users and groups via resource revisions, and resource ARNs as identifiers in requests.
* Inspector2 (4.0.106.0)
	* The ListFindingAggregations API now includes Low, Informational, and Untriaged counts alongside the existing severity counts in SeverityCounts.
* IoTSiteWise (4.0.102.4)
	* IoTSiteWise is now generated from its Smithy model. There are no changes to the public API.
* KinesisVideoArchivedMedia (4.0.100.15)
	* KinesisVideoArchivedMedia is now generated from its Smithy model. There are no changes to the public API.
* KinesisVideoMedia (4.0.100.15)
	* KinesisVideoMedia is now generated from its Smithy model. There are no changes to the public API.
* LakeFormation (4.0.100.15)
	* LakeFormation is now generated from its Smithy model. There are no changes to the public API.
* LambdaCore (4.0.100.15)
	* LambdaCore is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* Lex (4.0.100.15)
	* Lex is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* ManagedBlockchain (4.0.100.15)
	* ManagedBlockchain is now generated from its Smithy model. There are no changes to the public API.
* ManagedBlockchainQuery (4.0.100.15)
	* ManagedBlockchainQuery is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* MarketplaceCatalog (4.0.104.1)
	* MarketplaceCatalog is now generated from its Smithy model. There are no changes to the public API.
* MarketplaceDeployment (4.0.100.15)
	* MarketplaceDeployment is now generated from its Smithy model. There are no changes to the public API.
* MediaStoreData (4.0.100.15)
	* MediaStoreData is now generated from its Smithy model. There are no changes to the public API.
* MediaTailor (4.0.107.0)
	* AWS Elemental MediaTailor now supports beaconing configuration on playback configurations. In Insights reporting mode, MediaTailor will now gather client side beaconing metrics. Set the reporting mode to Disabled to turn this off.
* MedicalImaging (4.0.100.15)
	* MedicalImaging is now generated from its Smithy model. There are no changes to the public API.
* MigrationHubOrchestrator (4.0.100.15)
	* MigrationHubOrchestrator is now generated from its Smithy model. There are no changes to the public API.
* MigrationHubRefactorSpaces (4.0.100.15)
	* MigrationHubRefactorSpaces is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* MigrationHubStrategyRecommendations (4.0.100.15)
	* MigrationHubStrategyRecommendations is now generated from its Smithy model. There are no changes to the public API.
* NeptuneGraph (4.0.102.1)
	* NeptuneGraph is now generated from its Smithy model. There are no changes to the public API.
* Omics (4.0.102.3)
	* Omics is now generated from its Smithy model. There are no changes to the public API.
* OpenSearchService (4.0.103.0)
	* Amazon OpenSearch Service now supports advisory pre-validations for domain config changes. Non-critical checks now surface as warnings you can acknowledge (via the new AcceptedWarnings parameter) and proceed, instead of hard-blocking. Severity is reported in change-progress and dry-run results.
* Polly (4.0.100.15)
	* Polly is now generated from its Smithy model. There are no changes to the public API.
* QBusiness (4.0.100.15)
	* QBusiness is now generated from its Smithy model. There are no changes to the public API.
* QuickSight (4.0.109.1)
	* QuickSight is now generated from its Smithy model. There are no changes to the public API.
* RAM (4.0.100.15)
	* RAM is now generated from its Smithy model. There are no changes to the public API.
* RDS (4.0.106.0)
	* Adds the TargetResourceConfigurations parameter to CreateBlueGreenDeployment, letting you specify a target KMS key for each resource in the green environment.
* SageMaker (4.0.118.0)
	* Adds support for cpu flex type instances on SageMaker Training and Processing. Also contains minor updates to DescribeTrainingPlan to support ARN inputs.
* SagemakerJobRuntime (4.0.100.15)
	* SagemakerJobRuntime is now generated from its Smithy model. There are no changes to the public API.
* SageMakerRuntime (4.0.101.8)
	* SageMakerRuntime is now generated from its Smithy model. There are no changes to the public API.
* SageMakerRuntimeHTTP2 (4.0.100.15)
	* SageMakerRuntimeHTTP2 is now generated from its Smithy model. There are no changes to the public API.
* SecurityAgent (4.0.109.0)
	* Adds support for Azure DevOps and Bitbucket Data Center integration providers.
* SimpleEmailV2 (4.0.106.0)
	* Added Filter support for ListTenants, ListEmailIdentities, and ListConfigurationSets APIs.
* TranscribeStreaming (4.0.101.8)
	* TranscribeStreaming is now generated from its Smithy model. There are no changes to the public API.
* Transfer (4.0.103.0)
	* AWS Transfer Family now supports configuring up to three custom ports on public SFTP servers, instead of the single default port 22. You can also set each port's communication mode (server-talk-first or client-talk-first) so legacy and modern SFTP clients connect reliably.
* WorkMailMessageFlow (4.0.100.15)
	* WorkMailMessageFlow is now generated from its Smithy model. There are no changes to the public API.
* Extensions.NETCore.Setup (4.0.102.0)
	* Added AWSOptions.GetCredentials() to resolve the AWSCredentials described by an AWSOptions instance using the same logic used when creating a service client, so credential-only APIs such as RDSAuthTokenGenerator can share a single AWSOptions configuration source.

### 4.0.343.0 (2026-09-28 18:26 UTC)
* AgentRegistry (4.0.103.0)
	* AWS Agent Registry adds support for custom metadata. Discovery APIs now return custom metadata on registry records and support filtering by metadata fields. Semantic search includes custom metadata for improved relevance. Filter customMetadata fields using eq, ne, and in operators.
* AgentRegistryControl (4.0.102.0)
	* AWS Agent Registry adds support for custom metadata. Define a typed metadata schema on your registry and attach structured key-value metadata to registry records. Schemas are additive only. Enforcement is progressive. Records show a compliance status computed against the current schema.
* AppSync (4.0.100.15)
	* AppSync is now generated from its Smithy model. There are no changes to the public API.
* Backup (4.0.101.9)
	* Backup is now generated from its Smithy model. There are no changes to the public API.
* BackupSearch (4.0.100.15)
	* BackupSearch is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* BedrockAgentCoreControl (4.0.119.0)
	* Amazon Bedrock AgentCore Gateway now supports returning the complete MCP tools list in a single response by disabling pagination for the tools list operation. This feature is available in limited preview.
* BedrockDataAutomation (4.0.100.15)
	* BedrockDataAutomation is now generated from its Smithy model. There are no changes to the public API.
* Billing (4.0.105.0)
	* Adds support for (a) listing Business Support account charges via ListBusinessSupportAccountCharges and (b) subscription history via ListBusinessSupportSubscriptionHistory through the AWS Billing API.
* CleanRoomsML (4.0.101.8)
	* CleanRoomsML is now generated from its Smithy model. There are no changes to the public API.
* CloudDirectory (4.0.100.15)
	* CloudDirectory is now generated from its Smithy model. There are no changes to the public API.
* CloudWatchRUM (4.0.100.15)
	* CloudWatchRUM is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* Connect (4.0.121.0)
	* This release adds ConnectionTypes and ChatStreamingConfiguration to StartChatContact, and ConnectionCredentials, Websocket, and StreamingId to its response, so customers can request connection information and chat streaming in the same call that starts the chat.
* ControlCatalog (4.0.100.15)
	* ControlCatalog is now generated from its Smithy model. There are no changes to the public API.
* ControlTower (4.0.100.16)
	* ControlTower is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* Detective (4.0.100.15)
	* Detective is now generated from its Smithy model. There are no changes to the public API.
* DocDBElastic (4.0.100.15)
	* DocDBElastic is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* DynamoDBv2 (4.0.106.0)
	* Added AttributeCasing property and CaseMode enum (Unset, PascalCase, CamelCase, LegacyCamelCase) to DynamoDBTableAttribute for the object persistence model, plus DynamoDBTableAttribute constructors that take a CaseMode. CaseMode.CamelCase now camelCases nested objects (stored as DynamoDB Maps) that do not declare their own casing, addressing the long-standing gap where LowerCamelCaseProperties only affected root attribute names. AttributeCasing defaults to CaseMode.Unset, which lets an explicit CaseMode.PascalCase on a nested type opt out of inheriting an enclosing CamelCase. LowerCamelCaseProperties and the DynamoDBTableAttribute constructors that take a lowerCamelCaseProperties bool are now obsolete; use CaseMode instead (LowerCamelCaseProperties=true is equivalent to AttributeCasing=CaseMode.LegacyCamelCase, i.e. camelCase root, PascalCase nested).
* EC2 (4.0.125.0)
	* API changes to AWS Client VPN to support device posture assessment and Cedar authorization policies
* EKS (4.0.106.0)
	* An optional customer provided prefix used to construct the hostname of the Argo CD server endpoint for EKS Argo CD Capability.
	* EKS is now generated from its Smithy model. There are no changes to the public API.
* EMRContainers (4.0.103.8)
	* EMRContainers is now generated from its Smithy model. There are no changes to the public API.
* EMRServerless (4.0.100.15)
	* EMRServerless is now generated from its Smithy model. There are no changes to the public API.
* FSx (4.0.101.0)
	* Amazon FSx has expanded the model-level maximum on the ThroughputCapacity, ThroughputCapacityPerHAPair, and Iops API parameters. Actual supported values are unchanged and depend on file system type and configuration.
* GameLiftStreams (4.0.104.8)
	* GameLiftStreams is now generated from its Smithy model. There are no changes to the public API.
* Glue (4.0.109.0)
	* Added a new exception to several batch APIs
* GuardDuty (4.0.107.0)
	* Adding awsServiceName field to GuardDuty Findings
* InternetMonitor (4.0.100.15)
	* InternetMonitor is now generated from its Smithy model. There are no changes to the public API.
* MediaPackageVod (4.0.100.15)
	* MediaPackageVod is now generated from its Smithy model. There are no changes to the public API.
* NetworkFlowMonitor (4.0.100.15)
	* NetworkFlowMonitor is now generated from its Smithy model. There are no changes to the public API.
* NetworkManager (4.0.100.15)
	* NetworkManager is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* NetworkMonitor (4.0.100.15)
	* NetworkMonitor is now generated from its Smithy model. There are no changes to the public API.
* OSIS (4.0.100.15)
	* OSIS is now generated from its Smithy model. There are no changes to the public API.
* Outposts (4.0.104.2)
	* Outposts is now generated from its Smithy model. There are no changes to the public API.
* Pipes (4.0.100.15)
	* Pipes is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* QConnect (4.0.102.1)
	* QConnect is now generated from its Smithy model. There are no changes to the public API.
* Route53GlobalResolver (4.0.101.13)
	* Route53GlobalResolver is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* Route53Profiles (4.0.100.15)
	* Route53Profiles is now generated from its Smithy model. There are no changes to the public API.
* Route53RecoveryControlConfig (4.0.100.15)
	* Route53RecoveryControlConfig is now generated from its Smithy model. There are no changes to the public API.
* Route53RecoveryReadiness (4.0.100.15)
	* Route53RecoveryReadiness is now generated from its Smithy model. There are no changes to the public API.
* SecurityAgent (4.0.108.0)
	* Run automated penetration tests directly from your CI-CD pipeline to scan code changes before they ship, gating deployments on the findings
* SimpleSystemsManagement (4.0.104.0)
	* Add support for sharing SSM documents with organizations and OUs using RAM.
* SocialMessaging (4.0.103.1)
	* SocialMessaging is now generated from its Smithy model. There are no changes to the public API.
* SupplyChain (4.0.100.15)
	* SupplyChain is now generated from its Smithy model. There are no changes to the public API.

### 4.0.342.0 (2026-09-25 18:20 UTC)
* AccessAnalyzer (4.0.100.15)
	* AccessAnalyzer is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* Account (4.0.101.8)
	* Account is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* AIOps (4.0.100.15)
	* AIOps is now generated from its Smithy model. There are no changes to the public API.
* Amplify (4.0.102.5)
	* Amplify is now generated from its Smithy model. There are no changes to the public API.
* AmplifyUIBuilder (4.0.100.15)
	* AmplifyUIBuilder is now generated from its Smithy model. There are no changes to the public API.
* AppConfig (4.0.101.12)
	* AppConfig is now generated from its Smithy model. There are no changes to the public API.
* AppConfigData (4.0.100.15)
	* AppConfigData is now generated from its Smithy model. There are no changes to the public API.
* AppIntegrationsService (4.0.102.1)
	* AppIntegrationsService is now generated from its Smithy model. There are no changes to the public API.
* ARCRegionswitch (4.0.103.0)
	* Adds a service quota checker to Region switch to verify quota parity between your primary and standby Region, and automatically submit quota limit increases. Adds an optional EC2 Auto Scaling and ECS setting that waits for instances or tasks in the scaled-up Region to be healthy in target groups.
* AugmentedAIRuntime (4.0.100.15)
	* AugmentedAIRuntime is now generated from its Smithy model. There are no changes to the public API.
* BedrockAgent (4.0.103.0)
	* Adds support for calling VPC configuration API's in Bedrock. These configurations allow the use of On Prem connectors in Bedrock Managed Knowledge bases
* BedrockAgentCoreControl (4.0.118.0)
	* Amazon Bedrock AgentCore Payments now supports credential rotation for payment connectors, letting you rotate API and wallet secrets for Quick Create payment auths from the console. This release also adds Type and Creation type columns to the payment managers views.
* BillingConductor (4.0.102.1)
	* BillingConductor is now generated from its Smithy model.
	* Added a paginator for the GetBillingGroupCostReport operation.
	* Exception properties bound to response headers are now populated from those headers.
* CleanRooms (4.0.104.7)
	* CleanRooms is now generated from its Smithy model. There are no changes to the public API.
* Connect (4.0.120.0)
	* Agent Privacy During Hold is a new privacy capability for Amazon Connect Voice that prevents agent audio from being captured in call recordings or Contact Lens conversational analytics during hold. When enabled, agents are automatically muted on entering hold and unmuted on resuming the contact
* DirectoryServiceData (4.0.100.15)
	* DirectoryServiceData is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* DLM (4.0.100.15)
	* DLM is now generated from its Smithy model. There are no changes to the public API.
* Glue (4.0.108.0)
	* add support for table level federation
* InspectorScan (4.0.100.15)
	* InspectorScan is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* IotData (4.0.100.15)
	* IotData is now generated from its Smithy model. There are no changes to the public API.
* IoTDeviceAdvisor (4.0.100.15)
	* IoTDeviceAdvisor is now generated from its Smithy model. There are no changes to the public API.
* IoTJobsDataPlane (4.0.100.15)
	* IoTJobsDataPlane is now generated from its Smithy model. There are no changes to the public API.
* IoTManagedIntegrations (4.0.100.15)
	* IoTManagedIntegrations is now generated from its Smithy model. There are no changes to the public API.
* IoTTwinMaker (4.0.100.15)
	* IoTTwinMaker is now generated from its Smithy model. There are no changes to the public API.
* IoTWireless (4.0.102.1)
	* IoTWireless is now generated from its Smithy model. There are no changes to the public API.
* LicenseManagerLinuxSubscriptions (4.0.100.15)
	* LicenseManagerLinuxSubscriptions is now generated from its Smithy model. There are no changes to the public API.
* LocationService (4.0.100.15)
	* LocationService is now generated from its Smithy model. There are no changes to the public API.
* MainframeModernization (4.0.100.15)
	* MainframeModernization is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* MediaConnect (4.0.102.0)
	* This release adds support for RTMP push router outputs in AWS Elemental MediaConnect.
* NeptuneGraph (4.0.102.0)
	* Add GraphIdentifier filter for ListImportTasks
* OpenSearchService (4.0.102.14)
	* OpenSearchService is now generated from its Smithy model. There are no changes to the public API.
* PersonalizeEvents (4.0.100.15)
	* PersonalizeEvents is now generated from its Smithy model. There are no changes to the public API.
* PersonalizeRuntime (4.0.100.15)
	* PersonalizeRuntime is now generated from its Smithy model. There are no changes to the public API.
* QConnect (4.0.102.0)
	* Release shapes for the proactive agentic recommendations and the multi-knowledge base search features. Increases the maximum length of QuickResponseContent.
* Rekognition (4.0.101.0)
	* This release adds support for Feedback and Metadata in the GetFaceLivenessSessionResults response. Feedback returns codes explaining why a Face Liveness check produced its result. Metadata includes the client SDK type.
* Repostspace (4.0.100.15)
	* Repostspace is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* ResourceExplorer2 (4.0.100.15)
	* ResourceExplorer2 is now generated from its Smithy model. There are no changes to the public API.
* RTBFabric (4.0.102.2)
	* RTBFabric is now generated from its Smithy model. There are no changes to the public API.
* SecurityAgent (4.0.107.0)
	* This release adds the ListActorMessages operation, which returns the multi-factor authentication messages received at an actor's server-generated email address
* SsmSap (4.0.100.15)
	* SsmSap is now generated from its Smithy model. There are no changes to the public API.
* WellArchitected (4.0.102.0)
	* This change releases the Well-Architected Agent, a generative AI service that analyzes a customer's AWS environment and delivers personalized, prioritized recommendations across cost, security, performance, and resilience.

### 4.0.341.0 (2026-09-24 18:15 UTC)
* Appflow (4.0.101.3)
	* Appflow is now generated from its Smithy model. There are no changes to the public API.
* Artifact (4.0.102.9)
	* Artifact is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* AuditManager (4.0.100.15)
	* AuditManager is now generated from its Smithy model. There are no changes to the public API.
* Braket (4.0.100.15)
	* Braket is now generated from its Smithy model. There are no changes to the public API.
* CloudWatch (4.0.105.0)
	* This release adds Create, Get, Update, and DeleteResourceMetricsConfiguration to enable detailed metric collection for an AWS resource, and adds UpdateOTelEnrichment plus include and exclude filters on StartOTelEnrichment so you can choose which metric namespaces CloudWatch enriches.
* CodeCatalyst (4.0.100.15)
	* CodeCatalyst is now generated from its Smithy model. There are no changes to the public API.
* CodeGuruProfiler (4.0.100.15)
	* CodeGuruProfiler is now generated from its Smithy model. There are no changes to the public API.
* CodeGuruReviewer (4.0.100.15)
	* CodeGuruReviewer is now generated from its Smithy model. There are no changes to the public API.
* CodeGuruSecurity (4.0.100.15)
	* CodeGuruSecurity is now generated from its Smithy model. There are no changes to the public API.
* DataExchange (4.0.100.15)
	* DataExchange is now generated from its Smithy model. There are no changes to the public API.
* DataZone (4.0.107.0)
	* Amazon DataZone now supports the TOOLING blueprint category on CreateEnvironmentBlueprint, UpdateEnvironmentBlueprint, GetEnvironmentBlueprint, and ListEnvironmentBlueprints, for custom tooling blueprints. CreateConnection now accepts roleArn in iamProperties.
	* DataZone is now generated from its Smithy model. There are no changes to the public API.
* DynamoDBv2 (4.0.105.0)
	* Added support for using .NET record types, other immutable types, and value types (struct and record struct) with the DynamoDB DataModel (object persistence) API. On the .NET 8 (and later) target, a type without a public parameterless constructor is populated by binding stored attribute values to a parameterized constructor, matched to members by name. A value type is bound to a constructor only when every parameter names a modeled member, and is otherwise populated by zero-initialization followed by member assignment, so a struct with a convenience constructor whose parameter names differ from its members is supported. Use the new [DynamoDBConstructor] attribute to select the constructor when a type has more than one eligible constructor. Items are stored using the same DynamoDB attributes as an equivalent type with settable members, so data written by any build of the SDK remains readable by any other, and retargeting an application to .NET 8 does not change how an existing item is read or written.
	* Models that cannot round-trip are now rejected when the type is first configured rather than failing later, so that saving and loading fail the same way instead of an item being written that cannot be read back. This applies to a constructor parameter whose type cannot accept the value produced for the member that supplies it, a read-only member that no constructor parameter supplies, a version, atomic counter, auto-generated timestamp or UpdateBehavior.IfNotExists member that the SDK cannot write back after a save, and [DynamoDBFlatten] on a type that cannot be reconstructed when an item is loaded.
	* When loading an item into a type populated through a constructor, a missing attribute and an attribute stored as a DynamoDB NULL both fall back to the constructor parameter's declared default value, or to the default of its type when the parameter declares none. Parameters that can hold null receive the stored null. Matching is by parameter name rather than position, so adding a member, or reordering positional parameters, does not break existing items.
	* Fixed [DynamoDBFlatten] members nested inside another [DynamoDBFlatten] member being left null when an item was loaded. The values were already saved correctly, so no stored data changes and existing items become readable without migration. This fix applies to all target frameworks. Two behavior changes follow from it: when none of a nested flattened member's attributes are present the member is now an empty instance rather than null, which matches how the outermost flattened member has always behaved; and a [DynamoDBFlatten] member whose type cannot be instantiated is now rejected when the type is first configured, with an error naming the property, instead of failing only on save and silently loading as null.
	* Fixed [DynamoDBIgnore] not being honored when loading a member of a [DynamoDBFlatten] type. The member was correctly omitted when saving, but an attribute of the same name already present in the stored item was read back onto the object. Ignored members of a flattened type are now excluded on load as well as on save, matching how an ignored member of the top-level type has always behaved. This fix applies to all target frameworks.
	* Fixed [DynamoDBIgnore] not being honored for atomic counter and UpdateBehavior.IfNotExists members when saving. An ignored [DynamoDBAtomicCounter] member was still included in the update expression, so DynamoDB incremented an attribute the model declares as not persisted, and an ignored UpdateBehavior.IfNotExists member caused the whole updated item to be requested and applied back onto the instance unnecessarily. This affected a property declared directly on the model as well as a member of a [DynamoDBFlatten] type at any depth. Ignored members are now excluded in both cases. This fix applies to all target frameworks.
	* Fixed a [DynamoDBVersion] property inside a [DynamoDBFlatten] type not being used for optimistic locking when it was nested more than one level deep. The version was saved but not captured, so the conditional expression checked that the attribute did not exist and every update of an existing item failed its condition check. The version is now located through the whole flattened chain. Also fixed a KeyNotFoundException when a flattened type had a version property that was marked [DynamoDBIgnore]. Both fixes apply to all target frameworks.
	* Loading an item that does not exist into a struct or record struct now returns the default value of the type instead of throwing a NullReferenceException. Loading a missing item into a class continues to return null.
* ElastiCache (4.0.101.0)
	* Added tagging support for ElastiCache Global DataStore.
* EventBridge (4.0.101.0)
	* Adds a ManagedBy field to the DescribeEventBus and ListEventBuses responses, identifying the AWS service that created an event bus on your behalf.
* EventBridgeV2 (4.0.100.0)
	* Introducing Amazon EventBridge enhanced Custom event bus, a new shareable event bus for organizational-scale event-driven applications feature ordered delivery, deduplication, open event formats, and cross-account bus sharing.
* GroundStation (4.0.100.15)
	* GroundStation is now generated from its Smithy model. There are no changes to the public API.
* IoT (4.0.101.4)
	* Fixed ListV2LoggingLevels and DeleteV2LoggingLevel documentation to include all supported target-types
* Ivschat (4.0.100.15)
	* Ivschat is now generated from its Smithy model. There are no changes to the public API.
* ManagedGrafana (4.0.100.15)
	* ManagedGrafana is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* MarketplaceDiscovery (4.0.103.0)
	* AWS Marketplace Discovery API now supports localized responses and SigV4a request signing. It returns new fulfillment details, including AMI architecture, EBS volume and security group information, SaaS quick-launch status, and SageMaker input and output MIME types.
* PaymentCryptographyData (4.0.102.1)
	* PaymentCryptographyData is now generated from its Smithy model. There are no changes to the public API.
* PinpointEmail (4.0.100.15)
	* PinpointEmail is now generated from its Smithy model. There are no changes to the public API.
* PinpointSMSVoice (4.0.100.15)
	* PinpointSMSVoice is now generated from its Smithy model. There are no changes to the public API.
* RedshiftDataAPIService (4.0.103.0)
	* Updates to the ListDatabases and WorkgroupName validation
* Route53Resolver (4.0.100.15)
	* Documentation updates for Route 53 Resolver. Clarifies which Outpost Resolver operations apply to first-generation AWS Outposts and that Resolver is managed automatically on second-generation Outposts. Adds Local Network Interface subnet compatibility notes for Resolver endpoints.
* SageMakerMetrics (4.0.100.15)
	* SageMakerMetrics is now generated from its Smithy model. There are no changes to the public API.
* SecurityAgent (4.0.106.0)
	* Added support for Confluence export, enabling customers to publish security findings to Confluence pages.
* ServerlessApplicationRepository (4.0.100.15)
	* ServerlessApplicationRepository is now generated from its Smithy model. There are no changes to the public API.
* Signer (4.0.100.15)
	* Signer is now generated from its Smithy model. There are no changes to the public API.
* SignerData (4.0.100.15)
	* SignerData is now generated from its Smithy model. There are no changes to the public API.
* SnowDeviceManagement (4.0.100.15)
	* SnowDeviceManagement is now generated from its Smithy model. There are no changes to the public API.
* SSMGuiConnect (4.0.100.15)
	* SSMGuiConnect is now generated from its Smithy model. There are no changes to the public API.
* SSMIncidents (4.0.100.15)
	* SSMIncidents is now generated from its Smithy model. There are no changes to the public API.
* SSMQuickSetup (4.0.100.15)
	* SSMQuickSetup is now generated from its Smithy model. There are no changes to the public API.
* Sustainability (4.0.101.11)
	* Sustainability is now generated from its Smithy model. There are no changes to the public API.
* WorkSpacesThinClient (4.0.100.15)
	* WorkSpacesThinClient is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* WorkSpacesWeb (4.0.100.15)
	* WorkSpacesWeb is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* Core 4.0.102.7
	* Added an internal retry delay setting to GenericContainerCredentials so unit tests can skip the retry backoff. No customer-visible behavior change.

### 4.0.340.0 (2026-09-23 18:16 UTC)
* AppFabric (4.0.100.15)
	* AppFabric is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* ApplicationCostProfiler (4.0.100.15)
	* ApplicationCostProfiler is now generated from its Smithy model. There are no changes to the public API.
* ApplicationSignals (4.0.100.15)
	* ApplicationSignals is now generated from its Smithy model. There are no changes to the public API.
* AppRegistry (4.0.100.15)
	* AppRegistry is now generated from its Smithy model. There are no changes to the public API.
* Billing (4.0.104.0)
	* Added the ListBillingViewSegments API, which returns billing view segment information for a specified billing view ARN and time range. This API enables customers and integrated tools to programmatically determine the billing context of their accounts.
* Chatbot (4.0.100.15)
	* Chatbot is now generated from its Smithy model. There are no changes to the public API.
* Chime (4.0.100.15)
	* Chime is now generated from its Smithy model. There are no changes to the public API.
* ChimeSDKIdentity (4.0.100.15)
	* ChimeSDKIdentity is now generated from its Smithy model. There are no changes to the public API.
* ChimeSDKMediaPipelines (4.0.100.15)
	* ChimeSDKMediaPipelines is now generated from its Smithy model. There are no changes to the public API.
* ChimeSDKMeetings (4.0.100.15)
	* ChimeSDKMeetings is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* ChimeSDKMessaging (4.0.100.15)
	* ChimeSDKMessaging is now generated from its Smithy model. There are no changes to the public API.
* ChimeSDKVoice (4.0.101.11)
	* ChimeSDKVoice is now generated from its Smithy model. There are no changes to the public API.
	* Exception classes now expose the Code property, which was missing from the previous model.
* CloudFrontKeyValueStore (4.0.100.15)
	* CloudFrontKeyValueStore is now generated from its Smithy model. There are no changes to the public API.
* CodeStarNotifications (4.0.100.15)
	* CodeStarNotifications is now generated from its Smithy model. There are no changes to the public API.
* ConnectHealth (4.0.101.0)
	* Multi language support with code switching, custom template sectionHeader now allows underscores.
* Imagebuilder (4.0.102.0)
	* Documentation update for EC2 Image Builder - adds API request and response examples for all operations, improves descriptions throughout, and corrects response field patterns for image versions and workflow ARNs.
* IVS (4.0.101.12)
	* IVS is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* IVSRealTime (4.0.101.1)
	* IVSRealTime is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* Kinesis (4.0.104.0)
	* Amazon Kinesis Data Streams now supports service managed record distribution for on demand streams. Set the record distribution strategy to AUTO to evenly distribute records across shards. Configure it at stream creation with CreateStream or update anytime with UpdateStreamRecordDistributionStrategy
* KinesisVideo (4.0.100.15)
	* KinesisVideo is now generated from its Smithy model. There are no changes to the public API.
* KinesisVideoSignalingChannels (4.0.100.15)
	* KinesisVideoSignalingChannels is now generated from its Smithy model. There are no changes to the public API.
* LexModelBuildingService (4.0.100.15)
	* LexModelBuildingService is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* LexModelsV2 (4.0.101.0)
	* Adds support for speaker diarization on Amazon Lex V2 bot locales. Speaker diarization keeps your bot on the primary (loudest) speaker during a streaming voice conversation, so background voices do not start a turn or interrupt a prompt.
* Macie2 (4.0.100.15)
	* Macie2 is now generated from its Smithy model. There are no changes to the public API.
* MediaConvert (4.0.105.0)
	* This release adds support for SMPTE 337M audio passthrough, compositing up to five motion graphic overlays in a single output, and controlling how passthrough video is segmented in ABR outputs. It also adds 3GP, 3G2, AAC, AC-3, and E-AC-3 as supported input containers for the Probe operation.
* MediaPackageV2 (4.0.104.0)
	* This release adds support for signalling start and end in the ContentKeyPeriod element in key request from MediaPackageV2
* Neptunedata (4.0.100.15)
	* Neptunedata is now generated from its Smithy model. There are no changes to the public API.
* NetworkSecurityManager (4.0.100.0)
	* AWS Network Security Manager is a new service that helps you centrally configure, deploy, and continuously enforce security policies on network security services across the accounts and resources in your AWS Organization.
* NotificationsContacts (4.0.100.15)
	* NotificationsContacts is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* OAM (4.0.100.15)
	* OAM is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to response headers are now populated from those headers.
* PaymentCryptographyData (4.0.102.0)
	* Adds asymmetric key support to ReEncryptData for re-encrypting data between RSA and symmetric data encryption keys.
* ResilienceHub (4.0.100.15)
	* ResilienceHub is now generated from its Smithy model. There are no changes to the public API.
* S3 (4.0.103.4)
	* Follow region redirect on cross-region HeadBucket.
* SavingsPlans (4.0.100.15)
	* SavingsPlans is now generated from its Smithy model. There are no changes to the public API.
* XRay (4.0.100.15)
	* XRay is now generated from its Smithy model. There are no changes to the public API.

### 4.0.339.0 (2026-09-22 18:14 UTC)
* APIGateway (4.0.101.0)
	* API Gateway now supports two new security policies for REST APIs and custom domain names, SecurityPolicy-TLS13-1-2-Ext2-PQ-2025-09 (TLS 1.3 1.2 with post-quantum cryptography) and SecurityPolicy-TLS13-1-2-Ext2-FIPS-PQ-2025-09 (adds FIPS). Both retain legacy algorithms for backward compatibility.
* CloudWatchOmni (4.0.100.0)
	* Amazon CloudWatch Omni is now generally available, an AI-powered unified observability for AI agents, applications, and infrastructure. As part of it, organization centralization rules now support cross-account context graph centralization.
* EC2 (4.0.124.0)
	* Amazon EC2 now supports quote-based start date changes for future-dated Capacity Reservations
* Glue (4.0.107.0)
	* Adding two new fields for Glue Materialized Views feature - (1) SubObjectsStatistics and (2) SparkPipelineInfo.
* ObservabilityAdmin (4.0.105.0)
	* Amazon CloudWatch Omni is now generally available, an AI-powered unified observability for AI agents, applications, and infrastructure. Centralization now supports context graph for multi-account resource discovery, and dataset integrations makes logs available in CloudWatch datasets.
* QuickSight (4.0.109.0)
	* Adds support for granular custom permissions on 28 action connectors, including Gmail, Google Drive, Google Sheets, Airtable, and Dropbox. Administrators can now allow or deny individual connector operations instead of all action connectors at once.
* SSOAdmin (4.0.103.0)
	* AWS IAM Identity Center now returns PrimaryRegion and Regions in the DescribeInstance response, providing information about replicated instances, and returns IdentityStoreArn in both the ListInstances and DescribeInstance responses.

### 4.0.338.0 (2026-09-21 18:31 UTC)
* BedrockAgentCore (4.0.112.0)
	* Amazon Bedrock AgentCore Harness now supports lifecycle hooks for invocations and tool calls, with Lambda, SNS, and EventBridge targets. This release also adds apiBase for custom OpenAI-compatible endpoints.
* BedrockAgentCoreControl (4.0.117.0)
	* Amazon Bedrock AgentCore Harness now supports lifecycle hooks for invocations and tool calls, with Lambda, SNS, and EventBridge targets. This release also adds apiBase for custom OpenAI-compatible endpoints
* BillingConductor (4.0.102.0)
	* Launching Auto Billing Transfer Billing Group Creation Preference feature
* DocDB (4.0.101.0)
	* Add support for CopyTagsToSnapshot field in CreateDbCluster, ModifyDbCluster, RestoreDbClusterFromSnapshot and RestoreDbClusterToPointInTime for DocumentDB.
* SageMaker (4.0.117.0)
	* Add support for r6i, m8i, c8i, r8i instance types in Training and Processing

### 4.0.337.0 (2026-09-18 19:03 UTC)
* AppIntegrationsService (4.0.102.0)
	* This release adds support for A2A servers via the ApplicationType and AuthConfig fields, allowing customers to register their agent-to-agent servers with API key authentication.
* Bedrock (4.0.102.3)
	* Bedrock is now generated from its Smithy model. There are no changes to the public API.
* BedrockAgent (4.0.102.2)
	* BedrockAgent is now generated from its Smithy model. There are no changes to the public API.
* Connect (4.0.119.0)
	* This release adds the ListSecurityProfileAIAgents API and updates the CreateSecurityProfile and UpdateSecurityProfile APIs to support the AllowedAIAgents field on security profiles, allowing customers to manage the 3P AI agents associated with a security profile for Agent-to-Agent interactions.
* DataZone (4.0.106.0)
	* Adds support for specifying Notebook type
* DynamoDBv2 (4.0.104.0)
	* Added IDynamoDBContextBuilder.AddDefaultConverter to register an IPropertyConverter that is applied by default to every property of a given .NET type, so a custom converter no longer needs to be declared per-property via DynamoDBPropertyAttribute or a per-property mapping. A converter set explicitly on an individual property still takes precedence.
* EC2 (4.0.123.0)
	* This release adds documentation for the T8i instance family to the EC2 ModifyDefaultCreditSpecification and GetDefaultCreditSpecification APIs.
* EntityResolution (4.0.102.6)
	* EntityResolution is now generated from its Smithy model. There are no changes to the public API.
* GeoPlaces (4.0.101.12)
	* GeoPlaces is now generated from its Smithy model. There are no changes to the public API.
* GeoRoutes (4.0.100.15)
	* GeoRoutes is now generated from its Smithy model. There are no changes to the public API.
* Glue (4.0.106.0)
	* Introducing AWS Glue Data Quality advanced rule recommendations for faster recommendations. This capability uses Amazon Athena to analyze a sample of table data and Amazon Bedrock to recommend DQDL rules.
* IVSRealTime (4.0.101.0)
	* GetParticipant, ListParticipantEvents, ListParticipantReplicas, StartParticipantReplication, and StopParticipantReplication now accept participant IDs containing underscores.
* KafkaConnect (4.0.101.4)
	* KafkaConnect is now generated from its Smithy model. There are no changes to the public API.
* LambdaMicrovms (4.0.101.4)
	* LambdaMicrovms is now generated from its Smithy model. There are no changes to the public API.
	* The RetryAfterSeconds property on InternalServerException and ThrottlingException is now populated from the Retry-After response header.
* LicenseManagerUserSubscriptions (4.0.101.4)
	* LicenseManagerUserSubscriptions is now generated from its Smithy model. There are no changes to the public API.
* MediaPackageV2 (4.0.103.2)
	* MediaPackageV2 is now generated from its Smithy model. There are no changes to the public API.
* MediaTailor (4.0.106.2)
	* MediaTailor is now generated from its Smithy model. There are no changes to the public API.
* Mgn (4.0.102.3)
	* Mgn is now generated from its Smithy model. There are no changes to the public API.
	* The RetryAfterSeconds property on InternalServerException and ThrottlingException is now populated from the Retry-After response header.
* QConnect (4.0.101.0)
	* Amazon Connect AI Agents now support multi-agent orchestration and structured JSON input and output messaging for orchestration agents.
* SageMaker (4.0.116.0)
	* Adds support for the hub content resource in SageMaker Search.
* SecurityAgent (4.0.105.4)
	* SecurityAgent is now generated from its Smithy model. There are no changes to the public API.
* SecurityHub (4.0.103.8)
	* SecurityHub is now generated from its Smithy model. There are no changes to the public API.
* SimpleEmailV2 (4.0.105.1)
	* SimpleEmailV2 is now generated from its Smithy model. There are no changes to the public API.
* TranscribeService (4.0.102.0)
	* Amazon Transcribe now lets you encrypt your custom vocabularies, custom vocabulary filters, and custom language models with a customer managed AWS KMS key instead of an AWS owned key, and adds a new UpdateLanguageModel operation to transition CLM encryption to a different KMS key.
* WellArchitected (4.0.101.7)
	* WellArchitected is now generated from its Smithy model. There are no changes to the public API.
	* Delete operations no longer throw when ClientRequestToken is not set; an idempotency token is generated automatically.

### 4.0.336.0 (2026-09-17 18:23 UTC)
* BedrockAgentCore (4.0.111.0)
	* Batch evaluation now supports evaluating specific traces within a session. Each session can specify up to 100 trace IDs to evaluate.
* Connect (4.0.118.0)
	* Made the replicaAlias attribute optional in the ReplicateInstance API to support Global routing for Amazon Connect Global Resiliency (ACGR) instances. This change maintains backward compatibility. When onboarding to ACGR without Global routing, you must specify a custom replicaAlias in your API call
* EC2 (4.0.122.0)
	* Adding support for "Tunnel" VPC Endpoint
* GuardDuty (4.0.106.0)
	* This change surfaces AI Protection resources on existing public IAM attack sequences. Customers will now see which model was accessed and whether a guardrail intervened as part of the credential-compromise sequence.
* IoTWireless (4.0.102.0)
	* Adds Multi-frame GNSS support to the AWS IoT Core Device Location GetPositionEstimate API. The new GnssMultiFrame measurement type improves location accuracy by combining multiple GNSS signal captures (2, 4, 8, 16, or 32) from the same device to estimate its position.
* Notifications (4.0.101.0)
	* Added support for attachments on managed notification events. Added support to access and subscribe sensitive managed notification events.
* SimpleEmailV2 (4.0.105.0)
	* Added support to query the tenant name for BatchGetMetricData and CreateExportJob APIs to filter metrics and messages at the tenant level.
* SimpleNotificationService (4.0.100.15)
	* SNS API reference documentation update
* SocialMessaging (4.0.103.0)
	* Add support for WhatsApp Calling APIs.
* VPCLattice (4.0.102.0)
	* Adding support for CIDR Resource Configuration

### 4.0.335.0 (2026-09-16 18:46 UTC)
* Batch (4.0.103.2)
	* Fixed broken XML documentation comments where an unescaped placeholder like `<aws_account_id>` was read as an unclosed tag instead of literal text.
* BedrockAgentCoreControl (4.0.116.0)
	* Adds support for a new DELETE FAILED status for Bedrock AgentCore Runtimes and Bedrock AgentCore Runtime Endpoints.
* Connect (4.0.117.0)
	* Adds support for ContactAnalysis via ListContactReferences.
* CustomerProfiles (4.0.103.0)
	* This release introduces the SearchRecommendations API, which retrieves recommendations for a profile identified by a search key.
* EC2 (4.0.121.0)
	* Releasing new EC2 R9g and R9gd memory-optimized instances powered by AWS Graviton5 processors, with up to 25 percent better compute performance than R8g instances, faster DDR5 memory, and up to 100 Gbps network and 72 Gbps EBS bandwidth. R9gd instances additionally provide local NVMe SSD storage.
* ElasticBeanstalk (4.0.101.0)
	* Adds support to create and manage Elastic Beanstalk Cluster Environments.
* MarketplaceCatalog (4.0.104.0)
	* This release enhances the ListEntities API to support issuerAccountId and SourceAuthorization filter for ResaleAuthorization entity.
* MediaConvert (4.0.104.2)
	* Fixed broken XML documentation comments where an unescaped placeholder like `<Accessibility>` was read as an unclosed tag instead of literal text.
* Resiliencehubv2 (4.0.104.0)
	* Next Gen Resilience Hub now supports dependency insights (LLM-based insights about customer's service dependencies) and organization-level policy sharing (provision to share policy with member accounts for an organization)

### 4.0.334.0 (2026-09-15 18:15 UTC)
* BedrockAgentCoreControl (4.0.115.0)
	* Amazon Bedrock AgentCore Runtime now supports specifying the platform version of an agent runtime through the new platformVersion field on CreateAgentRuntime, UpdateAgentRuntime, and GetAgentRuntime.
* DirectConnect (4.0.103.0)
	* AWS Direct Connect is introducing flat-rate pricing, a simplified billing model that gives you a fixed monthly price for dedicated connectivity with no per-gigabyte data transfer out charges within the selected pricing tier.
* Transfer (4.0.102.0)
	* AWS Transfer Family now preserves the original source IP address using Proxy Protocol v2 when you place a Network Load Balancer in front of your server for SFTP connections.
* WorkSpaces (4.0.103.0)
	* Added support for 4 new graphics-optimized compute types - Graphics.g7 (2xlarge, 4xlarge, 8xlarge, 12xlarge).

### 4.0.333.0 (2026-09-14 19:02 UTC)
* AgentRegistry (4.0.102.3)
	* AgentRegistry is now generated from its Smithy model. There are no changes to the public API.
* AgentRegistryControl (4.0.101.3)
	* AgentRegistryControl is now generated from its Smithy model. There are no changes to the public API.
* Billing (4.0.103.0)
	* Increased the maximum number of services returned in the supportEligibleSpendByService field of ListEnterpriseSupportLinkedAccountCharges
* BillingConductor (4.0.101.0)
	* This release adds support for custom volume tiering. You can now define custom tiers on a pricing rule's tiering configuration, where each tier specifies a usage range and the rate applied to usage in that range.
* CodeDeploy (4.0.102.0)
	* AWS CodeDeploy now returns the deployment mode on GetDeployment and BatchGetDeployments. The new deploymentMode field on DeploymentInfo indicates whether a deployment used the standard deployment process or restarted the application using a previously installed revision (RESTART mode).
* DSQL (4.0.103.3)
	* DSQL is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to HTTP response headers (such as `ThrottlingException.RetryAfterSeconds`) are now populated. Previously they were always null because the value was read from the response body instead of the header.
* ElementalInference (4.0.105.1)
	* ElementalInference is now generated from its Smithy model. There are no changes to the public API.
* Glue (4.0.105.0)
	* Amazon Glue releasing the new API ListIntegrationTableProperties and adding IntegrationArn to TargetTableConfig
* Imagebuilder (4.0.101.0)
	* This release adds a dryRun option to Image Builder create APIs (except CreateImage), structured failure context on failed images including component and distribution failure details, and step retry attempt tracking.
* Kafka (4.0.103.3)
	* Kafka is now generated from its Smithy model. There are no changes to the public API.
* LaunchWizard (4.0.101.3)
	* LaunchWizard is now generated from its Smithy model. There are no changes to the public API.
* MediaConvert (4.0.104.1)
	* MediaConvert is now generated from its Smithy model. There are no changes to the public API.
* MWAA (4.0.101.3)
	* MWAA is now generated from its Smithy model. There are no changes to the public API.
* ObservabilityAdmin (4.0.104.6)
	* ObservabilityAdmin is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to HTTP response headers (such as `ThrottlingException.RetryAfterSeconds`) are now populated. Previously they were always null because the value was read from the response body instead of the header.
* SecurityToken (4.0.101.0)
	* Increases the maximum session token size to 4,096 bytes and removes the packed policy size limit. Adds SessionTokenSize and SessionTokenUtilization fields and a new MinimumSessionTokenSize parameter. PackedPolicySize is deprecated.
* VPCLattice (4.0.101.5)
	* VPCLattice is now generated from its Smithy model. There are no changes to the public API.
	* Exception properties bound to HTTP response headers (such as `ThrottlingException.RetryAfterSeconds`) are now populated. Previously they were always null because the value was read from the response body instead of the header.
* Core 4.0.102.6
	* Added MinimumSessionTokenSize to AssumeRoleAWSCredentialsOptions for AssumeRole credential requests.
	* All service and extension packages updated to require new Core

### 4.0.332.0 (2026-09-11 18:15 UTC)
* Batch (4.0.103.0)
	* Added new bulk job APIs (CancelJobs, TerminateJobs, TerminateServiceJobs) and new fields on ListJobs and ListServiceJobs responses. This allows customers to cancel or terminate multiple jobs in a single request. ListJobs and ListServiceJobs responses now include isCancelled and isTerminated fields.
* ECS (4.0.105.0)
	* This feature adds support for setting the cpu architecture type that should be used to launch tasks for an Express Gateway Service.
* Invoicing (4.0.102.0)
	* Add ListProcurementPortals and ListProcurementPortalSuppliers APIs to retrieve AWS-supported 3rd party procurement portals and their suppliers for e-invoice delivery and purchase order retrieval.
* Lightsail (4.0.102.0)
	* Amazon Lightsail now lets you serve website content from a private Lightsail bucket through a Lightsail distribution. This release adds enablePrivateOriginAccess to the CreateDistribution and UpdateDistribution actions, plus new defaultRootObject and customErrorResponses options.
* MediaConvert (4.0.104.0)
	* Adds Dolby Vision metadata to Probe results, including profile, level, and presence of the RPU, base layer, and enhancement layer. Adds video sample and display aspect ratios. Adds the UnprocessableEntityException (HTTP 422) error to Probe for recognized but malformed or corrupt inputs.
* S3 (4.0.103.2)
	* Updated S3 Object Lock Default Retention documentation.

### 4.0.331.0 (2026-09-10 18:14 UTC)
* BedrockAgent (4.0.102.0)
	* TwelveLabs Marengo 3.0 is now an embedding model option in Amazon Bedrock Managed Knowledge Base. Create multimodal embeddings for video, audio, and image content that capture visual scenes, speech, and video cues, not just transcribed text.
* ConnectContactLens (4.0.101.3)
	* ConnectContactLens is now generated from its Smithy model. There are no changes to the public API.
* EC2 (4.0.120.0)
	* The CreateImage API now supports a BootModeOverride parameter to explicitly set UEFI boot mode on a new AMI, overriding the source instance's inherited boot mode.
* GeoMaps (4.0.101.6)
	* GeoMaps is now generated from its Smithy model. There are no changes to the public API.
* IAMToolbox (4.0.100.3)
	* IAMToolbox is now generated from its Smithy model. There are no changes to the public API.
* Outposts (4.0.104.0)
	* Added fields to identify Outpost generation and rack scaling configuration on Outpost and CatalogItem resources.
* PricingPlanManager (4.0.100.7)
	* PricingPlanManager is now generated from its Smithy model. There are no changes to the public API.
* Resiliencehubv2 (4.0.103.0)
	* This release adds the ListTestRunSourceEvents and ListTestRunDependencies APIs, which return the alarm state changes during a test run and the dependencies the run blocked.
* RTBFabric (4.0.102.0)
	* AWS RTB Fabric now lets you control how traffic is routed to your responder gateway across Availability Zones. Set the new clientRoutingPolicy parameter  to keep traffic within the same Availability Zone or distribute traffic across all Availability Zones.
* SageMaker (4.0.115.0)
	* This release adds the ability for customers to attach customer owned Elastic Network Interfaces (ENIs) to HyperPod cluster nodes.
* SageMakerFeatureStoreRuntime (4.0.101.3)
	* SageMakerFeatureStoreRuntime is now generated from its Smithy model. There are no changes to the public API.
* Core 4.0.102.5
	* Reduced allocations in the clock skew correction pipeline by avoiding boxing of TimeSpan values and repeated Uri.ToString() calls for the request endpoint.

### 4.0.330.0 (2026-09-09 18:14 UTC)
* Connect (4.0.116.0)
	* Add metric configuration field to evaluation forms and ListEvaluationFormAIVersions API for retrieving AI-generated evaluation form versions
* EC2 (4.0.119.0)
	* This release adds support for sharing Amazon EBS volumes across AWS accounts using AWS Resource Access Manager (RAM). Consuming accounts can view shared volume metadata and create copies of shared volumes within the same Availability Zone, with optional re-encryption using their own KMS key.
* ElementalInference (4.0.105.0)
	* This release adds contextual metadata, a feed output type that generates a descriptive summary of your media content along with IAB taxonomy and GARM suitability classifications. It also adds feed resource policies for granting cross-account access to a feed.
* Lambda (4.0.108.0)
	* Updates documentation for lambda function timeout.
* MediaLive (4.0.105.0)
	* MediaLive now supports Manual Style Control for vertical caption positioning in TTML, WebVTT, and Embedded captions, Contextual Metadata Enrichment via Elemental Inference, and an Output Usage field on MediaPackage v2 for Dynamic Multiview validation.
* MediaPackageV2 (4.0.103.0)
	* Dynamic Multiview enables viewers to watch multiple live video streams in a single combined output. Viewers can select from 6 preset tiled layouts. Create MediaPackage channels with Input Type MULTIVIEW and configure Available Layouts and Available Sources. See the API Documentation for details.
* MediaTailor (4.0.106.0)
	* Added the AWS Service Request function type for MediaTailor Functions, enabling authenticated requests to AWS Elemental Inference for contextual ad targeting during ad insertion.
* PCS (4.0.102.0)
	* This release adds support for custom Gres.conf configuration and Slurm version 26.05 in AWS PCS. Customers can now specify generic resource (GRES) settings to control how GPUs and other resources are configured and shared on their compute node groups.
* Core 4.0.102.4
	* Fixed `StringUtils.FromMemoryStream` to always encode the entire stream contents regardless of the stream's current `Position`, making it consistent with streams whose buffers are exposable
	* All service and extension packages updated to require new Core

### 4.0.329.0 (2026-09-08 18:15 UTC)
* Appflow (4.0.101.0)
	* Amazon AppFlow now supports key pair (RSA private key) authentication for the Snowflake connector. You can provide a privateKey in SnowflakeConnectorProfileCredentials, and password is no longer required. This is a non-breaking, additive change available via the AWS SDK and CLI.
* CloudTrail (4.0.101.0)
	* Adds support for the RecursiveLogging trail setting, which suppresses recursive events generated when CloudTrail delivers logs to a trail's destinations.
* Connect (4.0.115.0)
	* Releasing workload types feature. A proper launch announcement or details will follow up.
* EC2 (4.0.118.0)
	* Adds the InterfaceTypes field to NetworkCardInfo in the DescribeInstanceTypes response. This field identifies the network interface types supported by each network card.
* Mgn (4.0.102.0)
	* This release adds support for configuring the EBS volume initialization rate and delete on termination behavior in launch configuration template
* Omics (4.0.102.0)
	* Added support for session policies in AWS HealthOmics Workflows, allowing customers to scope down IAM permissions for individual workflow runs without modifying the service role.
* PinpointSMSVoiceV2 (4.0.102.0)
	* This feature will allow customers to specify an area-code when requesting a 10DLC number. Why it matters- Customers can now select a number that matches where their business is located.
* S3 (4.0.103.0)
	* Adds support for Amazon S3 Object Lock variable retention.  Existing S3 APIs that support S3 Object Lock parameters now support two new parameters EventHold and EventHoldDuration at the object level, and DefaultEventHoldDuration at the bucket level.
* S3Control (4.0.101.0)
	* Adds support for Amazon S3 Object Lock variable retention.  Existing S3 APIs that support S3 Object Lock parameters now support two new parameters EventHold and EventHoldDuration at the object level, and DefaultEventHoldDuration at the bucket level.
* SageMaker (4.0.114.0)
	* Add support for InstancePreferences list for multiple instance type input support on SageMaker Training and Processing

### 4.0.328.0 (2026-09-04 18:15 UTC)
* Bedrock (4.0.102.0)
	* New AWS REVIEW mode as supported data retention mode for Bedrock models
* EC2 (4.0.117.0)
	* Adds support for ValidateSecurityGroupQuotasForInterface, an API that specifically authorized AWS services use to validate security group rule quotas before creating an elastic network interface.
* MediaTailor (4.0.105.0)
	* Elemental MediaTailor now supports two new Monetization Functions lifecycle hooks, Post Ads Response and Pre Manifest Insertion, and a VAST Request function type that calls a VAST or VMAP ad server. This release also adds Yield Optimization with demand from Amazon Publisher Services.
* ServiceQuotas (4.0.101.0)
	* Service Quotas adds the AdjustableAtLevel property to QuotaContext, indicating whether a quota is adjustable at the account or resource level.
* Core 4.0.102.3
	* Timestamps serialized as numeric epoch-seconds in JSON request bodies now preserve millisecond precision (e.g. `1756149554.123` instead of `1756149554`) rather than truncating to whole seconds.
	* All service and extension packages updated to require new Core

### 4.0.327.0 (2026-09-03 18:16 UTC)
* BedrockAgentCore (4.0.110.0)
	* Adds log group name prefix trace source selection, custom or source log group result destinations, and metrics namespace customization
* BedrockAgentCoreControl (4.0.114.0)
	* AgentCore Identity adds Consent Portal APIs to manage portals that let end users grant OAuth authorization for agents to access resources. AgentCore Evaluation adds trace source selection by log group prefix, custom or source log group result destinations, and metrics namespace customization.
* Connect (4.0.114.0)
	* This release enables TagOnCreate for Rule resource on CreateRule API. It also introduces a new field called PreEvaluationFilters to Rule resource, thereby impacting all Create, Update, Describe and Search APIs for Rules
* Drs (4.0.103.0)
	* AWS Elastic Disaster Recovery now includes source server architecture in SourceProperties to identify x86 and ARM64 systems.
* ECS (4.0.104.0)
	* Adds a critical parameter to the Amazon ECS managed daemon APIs that controls whether a daemon task failure drains the container instance. Non-critical daemon failures no longer drain the instance or block instance registration.
* EKS (4.0.105.0)
	* Deprecate EncryptionConfig resources field. Amazon EKS encrypts all Kubernetes API data with envelope encryption by default for clusters running Kubernetes version 1.28 or higher, so this field no longer affects which resources are encrypted.
* ElasticLoadBalancingV2 (4.0.101.8)
	* This release adds support for sending TCP resets for Gateway Load Balancer when a flow's idle timeout expires, or when a target becomes unhealthy or is deregistered. This adds updates the CLI documentation.
* Evs (4.0.102.0)
	* Amazon EVS now allows users to set, update, and retrieve values for parameters that apply across all EVS Environments in their account at a regional level, such as the VCF License portability core count.
* GuardDuty (4.0.105.0)
	* Adding support for Sequence Activities in GuardDuty Findings
* SocialMessaging (4.0.102.0)
	* Adding support for WhatsApp Flows with endpoints.
* StepFunctions (4.0.100.12)
	* Updates Step Functions API documentation around CloudTrail, Execution name reuse and sort order of ListExecutions API
* TranscribeService (4.0.101.0)
	* Amazon Transcribe now supports specifying up to 29 PII entity types in the ContentRedaction configuration of a StartTranscriptionJob request, allowing all supported entity types to be redacted in a single batch transcription job.
* Transfer (4.0.101.0)
	* AWS Transfer Family SFTP Connectors now support specifying an ordered list of AWS Secrets Manager version stages for secret retrieval. This enables seamless credential rotation workflows where external partners may take time to update their systems with new credentials.
* Core 4.0.102.2
	* Fixed `SigV4SigningHandler` producing an invalid signature for requests carrying a multi-value header. The values were joined with `,` when building the string-to-sign, but `HttpClient` sends them on the wire joined with `, ` (comma + space); they are now joined with `, ` to match, so the service-computed signature matches. Fixes #4493.

### 4.0.326.0 (2026-09-02 18:14 UTC)
* AppIntegrationsService (4.0.101.0)
	* This release adds a force parameter to DeleteApplication and a ConflictException to UpdateApplication, letting customers delete applications with existing associations in one call and get a clear error when an update conflicts with the application's current state.
* BedrockAgentCore (4.0.109.0)
	* Batch evaluation now supports up to 10 CloudWatch log groups per CloudWatchLogsSource
* EC2 (4.0.116.0)
	* This release adds support to retain interruptible Capacity Reservations in an active state when all capacity is reclaimed.
* MediaLive (4.0.104.0)
	* AWS Elemental MediaLive now supports AB forensic video watermarking
* Mgn (4.0.101.0)
	* AWS Transform for migrations adds a second network migration option - apply your source security posture to existing VPCs. Upload a source network file with firewall rules, tag the in-scope VPCs, and AWS Transform matches source subnets to them by CIDR and generates the security groups.
* MWAA (4.0.101.0)
	* Enabled customers to clear optional S3 paths (plugins, requirements, and startup script) for their Amazon MWAA environments by accepting empty strings for the associated fields in UpdateEnvironment requests.
* Odb (4.0.103.0)
	* Adds the ListFlexComponents API for listing the flex components available for a given DB system shape.
* SageMaker (4.0.113.0)
	* Amazon SageMaker Feature Store now supports the Standard V2 online store type, which enables feature-level writes to feature groups. You can select Standard V2 when creating a feature group, and update the storage type of an existing feature group via UpdateFeatureGroup.
* SageMakerFeatureStoreRuntime (4.0.101.0)
	* Amazon SageMaker Feature Store now supports the UpdateRecord API, enabling partial updates to individual feature values in an existing Online Store record without rewriting the entire record. This reduces write payloads and latency for high-frequency feature-level writes .

### 4.0.325.0 (2026-09-01 18:18 UTC)
* BedrockAgentCoreControl (4.0.113.0)
	* Online evaluation configurations now support up to 25 evaluators. CloudWatch Logs data sources for online evaluation now support up to 10 log groups.
* EC2 (4.0.115.0)
	* Update UserData and UploadPolicy shapes to use SecureBlob
* GuardDuty (4.0.104.0)
	* Amazon GuardDuty now supports custom detection rules, including APIs to manage rule associations and organization-level configurations.
* IoTSiteWise (4.0.102.0)
	* AWS IoT SiteWise Scenario Discovery now supports mounting Amazon S3 data directly into pipeline task containers via S3 Access Points, and configuring additional ephemeral storage per task. Mount configurations can be overridden at execution time. See the API guide for details.
* Kinesis (4.0.103.0)
	* Amazon Kinesis Data Streams now supports a dry run feature for data-plane APIs to validate the permissions and request parameters. If all checks complete successfully, the API returns a 'DryRunOperationException', confirming the request would have succeeded without the 'DryRun' parameter.
* Lambda (4.0.107.0)
	* AWS Lambda now provides configurable control over S3 direct access, allowing you to explicitly enable or disable how functions stream file reads directly from S3 buckets. This gives you flexibility to tune data access behavior based on your workload requirements, independent of memory size.
* Lightsail (4.0.101.0)
	* This release adds support for the Amazon Lightsail GetProfile API, which returns the profile for the specified account.
* MarketplaceAgreement (4.0.102.0)
	* This release adds renewal support for AWS Marketplace private offers. Agreements report whether they renew and, if not, why. Renewal terms add price increases, renewal limits, renewal decision deadlines, and payment schedule templates. SearchAgreements adds filters.
* MarketplaceDiscovery (4.0.102.0)
	* GetOfferTerms now returns renewalTerm for offers with pre-authorized renewals, exposing maxRenewals, lockoutPeriod, adjustmentDeadline, priceIncrease (fixed percentage or percentage range), and termTemplates (renewal payment schedules). Enables buyers to view renewal pricing and terms.
* MediaConvert (4.0.103.0)
	* Adds support for AAC passthrough. Adds ManifestCues option to support HLS manifest Cue marker passthrough. Adds playback device compatibility mode for DASH H.265 outputs. Adds TTML caption styling options. Adds interlace mode support for XAVC HD Intra CBG profile.
* SimpleEmailV2 (4.0.104.0)
	* Added support for managing SMIME signing certificates for email identities, including associating, listing, and disassociating certificates. Added the UpdateConfigurationSet operation to configure message security options such as signing scheme.
* TaxSettings (4.0.101.0)
	* France and Monaco Additional Info changes

### 4.0.324.0 (2026-08-31 22:16 UTC)
* AgentRegistry (4.0.102.0)
	* Release HTTP and AGUI descriptors to the dataplane model

### 4.0.323.0 (2026-08-31 18:20 UTC)
* AgentRegistry (4.0.101.0)
	* AWS Agent Registry becomes Generally Available
* AgentRegistryControl (4.0.101.0)
	* AWS Agent Registry becomes Generally Available
* AWSSupport (4.0.101.0)
	* AWS Support now allows up to 10 attachments (150 MB each) per case correspondence, up from 3 at 5 MB. Customers can share large diagnostic logs, heap dumps, and packet captures directly in cases to reduce back-and-forth and speed up resolution. Available in US East, US West, and Europe (Ireland).
* Batch (4.0.102.2)
	* Batch is now generated from its Smithy model. There are no changes to the public API.
* Connect (4.0.113.0)
	* Added support for global routing on Amazon Connect Global Resiliency instances. New APIs GetCrossRegionRouting and UpdateCrossRegionRouting allow you to view and control cross-region contact routing between linked instances, so both Regions are active at all times.
* ControlTower (4.0.100.12)
	* Updated the descriptions for the AWS Control Tower ListEnabledControls API parameters to make them more accurate and intuitive.
* CustomerProfiles (4.0.102.0)
	* This release introduces new APIs for segment membership events allowing segment definition membership events to be exported to a kinesis stream for downstream processing. Additionally, includes new calculated attribute statistic and 2 new segment dimension types.
* DevOpsAgent (4.0.103.0)
	* Adds support for Slack bidirectional communication configuration in AWS DevOps Agent agent spaces.
* KafkaConnect (4.0.101.0)
	* Amazon MSK Connect now supports restarting newly created connectors via the asynchronous RestartConnector API. Restart all tasks or only failed tasks, while preserving configuration and committed offsets. This returns a connector operation ARN that you can track with DescribeConnectorOperation.
* Kinesis (4.0.102.0)
	* Adds support for data delivery to Amazon S3 Tables (Apache Iceberg) and general purpose Amazon S3 buckets with new CreateChannel, UpdateChannel, DeleteChannel, DescribeChannel, and ListChannels APIs for Amazon Kinesis Data Streams.
* MediaConnect (4.0.101.4)
	* MediaConnect is now generated from its Smithy model. There are no changes to the public API.
* PinpointSMSVoiceV2 (4.0.101.0)
	* AWS End User Messaging SMS now returns ConditionalBehavior on DescribeRegistrationFieldDefinitions, allowing you to programmatically discover which registration fields are required, optional, or disallowed based on the values of other fields in the same form.
* QuickSight (4.0.108.0)
	* This release adds support for managing apps in Amazon QuickSight with ListApps, SearchApps, DescribeApp, DescribeAppPermissions, UpdateAppPermissions, and DeleteApp
* SageMaker (4.0.112.0)
	* Amazon SageMaker Batch Transform now supports G6e instances, powered by NVIDIA L40S Tensor Core GPUs. G6e instances are the most cost-efficient GPU instances for deploying generative AI models and the highest-performance GPU instances for spatial computing workloads.
* WorkspacesInstances (4.0.102.0)
	* Amazon WorkSpaces Core managed instances now support nested virtualization. Customers can enable nested virtualization with supported instance types at launch via CpuOptions.NestedVirtualization in CreateWorkspaceInstance to run hypervisors and virtual machines inside their WorkSpaces Instance.

### 4.0.322.0 (2026-08-28 18:24 UTC)
* BedrockAgent (4.0.101.0)
	* Adds an optional syncSchedule field to CreateDataSource and UpdateDataSource for Managed Knowledge Bases data source connectors, so a data source can sync automatically on a daily, weekly, or monthly schedule.
* BedrockAgentCore (4.0.108.0)
	* AgentCore Memory now supports direct ingestion into long-term memory via IngestData API
* CognitoIdentityProvider (4.0.105.0)
	* Adds two new operations - GetClientToken which allows M2M auth through the SDK, and DescribeTermsByClient to find which Terms are associated with a user-pool client without knowing the Terms resource id.
* ECS (4.0.103.0)
	* Amazon Elastic Container Service - This release adds support for early success criteria on ECS rolling deployments, letting deployment complete once a configurable percentage of tasks are healthy, with configurable BLOCKING (required) or DEFERRED (asynchronous) cleanup of previous service revisions.
* HealthLake (4.0.103.0)
	* New HealthLake API, RestoreFHIRDatastore, providing the capability to restore active datastores to a point in time within the last 30 days or recover a deleted datastore from the delete snapshot.
* PartnerCentralSelling (4.0.103.0)
	* Releasing PARC, new APN Program that lets sellers add solftware revenue details to aws opportunity summary

### 4.0.321.0 (2026-08-27 19:01 UTC)
* ApiGatewayManagementApi (4.0.100.12)
	* ApiGatewayManagementApi is now generated from its Smithy model. There are no changes to the public API.
* CloudWatchLogs (4.0.104.0)
	* Added resultCount to QueryStatistics in GetQueryResults. This field returns the total number of output rows in the final result set, helping customers programmatically determine whether a query produced results after all operations including post-aggregation filters.
* CodeDeploy (4.0.101.0)
	* Added a deploymentMode parameter to CreateDeployment. Set it to RESTART to restart an EC2 and on-premises fleet, using the last successful revision, honoring Deployment Configuration.
* CognitoIdentityProvider (4.0.104.0)
	* Adds the AdminDeleteSoftwareToken API operation, enabling administrators to remove a user's registered TOTP (software token) MFA configuration from a user pool.
* DataZone (4.0.105.0)
	* Add cascadeDelete to DeleteDomain. When specified, DataZone recursively deletes all projects, environments, subscriptions, and their underlying AWS resources before removing the domain. Deletion progress is reported via deleteProgress and resource failures via failureReasons on GetDomain.
* EC2 (4.0.114.0)
	* EC2 allows AMI owners to define compatible instance types on their AMIs, blocking RunInstances calls automatically for launches on non-permitted instance types.
* LambdaMicrovms (4.0.101.0)
	* Added InsufficientCapacityException to RunMicrovm for capacity-related failures. Added lifecycle status field (AVAILABLE, DEPRECATED) to ListManagedMicrovmImageVersions. Added ConflictException to CreateMicrovmAuthToken and CreateMicrovmShellAuthToken for unregistered MicroVMs.
* OpenSearchService (4.0.102.10)
	* Updating SDK and CLI documentation for AttachDataSource API.
* RDS (4.0.105.0)
	* Adding support for the full snapshot size, in bytes, of DB instance snapshots.

### 4.0.320.0 (2026-08-26 18:37 UTC)
* DevOpsAgent (4.0.102.0)
	* AWS DevOps Agent now supports trigger filter groups for Release Readiness Review, letting you control when the capability auto-triggers based on webhook events and target branches.
* EC2 (4.0.113.0)
	* Adds deleting state to possible VPC States.
* LicenseManagerUserSubscriptions (4.0.101.0)
	* Released support for License Expiry field in ListProductSubscriptions API
* NetworkFirewall (4.0.105.0)
	* Adding new status enum for Firewalls.
* SageMaker (4.0.111.0)
	* Amazon SageMaker AI now supports ml.g7 instances for model optimization. You can now run model optimization jobs on ml.g7 instances, in supported AWS Regions.

### 4.0.319.0 (2026-08-25 19:29 UTC)
* AutoScaling (4.0.104.0)
	* Adds support for Distribution Segments in mixed instances policies, providing ordered prioritization across On-Demand Capacity Reservations, Capacity Blocks, interruptible Capacity Reservations, and On-Demand capacity.
* AWSMarketplaceMetering (4.0.100.14)
	* Updated documentation to clarify duplicate-billing prevention and BatchMeterUsage retry guidance
* DevOpsAgent (4.0.101.0)
	* Adds the UpdateApprovalAction API for resolving agent action approvals in AWS DevOps Agent agent spaces.
* EC2 (4.0.112.0)
	* Fleet feature to support Capacity Reservation Resource Groups with Amazon EC2 Capacity Blocks and interruptible Capacity Reservations
* EKS (4.0.104.0)
	* This feature would give customers the ability to tune TerminatedPodGcThreshold configuration in an Amazon EKS cluster.
* Evs (4.0.101.0)
	* EVS now supports i7i.metal-48xl EC2 bare metal instance type, delivering high random IOPS performance with real-time latency, ideal for IO intensive and latency-sensitive workloads such as transactional databases, real-time analytics, and AI ML pre-processing.
* IAMToolbox (4.0.100.0)
	* AWS Identity and Access Management (IAM) announces access troubleshooter, helping you debug access denied errors faster. Supported error messages now include an identifier you can use to retrieve detailed evaluations of the policies considered and their results. Preview in US East (N. Virginia).
* IoT (4.0.101.0)
	* As part of this release, we are extending capability of AWS IoT Rules Engine to support IoT InfluxDB Action. The IoT InfluxDB action lets customers send messages from IoT sensors and applications to InfluxDB.

### 4.0.318.0 (2026-08-24 18:25 UTC)
* Batch (4.0.102.1)
	* Doc Update, Add note that UpdatePolicy applies only to EC2 managed compute environments
* Bedrock (4.0.101.0)
	* Adds support for specifying an inference profile ID or ARN, or an application inference profile ARN as the target model in CreateAdvancedPromptOptimizationJob.
* CloudTrailData (4.0.100.13)
	* Minor update to the generated code. There are no changes to the public API.
* Connect (4.0.112.0)
	* This release adds the ExtractedInformation segment to the ListRealtimeContactAnalysisSegmentsV2 API, enabling customers to retrieve information extracted from real-time contact analysis.
* ConnectContactLens (4.0.101.0)
	* This release adds the ExtractedInformation segment to the ListRealtimeContactAnalysisSegments API, enabling customers to retrieve information extracted from real-time contact analysis.
* DSQL (4.0.103.0)
	* Corrected the validation pattern on the ServiceName response field in the GetVpcEndpointServiceName API to match the values Amazon Aurora DSQL actually returns.
	* Internal refactor of the DSQL auth token generator to build its presigned token via the public `Amazon.Runtime.Signing.AWSSigV4Signer` facade. Token output is unchanged. The .NET Framework target now references `System.Net.Http`.
* EKSAuth (4.0.101.5)
	* Minor update to the generated code. There are no changes to the public API.
* ElementalInference (4.0.104.0)
	* Added support for the GetFixture API, enabling customers to retrieve the details of a fixture from its fixture ID, and added the access role ARN to the CreateFeed, GetFeed, and UpdateFeed responses.
* Kafka (4.0.103.0)
	* Amazon MSK Replicator now supports OAuth authentication when connecting to external Apache Kafka clusters, enabling customers to replicate data from clusters that require OAuth for client authentication. This new capability is supported in all AWS Regions where MSK Express brokers are available.
* KinesisVideoWebRTCStorage (4.0.100.12)
	* Minor update to the generated code. There are no changes to the public API.
	* Fix `seealso` links to API reference docs in generated service client
* LaunchWizard (4.0.101.0)
	* Added accountConstraints and patternType to GetWorkload, ListWorkloads, GetWorkloadDeploymentPattern and ListWorkloadDeploymentPatterns for Launch Wizard
* MarketplaceReporting (4.0.100.12)
	* Minor update to the generated code. There are no changes to the public API.
	* Fix `seealso` links to API reference docs in generated service client
* RDS (4.0.104.4)
	* Internal refactor of the RDS IAM auth token generator to build its presigned token via the public `Amazon.Runtime.Signing.AWSSigV4Signer` facade. Token output is unchanged. The .NET Framework target now references `System.Net.Http`.
* SecurityAgent (4.0.105.0)
	* Adding private and self-signed certificate configuration support for penetration tests
* SimpleDBv2 (4.0.100.12)
	* Minor update to the generated code. There are no changes to the public API.
	* Fix `seealso` links to API reference docs in generated service client
* SSO (4.0.100.13)
	* Minor update to the generated code. There are no changes to the public API.
	* Fix `seealso` links to API reference docs in generated service client
* SSOOIDC (4.0.100.12)
	* Minor update to the generated code. There are no changes to the public API.
	* Fix `seealso` links to API reference docs in generated service client
* SupportApp (4.0.100.13)
	* Minor update to the generated code. There are no changes to the public API.
	* Fix `seealso` links to API reference docs in generated service client
* TimestreamInfluxDB (4.0.103.0)
	* Service-managed parameter groups now only apply optimized defaults to DB Clusters automatically. New field effectiveDbParameterGroupIdentifier surfaces the parameter group actually applied.
* Uxc (4.0.100.12)
	* Minor update to the generated code. There are no changes to the public API.
* Core 4.0.102.1
	* Centralize `AwsQueryCompatible` error-header parsing into a shared helper (`AwsQueryCompatibleErrorHandler`) used by generated service unmarshallers
	* All service and extension packages updated to require new Core

### 4.0.317.0 (2026-08-21 18:32 UTC)
* Backup (4.0.101.4)
	* Updating CLI Docs for Backup Audit Manager List Job Summaries APIs.
* BedrockAgentCore (4.0.107.0)
	* Increase spans count from 1k to 20k
* BedrockAgentCoreControl (4.0.112.0)
	* Update Dataset schema to THIRDPARTYEVALUATIONV1
* CloudWatch (4.0.104.0)
	* Allows customers to specify an initial warm up period to wait for metrics to arrive when creating metric or log alarms
* DeviceFarm (4.0.102.0)
	* Added support to CreateRemoveAccessSession for selecting a server version on the mobile WebDriver endpoint.
* Kinesis (4.0.101.0)
	* Generate account endpoint for Kinesis Data Streams requests when the account ID is available
* MarketplaceReporting (4.0.100.11)
	* MarketplaceReporting is now generated from its Smithy model. There are no changes to the public API.
* SSO (4.0.100.12)
	* Removed the Content-Type header from requests that do not have a request body.
* SSOOIDC (4.0.100.11)
	* SSOOIDC is now generated from its Smithy model. There are no changes to the public API.
* SupportApp (4.0.100.12)
	* Removed the Content-Type header from requests that do not have a request body.
* Uxc (4.0.100.11)
	* Uxc is now generated from its Smithy model. There are no changes to the public API.
* WAFV2 (4.0.101.5)
	* DataProtectionConfig field Key Documentation Update
* Extensions.CloudFront.Signers (4.0.101.0)
	* Added ICloudFrontSigner and DelegateCloudFrontSigner, plus overloads of AmazonCloudFrontUrlSigner.SignUrl/GetCustomSignedURL and AmazonCloudFrontCookieSigner.GetCookiesForCustomPolicy that accept an ICloudFrontSigner, so policies can be signed with AWS KMS or another external signer (RSA or ECDSA P-256) without holding the private key in the process.

### 4.0.316.0 (2026-08-20 18:19 UTC)
* Amplify (4.0.102.0)
	* Increased the maximum allowed length from 255 to 4,096 characters to support longer access tokens.
* ARCRegionswitch (4.0.102.0)
	* Adds support for Rds switchover read replica for Oracle databases in Region switch plans
* Batch (4.0.102.0)
	* AWS Batch now supports a new compute environment type that provides fully managed EC2 capacity with broader compute flexibility than Fargate, including GPU instances, bare metal, and specific instance type selection, without infrastructure management overhead.
* CloudFront (4.0.101.0)
	* Added SigV4a as a supported signing protocol for Origin Access Control (OAC), enabling CloudFront to sign requests to Amazon S3 Multi-Region Access Point (S3-MRAP) origins.
* CloudTrailData (4.0.100.12)
	* Add @httpHeader unmarshalling for response and error (exception) members in the Smithy generator
* DirectConnect (4.0.102.0)
	* This release adds custom route prefix pool allocations for Direct Connect. You can set IPv4 and IPv6 route prefix counts on private and transit virtual interfaces, and view pool size and unallocated counts on connections and LAGs, plus direct connect gateway attachment prefix allocation totals.
* EC2 (4.0.111.0)
	* EC2 marks UEFI instance metadata field as sensitive.
* EKSAuth (4.0.101.4)
	* Add @httpHeader unmarshalling for response and error (exception) members in the Smithy generator
* KinesisVideoWebRTCStorage (4.0.100.11)
	* Add @httpHeader unmarshalling for response and error (exception) members in the Smithy generator
* Lambda (4.0.106.0)
	* Adds support for full JSON resource-based policies, enabling customers to create, retrieve, update, and delete function resource policies as complete JSON documents.
* PricingPlanManager (4.0.100.3)
	* Documentation update for the CreateSubscription API to correct the default value of the approval mode parameter. The default value for paid subscriptions is MANUAL, not IMMEDIATE as previously documented. The default value remains IMMEDIATE for FREE tier subscriptions.
* SageMaker (4.0.110.0)
	* Added IAM Identity Center (IdC) support to CreatePartnerApp and UpdatePartnerApp APIs. Added Customer Managed Key (CMK) support to CreateMlflowApp and DescribeMlflowApp.
* SimpleDBv2 (4.0.100.11)
	* Add @httpHeader unmarshalling for response and error (exception) members in the Smithy generator
* SimpleEmailV2 (4.0.103.0)
	* Amazon SES now supports per-message tracking overrides. You can use the new ConfigurationOverrides parameter in SendEmail and SendBulkEmail to enable or disable open and click tracking for individual messages without changing your account-level or configuration set settings.
* SSO (4.0.100.11)
	* Add @httpHeader unmarshalling for response and error (exception) members in the Smithy generator
* SupportApp (4.0.100.11)
	* SupportApp is now generated from its Smithy model. There are no changes to the public API.
* Extensions.CrtIntegration (4.0.100.10)
	* The SigV4a (CRT) signer now honors the per-client DisableClockSkewCorrection setting when resolving the request signing time, matching the SigV4 signer.
* Extensions.NETCore.Setup (4.0.101.0)
	* Added support for the DisableClockSkewCorrection client configuration option, including binding from IConfiguration and the configuration schema.
* Core 4.0.102.0
	* Added the DisableClockSkewCorrection client configuration option to disable clock skew correction per client, resolved in order of precedence from the programmatic client configuration, the AWS_DISABLE_CLOCK_SKEW_CORRECTION environment variable, and the disable_clock_skew_correction shared config profile setting. The global AWSConfigs.CorrectForClockSkew switch continues to be honored.
	* Clock skew errors are retried only when the absolute computed skew exceeds a 4-minute detection threshold, and clock skew retries now consume retry quota and count toward the maximum number of attempts.
	* Implemented the Clock Skew Correction specification. Client skew is now measured from the response Date header using an NTP-style midpoint calculation and recorded from every response, with guards that discard the measurement when the request took longer than 15 minutes or the response was served from a cache (Age header present).
	* The standalone AWSSigV4Signer now honors the DisableClockSkewCorrection configuration when resolving the signing timestamp.
	* All service and extension packages updated to require new Core

### 4.0.315.0 (2026-08-19 18:47 UTC)
* AccountAccess (4.0.101.0)
	* Adds throttling exceptions to operation outputs that were previously inconsistent with other operations.
* Batch (4.0.101.0)
	* AWS Batch now supports managing CloudWatch Container Insights on compute environments via CreateComputeEnvironment and UpdateComputeEnvironment.
* BedrockAgentCore (4.0.106.0)
	* AgentCore Memory now supports Flexible Namespaces and Non-Conversational Payloads in CreateEvent API
* BedrockAgentCoreControl (4.0.111.0)
	* AgentCore Memory now supports Flexible Namespaces
* EKS (4.0.103.0)
	* Adds support for EKS cluster certificate authorities (CA)
* MediaLive (4.0.103.0)
	* AWS Elemental MediaLive now supports video cropping and output positioning. Use cropRectangle and outputPositionRectangle to position the encoded video within the output frame, with the surrounding area filled with black.
* Redshift (4.0.102.0)
	* Amazon Redshift enhanced System Table retention that allows customers to store their system table data directly in S3 Tables in customer's account instead of Redshift Managed Storage
* RedshiftServerless (4.0.102.0)
	* Amazon Redshift Enhanced System Table Retention that allows customers to store their system table data directly in S3 Tables in customer's account instead of Redshift Managed Storage
* SimpleDBv2 (4.0.100.10)
	* SimpleDBv2 is now generated from its Smithy model. There are no changes to the public API.
* SSO (4.0.100.10)
	* SSO is now generated from its Smithy model. There are no changes to the public API.
* SupportApp (4.0.100.10)
	* SupportApp is now generated from its Smithy model. There are no changes to the public API.
* VPCLattice (4.0.101.0)
	* Amazon VPC Lattice now supports modification of private DNS options on Service Network VPC Associations

### 4.0.314.0 (2026-08-18 18:21 UTC)
* Batch (4.0.100.9)
	* Update AWS Batch documentation with newer Fargate Supported configurations, notes, and fix broken Docker link re-directs.
* EC2 (4.0.110.2)
	* Doc release for CreateImage support for instances with local snapshots in Outpost
* EntityResolution (4.0.102.0)
	* Added ResourceNotFoundException to DeleteSchemaMapping, DeleteMatchingWorkflow, DeleteIdMappingWorkflow, and DeleteIdNamespace. These operations now return a 404 ResourceNotFoundException (previously a 200 Success) when the target resource does not exist.
* MarketplaceCatalog (4.0.103.0)
	* Introducing two new APIs, DescribeAssessment and ListAssessments. These APIs expose validation issues on Marketplace resources. The validation issues are exposed via a newly created resource called Assessment.
* MediaLive (4.0.102.0)
	* AWS Elemental MediaLive now supports SCTE-35 marker passthrough without IDR frame insertion for CMAF Ingest, MediaPackage V2, and transport stream outputs.
* Outposts (4.0.103.0)
	* AWS Outposts now supports VPC Endpoint configuration in CreatePrivateConnectivityConfig, enabling scoped private connectivity with provisioning role creation for secure outpost installations
* WorkSpaces (4.0.102.0)
	* Amazon WorkSpaces now supports nested virtualization, allowing you to run hypervisors and virtualization-based workloads within your WorkSpaces. You can enable or disable nested virtualization when creating a WorkSpace or by modifying an existing WorkSpace's properties.
* Core 4.0.101.1
	* Update `RegionEndpoint.GetBySystemName` to validate the provided region system name is a valid host label
	* All service and extension packages updated to require new Core

### 4.0.313.0 (2026-08-17 19:35 UTC)
* BedrockAgentCoreControl (4.0.110.0)
	* Adds implementations of third-party evaluators, both managed-as-a-service and as templates within custom evaluators.
* BedrockAgentRuntime (4.0.102.0)
	* AgenticRetrieveStream API now supports Amazon Bedrock AgentCore Memory. Use the new memoryConfiguration parameter to continue a session from short-term memory and retrieve from long-term memory.
* Connect (4.0.111.0)
	* This release adds new APIs to create, describe, update, delete, and list extraction definitions, enabling customers to manage lifecycle of extraction definition resources. Additionally, this release adds new event sources for Rules related to ACW and new action to Extract Information.
* Drs (4.0.102.0)
	* AWS Elastic Disaster Recovery (AWS DRS) now offers Recovery Plans to recover multi-server applications in the right order in one action. Define the launch sequence once, with ordered steps and wait times, and DRS runs it automatically. Validate with non-disruptive drills and monitor in real time.
* DynamoDBv2 (4.0.103.2)
	* Fix regression for null `ExpressionAttributeNames` in document model
* ECR (4.0.101.0)
	* Documentation update for the ECR PutReplicationConfiguration API to increase the replication rule limit from 10 to 25
* GeoMaps (4.0.101.0)
	* Amazon Location Service now supports POI density and category filtering on dynamic maps. The GetStyleDescriptor API adds two optional parameters. PoiDensity (Off to VeryDense) controls POI volume, and PoiCategories filters by up to nine categories. Available on HERE and Grab map styles.
* Organizations (4.0.101.0)
	* Add new Transfer Responsibility error codes and document related CloudTrail events for accepting and terminating a Transfer Responsibility.

### 4.0.312.0 (2026-08-14 18:17 UTC)
* BedrockAgentCore (4.0.105.0)
	* Add support for the Machine Payments Protocol (MPP) and x402 upto scheme payments protocol in Amazon Bedrock AgentCore Payments. Customers can now pay for MPP-gated resources and also pay services which requires upto scheme in x402
* BedrockAgentCoreControl (4.0.109.0)
	* Adds AgentCore Payments support for CMK, Marketplace Subscriptions and QuickCreate
* BedrockAgentRuntime (4.0.101.0)
	* Adds CheckIngestedDocumentAcl and GetIngestedDocumentAcl APIs to Amazon Bedrock Knowledge Bases. Customers can verify user access to documents based on ingested ACLs and retrieve full ACL details including allow and deny entries, enabling validation of ACL ingestion without test retrievals.
* Glue (4.0.104.0)
	* Added support for associating glossary terms with iterable form items, such as table columns.
* MWAAServerless (4.0.101.0)
	* Adds support for Consuming code for MWAA Serverless
* ObservabilityAdmin (4.0.104.0)
	* CloudWatch Logs centralization rules now support tag propagation. You can configure a TagPropagationConfiguration on your centralization rule to automatically sync resource tags from source to destination log groups, with configurable conflict resolution strategies.
* Redshift (4.0.101.4)
	* Amazon Redshift now unlocks a locked admin user account and resets the failed-login counter when you update the admin password using the ModifyCluster API. This option is available only when account lockout security is enabled.
* RedshiftServerless (4.0.101.6)
	* Amazon Redshift now unlocks a locked admin user account and resets the failed-login counter when you update the admin password using the UpdateNamespace API. This option is available only when account lockout security is enabled.
* SageMaker (4.0.109.0)
	* Release support for g7.2xlarge, g7.4xlarge, g7.8xlarge, g7.12xlarge, g7.24xlarge, and g7.48xlarge instance types for SageMaker HyperPod
* Extensions.Bedrock.MEAI (Removed)
	* The AWSSDK.Extensions.Bedrock.MEAI extension has been renamed to `AWS.Bedrock.MEAI` and moved to the [AI Integrations on AWS for .NET](https://github.com/aws/aws-dotnet-ai) repository.

### 4.0.311.0 (2026-08-13 18:13 UTC)
* AutoScaling (4.0.103.0)
	* Amazon EC2 Auto Scaling now supports terminating multiple instances in a single TerminateInstanceInAutoScalingGroup call via the new InstanceIds parameter, returning an Activities list. LaunchInstances now returns IdempotentCallInProgressFault for duplicate client tokens.
* CertificateManager (4.0.102.0)
	* This change allows customers to update their existing email-validated certificates to use the DNS validation method.
* CleanRooms (4.0.104.0)
	* This release adds support for minimum aggregation thresholds and comparison controls to the Custom analysis rule type.
* CloudTrailData (4.0.100.10)
	* Add missing trait to service Smithy model. There are no changes to the public API.
* CodeCommit (4.0.101.0)
	* Added the GetBlobDifferences API operation, which returns line-level diffs between two blob versions without requiring a local clone. Returns structured hunks with context, additions, and deletions. Supports pagination for large diffs.
* Connect (4.0.110.0)
	* Adds the StartAssistantContact API to start chat contacts handled by an AI agent. Adds SegmentAttributes to StartWebRTCContact, and corrects its error response to now receive AccessDeniedException (previously returned as an internal server error due to a missing error declaration).
* EKSAuth (4.0.101.2)
	* EKSAuth is now generated from its Smithy model. There are no changes to the public API.
* KinesisVideoWebRTCStorage (4.0.100.9)
	* KinesisVideoWebRTCStorage is now generated from its Smithy model. There are no changes to the public API.
* SecurityAgent (4.0.104.0)
	* Add support for setting a maximum task-hour budget cap on penetration tests and code reviews, and for revalidating previously reported findings via a new REVALIDATION job type.

### 4.0.310.0 (2026-08-12 18:15 UTC)
* DSQL (4.0.102.0)
	* Improved validation of Kinesis stream ARN format to ensure only valid ARN characters are accepted
* Glue (4.0.103.2)
	* Documentation updates for materialized views APIs.
* IdentityManagement (4.0.103.0)
	* Introduced role manager, an IAM capability that automatically sets up the IAM roles your AWS services need. When you set up a supported service in the console, role manager creates a role for you or reuses an existing one from an AWS-managed template.
* MediaConnect (4.0.101.0)
	* AWS MediaConnect now supports tuning the internal recovery latency between Router Inputs and Outputs to prioritize stream quality versus end-to-end latency.
* Odb (4.0.102.0)
	* Adds support for Oracle Exadata on Exascale Infrastructure (ExaDB-XS) resources including storage vaults and VM clusters.
* QuickSight (4.0.107.0)
	* Added APIs for DLP with Microsoft Purview (manage configs with label enforcement across Spaces, Chat, Knowledge Bases), Approval Workflows (CRUD for policies on asset sharing for Agents, Knowledge Bases, Spaces), and Limits Management (limit profiles for index storage and agent hours per user).
* WellArchitected (4.0.101.0)
	* This change releases the Well-Architected Agent, a generative AI service that analyzes a customer's AWS environment and delivers personalized, prioritized recommendations across cost, security, performance, and resilience.

### 4.0.309.0 (2026-08-11 18:18 UTC)
* AccountAccess (4.0.100.0)
	* Adds SDK support for AWS IAM account access manager, a feature that enables mapping of IAM roles to the users and groups in AWS IAM Identity Center.
* BedrockAgentCore (4.0.104.0)
	* Adding online eval arn as input for recommendation API
* CleanRooms (4.0.103.0)
	* Adds support for exporting redacted query execution logs in AWS Clean Rooms
* CloudDirectory (4.0.100.8)
	* Added an end-of-support notice to Amazon Cloud Directory public CLI reference documentation.
* Connect (4.0.109.0)
	* Seven new APIs for managing custom metrics, including create, describe, update, and delete. Using Custom Metrics, customers of Amazon Connect Customer can tailor analytics dashboards to their needs by applying custom thresholds, filters, and calculations to one or more out of the box measurements.
* DataZone (4.0.104.0)
	* GetSubscriptionGrant now returns materialized asset scope name for mapping Lake Formation data cell filters or Redshift views to subscription grants.
* EKS (4.0.102.0)
	* This feature would give customers the ability to selectively tune certain configurations of Kubernetes control plane components in an Amazon EKS cluster.
* Organizations (4.0.100.10)
	* Documentation update for AWS Organizations that clarifies valid input values for the HandshakePartyType parameter in the InviteAccountToOrganization. API ORGANIZATION is valid in responses only. valid input values are ACCOUNT and EMAIL
* Textract (4.0.100.8)
	* Amazon A2I entered maintenance mode in July 2026 and now rejects StartHumanLoop requests from accounts that it does not recognize as existing customers. This update adds a corresponding note to the HumanLoopConfig parameter documentation so that the API Reference and SDK docs explain this behavior.
* Core 4.0.101.0
	* Added `IRequest.PrecomputedContentSha256`, a caller-supplied body hash that `AWS4Signer` uses verbatim (when payload signing is enabled) in place of reading the request body.
	* Added `SigV4SigningHandler`, a `System.Net.Http.DelegatingHandler` in the `Amazon.Runtime.Signing` namespace that SigV4-signs each outbound request. Install it on an `HttpClient` (directly or via `IHttpClientFactory`) to sign requests transparently. It is a thin layer over the standalone `AWSSigV4Signer` facade, resolves credentials on every send, and supports per-request region/service/payload-signing overrides via `HttpRequestMessage.Options`.
	* Added a public standalone SigV4 request signing API in the `Amazon.Runtime.Signing` namespace (`AWSSigV4Signer` with `Sign`/`SignAsync` for header signing and `Presign`/`PresignAsync` for presigned URLs, plus the `AWSSigningRequest`, `AWSSigV4Parameters`, `AWSSigningResult`, and `PresignResult` types). This lets callers sign an arbitrary HTTP request with SigV4 without constructing internal signer types.
	* Added time-accepting overloads of `AWS4Signer.SignRequest` and `AWS4PreSignedUrlSigner.SignRequest` that take an explicit `signedAt`, enabling deterministic signing. Existing overloads are unchanged and delegate to these with the previously computed default time.
	* All service and extension packages updated to require new Core

### 4.0.308.0 (2026-08-10 18:15 UTC)
* Connect (4.0.108.0)
	* Added Malay language option to use AI to automatically fill evaluation forms in Malay
* ElementalInference (4.0.103.0)
	* Added support for the SearchFixtures API and DataSourceConfiguration, enabling customers to map fixture event data onto clipping outputs for improved feature accuracy.
* MediaLive (4.0.101.0)
	* Added VirtualSourceAddress to multicast output destinations for MediaLive Anywhere channels. Specifies the source IP address for outbound multicast packets when downstream networks enforce source-IP filtering.
* SageMaker (4.0.108.0)
	* Added PREFIX AWARE routing strategy and PrefixAwareRoutingConfig to CreateEndpointConfig. Configure PrefixLength and ConcurrencyThreshold to route requests that share the same prompt prefix to the same instance.
* SageMakerRuntime (4.0.101.0)
	* Added the PrefixAwareId header to InvokeEndpoint and InvokeEndpointWithResponseStream. This optional parameter serves as a routing hint for endpoints configured with prefix-aware routing, differentiating routing decisions for requests that share the same prompt prefix.

### 4.0.307.0 (2026-08-07 18:19 UTC)
* Amplify (4.0.101.0)
	* Increased the maximum allowed length of the oauthToken parameter in the CreateApp and UpdateApp APIs to support longer OAuth tokens issued by third-party Git providers.
* CloudTrailData (4.0.100.8)
	* CloudTrailData is now generated from its Smithy model. There are no changes to the public API.
* Connect (4.0.107.0)
	* Supports updating the task template associated with in-progress task contacts using the new UpdateContactTaskTemplate API. This enables supervisors and developers to dynamically reassign task templates without creating a new task.
* EC2 (4.0.110.0)
	* This release adds support for BGP route protection in Amazon VPC IP Address Manager (IPAM), including route discovery, RPKI route protection findings, and delegated RPKI (Internet Registry Associations, routing policy registrations, and ROA management) for BYOIP prefixes.
* HealthLake (4.0.102.0)
	* Adds provenanceEnabled to StartFHIRImportJob
* MediaPackageV2 (4.0.102.0)
	* StreamNameOutputMode - a new optional field on MediaPackageV2 OriginEndpoints that lets customers choose whether egress manifests use numeric stream indices (default) or encoder-assigned stream names from the input
* MediaTailor (4.0.104.0)
	* Added support for inserting ads via the VAST Ad Buffet standard. You can now configure MediaTailor to insert ads in sequence order using the AdSequencingMode setting in your playback configuration. Standalone ads are used as fallbacks when a sequenced ad is unavailable.
* SageMaker (4.0.107.0)
	* Amazon SageMaker adds maintenance lifecycle statuses for Notebook Instances
* SecurityAgent (4.0.103.0)
	* Added enableEmailMfa input field on Actor to enable email-based MFA during penetration tests. When enabled, a server-generated mfaForwardingAddress is returned. Set up a forwarding rule in your email provider to forward MFA emails to this address so the agent can complete email-based MFA login flows

### 4.0.306.0 (2026-08-06 18:33 UTC)
* AgentRegistry (4.0.100.0)
	* Agent Registry's Public Preview release
* AgentRegistryControl (4.0.100.0)
	* Agent Registry's Public Preview release
* AutoScaling (4.0.102.0)
	* EC2 Auto Scaling now supports being managed by other AWS services via the operator field.
* Backup (4.0.101.0)
	* AWS Backup now lets you create read-only access points for Amazon S3 recovery points, enabling you to access backup data using S3 APIs without initiating a restore.
* BedrockAgentCore (4.0.103.0)
	* Add support for capacity provider sessions in Amazon Bedrock AgentCore. Customers can now delete an active session running on a runtime instance launched through their capacity provider.
* BedrockAgentCoreControl (4.0.108.0)
	* Add support for Gateway rate limits and Runtime instances in Amazon Bedrock AgentCore. Customers can now configure rate limits scoped to control request rates, token consumption rates, and active connection rates. Customers can now create capacity providers to launch runtimes on their EC2 instances.
* CloudWatchLogs (4.0.103.0)
	* This release adds index category support to the CloudWatch Logs DescribeFieldIndexes API. Customers can filter and identify DEFAULT, CUSTOM, AUTO, and INACTIVE field indexes.
* DeviceFarm (4.0.101.0)
	* Adds support for service generated insights across runs, jobs, and tests.
* EC2 (4.0.109.0)
	* Adds a new optional IncludeLocalZones parameter to the Spot Placement Score API that defaults to false. When set to true, the Spot Placement Score API will consider the relevant Local Zones with Spot capacity when computing the Spot Placement Score.
* GameLift (4.0.102.0)
	* Adds support for C8a, C8i, C9g, M8a, M8i, and M9g EC2 instance type families for managed EC2 and container fleets. Also adds explicit anchors on most string regexes.
* Kafka (4.0.102.0)
	* MSK Clusters can now deliver authorizer logs alongside broker logs to the destinations defined by you
* MarketplaceAgreement (4.0.101.0)
	* GetAgreementTerms now returns a new term variant in AcceptedTerm, netPaymentTerm, with a paymentDuePeriod field (example "P30D").
* MarketplaceDiscovery (4.0.101.0)
	* GetOfferTerms now returns netPaymentTerm in offerTerms, specifying payment due period after invoice date. The paymentDuePeriod field uses ISO 8601 duration format (e.g., "P30D" for net 30 days). This is a backward-compatible addition. See API documentation for full structure and examples.
* MediaTailor (4.0.103.0)
	* AWS Elemental MediaTailor now supports concurrent function execution. The new Concurrent Executor function type runs multiple independent child functions in parallel within a single lifecycle hook, reducing pipeline latency to the duration of the slowest call instead of the sum of all calls.
* S3 (4.0.102.0)
	* AWS Backup now lets you create read-only access points for Amazon S3 recovery points, enabling you to access backup data using S3 APIs without initiating a restore.
* SageMaker (4.0.106.0)
	* Releases new Model Customization SequenceLength parameter for Training and g7 instance types for Training and Processing.
* SecurityHub (4.0.103.0)
	* Security Hub is adding a new public API, ListFreeTrialStatusesV2 to describe the free trial statuses of the Security Hub service and its opt-in features.
* SocialMessaging (4.0.101.0)
	* Add support for WhatsApp Conversions APIs.

### 4.0.305.0 (2026-08-05 18:19 UTC)
* ACMPCA (4.0.101.0)
	* Private Certificate Authority service now supports RSASSA-PSS signing algorithm.
* BedrockAgentCoreControl (4.0.107.0)
	* Adding support for fine-grained access control for AgentCore Memory through managed AgentCore Gateway HTTP Connectors.
* Deadline (4.0.101.0)
	* AWS Deadline Cloud now reports persistent volume costs alongside compute and license costs. Customers can view per-fleet storage costs in Usage Explorer by selecting the Usage Type grouping, helping them better understand the costs of their infrastructure.
* ECS (4.0.102.0)
	* New enum values added for Agent Connectivity issues
* Glue (4.0.103.0)
	* Added the PutDataCatalogExportConfiguration to export Glue Data Catalog metadata to systems tables stored in S3 Tables.

### 4.0.304.0 (2026-08-04 21:04 UTC)
* Connect (4.0.106.0)
	* Amazon Connect Customer now supports up to 50 attachments per email, increased from the previous limit of 10. The individual maximum attachment size limit of 20 MB and the total email size limit of 25 MB still hold true.
* DSQL (4.0.101.5)
	* UpdateCluster now checks the RemovePeerCluster permission on the specific cluster being removed, not a wildcard and docs now clarify how to set kmsEncryptionKey so the cluster uses the AWS-owned key.
* DynamoDBv2 (4.0.103.0)
	* Vector indexes are a type of index in Amazon DynamoDB that enable similarity search on vector embedding stored in your table items. Vector indexes use approximate nearest neighbor search to find items whose vectors are most similar to a query vector that you provide.
* EC2 (4.0.108.0)
	* Amazon EC2 now supports Application Status Checks, a new status check that monitors your application's health through configurable HTTP(S) paths and ports, so you can detect and automatically respond to application-level impairments.
* IdentityManagement (4.0.102.0)
	* Updating endpoint generation logic
* Inspector2 (4.0.105.0)
	* Adding Azure SBOM export capability.
* Organizations (4.0.100.9)
	* Improved accuracy of CloudTrail event documentation for AWS Organizations membership operations.
* PartnerCentralSelling (4.0.102.0)
	* Partners can now create leads with only 5 required fields and free-text values for all other fields, reducing import friction. Engagement invitations now include enrichment data (propensity scores, lead readiness) directly in the response.
* S3 (4.0.101.7)
	* Fix round-trip of empty filters for lifecycle configurations (https://github.com/aws/aws-sdk-net/issues/4480)
* SSOAdmin (4.0.102.0)
	* AWS IAM Identity Center now lets you create organization-level instances without enabling multi-account permissions. You can enable multi-account permissions during instance creation or later via console or API, which then provisions the necessary service-linked roles.
* WorkSpaces (4.0.101.0)
	* Added ClientExperiencePolicy to ClientProperties object for ModifyClientProperties and DescribeClientProperties APIs.

### 4.0.303.0 (2026-08-03 18:35 UTC)
* DirectConnect (4.0.101.0)
	* Added route visibility support for AWS Direct Connect, allowing customers to call ListVirtualInterfaceRoutes to view the BGP routes including AS path and BGP communities advertised over their virtual interfaces.
* EKSAuth (4.0.101.0)
	* Added eksNodeName, instanceId, and zone optional parameters to the AssumeRoleForPodIdentity API.
* MediaConvert (4.0.102.0)
	* Updates Kantar server URL validation to accept Fifty5Blue domain. Adds support for output to S3 Glacier Instant Retrieval.
* NetworkFirewall (4.0.104.0)
	* This launch allows customers to use Network Firewall as an explicit Proxy and protect their workloads against threat of data exfiltration.
* ObservabilityAdmin (4.0.103.0)
	* Launch CMK support for Telemetry Enablement Organization and Account Rules.
* TimestreamInfluxDB (4.0.102.0)
	* This release adds support for customer-managed backup restore, and encryption of new DbInstances and DbClusters using customer-managed KMS keys.
* WAFV2 (4.0.101.1)
	* Updated descriptions for number of PreParseTextTransformations allowed per rule statement

### 4.0.302.0 (2026-07-31 18:13 UTC)
* BedrockRuntime (4.0.101.0)
	* Added support for mid-conversation tool changes in the Amazon Bedrock Converse and ConverseStream APIs
* Billing (4.0.102.0)
	* Adds GetEnterpriseSupportChargeSummary, GetEnterpriseSupportContractDetails, and ListEnterpriseSupportLinkedAccountCharges. These APIs provide first-time programmatic access to billing data for Enterprise Support usage previously only available upon request through AWS Concierge or Support.
* CloudFormation (4.0.102.0)
	* Adding enum for sensitive property to DriftIgnoredReason
* CloudWatchLogs (4.0.102.0)
	* Amazon CloudWatch Logs now lets you create and update lookup tables directly from CloudWatch Logs query results by passing a queryId, and configure a lookup table as a scheduled query destination so it refreshes automatically with the latest query results on each run.
* ConnectCampaignsV2 (4.0.101.0)
	* Launching feature for abandonment rate pacing control for outbound campaigns.
* DataZone (4.0.103.0)
	* Adding support for enhanced Git experience in Sagemaker Unified Studio.
* ElementalInference (4.0.102.0)
	* AWS Elemental Inference now supports graphic composition on cropped video outputs, enabling branded graphics and other visual elements to be overlaid as part of the inference workflow.
* MarketplaceCatalog (4.0.102.0)
	* This release enhances the ListEntities API to support TargetAgreementId, TargetAgreementIntent, and CreatedBySource filters for the Offer entity type.
* NetworkFirewall (4.0.103.0)
	* Doc Updates for Container Attributes
* Outposts (4.0.102.0)
	* Adds the "EKS" value to the AWSServiceName enum and marks the Address field as sensitive.
* PrometheusService (4.0.102.0)
	* Amazon Managed Service for Prometheus adds support for an Amazon OpenSearch Service exporter for managed collectors.
* QuickSight (4.0.106.0)
	* Adding TopicV2 management APIs, adding possibility to use Topics in Analysis
* RDS (4.0.104.0)
	* Adds StorageOperationStatus and StorageOperationPercentProgress to DescribeDBInstances, letting you monitor RDS storage initialization and optimization progress.
* Resiliencehubv2 (4.0.102.0)
	* Adding support for new testing capability in AWS Resilience Hub.
* TranscribeStreaming (4.0.101.0)
	* This release adds a new optional TranscriptFormat parameter to the Amazon Transcribe streaming API, letting customers select spoken or written form for numeric and formatted output.

### 4.0.301.0 (2026-07-31 02:59 UTC)
* BCMPricingCalculator (4.0.102.0)
	* Removing Smithy RPC v2 CBOR support that was added in previous SDK release.
* BCMRecommendedActions (4.0.102.0)
	* Removing Smithy RPC v2 CBOR support that was added in previous SDK release.

### 4.0.300.0 (2026-07-30 18:14 UTC)
* BedrockAgentCoreControl (4.0.106.0)
	* Adds support for configuring models through the OpenResponses API for custom evaluators. CreateEvaluator and UpdateEvaluator now accept an OpenResponses model configuration for LLM-as-a-Judge evaluations.
* IdentityManagement (4.0.101.0)
	* Improved IAM Policy Simulator accuracy. Simulator now evaluates SCP conditions and resource scoping, returns explicitDeny for explicit SCP denials, and reports accurate cross-account decisions.
* Kafka (4.0.101.0)
	* Amazon MSK Express brokers now support streaming tables for Apache Iceberg, continuously materializing Apache Kafka topics as Iceberg tables in Amazon S3 Tables. Express brokers also now support data delivery to Amazon S3 general purpose buckets.
* Lambda (4.0.105.0)
	* Add Python3.15 (python3.15) and NodeJs 26 (nodejs26.x) support to AWS Lambda
* NetworkFirewall (4.0.102.0)
	* Adds UPDATING field to Container Association Status
* PricingPlanManager (4.0.100.0)
	* Adds support for Public PricingPlanManager SDK
* S3 (4.0.101.6)
	* Added `S3EventNotification.ToJson` to serialize an event notification into the documented S3 wire format that `ParseJson` can round-trip (https://github.com/aws/aws-sdk-net/issues/2124)
	* Fixed `TransferUtility` multipart download in RANGE mode failing on zero-byte objects. The initial ranged GET (`bytes=0-{partSize-1}`) returns `416 Range Not Satisfiable` for an empty object; the RANGE strategy now detects the 416, probes with a `partNumber=1` GET, and completes as an empty file, matching the PART strategy's behavior.
* SageMaker (4.0.105.0)
	* Adds support for g7 family instance types for SageMaker Studio JupyterLab and CodeEditor apps for IAD (us-east-1), PDX (us-west-2), CMH (us-east-2).
* SecurityAgent (4.0.102.0)
	* Adds support for providing a branch override when configured integrated repositories

### 4.0.299.0 (2026-07-29 18:16 UTC)
* DatabaseMigrationService (4.0.100.8)
	* Updated documentation for various DMS Schema Conversion operations
* EC2 (4.0.107.0)
	* This release adds support for policy-based routing on AWS Transit Gateway, enabling you to route traffic based on 5-tuple matching (source IP, destination IP, source port, destination port, and protocol) using new policy table entry APIs that direct matching traffic to a target route table.
* GameLiftStreams (4.0.104.0)
	* Adds ListApplicationShaderCaches API to retrieve shader cache metadata for applications and adds stream URLs, which give end users temporary, unauthenticated access to a stream session in their browser. Includes CreateStreamUrl, GetStreamUrl, ListStreamUrls, and RevokeStreamUrl operations.
* Glue (4.0.102.0)
	* Adding filtering, partitioning, and VPC support to AWS Glue REST API connector
* IoTSiteWise (4.0.101.0)
	* We have released a new set of APIs in support of a major new feature within AWS IoT SiteWise called Scenario Discover. Please see user guide about the feature and the API guide in public documentation for new APIs.
* WAFV2 (4.0.101.0)
	* AWS WAF now supports pre-parse text transformations, letting you normalize raw query strings before parsing, available on rule statements that use SingleQueryArgument or AllQueryArguments as the FieldToMatch. AWS WAF also added 10 new text transformations, including ModSecurity v3 parity options.

### 4.0.298.0 (2026-07-28 18:18 UTC)
* BedrockAgentCoreControl (4.0.105.0)
	* AgentCore Identity now supports Private Key JWT client authentication for OAuth 2.0 credential providers. Agents can authenticate to identity provider token endpoints with a JWT client assertion signed by a customer-managed AWS KMS asymmetric key, eliminating the need for client secrets.
* Connect (4.0.105.4)
	* Documentation updates for SearchRules, AssociateRoutingProfileQueues, CreateRoutingProfile, AssociateContactWithUser CreateTaskTemplate, and UpdateTaskTemplate
* DataSync (4.0.100.8)
	* Adds Enhanced mode support for EFS and FSx Lustre locations without an agent, and for HDFS (TDE), Azure Blob, and object storage locations with an agent. HDFS Enhanced mode supports multiple NameNodes for High Availability. Enhanced mode agents can now be deployed on Microsoft Hyper-V.
* IAMRolesAnywhere (4.0.101.0)
	* Increases certificate string length for trust anchor source data to support new adjustable trust anchor limits.
* TrustedAdvisor (4.0.101.0)
	* Adds ListRecommendationsForResource API and four CheckSummary fields (resourceArnQueryable, awsResourceTypes, checkGranularity, recommendationId) to retrieve recommendations for a given resource ARN.
* Extensions.Numerics (4.0.0.2)
	* Publish/pack the AWSSDK.Extensions.Numerics NuGet package (BigDecimal support)

### 4.0.297.0 (2026-07-27 18:16 UTC)
* Account (4.0.101.0)
	* This release adds support for the GetPrimaryEmailUpdateStatus API operation, which allows customers to retrieve the current status of a primary email address update request for an AWS account. The operation returns status information including whether the update is pending, completed, or failed.
* BCMDataExports (4.0.101.0)
	* With this release, customers can configure their data exports to deliver CSV reports in ZIP compressed format.
* CleanRooms (4.0.102.0)
	* This release adds support for the CR.8X worker type for SQL (32 vCPU)
* CleanRoomsML (4.0.101.0)
	* This release adds support for the CR.8X worker type for SQL (32 vCPU)
* EMRContainers (4.0.103.0)
	* With this launch, you can now set concurrent job limits on a virtual cluster, giving you fine-grained control over how many job runs execute at once and how many can wait in queue.
* Glue (4.0.101.0)
	* Adds BatchGetDataQualityRulesetEvaluationRun API to retrieve multiple runs in one call, ObservationScope and ObservationMode parameters for anomaly detection, writing evaluation results to Data Catalog tables, and custom log group paths for recommendation runs.
* PartnerCentralAccount (4.0.102.0)
	* Adds optional headquarters location to StartProfileUpdateTask, letting partners record their headquarters as an ISO 3166 country and subdivision code on their profile. When headquarters is provided, both the country and subdivision codes are required.
* QuickSight (4.0.105.0)
	* Added new Governance fields to Custom Permissions API to support Deny By Default functionality.
* SageMaker (4.0.104.0)
	* This release adds LoRA adapters, training plans, and new instance types to SageMaker inference optimization. CreateAIRecommendationJob accepts optional AdapterSource and CreateOptimizationJob accepts optional TrainingPlanArns and the ml.g7e and ml.p6-b200 families.
* SecurityAgent (4.0.101.0)
	* AWS Security Agent adds a new task hours field that reflects the active work done for a task.
* SecurityToken (4.0.100.7)
	* Classify IDPCommunicationError as retryable for all STS operations.
* Extensions.Numerics (4.0.0.1)
	* Add new Numerics package to provide BigDecimal support similar to Java's BigDecimal type
* Core 4.0.100.9
	* Refill adaptive token bucket per ObtainCapacity when using NewRetries2026.
	* All service and extension packages updated to require new Core

### 4.0.296.0 (2026-07-24 18:12 UTC)
* ApplicationInsights (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* Artifact (4.0.102.0)
	* Added the PutComplianceInquiryFeedback API, enabling customers to submit feedback on compliance inquiry responses. Customers can rate responses as helpful or not helpful and provide optional reason codes and comments.
* CognitoIdentityProvider (4.0.103.0)
	* Amazon Cognito user pools now support the AdminGetUserAuthFactors operation, which lets administrators retrieve the configured authentication factors (such as password, SMS, email, and TOTP) available for a specific user in a user pool.
* DynamoDBv2 (4.0.102.0)
	* Endpoint test standardizations
* NeptuneGraph (4.0.101.0)
	* Update validations for Tag Keys and KMS Key ARNs.
* Odb (4.0.101.2)
	* Documentation-only update to clarify the operation-specific valid values for the externalIdType field.
* RTBFabric (4.0.101.0)
	* The deprecated inboundLinksCount field has been removed from the GetResponderGateway API response. Customers who previously relied on this field should use linksRequestedCount instead.

### 4.0.295.0 (2026-07-23 18:11 UTC)
* AppStream (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* BackupGateway (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.0. The SDK will prioritize its most performant protocol.
* BCMPricingCalculator (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.0. The SDK will prioritize its most performant protocol.
* BCMRecommendedActions (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.0. The SDK will prioritize its most performant protocol.
* BedrockAgentCore (4.0.102.0)
	* Adds support for the Bring Your Own Storage(BYOS) feature in AgentCore Browser and Code Interpreter. Enables mounting S3Files and EFS File Systems via Access points.
* BedrockAgentCoreControl (4.0.104.0)
	* Adds support for the Bring Your Own Storage(BYOS) feature in AgentCore Browser and Code Interpreter. Enables mounting S3Files and EFS File Systems via Access points.
* DataZone (4.0.102.0)
	* Adds support for notebook sync with S3 ipynb files
* GameLiftStreams (4.0.103.0)
	* GameLift Streams now supports configuring a custom aspect ratio per stream session to accommodate different player devices. Supported aspect ratios include landscape, portrait, and square - delivering a full-screen experience without letterboxing or cropping.
* KendraRanking (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.0. The SDK will prioritize its most performant protocol.
* MediaPackageV2 (4.0.101.0)
	* This release adds support for non-epoch-locked CMAF ingest in MediaPackageV2 channels.
* QuickSight (4.0.104.0)
	* Added new capabilities to custom permissions profiles to control access to Amazon Quick through the browser extension and Microsoft Word, Outlook, Excel, and PowerPoint add-ins.
* RedshiftDataAPIService (4.0.102.0)
	* This release include long polling provids a new parameter wait-time-seconds to 5 API operations, new API ListSessions, and a new parameter execution-mode to BatchExecuteStatement
* SageMaker (4.0.103.0)
	* Release support for c6a, m6a, m6g, m7g, m8g instance types for SageMaker HyperPod
* WorkspacesInstances (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.0. The SDK will prioritize its most performant protocol.

### 4.0.294.0 (2026-07-22 18:11 UTC)
* ARCRegionswitch (4.0.101.0)
	* Adds support for a client token in StartPlanExecution to make plan execution requests idempotent for safe retries.
* CloudWatch (4.0.103.0)
	* Adds documented value constraints for CloudWatch Log Alarm scheduled query configuration fields, and makes LogGroupIdentifiers optional for log alarms.
* ElasticLoadBalancingV2 (4.0.101.2)
	* This adds CLI examples for the IpAddressType field on SourceIpConfig, enabling Network Load Balancer listener rules to match traffic based on whether the source IP is IPv4 or IPv6.
* GuardDuty (4.0.103.0)
	* Amazon GuardDuty now returns filter lifecycle metadata in GetFilter responses. The response includes createdAt and updatedAt timestamps and a version number that increments on each update, giving you visibility into when a filter was created and last modified.
* ObservabilityAdmin (4.0.102.0)
	* Enablement for ALB and Bedrock Knowledge Base logs via Observability Admin Telemetry Rule for account and organization level
* PartnerCentralAccount (4.0.101.0)
	* Adds Qualifications Association APIs that enable partners to associate a subsidiary account's qualifications with a primary account. Once associated, qualifications are shared across all connected accounts and scorecards are consolidated. Partners can start and track association and disassociation.
* PCS (4.0.101.0)
	* AWS PCS Node Lifecycle Actions provides a structured way to run custom scripts at defined points in a compute node's lifecycle directly through the AWS PCS compute node group API.
* PrometheusService (4.0.101.0)
	* Add CloudWatch dataset destinations for Amazon Managed Service for Prometheus collectors.
* S3 (4.0.101.4)
	* `AmazonS3Client.GetPreSignedURL` now throws `InvalidOperationException` when custom `Parameters` are set and the expiration is more than 7 days out, instead of silently falling back to SigV2. SigV2 does not sign custom parameters, so those URLs could be tampered with.
* SimpleEmailV2 (4.0.102.0)
	* Launching DEED and MREP in US GOV
* Core 4.0.100.8
	* Consolidate .NET build target configuration to a single Directory.Build.props file
	* Fixed the directory containment check in `InternalSDKUtils.IsFilePathRootedWithDirectoryPath` to use an ordinal string comparison. The previous culture-sensitive comparison could let certain crafted paths pass as being inside the target directory, affecting `S3 TransferUtility.DownloadDirectory` and `S3DirectoryInfo.CopyToLocal/MoveToLocal`.
	* All service and extension packages updated to require new Core

### 4.0.293.0 (2026-07-21 18:12 UTC)
* EMRContainers (4.0.102.0)
	* Added support for the DeleteSecurityConfiguration API, which allows customers to delete security configurations in Amazon EMR on EKS. Also added authenticationConfiguration in securityConfigurationdata structure.
* EntityResolution (4.0.101.0)
	* Add support for real time matching with AWS Entity Resolution matching workflows with advanced rule sets.
* Inspector2 (4.0.104.0)
	* GA date - July 21st 2026, remove Tags field from ListCodeSecurityIntegration and ListCodeSecurityScanConfiguration.
* Invoicing (4.0.101.0)
	* Added the SendProcurementPortalValidation and VerifyProcurementPortalValidation APIs. You can use the AWS SDKs to self-service activate your Procurement Portal Preferences created on the Billing Preferences page with a one-time-passcode (OTP) delivered to your portal.
* Redshift (4.0.101.0)
	* Amazon Redshift - Added support for managing Query Editor V2 IAM Identity Center applications via new CreateQev2IdcApplication, DescribeQev2IdcApplications, ModifyQev2IdcApplication, and DeleteQev2IdcApplication API operations.
* RedshiftDataAPIService (4.0.101.0)
	* update the workgroupArn to include EUSC partition, tests in THF Gamma and Prod no issue
* SecurityHub (4.0.102.2)
	* Security Hub standard and control multicloud API documentation updates
* SimpleSystemsManagement (4.0.103.0)
	* Added a WarningMessage field to Automation along with corresponding public documentation.
* TimestreamInfluxDB (4.0.101.0)
	* This release adds support for custom plugins in Amazon Timestream for InfluxDB. InfluxDB 3 Core and Enterprise DB parameter groups now accept a plugin repository URL and optional AWS Secrets Manager secret ARN, so the Processing Engine loads your Python plugins from a public or private repository.
* Core 4.0.100.7
	* Fixed SSO login failure in the GovCloud partition by adding the issuer domain to the SSOEndpointResolver AWS-owned allowlist. The derived issuer URL now uses the GovCloud issuer host (distinct from commercial) for GovCloud endpoints, identified by the us-gov- region.

### 4.0.292.0 (2026-07-20 18:12 UTC)
* AWSMarketplaceMetering (4.0.100.7)
	* For new SaaS product integrations, CustomerIdentifier is not populated in ResolveCustomer responses and is not supported in BatchMeterUsage. Use CustomerAWSAccountId and LicenseArn instead.
* BedrockAgentCore (4.0.101.0)
	* Add W3C trace context headers (traceparent, tracestate, baggage) and X-Amzn-Trace-Id to InvokeHarness request for end-to-end observability propagation. Add toolResultMetadata to the streaming content block delta for MCP tool result meta delivery without oversized SSE frames.
* BedrockAgentCoreControl (4.0.103.0)
	* This release adds support for specifying a connector version on Gateway targets to pin the connector's tool schema. It also introduces web-search connector version 1.2.0, which adds agent-side domain filtering, published date range filtering, and admin-side domain allowlisting.
* Inspector2 (4.0.103.0)
	* Adds Windows path support for deep inspection. Fixes tag propagation for connector CloudFormation stack operations.
* MediaTailor (4.0.102.0)
	* This change adds api support for configuring ad decision server timeouts and concurrency fields on MediaTailor playback configurations
* Organizations (4.0.100.6)
	* Updated InvalidInputException error documentation to clarify that the service validates free-text field values against common cross-site scripting (XSS) patterns.
* QuickSight (4.0.103.0)
	* Adds support for custom permissions for Triggers, allowing administrators to control user access to Schedule, Inbound Email and Quick Event triggers.
* SimpleEmailV2 (4.0.101.0)
	* Amazon SES introduces three new Pricing Plans (Essentials, Pro, Enterprise), which bundle SES features under one pricing umbrella.  The new PutAccountPricingAttributes API lets the user set the account's plan, while current plan retrievalif done through the new PricingAttributes field on GetAccount.

### 4.0.291.0 (2026-07-17 18:18 UTC)
* CognitoIdentityProvider (4.0.102.0)
	* Amazon Cognito user pools now support sending SMS via AWS End User Messaging. A new EumsSms object in SmsConfigurationType lets you deliver MFA and verification texts through AWS End User Messaging, alongside the existing Amazon SNS option.
* GameLiftStreams (4.0.102.0)
	* Amazon GameLift Streams now supports assigning an IAM role to a stream session, enabling your application to securely access resources in your AWS account, such as Amazon S3 buckets and DynamoDB tables.
* KinesisAnalyticsV2 (4.0.101.0)
	* Support for Flink 2.3 in Managed Service for Apache Flink
* Odb (4.0.101.0)
	* Adds support for sourcing Autonomous Database admin and wallet passwords from customer-managed AWS Secrets Manager secrets, including password source configuration and summaries, and enabling or disabling the OCI IAM service role for Secrets Manager integration via InitializeService.
* RDS (4.0.103.0)
	* Adds the AssociatedRoles parameter to CreateDBCluster, RestoreDBClusterFromSnapshot, RestoreDBClusterToPointInTime, and RestoreDBClusterFromS3, letting customers associate IAM roles with an Aurora DB cluster at create or restore time instead of calling AddRoleToDBCluster afterward.
* Core 4.0.100.6
	* Eliminates per node path allocation in XML and AWSQuery response unmarshalling.
	* Fixed SSO login failure in the European Sovereign Cloud (aws-eusc) partition by adding the issuer domain identitycenter.amazonaws.eu to the SSOEndpointResolver AWS-owned allowlist, so it is no longer misclassified as a vanity URL. The derived issuer URL now uses the EUSC issuer host.
	* Reduce memory allocations in XML primitive unmarshalling.
	* All service and extension packages updated to require new Core

### 4.0.290.0 (2026-07-16 18:14 UTC)
* ChimeSDKVoice (4.0.101.0)
	* Marked CreateProxySession, DeleteProxySession, GetProxySession, ListProxySessions, UpdateProxySession, PutVoiceConnectorProxy, DeleteVoiceConnectorProxy, and GetVoiceConnectorProxy as deprecated.
* ElasticMapReduce (4.0.101.0)
	* Amazon EMR updates the Session object returned by GetSession API
* Omics (4.0.101.0)
	* Adds support for returning the task UUID (universally unique identifier) in GetRunTask and ListRunTasks responses
* Redshift (4.0.100.5)
	* Amazon Redshift - Added support for rg.large and rg.12xlarge node types in CreateCluster, ModifyCluster, and ResizeCluster API operations.
* S3 (4.0.101.2)
	* Documentation update for removing the 30 day minimum restriction for transition to Standard-IA or OneZone-IA storage classes
* SageMaker (4.0.102.0)
	* Release support for g7 instance type for SageMaker inference endpoints.
* Sustainability (4.0.101.0)
	* Adds support for retrieving estimated water allocation data.

### 4.0.289.0 (2026-07-15 18:16 UTC)
* BedrockAgentCoreControl (4.0.102.0)
	* Fix HarnessEndpointArn pattern to match the actual service-emitted ARN format ('harness-endpoint' instead of 'endpoint'). Add additionalParams to Gemini model configuration for passing provider-specific parameters through to the model unchanged.
* ElasticLoadBalancingV2 (4.0.101.0)
	* This release adds support for the IpAddressType field on SourceIpConfig, enabling Network Load Balancer listener rules to match traffic based on whether the source IP is IPv4 or IPv6.
* HealthLake (4.0.101.0)
	* AWS HealthLake now offers data transformation in Preview to convert CSV and C-CDA data to FHIR R4. Customers can maintain reusable mapping profiles, run sync or async jobs with provenance tracking and drift detection, and use an AI agent to build and edit mapping logic from natural language.
* PaymentCryptographyData (4.0.101.0)
	* Adds support for UnionPay session key derivation to the GenerateAuthRequestCryptogram, VerifyAuthRequestCryptogram, GenerateMac, and VerifyMac APIs.
* RDS (4.0.102.0)
	* Adds support for modifying EngineLifecycleSupport on DB instances and DB clusters through ModifyDBInstance and ModifyDBCluster.

### 4.0.288.0 (2026-07-14 18:13 UTC)
* Connect (4.0.105.0)
	* This release adds SearchRules API which can be used to search for rules within an Amazon Connect instance.
* Drs (4.0.101.0)
	* Fast recovery of EC2 based drs workloads by skipping the conversion step
* EMRContainers (4.0.101.0)
	* Introduced 5 new fields across 3 APIs as part of Spark Connect server launch for EMR on EKS. The fields added are sessionIdleTimeoutInMinutes, sessionEnabled, endpointToken, authProxyUrl and encryptionKeyArn.
* Lambda (4.0.104.0)
	* AWS Lambda now returns a new DependencyError value in StateReasonCode and LastUpdateStatusReasonCode to provide more actionable information when a function reaches a failed state due to an error from an upstream dependency or service.
* MQ (4.0.101.0)
	* This release adds storage size parameter for Amazon MQ for RabbitMQ cluster deployment broker on engine version RabbitMQ 4.2. You can now set a configurable storage size within a range of sizes dependent on broker instance size.
* SecurityHub (4.0.102.0)
	* AWS Security Hub now provides an AI inventory, giving central security teams a continuously updated, organization-wide view of AI assets and their security posture
* ServiceDiscovery (4.0.101.0)
	* Fixed Cloud Map endpoint resolution to correctly route to the dualstack endpoint when dualstack is enabled.
* SimpleSystemsManagement (4.0.102.0)
	* Update AWS Systems Manager Automation Targets to be correct max value.
* Core 4.0.100.5
	* [Breaking Change] When service clients are configured with a service URL and the signing region can not be determined from the host name the SDK would incorrectly default to us-east-1. Now the SDK will detect the default region configured for the environment and use that for signing region. If there is no default region the SDK falls back to the previous behavior and defaults to us-east-1.
	* All service and extension packages updated to require new Core

### 4.0.287.0 (2026-07-13 18:15 UTC)
* Elasticsearch (4.0.101.0)
	* Adds support for the EngineMode and UseCase parameters on Amazon Elasticsearch Service domains, enabling GENERAL or OPTIMIZED engine modes and SEARCH, VECTOR, OBSERVABILITY, or MIXED usecases when creating and updating domain configurations.
* GameLift (4.0.101.0)
	* Amazon GameLift Servers now includes fleet expiration for managed fleets. A managed fleet expires one year after creation, transitioning to EXPIRED status, emitting a FLEET EXPIRED event, and scaling to zero instances. Expired fleets cannot host new game sessions or increase capacity.
* GuardDuty (4.0.102.0)
	* GuardDuty AI Protection is now publicly available. Findings include Bedrock guardrail details, model details, observation numbers, and continuous scan details. GuardrailArn and GuardrailVersion are deprecated in favor of the guardrails list.
* Lambda (4.0.103.0)
	* Add Java 8, 11 and 17 on AL2023 (java8.al2023, java11.al2023, java17.al2023) support to AWS Lambda.
* RedshiftServerless (4.0.101.0)
	* Add support for preserving datasharing, zero-ETL and S3 event integrations on snapshot restore to serverless namespace.
* S3 (4.0.101.0)
	* Added `TransferUtilityDownloadDirectoryRequest.DownloadDirectoryFileRequestEvent`, which is raised for each file before it is downloaded and allows subscribers to inspect and modify the individual `TransferUtilityDownloadRequest`. This mirrors the existing `TransferUtilityUploadDirectoryRequest.UploadDirectoryFileRequestEvent`.

### 4.0.286.0 (2026-07-10 18:17 UTC)
* CloudWatch (4.0.102.0)
	* CloudWatch now assigns a unique identifier to each anomaly detector. PutAnomalyDetector and DescribeAnomalyDetectors return this AnomalyDetectorId, which you can use to describe or delete a specific anomaly detector directly.
* EC2 (4.0.106.0)
	* New Amazon EC2 instances. M9g, M9gd, C9g, and C9gd on AWS Graviton5. C8in, M8in, and R8in add 600 Gbps network. C8ib, M8ib, and R8ib add 300 Gbps EBS. C8ine, M8ine, M8idn, R8idn, M8idb, and R8idb round out Intel Xeon 6. Mac-m3ultra with Apple M3 Ultra. G7 with NVIDIA RTX PRO 4500 Blackwell GPUs.
* Inspector2 (4.0.102.0)
	* Support for 3 day and 7 day ECR re-scan durations
* Lambda (4.0.102.0)
	* Added TelemetryConfig support for Managed Instances Capacity Provider, enabling customers to configure system log level and custom log group for managed instance logging.
* LicenseManager (4.0.101.0)
	* Added the ResetUsage field to the CreateLicenseVersion API. When set to true, the entitlement usage counts for the license are reset to 0. If it is false or not specified, entitlement usage is left unchanged.
* QuickSight (4.0.102.0)
	* Provides CreateKnowledgeBase and UpdateKnowledgeBase APIs
* SageMaker (4.0.101.0)
	* Release support for g4d, c6g, c7g, c8g instance types for SageMaker HyperPod
* Core 4.0.100.4
	* Fixed SSO login failure for non-commercial partition start URLs. SSOEndpointResolver now recognizes China (aws-cn), GovCloud (aws-us-gov), and European Sovereign Cloud (aws-eusc) Identity Center domain formats in addition to commercial, including the legacy China and GovCloud portal forms.
	* Memory and CPU optimizations in AWS4Signer.

### 4.0.285.0 (2026-07-09 18:15 UTC)
* Connect (4.0.104.0)
	* Amazon Connect - Added DeleteContactData API to support PII deletion of customer endpoint, additional email recipients and email subject.
* EC2 (4.0.105.0)
	* Added support for additional override parameters in CreateFleet, including LaunchTemplateSpecificationUserData, KeyName, IamInstanceProfile, and MetadataOptions. The CreateFleet response now also includes SubnetId, AvailabilityZone, and AvailabilityZoneId for launched instances.
* GuardDuty (4.0.101.0)
	* Adding "AI Analyst" enum value for detector
* IVS (4.0.101.0)
	* adds support for AWS IVS ad configuration APIs to allow for a postRollConfiguration object on the ad configuration resource
* Synthetics (4.0.101.0)
	* CloudWatch Synthetics adds support for customer managed KMS keys for canary environment variables. Customers can now encrypt their canary's Lambda function environment variables at rest using their own AWS KMS key, providing additional control over data protection.

### 4.0.284.0 (2026-07-08 23:18 UTC)
* Signin (4.0.101.0)
	* Adds support for OAuth 2.0 token operations in AWS Sign-In, CreateOAuth2TokenWithIAM (client credentials flow), IntrospectOAuth2TokenWithIAM (token inspection), and RevokeOAuth2TokenWithIAM (token revocation).

### 4.0.283.0 (2026-07-08 18:19 UTC)
* AppConfig (4.0.101.0)
	* Update ExperimentRun APIs to support ConflictExceptions.
* BedrockAgentCoreControl (4.0.101.0)
	* AgentCore Gateway now supports mapping allowed scopes to separate advertised scopes on the inbound authorizer.
* DSQL (4.0.101.0)
	* `DSQLAuthTokenGenerator` now forces a refresh when the credentials would expire before the generated token, so the token remains valid for its full lifetime (or as close to it as the credentials session duration allows). This applies to credential providers deriving from `RefreshingAWSCredentials` (such as `AssumeRoleAWSCredentials` and `AssumeRoleWithWebIdentityCredentials`); EC2 instance profile credentials and static credentials are unaffected. Token generation may now throw if the credentials refresh fails; previously a token could be returned signed with credentials nearing expiration, which the database could reject.
* EC2 (4.0.104.0)
	* Replace Root Volume now supports a VolumeId parameter. This allows the customer to pass in a pre-prepared volume as the target root volume for an RRV workflow.
* ECS (4.0.101.0)
	* Amazon ECS now automatically detects the correct CPU architecture for Express Mode services.
* GeoPlaces (4.0.101.0)
	* Added AddressNamesMode, AddressNameTranslations, MobilityMode, PostalCodeMode, SecondaryAddresses, and DriveThrough features across Places V2 APIs to support address name formatting,  multilingual translations, travel-aware search, multi-city postal codes, and unit-level address resolution.
* IoTWireless (4.0.101.0)
	* Default session downlink transmission parameters have been added to the existing Multicast Group APIs. Explicit transmission parameters are no longer required when starting a multicast session during the FUOTA procedure.
* RDS (4.0.101.0)
	* `RDSAuthTokenGenerator` now forces a refresh when the credentials would expire before the generated token, so the token remains valid for its full lifetime. This applies to credential providers deriving from `RefreshingAWSCredentials` (such as `AssumeRoleAWSCredentials` and `AssumeRoleWithWebIdentityCredentials`); EC2 instance profile credentials and static credentials are unaffected. `GenerateAuthToken` may now throw if the credentials refresh fails; previously a token could be returned signed with credentials nearing expiration, which the database could reject.
* Resiliencehubv2 (4.0.101.0)
	* Next Generation Resilience Hub now supports filtering and sorting failure mode assessments, resource type filtering in ListResources, cross-region and cross-account topology edges, data recovery achievability status, and more granular dependency discovery progress tracking.
* Extensions.Bedrock.MEAI (4.0.101.3)
	* Surface strict tool use (ToolSpecification.Strict) through BedrockChatClient
* Core 4.0.100.3
	* Added `RefreshingAWSCredentials.GetCredentials(TimeSpan)` and `GetCredentialsAsync(TimeSpan)` methods that regenerate credentials when the current credentials would expire within the requested minimum lifetime, and return the existing credentials otherwise.
	* Eliminates the intermediate string allocations in the AWS Query request marshalling
	* All service and extension packages updated to require new Core

### 4.0.282.0 (2026-07-07 18:19 UTC)
* AWSMarketplaceMetering (4.0.100.3)
	* The usage reporting window for the BatchMeterUsage API has been extended from 6 hours to 24 hours. Sellers can now submit usage records for up to 24 hours after a metered event occurs. The existing 6-hour grace period at the end of a billing cycle still applies.
* ConfigService (4.0.102.0)
	* Added support for connecting AWS Config to third-party cloud service providers. New APIs include PutConnector, GetConnector, DeleteConnector, and ListConnectors for managing connectors, and PutThirdPartyServiceLinkedConfigurationRecorder for creating third-party service-linked recorders.
* Connect (4.0.103.0)
	* Adds support for CreateAuthCode and DeleteSession APIs.
* DynamoDBv2 (4.0.101.0)
	* Fix `BatchGet` to honor `ConsistentRead` from `BatchGetConfig` (previously the config value was silently dropped, causing all batch gets to use eventually-consistent reads)
	* Added `SaveConfig.ConditionalExpression` to support conditional expressions on `DynamoDBContext.SaveAsync` and fixed expression evaluation for nullable-typed constants (e.g. comparisons against int?) in `DynamoDBContext` filter/condition expressions
* EC2 (4.0.103.0)
	* This launch surfaces the public SSM parameter associated with public AMIs in the AMI metadata.
* Inspector2 (4.0.101.0)
	* This release extends vulnerability management to Azure VM, container registries and function apps. Adds support for per-member-account scan configuration settings.
* Lambda (4.0.101.0)
	* AWS Lambda Durable Functions now supports customer managed KMS keys. This allows customers to configure a KMS key in Durable Config to have all their durable execution data encrypted.
* MarketplaceCatalog (4.0.101.0)
	* This release enhances the ListEntities API to support ResellerRole filter for ResaleAuthorization entity.
* PartnerCentralRevenueMeasurement (4.0.100.0)
	* Add support for AWS Partner Central Revenue Measurement API for creating, managing, and tracking revenue attributions and marketplace revenue share allocations.
* Route53GlobalResolver (4.0.101.0)
	* Adds ListSharedDNSViews operation to list all DNS Views shared with caller using AWS Resource Access Manager. Also updates ListHostedZoneAssociations operation so that resource ARN param is optional, allowing caller to list all HostedZoneAssociations in account.
* SecurityHub (4.0.101.0)
	* release SecurityHub MultiCloud integration with Azure
* SimpleSystemsManagement (4.0.101.0)
	* Adding SSM Cloud Connector to support Azure Virtual Machines onboarding to AWS Systems Manager

### 4.0.281.0 (2026-07-06 18:18 UTC)
* Billing (4.0.101.0)
	* Adds support for managing AWS account credits and billing preferences, including retrieving credit details, viewing per-month credit allocation history, redeeming promotional codes, and configuring credit sharing and billing preferences.
* CloudWatchLogs (4.0.101.0)
	* Added PutStorageTierPolicy and GetStorageTierPolicy APIs to Amazon CloudWatch Logs. Customers can now configure account-level Intelligent Tiering to automatically optimize log storage costs by moving infrequently accessed data to lower-cost storage tiers.
* MailManager (4.0.101.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.0. The SDK will prioritize its most performant protocol.
* OpenSearchService (4.0.102.0)
	* This release introduces Saved Object Migration APIs, enabling users to migrate dashboards, visualizations, index patterns, and other saved objects from a data source into an Amazon OpenSearch Service application workspace with configurable export filters and conflict resolution strategies.

### 4.0.280.0 (2026-07-02 20:08 UTC)
* CognitoIdentityProvider (4.0.101.0)
	* Add support for provisioned limit management, enabling customers to view and update their provisioned API rate limits for Amazon Cognito User Pools programmatically through the new GetProvisionedLimit and UpdateProvisionedLimit APIs.
* ConfigService (4.0.101.0)
	* AWS Config now supports tag-on-create for organization-managed Config rules and conformance packs through the PutOrganizationConfigRule and PutOrganizationConformancePack APIs.
* CustomerProfiles (4.0.101.0)
	* Amazon Connect Customer Profiles adds support for diversityConfig to recommenderConfig which can be used for diversifying the recommendations. This release also includes model versioning support which helps customer to rollback trained models.
* ElementalInference (4.0.101.0)
	* Adding new BDD representation of endpoint ruleset
* MediaTailor (4.0.101.0)
	* Added dual-stack (IPv4 and IPv6) endpoint fields to SSAI and Channel Assembly API responses.
* Outposts (4.0.101.0)
	* Tighten Outpost site ContactPhoneNumber regex to perform phone number validation.
* Extensions.NETCore.Setup (4.0.100.2)
	* Add JsonMaxDepth to DefaultClientConfig to mirror ClientConfig in Core.
* Core 4.0.100.2
	* Add JsonMaxDepth option to ClientConfig for reading deeply nested JSON documents.
	* AWSSDKUtils.EncodeTraceIdHeaderValue now uses rented buffers and O(1) lookup
	* All service and extension packages updated to require new Core

### 4.0.279.0 (2026-07-01 18:16 UTC)
* Artifact (4.0.101.0)
	* Add support for Assurance Assistant APIs for managing compliance inquiries along with tagging features.
* AWSMarketplaceMetering (4.0.100.1)
	* The usage reporting window for the BatchMeterUsage API has been extended from 6 hours to 24 hours. Sellers can now submit usage records for up to 24 hours after a metered event occurs.
* Cloud9 (4.0.100.1)
	* Since Amazon Linux 2 (AL2) will reach its end-of-life (EOL) and stop receiving security updates on June 30, 2026, Cloud9 will remove AL2 from AMI options in public API create-environment-ec2.
* Connect (4.0.102.0)
	* Adds a new Amazon Connect Service API, SendOutboundWebNotification, that delivers web notifications to end-customer chat widget sessions. Callable only by the Amazon Connect Outbound Campaigns service principal.
* EC2 (4.0.102.0)
	* Use declarative policies to enable VPC Encryption Controls across your organization or select accounts. Added AMD SEV-SNP support for EC2 Dedicated Hosts. Managed resource visibility settings control whether AWS-provisioned resources in your account appear in console views and API list operations.
* GameLiftStreams (4.0.101.0)
	* Added CreateStreamSessionAdminShell API operation to enable customers to establish secure terminal connections to the live runtime environment of streaming sessions for troubleshooting purposes.
* MediaConvert (4.0.101.0)
	* Adds support for integer-second duration normalization and the option to disable explicit weighted prediction.
* OpenSearchService (4.0.101.0)
	* To create a Mustang domain via the AWS CLI, you must pass EngineMode OPTIMIZED (along with UseCase OBSERVABILITY or MIXED)  without it, the domain defaults to a regular (GENERAL) domain. Also this release includes Insights Feedback API which user can use to provide feedback for Insight API.
* QuickSight (4.0.101.0)
	* Adding support for FileSource PhysicalTables.  This adds support for datasets with file sources.
* SSOOIDC (4.0.100.1)
	* Add SSO_LOGIN_VANITY_URL feature ID on SSO-OIDC requests when login resolves a vanity URL.
* Core 4.0.100.1
	* Add vanity URL resolution support for SSO login flow.
	* Optimize Fn.Interpolate
	* All service and extension packages updated to require new Core

### 4.0.278.0 (2026-06-30 18:41 UTC)
* AutoScaling (4.0.101.0)
	* This release adds support for a new reservations-then-balanced capacity distribution strategy, which first attempts to launch instances into your Capacity Reservations and then balances remaining capacity across healthy Availability Zones.
* CertificateManager (4.0.101.0)
	* AWS Certificate Manager now supports the Automatic Certificate Management Environment (ACME) protocol to issue public certificates. ACME is an industry-standard protocol for automating certificate lifecycle on customer-managed infrastructure such as on-premises servers and Kubernetes clusters.
* CleanRooms (4.0.101.0)
	* Adds support for intermediate tables in AWS Clean Rooms collaborations.
* CloudFormation (4.0.101.0)
	* AWS CloudFormation adds a DeploymentConfig parameter to enable Express mode, which completes stack operations as soon as resource configuration is applied. Also adds a DisableValidation parameter to skip pre-deployment validation, which now runs automatically on CreateStack and UpdateStak.
* CloudWatch (4.0.101.0)
	* Customers can configure alarms with wall-clock-aligned evaluation windows instead of sliding windows, with optional timezone support for daily or weekly periods
* CodeBuild (4.0.101.0)
	* Adds support for host kernel selection for on-demand builds.
* Connect (4.0.101.0)
	* Amazon Connect - Added CreateAttachedFile and StartContactConversationalAnalyticsJob APIs to import call recordings and run conversational analytics.
* DataZone (4.0.101.0)
	* Amazon DataZone now supports SNOWFLAKE as a connection type in the CreateConnection API, enabling metadata and lineage retrieval from Snowflake databases. Specify snowflakeProperties with connection details, a Secrets Manager secret, an Athena spill bucket, and an identity mapping for Snowflake.
* EC2 (4.0.101.0)
	* Adds ModifyVpcEndpointPayerResponsibility API, which enables VPC endpoint service owners to modify the billing account for VPC endpoint usage charges at the individual endpoint level
* ECS (4.0.100.1)
	* Updated threshold configuration documentation.
* EKS (4.0.101.0)
	* Adds Kubernetes version rollback support, including the CancelUpdate operation to cancel an in-progress VersionRollback update, the RollbackConfig structure with a timeoutMinutes field, and the Cancellation structure surfaced via the new cancellation field on the Update object.
* NetworkFirewall (4.0.101.0)
	* AWS Network Firewall now supports container associations for monitoring ECS and EKS workloads. You can create container associations to dynamically track the IP addresses of running containers in your Amazon ECS and Amazon EKS clusters.
* ObservabilityAdmin (4.0.101.0)
	* Organization and account level telemetry rule via Observability Admin and CloudWatch pipelines for metrics
* PartnerCentralSelling (4.0.101.0)
	* This release adds AwsMarketplaceSolutions and AwsMarketplaceProducts entity types to the Associate and Disassociate APIs, returns them in GetOpportunity, and adds AwsMarketplaceSolutionArn to ListSolutions ,letting partners link Marketplace listings directly to opportunities.
* SSOAdmin (4.0.101.0)
	* AWS IAM Identity Center now returns PrimaryRegion and Regions in the ListInstances response, providing information about replicated instances.
* SupportAuthZ (4.0.100.0)
	* New SDK release for SupportAuthZ.
* Extensions.Bedrock.MEAI (4.0.101.0)
	* Add support for native structured outputs (https://github.com/aws/aws-sdk-net/issues/4425)

### 4.0.277.0 (2026-06-29 18:17 UTC)
* AppConfig (4.0.100.0)
	* AWS AppConfig introduces Experimentation tools - enhanced capabilities within AWS AppConfig that enable you to run AB tests, multivariate tests, and gradual feature rollouts across your application stack.
* CloudWatch (4.0.100.0)
	* This release adds the API (PutLogAlarm) to manage a new CloudWatch resource, Log Based Alarms. Log Based Alarms allows customers to alarm directly on CloudWatch Logs query results.
* ConnectCampaignsV2 (4.0.100.0)
	* Adding new attributes to PutProfileOutboundRequest API that will create an outbound request call for the customer's Web Notification outbound campaign.
* ConnectHealth (4.0.100.0)
	* Expand input validation to support Unicode characters and markdown table syntax.
* DynamoDBv2 (4.0.100.0)
	* ReturnConsumedCapacity Support for DynamoDB Transactions in DynamoDBContext and Table APIs
* EC2 (4.0.100.0)
	* Adds support for the precision time strategy and a parentGroupId parameter on CreatePlacementGroup and DescribePlacementGroups. Precision time placement groups and cluster placement groups with a parent precision time placement group ensure instances launch on precision time capable hardware.
* ECS (4.0.100.0)
	* Amazon ECS now supports customizable deployment circuit breaker configurations. Customers can now define the failure threshold or control the failure counting mechanism.
* ElastiCache (4.0.100.0)
	* Updated documentation for the ApplyImmediately parameter in ModifyCacheCluster and ModifyReplicationGroup to clarify modification behavior.
* Evs (4.0.100.0)
	* Amazon EVS introduces a VMware Cloud Foundation (VCF) self-deployed mode, along with new connectors to VCF components such as the Operations and SDDC managers to monitor coverage and usage.
* Glue (4.0.100.0)
	* Added the UpdateAsset operation to set the business name and description for an existing AWS Glue Data Catalog asset.
* Imagebuilder (4.0.100.0)
	* Adds support for AMI watermarks in Image Builder.
* Lambda (4.0.100.0)
	* Lambda now supports self-managed S3 buckets for Lambda code storage giving you the option for Lambda to reference a copy of your source code from your own S3 buckets. This allows you to maintain a single copy of your source code and manage your own code storage limits.
* PCS (4.0.100.0)
	* Add support for in-place Slurm version upgrades on existing clusters by accepting scheduler.version in UpdateCluster.
* PinpointSMSVoiceV2 (4.0.100.0)
	* This launch is an expansion of our Q1 RCS for business launch where we will release an API that supports rich media and interactive messaging elements.
* RDSDataService (4.0.100.0)
	* Updated documentation to remove Aurora Serverless V1 references.
* ResourceExplorer2 (4.0.100.0)
	* Added CFN resource type fields for Search and ListSupportedResourceTypes responses. Added SLRec field for ServiceView
* SageMakerFeatureStoreRuntime (4.0.100.0)
	* Add support for ListRecords and BatchWriteRecord APIs to Feature Store.
* VPCLattice (4.0.100.0)
	* Amazon VPC Lattice now supports mutable idle timeout configuration on VPC Lattice Services
* WAFV2 (4.0.100.0)
	* AWS WAF added support for associating AWS WAF web ACLs with Amazon Bedrock AgentCore Gateway resources. You can now use AssociateWebACL, DisassociateWebACL, GetWebACLForResource, and ListResourcesForWebACL to protect your AgentCore Gateways with AWS WAF.
* Extensions.CborProtocol (4.0.100.0)
	* Use Lax CBOR conformance mode in the writer pool to avoid per-request map-key sorting, reducing marshal CPU for key-heavy payloads.
* Extensions.Logging.ILoggerAdaptor (4.0.100.0)
	* ILoggerAdapter ConfigureAWSSDKLogging now throws when called with null ILoggerFactory
* Core 4.0.100.0
	* One time synchronized package versions to mark build system changes.
	* Reduce memory allocations in CBOR request marshalling by encoding directly into a pooled buffer.
	* Remove unnecessary allocation for unused exceptions in `FallbackRegionFactory.GetRegionEndpoint` (https://github.com/aws/aws-sdk-net/pull/4448)
	* Small performance improvements in `AWSSDKUtils` class (https://github.com/aws/aws-sdk-net/pull/4447)
	* All service and extension packages updated to require new Core

### 4.0.276.0 (2026-06-23 01:32 UTC)
* Kafka (4.0.12.0)
	* Amazon MSK Replicator now supports mTLS authentication when connecting to external Apache Kafka clusters, enabling customers to replicate data from clusters that require mutual TLS for client authentication. This capability is supported when replicating to Amazon MSK Express brokers.

### 4.0.275.1 (2026-06-22 21:15 UTC)
* Core 4.0.9.7
	* Revert change in Core 4.0.9.4 due to multiple regressions
	* All service and extension packages updated to require new Core

### 4.0.275.0 (2026-06-22 19:05 UTC)
* ApplicationSignals (4.0.10.0)
	* Application Signals now supports dynamic instrumentation and Service Events telemetry. Add instrumentation at runtime without restarts, and use fine-grained profiling data to quickly pinpoint latency and error root causes.
* BedrockAgentCore (4.0.31.0)
	* Adds an optional extractionMode field to CreateEvent. SKIP retains the event in short-term memory but excludes it from long-term memory extraction.
* CloudWatchLogs (4.0.29.0)
	* CloudWatch Logs Updates - New APIs introduced to support syslog ingestion to a log group. For more information, see CloudWatch Logs API documentation.
* DirectConnect (4.0.6.0)
	* Added VIF rate limiting support for AWS Direct Connect, allowing customers to set bandwidth allocations on virtual interfaces to manage traffic on dedicated connections.
* EC2 (4.0.94.0)
	* This release adds support for AMI Watermark and Allowed AMIs integration
* GuardDuty (4.0.23.0)
	* Added AI-powered investigations that automatically analyze security findings, correlate related activity, and produce structured summaries with risk assessment, confidence scoring, MITRE technique classification, and actionable next steps.
* Kafka (4.0.11.0)
	* Amazon MSK Replicator now supports mTLS authentication when connecting to external Apache Kafka clusters, enabling customers to replicate data from clusters that require mutual TLS for client authentication. This capability is supported when replicating to Amazon MSK Express brokers.
* Lambda (4.0.19.0)
	* Add support for tagging Network Connector resources in AWS Lambda.
* LambdaCore (4.0.0.0)
	* Initial release of the AWS Lambda Core SDK with APIs to create, manage, and tag network connectors that enable Lambda compute resources to access private resources in your Amazon VPC.
* LambdaMicrovms (4.0.0.0)
	* Lambda MicroVMs GA launch. Lambda MicroVMs enable isolated and highly responsive execution of user-supplied or LLM-generated code.
* MediaConnect (4.0.10.0)
	* AWS MediaConnect now supports Content Quality Analysis for Router Inputs, enabling detection of black frames, frozen frames, and silent audio with configurable thresholds.
* Omics (4.0.13.0)
	* Adds support for scratch ephemeral storage mounted at tmp
* QuickSight (4.0.27.0)
	* Updated the Amazon Quick Spaces API to remove unsupported SPACE and ARTIFACT values from the SpaceQuickSightResourceType enum.

### 4.0.274.0 (2026-06-19 18:16 UTC)
* AppStream (4.0.13.0)
	* Amazon WorkSpaces Agent Access now supports domain-joined fleets for enterprise identity integration, real-time agent observation with instant stop controls, and MCP tool forwarding for lower-latency, cost-effective desktop tool access.
* BedrockAgent (4.0.11.0)
	* Add support for metadata-only retrieval on GetFlow, GetFlowVersion, and GetPrompt APIs.
* Connect (4.0.48.0)
	* This is the release for point based scoring system and the evaluation form validation project
* Glue (4.0.34.0)
	* Adds the SearchAssets operation for discovering assets in the AWS Glue Data Catalog using full-text search and filters. Minor naming refinements across the Glossary Terms and Attachment APIs for consistency.
* OpenSearchService (4.0.24.0)
	* This release introduces data source attachment APIs, enabling users to attach and detach Amazon OpenSearch Service domains and Amazon OpenSearch Serverless collections to an OpenSearch application.

### 4.0.273.0 (2026-06-18 18:17 UTC)
* ApplicationAutoScaling (4.0.4.0)
	* Adds support for ECS high-resolution predefined scaling metrics (ECSServiceAverageCPUUtilizationHighResolution, ECSServiceAverageMemoryUtilizationHighResolution) enabling 20-second metric periods for faster scaling
* Batch (4.0.11.0)
	* Adds Support for ordered allocation strategies- BEST-FIT-PROGRESSIVE-ORDERED or SPOT-CAPACITY-OPTIMIZED-PRIORITIZED
* CloudWatchLogs (4.0.28.0)
	* Added optional startFromHead parameter to FilterLogEvents enabling descending timestamp order (newest first) when set to false. Default true preserves existing ascending order. Reverse sorting requires a startTime on or after Jan 1, 2024.
* CognitoIdentityProvider (4.0.10.0)
	* In order to support the new TLS Self-Service feature, this change adds SecurityPolicyType to CustomDomainConfigType. During CreateUserPoolDomain and UpdateUserPoolDomain this is used to select a custom domain's TLS enforcement, and for DescribeUserPoolDomain it informs users about the current TLS.
* ComputeOptimizer (4.0.9.0)
	* This release surfaces two new metrics Volume IOPS Exceeded and Volume Throughput Exceeded into EBS volume rightsizing recommendations.
* DynamoDBv2 (4.0.21.6)
	* Fix regression where null properties cannot be used in a Save operation (https://github.com/aws/aws-sdk-net/issues/4438)
	* Fix empty ExpressionAttributeNames being sent for batch get ProjectionExpression
* EC2 (4.0.93.4)
	* Documentation updates clarifying CancelCapacityReservation cancellable states
* ECS (4.0.26.0)
	* Amazon ECS services now support high resolution (20 second) CloudWatch metrics for CPUUtilization and MemoryUtilization. Use these metrics for faster service auto scaling.
* EKS (4.0.20.0)
	* Adds support for configurable control plane egress routing in Amazon EKS, allowing you to route control plane egress traffic through your VPC and control how the control plane reaches resources in your network such as webhook servers and OIDC providers.
* GameLift (4.0.12.0)
	* Amazon GameLift Servers has launched support for customizing Linux capabilities in container fleets. You can now specify additional Linux capabilities for containers in a container group definition, giving you finer control over the default Docker capabilities available to your containers.
* HealthLake (4.0.6.0)
	* Adding New Configurations to the FHIR Create Datastore. The new configurations include NLP Configuration, AnalyticsConfiguration, ProfileConfiguration
* Lambda (4.0.18.0)
	* Converging and fixing existing documentation gaps in Lambda SDK
* SageMaker (4.0.66.0)
	* Adds support for automatic AMI patching on HyperPod clusters. Customers can configure patching strategies to automatically apply security patch with zero job termination. Customers can also specify an AMI version at instance group level and update cluster software to a certain AMI version.
* Synthetics (4.0.10.0)
	* CloudWatch Synthetics adds support for multi-location canaries. Customers can now monitor their endpoints from multiple locations with centralized management from a primary location. The SDK includes new parameters for configuring multiple locations and tracking their state.
* Core 4.0.9.6
	* Invalidate the DefaultAWSCredentialsIdentityResolver default-chain credential cache when the shared credentials file is modified, so credentials rotated by an external tool are picked up mid-process without requiring a restart.
	* All service and extension packages updated to require new Core

### 4.0.272.0 (2026-06-17 18:16 UTC)
* BedrockAgent (4.0.10.0)
	* Launching Bedrock Managed Knowledge Bases. Added support for resource-based policies on Knowledge Base resources, enabling cross-account access for Managed Knowledge Bases.
* BedrockAgentCore (4.0.30.0)
	* AgentCore Harness service will be Generally Available at NYS 2026 with this Treb release. Harness will support invoking specific endpoints via the qualifier parameter, AWS Skills for pre-built agent capabilities, and improved validation for skill git source URLs.
* BedrockAgentCoreControl (4.0.43.0)
	* AgentCore Gateway now supports inference targets to LLM providers (direct config or built-in connectors), HTTP passthrough targets with session stickiness, runtime target API schemas, AWS WAF web ACL association with configurable fail-open or fail-close modes, and interceptor payload filtering.
* BedrockAgentRuntime (4.0.10.0)
	* Adds new AgenticRetrieveStream API for managed knowledge bases to use conversation history and autonomously plan for multi-hop multi-KB reasoning with built-in evaluation and access-control. Updates Retrieve API for access-control-based filtering for managed knowledge bases.
* ComputeOptimizerAutomation (4.0.3.0)
	* This launch adds IfExists comparison operators to Compute Optimizer Automation rule criteria, so a rule can include recommended actions whose specified attribute isn't present.
* DevOpsAgent (4.0.8.0)
	* Adds support for Remote A2A (Agent-to-Agent) agent registration and management. Adds new Release Readiness Review and Release Testing capabilities. Adds support for Git managed skills in AWS DevOps Agent.
* ECS (4.0.25.0)
	* Releasing the ability to bring-your-own task-definition for CreateExpressGatewayService and UpdateGatewayExpressService
* Glue (4.0.33.0)
	* This release adds support for Search and Discovery in AWS Glue, letting you and your applications search Data Catalog assets such as table and enrich them with business context and glossary terms.
* MQ (4.0.5.0)
	* This release adds private networking support for Amazon MQ for RabbitMQ. You can now associate AWS RAM resource shares with your broker and retrieve shared resource details using the new DescribeSharedResources API.
* OpenSearchService (4.0.23.0)
	* Adds support for configuring IAM Identity Center options on existing OpenSearch applications via the UpdateApplication API.
* PartnerCentralSelling (4.0.14.0)
	* Cosell Resonate AND Prospecing API Launch with ARN correction
* S3 (4.0.25.1)
	* Fix `PutObject` failing with `ArgumentException` when given a non-seekable zero-length stream that reports its length (https://github.com/aws/aws-sdk-net/issues/4432). The SDK now forces chunked transfer encoding for non-seekable streams so the checksum is sent as a trailing header, instead of requiring seekability for upfront calculation. Seekable streams are unaffected. Note: non-seekable streams that do not report their length still require `ContentLength` to be set on the request.
* SecurityAgent (4.0.5.0)
	* Updated AWS Security Agent SDK model with new APIs for threat modeling, code review, security requirements, and additional integration providers.
* Core 4.0.9.5
	* Add fallback in the `ChecksumUtils` class for future services that won't support chunk encoding.

### 4.0.271.0 (2026-06-16 18:28 UTC)
* DirectConnect (4.0.5.0)
	* Added VIF rate limiting support for AWS Direct Connect, allowing customers to set bandwidth allocations on virtual interfaces to manage traffic on dedicated connections.
* IoTEvents (Removed)
	* AWS IoT Events has been removed from the SDK because it has been discontinued.
* IoTEventsData (Removed)
	* AWS IoT Events Data has been removed from the SDK because it has been discontinued.
* Outposts (4.0.9.0)
	* Adds support for creating an order from quotes.
* Panorama (Removed)
	* AWS Panorama has been removed from the SDK because it has been discontinued.
* PartnerCentralSelling (4.0.13.0)
	* Added Prospecting APIs to convert engagements into AI-enriched leads with scoring insights. Extended Engagement APIs with ProspectingResult and Lead contexts. Added CoSell Scoring to GetAwsOpportunitySummary- quality score, trend, agent-driven recommendations, and engagement classification.
* Route53Resolver (4.0.9.0)
	* Adds supports for PartnerManagedRules
* S3 (4.0.25.0)
	* Added support for annotations. You can now attach up to 1000 annotations (up to 1 MB each) directly to objects and create, retrieve, list, and delete them using new annotation APIs. Also added support for configuring an annotation table in S3 Metadata.
	* Apply PooledContentStream optimization to S3 custom XML marshallers.
* S3Vectors (4.0.6.0)
	* Amazon S3 Vectors now supports paginated QueryVectors requests, returning up to 10,000 results per query.
* SageMaker (4.0.65.0)
	* Add EnableDetailedObservability to Endpoint MetricsConfig. Publishes GPU, host, and framework-native inference metrics to CloudWatch with per-inference-component, availability-zone, and instance dimensions. Adds Inference Component provisioning lifecycle and multi-AZ placement metrics.
* SimSpaceWeaver (Removed)
	* AWS SimSpace Weaver has been removed from the SDK because it has been discontinued.
* Core 4.0.9.4
	* [Breaking Change] When service clients are configured with a service URL and the signing region can not be determined from the host name the SDK would incorrectly default to us-east-1. Now the SDK will detect the default region configured for the environment and use that for signing region. If there is no default region the SDK falls back to the previous behavior and defaults to us-east-1.
	* All service and extension packages updated to require new Core

### 4.0.270.0 (2026-06-15 19:16 UTC)
* BedrockRuntime (4.0.21.0)
	* InvokeGuardrailChecks API evaluates prompts and responses against safety checks (content filters, prompt attacks, sensitive info) without creating guardrail resources. It's a detect-only API, returning numeric scores so you can build adaptive logic as per your application.
* CloudWatchLogs (4.0.27.0)
	* Added endTimeOffset parameter to Scheduled Queries APIs (Create, Update, Get) enabling bounded time window configuration. Introduced scheduleType filter (CUSTOMER MANAGED, AWS MANAGED) for ListScheduledQueries and exposed it in Get and Update responses.
* DataZone (4.0.31.0)
	* Adds support for deleting lineage events in Amazon DataZone.
* Mgn (4.0.10.0)
	* AWS Transform for VMware now supports Amazon FSx for NetApp ONTAP as a target storage. Customers can migrate source server disks directly to FSx for NetApp ONTAP iSCSI LUNs. Target storage is configurable per source server, and compute, network, and storage migrate together in coordinated waves.
* RDS (4.0.21.5)
	* Adding support for RDS SQL Server BYOM and DB2 Community Edition
* SQS (4.0.3.5)
	* Reduce memory allocations in SQS MD5 validation pipeline.
* WAFV2 (4.0.10.0)
	* AWS WAF now supports AI traffic monetization for CloudFront. Configure payment networks and pricing on your web ACL, use the new Monetize rule action to charge AI agents via x402, and monitor revenue with new GetRevenueStatisticsSummary, GetRevenueStatistics, and ListSettlementRecords APIs.
* WorkSpaces (4.0.13.0)
	* Added a validation for null check for ImageIds in DescribeWorkspaceImages API request parameters.
* Core 4.0.9.3
	* Added ComputeMD5Hash(byte[], int, int) overload to ICryptoUtil to support hashing from offset/count ranges without copying.
	* Fix regression where AmazonUnmarshallingException.LastKnownLocation did not display the correct path.
	* All service and extension packages updated to require new Core

### 4.0.269.0 (2026-06-12 18:20 UTC)
* BedrockAgentCore (4.0.29.0)
	* Added tagging and CMK support across optimization, an explanation field in recommendation output, and an insights feature to identify failure patterns, extract user intents, and summarize execution behavior
* BedrockAgentCoreControl (4.0.42.0)
	* Added tagging and CMK support for optimizations and an insights feature to identify failure patterns, extract user intents, and summarize execution behavior
* CertificateManager (4.0.5.0)
	* Certificate transparency logging opt-out is no longer available. Per compliance requirements, all public ACM certificates are automatically recorded in certificate transparency logs. The CertificateTransparencyLoggingPreference option is deprecated.
* DevOpsAgent (4.0.7.0)
	* Adds support for Trigger CRUD APIs (CreateTrigger, GetTrigger, UpdateTrigger, DeleteTrigger, ListTriggers) for managing schedule-based automation triggers in DevOps Agent agent spaces.
* DynamoDBv2 (4.0.21.3)
	* Projection support in TransactGet at the DynamoDBContext level
* EKS (4.0.19.0)
	* Patches missing enum values for EKS updates
* Glue (4.0.32.0)
	* Adds support for retrieving Apache Iceberg table metadata via GetTable. Use the new AttributesToGet parameter with LATEST ICEBERG METADATA to receive schema, partition specs, sort orders, and table properties in the response.
* IdentityManagement (4.0.10.5)
	* Updating documentation for select service-specific credential APIs
* KinesisFirehose (4.0.5.0)
	* Update KeyARN in DeliveryStreamEncryptionConfigurationInput to accept KMS key ARNs only (not alias ARNs), matching service behavior.
* SageMakerRuntime (4.0.4.0)
	* Added support for inline request payloads to the InvokeEndpointAsync operation to allow users to provide the inference payload directly in the request Body (up to 128,000 bytes) as an alternative to uploading the payload to Amazon S3 and passing InputLocation.
* Core 4.0.9.2
	* Eliminate intermediate string and byte[] allocation in XML marshallers.
	* All service and extension packages updated to require new Core

### 4.0.268.0 (2026-06-11 18:18 UTC)
* AWSSupport (4.0.1.0)
	* Adding new BDD representation of endpoint ruleset
* BedrockAgentCore (4.0.28.0)
	* Adds support to perform cross account data plane actions on an AgentCore Memory resource
* BedrockAgentCoreControl (4.0.41.0)
	* Supports deterministic metadata for AgentCore Memory
* DynamoDBv2 (4.0.21.2)
	* Reduce memory allocations in DynamoDB Document Model JSON serialization.
* EKS (4.0.18.0)
	* Introduce new CreateCluster parameters for Amazon EKS local clusters on AWS Outposts. Added etcdInstanceType for configuring the EC2 instance type for dedicated etcd instances, and spreadLevel for configuring the placement group spread level for Kubernetes control plane and etcd instances.
* HealthLake (4.0.5.0)
	* Adds the UpdateFHIRDatastore API and adds analytics, NLP, and profile configuration support to CreateFHIRDatastore and DescribeFHIRDatastore.
* Neptune (4.0.7.0)
	* Amazon Neptune now supports IPv6 dual-stack networking. You can create and manage Neptune DB clusters accessible over both IPv4 and IPv6 by specifying NetworkType as DUAL in CreateDBCluster, ModifyDBCluster, RestoreDBClusterFromSnapshot, and RestoreDBClusterToPointInTime API operations
* Omics (4.0.12.0)
	* Adds support for workflowName in the ListRuns API response.
* Core 4.0.9.1
	* For .NET 8+ reduce allocations when computing the HMAC by using .NET's newer static .NET runtime HashData method

### 4.0.267.0 (2026-06-10 18:18 UTC)
* ConnectHealth (4.0.3.0)
	* Add support for MedicalScribeBinaryAudioEvent in the Medical Scribe streaming input. This new event type lets you send audio as a raw binary payload instead of a base64-encoded value
* EC2 (4.0.93.0)
	* This release adds support for AMI Watermark which a structured identifier that helps in tracking AMI provenance
* ECS (4.0.24.0)
	* Amazon ECS Managed Daemon task definitions now support pidMode and ipcMode parameters. Set shared to allow daemons to share PID or IPC namespaces with co-located tasks on Managed Instances, enabling process tracing and shared memory communication.
* Lightsail (4.0.10.0)
	* This release adds support for Asia Pacific (Hong Kong) (ap-east-1), Europe (Spain) (eu-south-2) and South America (Sao Paulo) (sa-east-1) Regions.
* MediaLive (4.0.23.0)
	* Adding premixer settings to pid and track audio inputs in MediaLIve to allow greater control over mixing audio from multiple source streams including support for AudioPidSelectors made up of multiple audio PIDs.
* PrometheusService (4.0.9.0)
	* Adds supports for out-of-order sample ingestion (default 1-minute window) and a configurable rule query offset to reduce data loss and improve alerting accuracy.
* SageMaker (4.0.64.0)
	* Add support for G6e instances (ml.g6e.xlarge through ml.g6e.48xlarge) on Amazon SageMaker Notebook Instances.
* Signin (4.0.2.0)
	* AWS Sign-In now allows customers to control access to the AWS Management Console using resource-based policies. With this release customers can restrict console access based on network perimeters such as VPC IDs, VPC endpoints, and IP addresses.
* Core 4.0.9.0
	* Reduced allocations when unmarshalling JSON responses by matching property names directly against the Utf8JsonReader instead of building a path string per property.
	* All service and extension packages updated to require new Core

### 4.0.266.0 (2026-06-09 18:18 UTC)
* AWSMarketplaceCommerceAnalytics (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Bedrock (4.0.30.0)
	* Adds support for the Amazon Bedrock account-level data retention APIs PutAccountDataRetention and GetAccountDataRetention.
* BedrockAgentCore (4.0.27.0)
	* Add RetryableConflictException (HTTP 409) to InvokeAgentRuntimeCommand and GetAgentCard to prevent orphaned VMs during concurrent session access. The SDK automatically retries this exception with backoff. Enforcement is not yet active and will be enabled in a future service update.
* CloudWatch (4.0.12.0)
	* This release adds the APIs (AssociateDatasetKmsKey, DisassociateDatasetKmsKey, GetDataset) to manage encryption at rest for OpenTelemetry metrics in CloudWatch using AWS KMS customer managed keys.
* DynamoDBStreams (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* DynamoDBv2 (4.0.21.0)
	* Replace legacy parameter Expected with ConditionExpression in DeleteItem and DeleteItemAsync flow
* EC2 (4.0.92.0)
	* Added TagFieldSpecifications to CreateFlowLogs and DescribeFlowLogs APIs. Customers can now specify tag keys in their Flow Logs subscriptions to capture associated EC2 resource tag values in their logs, enabling tag-based visibility.
* IoTSiteWise (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* Odb (4.0.8.0)
	* Releases Autonomous Database Serverless APIs, autonomousDatabaseOciIntegrationIamRoles, linkedOciTenancyId, linkedOciCompartmentId, and subscriptionErrors fields in GetOciOnboardingStatus API response.
* Outposts (4.0.8.0)
	* Added AWS Outposts APIs for self-service Outposts quoting and ordering. New operations include CreateQuote, GetQuote, UpdateQuote, DeleteQuote, ListQuotes, and ListOrderableInstanceTypes.
* TimestreamQuery (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* TimestreamWrite (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset

### 4.0.265.0 (2026-06-08 18:32 UTC)
* ComputeOptimizer (4.0.8.0)
	* Adds new Idle Recommendation Resource types in the AWS Compute Optimizer API
* CostOptimizationHub (4.0.8.0)
	* Adds new Idle Recommendation types in the Cost Optimization Hub API
* Deadline (4.0.21.0)
	* Added optional identityCenterRegion parameter to AssociateMember APIs to allow managing memberships for users and groups in other regions.
* DevOpsAgent (4.0.6.0)
	* Add Asset APIs for managing versioned assets and asset files in AWS DevOps Agent agent spaces.
* MediaPackageV2 (4.0.15.0)
	* Adds support for DASH Audio Timeline Patternization. This enables your DASH manifests to templatize the repeating patterns that emerge in audio segment timelines. This compacts the total timeline length, utilizing the repeat notation, such that manifests don't grow indefinitely long.
* Mgn (4.0.9.0)
	* AWS Transform discovery tool now supported as network migration input source. You can now use the AWS Transform Discovery tool as a source for network migration alongside modelizeIT, enabling hybrid network migrations for environments running both VMware and non-VMware workloads.
* ObservabilityAdmin (4.0.13.0)
	* CloudWatch Observability Admin extends CentralizationRuleForOrganization APIs to support metrics, enabling centralization of metrics across accounts and Regions alongside logs.
* Omics (4.0.11.0)
	* StartRunBatch API - Add EngineSettings
* TaxSettings (4.0.3.0)
	* Adds support for additional tax information fields for Philippines, Belgium, Chile, France, Poland, and Italy in the Tax Settings API.
* Core 4.0.8.1
	* Optimize AWSSDKUtils.UrlEncode with lookup tables and net8 SIMD fast path
	* All service and extension packages updated to require new Core

### 4.0.264.0 (2026-06-05 18:18 UTC)
* DynamoDBv2 (4.0.20.0)
	* Adding new BDD representation of endpoint ruleset
* EMRServerless (4.0.11.0)
	* Adds support for updating max capacity and custom fields while application is started
* MediaConvert (4.0.19.0)
	* Adds support for configurable number of Clear Lead segments at the beginning of encrypted output. Adds support for multiple trickplay variants.
* PaymentCryptography (4.0.11.0)
	* Adds CloudFormation support for resource-based policies on AWS Payment Cryptography keys.
* QuickSight (4.0.26.0)
	* Adds support for Knowledge Base APIs and Index Capacity API
* SageMaker (4.0.63.0)
	* This release adds support for MLflow experiment tracking in SageMaker inference optimization. CreateAIRecommendationJob and CreateAIBenchmarkJob now accept an optional OutputConfig.MlflowConfig (MLflow App ARN, experiment, run name) to stream benchmark metrics and artifacts to your own MLflow App.
* Core 4.0.8.0
	* Eliminate byte[] copy in JSON marshalling pipeline by keeping pooled buffer in request
	* All service and extension packages updated to require new Core

### 4.0.263.0 (2026-06-04 18:21 UTC)
* AmplifyBackend (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Appflow (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* AppIntegrationsService (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* AuditManager (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* ChimeSDKVoice (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* CloudFormation (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* ConfigService (4.0.9.0)
	* AWS Config now supports internal service-linked rules, allowing AWS service partners to deploy Config rules for customers and use the evaluation results to build enhanced features.
* ConnectParticipant (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* CostExplorer (4.0.13.0)
	* Adding new BDD representation of endpoint ruleset
* DynamoDBv2 (4.0.19.1)
	* Replace legacy parameters with Expression API in DataModel Save operations
* EC2InstanceConnect (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ElasticFileSystem (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* ElasticMapReduce (4.0.11.0)
	* Added support for Spark Connect interactive sessions on Amazon EMR on EC2 with new APIs - StartSession, GetSession, GetSessionEndpoint, ListSessions, and TerminateSession. Added sessionEnabled field in RunJobFlow and DescribeCluster to enable Spark Connect endpoints on EMR clusters.
* GeoMaps (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* Glue (4.0.31.0)
	* AWS Glue Interactive Sessions now supports Apache Spark Connect, enabling remote Spark execution over gRPC with minimal client-side dependencies. Adds GetSessionEndpoint and GetDashboardUrl APIs. Modifies CreateSession now accepts SPARK CONNECT session type.
* GuardDuty (4.0.22.1)
	* Remove unsupported RDS field for filter
* Interconnect (4.0.1.0)
	* Adding new BDD representation of endpoint ruleset
* IVS (4.0.7.0)
	* adds UpdateAdConfiguration operation to AWS IVS low-latency APIs
* Kendra (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* MediaConnect (4.0.9.0)
	* BDD bulk update change rollout
* MediaPackage (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* MediaPackageVod (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* MQ (4.0.4.0)
	* BDD bulk update change rollout
* MWAAServerless (4.0.1.0)
	* Adding new BDD representation of endpoint ruleset
* OpenSearchServerless (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* Route53RecoveryReadiness (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* S3Files (4.0.1.0)
	* Adding new BDD representation of endpoint ruleset
* SageMaker (4.0.62.0)
	* Adds the IncludedData parameter to DescribeModelCard and DescribeModelPackage. Set it to MetadataOnly to retrieve a model card without decrypt permission on the customer managed AWS KMS key (default AllData returns full content). Adds support for the MTRL Job resource in SageMaker Search.
* SageMakerRuntimeHTTP2 (4.0.1.0)
	* Adding new BDD representation of endpoint ruleset
* SignerData (4.0.1.0)
	* Adding new BDD representation of endpoint ruleset
* SimpleNotificationService (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Sustainability (4.0.1.0)
	* Adding new BDD representation of endpoint ruleset
* TaxSettings (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* Uxc (4.0.1.0)
	* Adding new BDD representation of endpoint ruleset
* Wickr (4.0.3.0)
	* AWS Wickr now allows network administrators to configure a maximum session duration for non-SSO users in security groups, and display customizable consent popups to users at login for terms of use or compliance acknowledgements.
* WorkDocs (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* WorkSpaces (4.0.12.0)
	* Adding new BDD representation of endpoint ruleset

### 4.0.262.0 (2026-06-03 18:17 UTC)
* ApiGatewayManagementApi (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* AppConfigData (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* AppFabric (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ApplicationAutoScaling (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ARCRegionswitch (4.0.8.0)
	* ARC Region Switch now supports three new execution blocks for multi-Region database workloads-Amazon Aurora Serverless scaling, Amazon Aurora Provisioned scaling, and Amazon Neptune Global Database failover.
* CloudFront (4.0.17.0)
	* Adding new BDD representation of endpoint ruleset
* CloudTrailData (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* CloudWatchLogs (4.0.26.0)
	* Adding new BDD representation of endpoint ruleset
* ComputeOptimizer (4.0.7.0)
	* This release lets customers extend the lookback period for Amazon EBS volume and Amazon ECS rightsizing recommendations to 32 days.
* Connect (4.0.47.0)
	* SearchContacts Connect API now supports filtering contacts by the AI Agents involved in handling them
* ConnectCampaignService (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ConnectWisdomService (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* CostExplorer (4.0.12.0)
	* Added support for target-coverage-based Savings Plans purchase analysis. The StartCommitmentPurchaseAnalysis API now accepts a new TARGET AVERAGE COVERAGE value for AnalysisType, as well as an optional SavingsPlansTargetCoverage field in SavingsPlansPurchaseAnalysisConfiguration
* DAX (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* DirectConnect (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Inspector2 (4.0.11.0)
	* Inspector support for enhanced scanning
* IoTEvents (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* IoTSecureTunneling (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Kinesis (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* KinesisFirehose (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* LakeFormation (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* Macie2 (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* PinpointSMSVoice (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* RDS (4.0.21.0)
	* Adding new BDD representation of endpoint ruleset
* ResourceGroups (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Route53Profiles (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* S3Outposts (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* SecurityLake (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* SimpleEmail (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* SnowDeviceManagement (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* SocialMessaging (4.0.7.0)
	* Adding support for WhatsApp flow APIs and adding AccessDeniedByMetaException for Template APIs
* TranscribeStreaming (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* VPCLattice (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* WAFRegional (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset

### 4.0.261.0 (2026-06-03 05:56 UTC)
* DynamoDBv2 (4.0.19.0)
	* Replace legacy parameter AttributesToGet with ProjectionExpression and ExpressionAttributeNames in LoadAsync flow
* GeoRoutes (4.0.7.0)
	* Add "standardRegionalEndpoints" back to fix 'Could not connect to the endpoint URL'

### 4.0.260.0 (2026-06-02 18:32 UTC)
* AWSMarketplaceMetering (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* CloudWatch (4.0.11.0)
	* Adding new BDD representation of endpoint ruleset
* EC2 (4.0.91.0)
	* Amazon EC2 now supports self-service cancellation of future-dated Capacity Reservations. A cancellation charge applies based on remaining commitment. Customers can generate a cancellation quote to review charges before confirming.
* ElastiCache (4.0.5.0)
	* Amazon ElastiCache for Valkey now supports durability. This new capability is enabled through a Multi-AZ transactional log, enabling fast recovery and restart during failures.
* GeoRoutes (4.0.6.0)
	* Added Transit and Intermodal travel modes to CalculateRoutes. Plan routes using public transit (bus, subway, train, ferry) or combine transit with driving, taxi, and rental car segments in a single multi-modal route.
* GuardDuty (4.0.22.0)
	* Amazon GuardDuty Runtime Monitoring now supports 3 new SensitiveFileModified finding types (Persistence, PrivilegeEscalation, DefenseEvasion) that detect when security-sensitive system files are modified on EC2 instances or containers, indicating potential compromise through file tampering.
* IoT (4.0.9.1)
	* Fleet indexing documentation update
* KeyspacesStreams (4.0.5.0)
	* Added iterator description to the GetRecords API response for Amazon Keyspaces Change Data Capture (CDC) streams, enabling consumers to track their current position within the stream.
* Lambda (4.0.17.0)
	* Adds configuration for tag propagation to Lambda-managed resources.
* Lex (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* ManagedBlockchain (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* MediaConvert (4.0.18.0)
	* Adding new BDD representation of endpoint ruleset
* MediaLive (4.0.22.0)
	* Adding new BDD representation of endpoint ruleset
* MediaStore (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* MigrationHub (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* MTurk (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Neptune (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* PersonalizeRuntime (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* PI (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Pinpoint (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* PinpointEmail (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Polly (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* RAM (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* Redshift (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* Rekognition (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* ResourceGroupsTaggingAPI (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Route53 (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* Route53Domains (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* S3 (4.0.24.0)
	* Adding new BDD representation of endpoint ruleset
* SageMaker (4.0.61.0)
	* Amazon SageMaker Job is a new service to help you manage various workloads related to model fine tuning, evaluation etc. Two job categories are supported today, AgentRFT for multi-turn agentic reinforcement fine tuning, and AgentRFTEvaluation for evaluating base model or trained model from AgentRFT.
* SagemakerJobRuntime (4.0.0.0)
	* Amazon SageMaker Job Runtime is a new service for managing trajectory data during multi-turn customization jobs. It provides APIs to send inference requests to models during job execution, mark rollouts as complete, and submit reward values for training trajectories.
* SecretsManager (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* SecurityToken (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* ServiceCatalog (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Shield (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* SimpleSystemsManagement (4.0.8.0)
	* Adding new BDD representation of endpoint ruleset
* SimpleWorkflow (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Snowball (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* SQS (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* SSO (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* StepFunctions (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* StorageGateway (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* TranscribeService (4.0.7.0)
	* Release new Language locales including am-ET, es-MX, fa-AF, ht-HT, jv-ID, km-KH, my-MM, sq-AL, ne-NP. The commit shows past locales that have already been release which include cy-gb, ga-ie, gd-gb.
* Transfer (4.0.10.0)
	* Adding new BDD representation of endpoint ruleset
* WAF (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* XRay (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Core 4.0.7.5
	* Fix: Fix an issue where AWS_REGION and AWS_ENDPOINT_URL both being set would cause the region to be nullified.
	* All service and extension packages updated to require new Core

### 4.0.259.0 (2026-06-01 18:19 UTC)
* Amplify (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* ApplicationDiscoveryService (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* AppMesh (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* AppSync (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* AWSHealth (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* CloudWatchEvents (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* CodePipeline (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* CognitoIdentity (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* CognitoIdentityProvider (4.0.9.0)
	* Add support for multi-region replication, enabling synchronization of user data and configurations to a secondary user pool in a standby Region. Add support for customer managed keys (CMK) in AWS KMS for encrypting user pool data at rest.
* CognitoSync (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ConfigService (4.0.8.0)
	* Adding new BDD representation of endpoint ruleset
* CostAndUsageReport (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* DatabaseMigrationService (4.0.10.0)
	* Adding new BDD representation of endpoint ruleset
* DataPipeline (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* DeviceFarm (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* DirectoryService (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* DocDB (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* ECR (4.0.14.0)
	* Adding new BDD representation of endpoint ruleset
* ECS (4.0.23.0)
	* Adding new BDD representation of endpoint ruleset
* ElastiCache (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* ElasticBeanstalk (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* ElasticLoadBalancing (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ElasticLoadBalancingV2 (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* ElasticMapReduce (4.0.10.0)
	* Adding new BDD representation of endpoint ruleset
* Elasticsearch (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* GameLift (4.0.11.0)
	* Adding new BDD representation of endpoint ruleset
* Glacier (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Greengrass (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* IdentityManagement (4.0.10.0)
	* Adding new BDD representation of endpoint ruleset
* Inspector (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* IoT (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* IoTEventsData (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* KeyManagementService (4.0.12.0)
	* Adding new BDD representation of endpoint ruleset
* KinesisAnalytics (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* KinesisVideo (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* KinesisVideoMedia (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Lambda (4.0.16.0)
	* Adding new BDD representation of endpoint ruleset
* LexModelBuildingService (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* LicenseManager (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* Lightsail (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* MachineLearning (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* MarketplaceAgreement (4.0.8.0)
	* Adding Entitlements in SearchAgreements Response
* MarketplaceCatalog (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* MediaStoreData (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Personalize (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* QuickSight (4.0.25.0)
	* This release adds public APIs for Amazon QuickSight Spaces, Agents, and Flows. Spaces APIs enable management of curated resource collections. Agents APIs provide lifecycle control over AI-powered agents that leverage Spaces. Flows APIs add CRUDL APIs for automated workflows.
* S3 (4.0.23.6)
	* Fixed issue where calling `UploadPart` with an unseekable stream and `DisablePayloadSigning` set to true would fail (https://github.com/aws/aws-sdk-net/issues/4010). If the stream reports its length it is used directly (capped at `PartSize` when one is set); `PartSize` is only required for a forward-only stream that cannot report its length.

### 4.0.258.0 (2026-05-29 18:23 UTC)
* Account (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* ApplicationInsights (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ARCZonalShift (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Athena (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* AutoScaling (4.0.11.0)
	* Adding new BDD representation of endpoint ruleset
* AutoScalingPlans (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* BackupGateway (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Bedrock (4.0.29.0)
	* Automated Reasoning checks - Added two build workflows for policies. Iterative Refine Policy uses AI to update policy definitions based on test results and feedback. Resolve Policy Ambiguities consolidates ambiguous variables in Automated Reasoning policies, a common source of ambiguous validation.
* BedrockAgentCoreControl (4.0.40.0)
	* Reference your own AWS Secrets Manager secrets when configuring credential providers, giving you control over encryption, rotation, and access policies instead of using service-managed secrets.
* Budgets (4.0.10.0)
	* Adding new BDD representation of endpoint ruleset
* Chime (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* CloudDirectory (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* CloudHSM (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* CloudHSMV2 (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* CloudSearch (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* CloudSearchDomain (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* CloudTrail (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* CodeBuild (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* CodeCatalyst (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* CodeCommit (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* CodeDeploy (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* CodeGuruSecurity (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* ConnectCampaignsV2 (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* ConnectContactLens (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* DirectoryServiceData (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Drs (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* EntityResolution (4.0.8.0)
	* Adding new BDD representation of endpoint ruleset
* GroundStation (4.0.6.0)
	* Adds support for Alpha-5 satellite number encoding in the Two-Line Element ephemeris format.
* InspectorScan (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* LexModelsV2 (4.0.8.0)
	* Adding new BDD representation of endpoint ruleset
* LexRuntimeV2 (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* MailManager (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* ManagedGrafana (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* MWAA (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* NetworkFlowMonitor (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* Omics (4.0.10.0)
	* Add engineSettings to StartRun and GetRun. Add profiles and profileParameterTemplates to GetWorkflow and GetWorkflowVersion.
* PaymentCryptographyData (4.0.8.0)
	* Adding new BDD representation of endpoint ruleset
* PCS (4.0.16.0)
	* Adding new BDD representation of endpoint ruleset
* PersonalizeEvents (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Proton (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* QBusiness (4.0.8.0)
	* Adding new BDD representation of endpoint ruleset
* QuickSight (4.0.24.0)
	* Adds support for creating, updating, describing, listing, and deleting an OAuthClientApplication resource, a new quicksight resource that allows customers to store OAuth configurations to connect to their databases via 3 Legged OAuth.
* RDSDataService (4.0.3.0)
	* RDS Data API arrays (longValues, doubleValues, stringValues, booleanValues) in ExecuteStatement responses now correctly support null elements. Runtime change for JS v3 and .NET. Compile-time change for C plus plus, .NET, Kotlin, Rust. No impact for Java, Python, Ruby, PHP, Go.
	* `ArrayValue` members `LongValues`, `DoubleValues`, and `BooleanValues` are now `List<long?>`, `List<double?>`, and `List<bool?>`, and preserve null elements returned in SQL arrays. Previously, null elements were coerced to `0`, `0.0`, and `false` (for example, `SELECT ARRAY[1, NULL, 3]::bigint[]` returned `[1, 0, 3]` and now returns `[1, null, 3]`). `StringValues` and nested `ArrayValues` are unchanged -- reference types already preserved null. Existing code that assigns value-type elements to non-nullable variables won't compile; migrate by unwrapping with `.GetValueOrDefault()`, changing the target type to nullable, or using `??` to supply a default.
* Route53RecoveryCluster (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Route53Resolver (4.0.8.0)
	* Added BatchCreateFirewallRule, BatchUpdateFirewallRule, BatchDeleteFirewallRule, and ListFirewallRuleTypes APIs. Added FirewallRuleType support to Firewall Rule APIs.
* SimpleEmailV2 (4.0.14.0)
	* This release introduces support for Tenant Suppression Lists
* SSMGuiConnect (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Synthetics (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* WAFV2 (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* WorkspacesInstances (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Core 4.0.7.4
	* Fix CryptoUtil.ComputeMD5Hash failure in FIPS-enforced environments.
	* All service and extension packages updated to require new Core

### 4.0.257.0 (2026-05-28 18:29 UTC)
* AccessAnalyzer (4.0.8.0)
	* Adding new BDD representation of endpoint ruleset
* AmplifyUIBuilder (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* AppStream (4.0.12.0)
	* Amazon WorkSpaces Applications now supports BYOL (Bring Your Own License). This enables customers to import their own WorkSpaces images and use them in WorkSpaces Applications.
* ARCRegionswitch (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* Artifact (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* AugmentedAIRuntime (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* BackupSearch (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Bedrock (4.0.28.0)
	* Add support for ModelPackageArn in Bedrock's CreateCustomModel API
* BedrockAgentCore (4.0.26.0)
	* Added Harness support for LiteLLM model configuration for third-party model providers. Added S3 and Git skill source types. Added Responses API format for OpenAI and Bedrock models. Added runtimeUserId and runtimeClientError to InvokeHarness.
* BedrockAgentCoreControl (4.0.39.0)
	* Added Harness support for LiteLLM model configuration for third-party model providers. Added S3 and Git skill source types. Added Responses API format for OpenAI and Bedrock models. Added runtimeUserId parameter to InvokeHarness for end-user identification.
* BedrockDataAutomationRuntime (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* BedrockRuntime (4.0.20.0)
	* Support system role in message
* BillingConductor (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* Braket (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* Chatbot (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* ChimeSDKMeetings (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* ChimeSDKMessaging (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* CloudFrontKeyValueStore (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* CodeGuruReviewer (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* CodeStarconnections (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ControlCatalog (4.0.6.0)
	* AWS Control Catalog - Added GovernedProviders response field and inclusion filter to GetControl and ListControls APIs to identify and filter by cloud provider. Added ParameterRequirementSummary response field indicating parameter requirements.
* CostOptimizationHub (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* CustomerProfiles (4.0.14.0)
	* BatchPutProfileObject API adds multiple profile objects to a domain of a given ObjectType in a single API call.
* Deadline (4.0.20.0)
	* Added support for persistent storage on Service-Managed Fleets, allowing customers to configure persistent storage that preserves data across worker sessions which reduces job startup times for workloads with large software installations or asset caches.
* Detective (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* FinSpaceData (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* GeoRoutes (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* GroundStation (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* IoT (4.0.8.0)
	* Adds new connectivity-related fields to Fleet Indexing API requests and responses.
* IotData (4.0.3.0)
	* Adding GetConnection, ListSubscriptions, and SendDirectMessage APIs to IoT Data Plane
* IoTTwinMaker (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* IVS (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* Keyspaces (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* KinesisAnalyticsV2 (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* KinesisVideoSignalingChannels (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* LookoutEquipment (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* MarketplaceReporting (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* MigrationHubStrategyRecommendations (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* NeptuneGraph (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* NetworkMonitor (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* OpenSearchServerless (4.0.8.0)
	* Adds support for deletion protection on collections, ability to create NEXTGEN collection groups and autoscaling visibility for NEXTGEN collection groups
* PCS (4.0.15.0)
	* This release adds support for configuring scaleDownIdleTimeInSeconds at the compute node group level, allowing customers to set different idle timeouts per node group. Previously this setting was only available at the cluster level.
* PinpointSMSVoiceV2 (4.0.8.0)
	* Adding new BDD representation of endpoint ruleset
* PrometheusService (4.0.8.0)
	* Adding new BDD representation of endpoint ruleset
* RedshiftDataAPIService (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* Resiliencehubv2 (4.0.0.0)
	* This is the initial SDK release for the next generation of Resilience Hub.
* Route53RecoveryControlConfig (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* S3Control (4.0.12.0)
	* Update the minimum value of MinStorageBytesPercentage in StorageLensPrefixLevel.SelectionCriteria from 0.1 to 1, aligning the model with the documented contract.
* SageMakerRuntime (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* SecurityAgent (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Signin (4.0.1.0)
	* Adding new BDD representation of endpoint ruleset
* SocialMessaging (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* SSMIncidents (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* SupplyChain (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* TimestreamInfluxDB (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* TrustedAdvisor (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* VerifiedPermissions (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* Wickr (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset

### 4.0.256.0 (2026-05-27 18:22 UTC)
* BCMDashboards (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* BedrockDataAutomation (4.0.10.0)
	* Matcher Fallback extends the CustomOutputConfiguration for the Document modality in DataAutomationProjects, enabling a fallback blueprint when no match is found. A FALLBACK match status is returned, improving the matching experience and guaranteeing customers always receive CustomOutputResults.
* CloudWatchRUM (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* ComputeOptimizer (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* ComputeOptimizerAutomation (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* ConnectCases (4.0.15.0)
	* Adding new BDD representation of endpoint ruleset
* DataExchange (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* DevOpsAgent (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* DocDBElastic (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* EBS (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ECRPublic (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* ECS (4.0.22.0)
	* Add support for Neuron device resource requirements for Amazon ECS
* EKSAuth (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* ElementalInference (4.0.1.0)
	* Added support for smart subtitles in Elemental Inference, enabling automatic generation of subtitles for media content. Available in English, Spanish, French, German, Italian, and Portuguese.
* EventBridge (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* Finspace (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* FIS (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Imagebuilder (4.0.12.0)
	* Adding new BDD representation of endpoint ruleset
* Inspector2 (4.0.10.0)
	* Adding new BDD representation of endpoint ruleset
* IoTDeviceAdvisor (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* IoTFleetWise (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* IoTThingsGraph (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* LaunchWizard (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* LocationService (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* MainframeModernization (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* MarketplaceDeployment (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* MediaLive (4.0.21.0)
	* AWS Elemental MediaLive now supports Smart Subtitles, a new caption source that uses AWS Elemental Inference to automatically generate WebVTT and TTML captions from source audio. Available in English, Spanish, French, German, Italian, and Portuguese.
* MemoryDB (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Mgn (4.0.8.0)
	* Adding new BDD representation of endpoint ruleset
* MPA (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* NovaAct (4.0.1.0)
	* Adding new BDD representation of endpoint ruleset
* Omics (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* OpenSearchService (4.0.22.0)
	* OpenSearch will now support multi-segment paths in JWKS URLs.
* Organizations (4.0.11.13)
	* AWS Organizations now emits CloudTrail events (AccountJoinedOrganization, AccountDepartedOrganization) to the management account for membership changes, including join and departure method and timestamp.
* PartnerCentralBenefits (4.0.1.0)
	* Adding new BDD representation of endpoint ruleset
* PartnerCentralSelling (4.0.12.0)
	* Adding new BDD representation of endpoint ruleset
* PaymentCryptography (4.0.10.0)
	* Adding new BDD representation of endpoint ruleset
* PcaConnectorAd (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* ResourceExplorer2 (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* RTBFabric (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* SageMaker (4.0.60.0)
	* Adds shared environment support for Restricted Instance Groups (RIGs) on SageMaker HyperPod, enabling cross-RIG workload scheduling and FSx sharing. This unlocks shared CPU-GPU environments needed for cost-efficient RL training (e.g., Nova Forge). Adds p6 instance support for recommendation jobs
* SageMakerFeatureStoreRuntime (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* SavingsPlans (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* SecurityIR (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* SimpleDBv2 (4.0.1.0)
	* Adding new BDD representation of endpoint ruleset
* SSMContacts (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* SsmSap (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* SupportApp (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* VoiceID (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* WellArchitected (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* WorkMailMessageFlow (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* WorkSpacesWeb (4.0.10.0)
	* Adding new BDD representation of endpoint ruleset

### 4.0.255.0 (2026-05-26 18:33 UTC)
* AIOps (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* ApplicationCostProfiler (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* AppRunner (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Backup (4.0.13.0)
	* Launching S3 PITR malware scanning support for AWS Backup
* Batch (4.0.10.0)
	* Increase the maximum value of jobExecutionTimeoutMinutes to support longer job timeouts during compute environment infrastructure updates.
* BCMDataExports (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* BedrockAgentCore (4.0.25.0)
	* Adding new BDD representation of endpoint ruleset
* BedrockAgentCoreControl (4.0.38.0)
	* Adding new BDD representation of endpoint ruleset
* BedrockDataAutomation (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* Billing (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* Budgets (4.0.9.20)
	* AWS Budget Name Validation Documentation Updates.
* ChimeSDKIdentity (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ChimeSDKMediaPipelines (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* CleanRooms (4.0.18.0)
	* Adding new BDD representation of endpoint ruleset
* CleanRoomsML (4.0.11.0)
	* Adding new BDD representation of endpoint ruleset
* CodeConnections (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* ConnectHealth (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* ControlCatalog (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* DataZone (4.0.30.0)
	* Added resourceConfigurations and allowUserProvidedConfigurations fields to environment blueprint configuration APIs, enabling customers who migrated from V1 to V2 domains to update resource configurations (such as lineage schedules) programmatically via the SDK.
* DevOpsGuru (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* EMRServerless (4.0.10.0)
	* Adding new BDD representation of endpoint ruleset
* Evs (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* GreengrassV2 (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* GuardDuty (4.0.21.0)
	* Add malware scan support for Continuous Backups, also known as Point-In-Time Recovery Points (PITR).
* IAMRolesAnywhere (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* IdentityStore (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* IoTManagedIntegrations (4.0.8.0)
	* Adding new BDD representation of endpoint ruleset
* Ivschat (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* KeyspacesStreams (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* KinesisVideoWebRTCStorage (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ManagedBlockchainQuery (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* MarketplaceAgreement (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* MediaPackageV2 (4.0.14.0)
	* Adding new BDD representation of endpoint ruleset
* MedicalImaging (4.0.8.0)
	* Adding new BDD representation of endpoint ruleset
* Notifications (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* ObservabilityAdmin (4.0.12.0)
	* Adding new BDD representation of endpoint ruleset
* Odb (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* OSIS (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* PartnerCentralChannel (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* PcaConnectorScep (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Pipes (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* RedshiftServerless (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* ResilienceHub (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* ResourceGroupsTaggingAPI (4.0.3.0)
	* The GetResources API now returns MissingTagKeys in ComplianceDetails, listing tag keys defined as required in the ReportRequiredTagBlock block of the effective tag policy that are absent from the resource.
* Route53GlobalResolver (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* S3Tables (4.0.11.0)
	* Adding new BDD representation of endpoint ruleset
* SagemakerEdgeManager (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* SageMakerGeospatial (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Scheduler (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ServiceDiscovery (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ServiceQuotas (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* SSMQuickSetup (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* WorkSpacesThinClient (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset

### 4.0.254.0 (2026-05-22 18:21 UTC)
* AppConfig (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* ApplicationSignals (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* B2bi (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* BCMPricingCalculator (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* BCMRecommendedActions (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Bedrock (4.0.27.0)
	* Adding new BDD representation of endpoint ruleset
* BedrockAgentRuntime (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* CloudControlApi (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* CodeStarNotifications (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* ControlTower (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* CustomerProfiles (4.0.13.0)
	* Adding new BDD representation of endpoint ruleset
* DataZone (4.0.29.0)
	* Add support for VPC connection
* DSQL (4.0.11.0)
	* Adding new BDD representation of endpoint ruleset
* DynamoDBv2 (4.0.18.5)
	* Updated InternalsVisibleTo entries to reflect the renamed unit-test project assemblies. No customer-visible behavior change.
* EC2 (4.0.90.0)
	* The ModifyInstanceAttribute API now supports modification of EnclaveOptions for the instance as a typed parameter.
* EMRContainers (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ForecastQueryService (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ForecastService (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* FraudDetector (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* FreeTier (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* GameLiftStreams (4.0.7.16)
	* Added new Gen6 stream classes based on the EC2 G6e instance family. These classes are designed for streaming high-fidelity, graphically demanding games and applications that benefit from additional GPU memory and performance.
* GeoPlaces (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* GlueDataBrew (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* InternetMonitor (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Invoicing (4.0.8.0)
	* Adds support for idempotency with a new ClientToken field for the CreateInvoiceUnit, DeleteInvoiceUnit, UpdateInvoiceUnit, DeleteProcurementPortalPreference, PutProcurementPortalPreference, and UpdateProcurementPortalPreferenceStatus APIs.
* IoTWireless (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* IVSRealTime (4.0.8.0)
	* Adding new BDD representation of endpoint ruleset
* KafkaConnect (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* LicenseManagerLinuxSubscriptions (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* LicenseManagerUserSubscriptions (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* MarketplaceDiscovery (4.0.1.0)
	* Adding new BDD representation of endpoint ruleset
* MigrationHubRefactorSpaces (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Neptunedata (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* NetworkFirewall (4.0.12.0)
	* Adding new BDD representation of endpoint ruleset
* NotificationsContacts (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* OAM (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Outposts (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* Panorama (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* PartnerCentralAccount (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* PI (4.0.3.0)
	* Added ListPerformanceAnalysisReportRecommendations API to retrieve recommendations for a performance analysis report. Added analysis configuration support to CreatePerformanceAnalysisReport for enhanced analysis types such as vacuum analysis.
* QConnect (4.0.12.0)
	* Added guardrail assessment results to inference spans in the ListSpans API. You can now see which AI Guardrail policies were evaluated, whether content was blocked or masked, and per-policy details for each Bedrock Converse call
* RecycleBin (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Repostspace (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* S3 (4.0.23.4)
	* Updated InternalsVisibleTo entries to reflect the renamed unit-test project assemblies. No customer-visible behavior change.
* S3Vectors (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* Schemas (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* SecurityAgent (4.0.3.0)
	* Adds support for verification scripts on penetration test findings. Customers can now download executable scripts to independently reproduce confirmed vulnerabilities, with instructions and required environment variables provided for each finding.
* SimpleEmailV2 (4.0.13.0)
	* Adding new BDD representation of endpoint ruleset
* SimSpaceWeaver (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* SSOOIDC (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Tnb (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Core 4.0.7.3
	* Updated InternalsVisibleTo entries in Core to reflect the renamed unit-test project assemblies. No customer-visible behavior change.
	* All service and extension packages updated to require new Core

### 4.0.253.0 (2026-05-21 20:23 UTC)
* ACMPCA (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* APIGateway (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* ApiGatewayV2 (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* AppRegistry (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* AppStream (4.0.11.0)
	* Adding new BDD representation of endpoint ruleset
* Backup (4.0.12.0)
	* Adding new BDD representation of endpoint ruleset
* Batch (4.0.9.6)
	* Clarified CreateComputeEnvironment parameter requirements - serviceRole is required for UNMANAGED compute environments, allocationStrategy is required for EKS compute environments, and compute environments must be created in the ENABLED state.
* BedrockAgent (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* BedrockAgentCoreControl (4.0.37.0)
	* Adds dataset management APIs for creating, versioning, and managing evaluation datasets.
* BedrockRuntime (4.0.19.0)
	* Adding new BDD representation of endpoint ruleset
* CertificateManager (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* CleanRooms (4.0.17.0)
	* Collaboration creators can update payment configurations without recreating the collaboration. When multiple payer candidates are configured for a cost type, analysis runners can specify the actual payer at submission time, providing granular control over billing.
* CleanRoomsML (4.0.10.0)
	* Collaboration creators can update payment configurations without recreating the collaboration. When multiple payer candidates are configured for a cost type, analysis runners can specify the actual payer at submission time, providing granular control over billing.
* Cloud9 (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* CodeArtifact (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* CodeGuruProfiler (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Comprehend (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* ComprehendMedical (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* Connect (4.0.46.0)
	* Adding new BDD representation of endpoint ruleset
* DataSync (4.0.11.0)
	* Adding new BDD representation of endpoint ruleset
* DLM (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* EKS (4.0.17.0)
	* Adding new BDD representation of endpoint ruleset
* Evs (4.0.8.0)
	* A new GetDepotUrl API has been added to retrieve a URL for accessing Amazon EVS custom addon packages. Customers can use this URL to configure vSphere Lifecycle Manager (vLCM) as an online depot source, enabling upgrades of addon components across ESXi hosts.
* FMS (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* FSx (4.0.10.0)
	* Adding new BDD representation of endpoint ruleset
* GlobalAccelerator (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* GuardDuty (4.0.20.0)
	* Adding new BDD representation of endpoint ruleset
* HealthLake (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* IoTJobsDataPlane (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* Kafka (4.0.10.0)
	* Adding new BDD representation of endpoint ruleset
* KendraRanking (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* KinesisVideoArchivedMedia (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* MarketplaceEntitlementService (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* MediaConnect (4.0.8.0)
	* Adds support for controlling the timecode source of NDI flow outputs.
* MediaTailor (4.0.9.0)
	* Adding new BDD representation of endpoint ruleset
* MigrationHubConfig (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* MigrationHubOrchestrator (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* NetworkManager (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* Pricing (4.0.5.0)
	* Adding new BDD representation of endpoint ruleset
* QApps (4.0.3.0)
	* Adding new BDD representation of endpoint ruleset
* QuickSight (4.0.23.0)
	* Adding new BDD representation of endpoint ruleset
* Route53Resolver (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* SageMaker (4.0.59.0)
	* Add support for disabling home EFS file system creation on SageMaker domains.
* SageMakerMetrics (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* SecurityHub (4.0.11.0)
	* Adding new BDD representation of endpoint ruleset
* ServerlessApplicationRepository (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* Signer (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* SSOAdmin (4.0.7.0)
	* Adding new BDD representation of endpoint ruleset
* Textract (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset
* TranscribeService (4.0.6.0)
	* Adding new BDD representation of endpoint ruleset
* Translate (4.0.2.0)
	* Adding new BDD representation of endpoint ruleset
* VerifiedPermissions (4.0.8.0)
	* Support hard deleting policy store aliases. Users can now delete an alias and immediately reassign it to a different policy store without waiting for the soft-delete retention period.
* WorkMail (4.0.4.0)
	* Adding new BDD representation of endpoint ruleset

### 4.0.252.0 (2026-05-20 18:24 UTC)
* BedrockRuntime (4.0.18.0)
	* Supporting Request Metadata for Invoke Model and Invoke Model with Response Stream
* CustomerProfiles (4.0.12.0)
	* Amazon Connect Customer Profiles adds support for item catalog columns in RecommenderSchema, ExcludedColumns in Create and Update Recommender to specify columns to exclude from training, and the ability to disable automatic retraining by setting TrainingFrequency to 0.
* KeyManagementService (4.0.11.0)
	* AWS KMS now supports creating grants for AWS service principals using new GranteeServicePrincipal and RetiringServicePrincipal parameters. This release adds SourceArn grant constraint and three condition keys for controlling CreateGrant access. For more information, see Grants in AWS KMS.
* MWAA (4.0.4.4)
	* Updated API documentation to describe the PublicAndPrivate webserver access mode.
* PaymentCryptographyData (4.0.7.0)
	* GenerateAuthRequestCryptogram API launch.
* Extensions.NETCore.Setup (4.0.4.0)
	* Added new callback for the `AddAWSService` and similar methods allowing customization of the service client config before being used to create the service client. For example the callback can be used to configure the `HttpClientFactory` with an implementation coming from the DI using the `IHttpClientFactory` provided by Microsoft.
	* Note: Callers passing a literal null as the second argument to AddAWSService or AddKeyedAWSService may need to cast (e.g., (AWSOptions)null) to resolve overload ambiguity.
* Core 4.0.7.2
	* Remove outdated xamarin links on httpClientFactory docs.

### 4.0.251.0 (2026-05-19 18:24 UTC)
* BedrockAgentCore (4.0.24.0)
	* Add RetryableConflictException (HTTP 409) to InvokeAgentRuntime and StopRuntimeSession to prevent orphaned VMs during concurrent session access. The SDK automatically retries this exception with backoff. Enforcement is not yet active and will be enabled in a future service update.
* DevOpsAgent (4.0.4.0)
	* Added a new serviceType mcpserversigv4 service and association. This provides feature to register MCP sigv4 authorization based MCPs
* GuardDuty (4.0.19.0)
	* Adding support for exposure and vulnerability context from AWS Security Hub in GuardDuty Extended Threat Detection attack sequence findings.
* ManagedGrafana (4.0.5.0)
	* Introduce degraded workspace status as a possible Amazon Managed Grafana workspace status, and a new field named degraded workspace reason which informs customers why the workspace is degraded in the DescribeWorkspace API response.
* RTBFabric (4.0.6.0)
	* This release is to deprecate 'inboundLinksCount' field in GetResponderGateway response and introduce the new field 'linksRequestedCount' to replace it.
* SageMaker (4.0.58.0)
	* Add support for ml.p5.4xlarge and ml.p5en.48xlarge instances on SageMaker Notebook Instances Platform.

### 4.0.250.0 (2026-05-18 18:30 UTC)
* AccessAnalyzer (4.0.7.0)
	* Services manage service-linked analyzers through dedicated APIs - CreateServiceLinkedAnalyzer and DeleteServiceLinkedAnalyzer that separate service-linked specific operations from customer-managed operations. It also shows up in ListAnalyzers and GetAnalyzer responses.
* Connect (4.0.45.0)
	* Amazon Connect Cases now supports SLA durations of up to 2 years (1,051,200 minutes), increased from the previous maximum of 90 days (129,600 minutes). This enables you to track long-running service level agreements for cases that require extended resolution timelines.
* EC2 (4.0.89.0)
	* Amazon VPC IP Address Manager (IPAM) now supports tags on IPAM pool allocations, enabling all standard tagging features for allocations including tag-on-create.
* ECS (4.0.21.0)
	* Amazon ECS now supports Pause lifecycle hooks for service deployments, allowing customers to automatically pause deployments at specified stages and use the new ContinueServiceDeployment API to continue or roll back with confidence.
* Evs (4.0.7.5)
	* Amazon EVS now supports up to 32 hosts per EVS environment, increasing the previous host limit to allow a larger scale of VMware workload deployments and reduce operational overhead.
* IVS (4.0.5.0)
	* Adds support for up to 3 mediaTailorPlaybackConfiguration objects in an ad configuration resource
* QuickSight (4.0.22.0)
	* Support for dataset enrichment and geo spatial in new data preparation experience

### 4.0.249.0 (2026-05-15 19:41 UTC)
* CloudWatchLogs (4.0.25.0)
	* Updating the max limit for start query api parameter.
* MediaPackageV2 (4.0.13.0)
	* This release adds support for AvailabilityStartTimeConfiguration in MediaPackageV2 DASH manifests
* PartnerCentralSelling (4.0.11.0)
	* Enable TCV intake on Opportunity to improve Opportunities Hygiene and downstream revenue attribution.
* Core 4.0.7.1
	* Reduced CPU on the JSON unmarshalling hot path by removing a redundant Convert.ChangeType conversion in StringUnmarshaller.
	* Reduced per-response allocations in JSON unmarshalling by deferring StreamReader construction in JsonUnmarshallerContext until Peek() is called.
	* All service and extension packages updated to require new Core

### 4.0.248.0 (2026-05-14 18:18 UTC)
* Bedrock (4.0.26.0)
	* Advanced Prompt Optimization (AdvPO) allows you to optimize and migrate your prompts for any model on Bedrock by automatically evaluating responses and rewriting prompts to improve performance. This release provides a programmatic way to create, get, list, stop, and delete AdvPO jobs.
* CloudFront (4.0.16.0)
	* Adding a new boolean for OCSP Revocations in Viewer mTLS Create and Update APIs, and adding a new 'Passthrough' option for TrustStore modes
* DatabaseMigrationService (4.0.9.0)
	* Add 9 SDK waiters for DMS Schema Conversion async operations. Eliminates manual polling for import, assessment, conversion, export, and creation jobs.
* DataZone (4.0.28.0)
	* Adds support for SageMaker Unified Studio notebook operations, including notebook import and export
* Glue (4.0.30.0)
	* Release --has-databases parameter for AWS Glue get-catalogs API, which filters catalog responses to include only those capable of containing databases, excluding parent catalogs that hold only other catalogs. Remove model-level validation on partition index list size for AWS Glue tables.
* ManagedGrafana (4.0.4.0)
	* Adds support for dual-stack (IPv4 and IPv6) connectivity to Amazon Managed Grafana workspaces. Customers can configure the ipAddressType parameter when creating or updating a workspace to choose between IPv4-only or dual-stack (IPv4 and IPv6) access.
* Mgn (4.0.7.0)
	* Introducing new option for security groups mapping - with MAP-DHCP the service translates security rules from your source environment with DHCP compatibility.
* QConnect (4.0.11.0)
	* ListModels is an API that returns the available AI models for a Connect Assistant based on its region and AI prompt type.
* Core 4.0.7.0
	* Fixed JSON deserialization of settings files with trailing commas on .NET 8 by adding AllowTrailingCommas to source-generated serializer contexts.
	* On Unix/macOS, SSO token and Login token cache files are now created with 0600 (owner read/write only) and cache directories with 0700 (owner only). Behavior is configurable via AWSConfigs.RestrictFilePermissions.
	* All service and extension packages updated to require new Core

### 4.0.247.0 (2026-05-13 18:21 UTC)
* ARCRegionswitch (4.0.6.0)
	* Adds support for enabling and disabling Lambda event source mappings in Region switch plans.
* Batch (4.0.9.3)
	* Adds a billing callout to docs regarding using the CE Scale Down Delay feature
* BedrockAgentCoreControl (4.0.36.0)
	* Adds support for read-only summary APIs for Policy Engine, Policy, and Policy Generation resources, enabling metadata retrieval without KMS decryption for AWS Config integration.
* BillingConductor (4.0.6.0)
	* Add ConflictException to UpdateCustomLineItem operation.
* Connect (4.0.44.0)
	* This change added three new EventSourceName for schedule notification feature
* ConnectCampaignsV2 (4.0.8.0)
	* This release added support for Outbound Campaign timezone detection using all available contact methods
* ConnectCases (4.0.14.0)
	* Amazon Connect Cases now supports SLA durations of up to 2 years (1,051,200 minutes), increased from the previous maximum of 90 days (129,600 minutes). This enables you to track long-running service level agreements for cases that require extended resolution timelines.
* DSQL (4.0.10.0)
	* Added support for Amazon Aurora DSQL change data capture (CDC) streams that deliver row-level database changes to Amazon Kinesis in JSON format. Includes CreateStream, GetStream, ListStreams, and DeleteStream operations.
* EC2 (4.0.88.0)
	* Include length limits in the SDK and documentation for text fields in Image (AMI) APIs such as the image name and description
* Elasticsearch (4.0.6.0)
	* Adds support for AutomatedSnapshotPauseOptions.
* Glue (4.0.29.1)
	* AWS Glue now defaults the job timeout to 480 minutes for Glue version 5.0 and later when no timeout value is specified. The default remains 2,880 minutes for Glue version 4.0 and earlier.
* Lightsail (4.0.8.0)
	* Added OriginIpAddressTypeEnum (ipv4, ipv6, dualstack) and ipAddressType field to Origin and InputOrigin structures for Lightsail CDN distributions. Allows customers to specify how the distribution connects to origins, using IPv4, IPv6, or dualstack networking
* OpenSearchService (4.0.21.0)
	* Adds support for AutomatedSnapshotPauseOptions.
* PartnerCentralAccount (4.0.3.0)
	* Added ServiceQuotaExceededExceptions for Profile operations
* PCS (4.0.14.0)
	* Add support for Amazon EC2 Interruptible-ODCR
* QuickSight (4.0.21.0)
	* Adds five new custom permission option for Quick Apps so that these capabilities can be controlled by public SDK and CLI.
* Redshift (4.0.6.19)
	* Added rg.xlarge and rg.4xlarge to valid NodeType values and updated documentation for CreateCluster, ModifyCluster, ResizeCluster, and RestoreFromClusterSnapshot APIs to reflect RG node type support.
* RTBFabric (4.0.5.0)
	* Customers can now configure custom domain names for their RTB Fabric gateways. This enables partners to use their own branded domain for RTB traffic instead of the default rtbfabric endpoint
* SageMaker (4.0.57.0)
	* Adds execution role session name mode to reflect user identity in Studio. Adds Flexible Training Plans on Studio apps. Adds restricted model packages to control access to proprietary model artifacts via IAM. Fixed instance type parity between inference endpoints and managed shadow tests.
* SecurityAgent (4.0.2.0)
	* Add support for code reviews, a new resource type that enables automated security-focused static analysis of source code repositories.
* SocialMessaging (4.0.5.0)
	* Adds parameters to call the GetWhatsAppMessageTemplate and UpdateWhatsAppMessageTemplate APIs with a template name and language code in place of the template ID. Linked WhatsApp accounts also describe whether the WABA is onboarded to Meta's Marketing Messages API.
* StepFunctions (4.0.3.0)
	* Updated default SDK endpoints for AWS Step Functions in AWS GovCloud (US) regions. The default Dual-Stack endpoints now resolve to "states-fips" prefixed hostnames. There are no changes to service behavior. No customer action is required.
* Core 4.0.6.2
	* Cache credentials sourced from profiles when calling using the DefaultAWSCredentialsIdentityResolver's ResolveIdentity rather than doing a full file read every time a profile is specified on the config.
	* Introduce a new internal CredentialsGenerator CachedProfileCredentialResolver which handles caching of profiles and resolving of credentials via profile.
	* All service and extension packages updated to require new Core

### 4.0.246.0 (2026-05-07 18:38 UTC)
* BCMDataExports (4.0.4.0)
	* With this release, customers can configure their data exports to generate additional integration artifacts for Athena and Redshift.
* BedrockAgentCore (4.0.23.0)
	* Launching AgentCore payments - a capability that provides secure, instant microtransaction payments for AI agents to access paid APIs, MCP servers, and content. It handles payment processing for x402 protocol, payment limits, and 3P wallet integrations with Coinbase CDP and Stripe (Privy).
* BedrockAgentCoreControl (4.0.35.0)
	* Launching AgentCore payments - a capability that provides secure, instant microtransaction payments for AI agents to access paid APIs, MCP servers, and content. It handles payment processing for x402 protocol, payment limits, and 3P wallet integrations with Coinbase CDP and Stripe (Privy).
* EC2 (4.0.87.0)
	* DescribeInstanceTypes now accepts an IncludeUnsupportedInRegion parameter. When set, the response also lists instance types that are not available in the current Region. Each instance type includes a SupportedInRegion field indicating its regional availability.
* GuardDuty (4.0.18.6)
	* This is a documentation update
* Invoicing (4.0.7.0)
	* Updated ListInvoiceSummaries API to add new ReceiverRole filter in Request and Response
* Route53Resolver (4.0.6.0)
	* Adds supports for DNS64 on inbound endpoints and IPv6 forwarding through the internet gateway (IGW) on outbound endpoints, making it easier to manage hybrid DNS across IPv4 and IPv6 networks.
* Extensions.NETCore.Setup (4.0.3.37)
	* Fix #3538. Allow service specific endpoints to work with SSO profiles.

### 4.0.245.0 (2026-05-06 18:38 UTC)
* BedrockAgentCoreControl (4.0.34.0)
	* Adds support for bring-your-own file system in AgentCore Runtime. Developers can mount Amazon S3 Files and Amazon EFS access points directly into agent sessions using filesystemConfigurations.
* Glue (4.0.29.0)
	* Adds support for a CustomLogGroupPrefix parameter in StartDataQualityRulesetEvaluationRun to specify custom CloudWatch log group paths, and a RulesetName filter in ListDataQualityRulesetEvaluationRuns to filter evaluation runs by ruleset name.
* Imagebuilder (4.0.11.0)
	* The ImportDiskImage API now enforces a maximum character limit of 128 characters on the image name field.
* LexModelsV2 (4.0.7.0)
	* Amazon Lex V2 introduces audio filler support for speech-to-speech bots. Configure melody or typing sounds that play during backend processing to reduce perceived latency and maintain a natural conversational experience for callers.
* MWAA (4.0.4.0)
	* Amazon MWAA now supports a PublicAndPrivate webserver access mode. The Airflow web server is accessible over both public and private endpoints, enabling workers in VPCs without internet access to reach the Task API privately while retaining public access to the Airflow UI.
* S3 (4.0.23.0)
	* Validate outpost access point resource name
* SageMaker (4.0.56.0)
	* Amazon SageMaker HyperPod now returns ImageVersionStatus in DescribeCluster, DescribeClusterNode, and ListClusterNodes responses, indicating whether cluster instances are running the latest available image version.
* SecurityHub (4.0.10.0)
	* Release GenerateRecommendedPolicyV2 and GetRecommendedPolicyV2 APIs. This supports generating and retrieving policy recommendations to remediate unused permissions findings that are now being supported on Security Hub.
* Extensions.Bedrock.MEAI (4.0.8.0)
	* (Preview) Add Bedrock Nova Sonic realtime provider implementing `IRealtimeClient` / `IRealtimeClientSession` for real-time bidirectional audio conversations with tool calling support.

### 4.0.244.0 (2026-05-05 18:16 UTC)
* CleanRoomsML (4.0.9.0)
	* Increase max configurable output limits in the Clean Rooms ML configured model algorithm association resource.
* CloudFront (4.0.15.0)
	* Adds support for tagging CloudFront Functions and KeyValueStores resources.
* MarketplaceAgreement (4.0.6.0)
	* With this release, Agreements API provides a programmatic way to generate quotes, accept offers, track charges and entitlements, manage renewals and cancellations, and streamline operations entirely through APIs without navigating to the AWS Marketplace website or AWS Management Console.
* MediaTailor (4.0.8.0)
	* Added support for Monetization Functions. Monetization Functions let you enrich ad requests with external data and transform session parameters using JSONata expressions, without deploying custom infrastructure.
* MedicalImaging (4.0.7.0)
	* Add support for DICOM Json Metadata Override features in startDICOMImportJob API
* OpenSearchService (4.0.20.0)
	* Amazon OpenSearch Service now supports VPC egress, enabling outbound traffic from your OpenSearch domain to route privately through your VPC instead of the public internet.
* Route53Domains (4.0.4.0)
	* This release adds the TLDInMaintenance exception.
* SageMaker (4.0.55.0)
	* Adds support for ml.p5.4xlarge instance type for SageMaker Studio JupyterLab and CodeEditor apps for IAD (us-east-1), NRT (ap-northeast-1), BOM (ap-south-1), CGK (ap-southeast-3), GRU (sa-east-1), PDX (us-west-2), CMH (us-east-2).

### 4.0.243.0 (2026-05-04 18:24 UTC)
* BedrockAgentCoreControl (4.0.33.0)
	* Amazon Bedrock AgentCore gateways now support MCP Sessions and response streaming from MCP targets. Session timeouts can be set between 15 minutes and 8 hours, and response streaming enables forwarding stream events sent by MCP targets to gateway users.
* CloudWatchLogs (4.0.24.0)
	* Adding an additional optional deliverySourceConfiguration field to PutDeliverySource API. This enables customers to pass service-specific configurations through IngestionHub such as tracing enablement or sampling rates that will be propagated to the source resource.
* EC2 (4.0.86.0)
	* This feature allows customers to change the tunnel bandwidth on existing VPN connections using the ModifyVpnConnectionOptions API
* GeoRoutes (4.0.4.0)
	* Added support for TravelTimeExceedsDriverWorkHours, ViolatedBlockedRoad, and ViolatedVehicleRestriction notice codes to the CalculateRoutes API response.
* LexModelBuildingService (4.0.3.0)
	* Lex V1 is deprecated, use Lex V2 instead
* MediaLive (4.0.20.0)
	* Updates the type of the MediaLiveRouterOutputConnectionMap.
* SecurityAgent (4.0.1.0)
	* AWS Security Agent is adding a new target domain verification method for private VPC penetration testing. Additionally, the target domain resource will now have a verification status reason field to surface additional details about domain verification
* VPCLattice (4.0.5.0)
	* Amazon VPC Lattice now supports privately resolvable DNS resources
* Extensions.Bedrock.MEAI (4.0.7.0)
	* Update `IChatClient` with latest `BedrockRuntime` / M.E.AI (adding support for multi-modal tool returns and citations with URIs)
* Core 4.0.6.1
	* Add thread safety note to all generated service client classes (https://github.com/aws/aws-sdk-net/issues/2098)
	* All service and extension packages updated to require new Core

### 4.0.242.0 (2026-05-01 18:26 UTC)
* AppStream (4.0.10.0)
	* Amazon WorkSpaces Applications now enables AI agents to securely operate desktop applications. Administrators configure stacks to provide agents access to WorkSpaces. Agents can click, type, and take screenshots. Agents authenticate with AWS IAM credentials with activity logged in AWS CloudTrail.
* CloudWatch (4.0.10.0)
	* This release adds tag support for CloudWatch Dashboards. The PutDashboard API now accepts a Tags parameter, allowing you to tag dashboards at creation time. Additionally, the TagResource, UntagResource, and ListTagsForResource APIs now support dashboard ARNs as resources.
* CloudWatchLogs (4.0.23.0)
	* Adds support for filtering log groups by tags in the ListLogGroups API via the new logGroupTags parameter.
* DynamoDBv2 (4.0.18.0)
	* Replace AttributesToGet usage with ProjectionExpression for batch get requests
* EntityResolution (4.0.7.0)
	* Add support for transitive matching in AWS Entity Resolution rule-based matching workflows. When enabled, records that match through different rules are grouped together into the same match group, allowing related records to be connected across rule levels.
* IdentityManagement (4.0.9.21)
	* Added guidance for CreateOpenIDConnectProvider to include multiple thumbprints when OIDC discovery and JWKS endpoints use different hosts or certificates
* IoT (4.0.7.0)
	* AWS IoT HTTP rule actions now support cross-topic batching, combining messages from different MQTT topics into single HTTP requests.
* QConnect (4.0.10.0)
	* Added reasoning details, statusDescription, and timeToFirstTokenMs fields to the ListSpans response in Amazon Q in Connect to provide visibility into model thinking, error diagnostics, and inference latency metrics.
* QuickSight (4.0.20.0)
	* Add IdentityProviderCACertificatesBundleS3Uri for private CA certs with OAuth datasources. 256-char limit for FontFamily in themes. ControlTitleFormatText on all 13 filters. ControlTitleFontConfiguration. ContextRegion for cross-region identity context. Story,scenario in CreateCustomCapability API.
* Extensions.Bedrock.MEAI (4.0.6.12)
	* Fixed TypeInitializationException crash in BedrockChatClient tool calling under NativeAOT caused by circular static initialization in BedrockJsonContext

### 4.0.241.0 (2026-04-30 18:16 UTC)
* BedrockAgentCore (4.0.22.0)
	* AgentCore Identity now supports on-behalf-of token exchange OAuth2. AgentCore Memory now supports metadata for LongTerm Memory Records.
* BedrockAgentCoreControl (4.0.32.0)
	* AgentCore Identity now supports on-behalf-of token exchange OAuth2. AgentCore Memory now supports metadata for LongTerm Memory Records.
* DataZone (4.0.27.0)
	* Adds support for asynchronous notebook runs
* EKS (4.0.16.0)
	* Vended logs update param for capability vended logs feature
* Kafka (4.0.9.0)
	* Adds support for ZookeeperAccess field to control the Client-Zookeeper connectivity.
* ObservabilityAdmin (4.0.11.0)
	* Observability Admin enablement launch for AWS Kafka, Bedrock Agent Core Workload Identity and OTel metric enablement.
* PaymentCryptography (4.0.9.0)
	* Adds support for resource-based policies on AWS Payment Cryptography keys, enabling cross-account key sharing. Also adds Multi-Party Approval (MPA) team association APIs for protecting sensitive import root public key operations.
* Route53GlobalResolver (4.0.2.0)
	* Adds support for regions in the UpdateGlobalResolver input.
* SageMaker (4.0.54.0)
	* Add InstancePools support to Endpoint for flexible provisioning across a prioritized list of instance types. Add Specifications support to InferenceComponent for per-instance-type model configurations.
* SSOAdmin (4.0.6.0)
	* Add InstanceArn and IdentityStoreArn in the response of CreateApplication API and IdentityStoreArn in the response of DescribeApplication API
* Core 4.0.6.0
	* [Breaking Change] The AWSSDK ZIP artifact now organizes extension assemblies into dedicated subfolders under `extensions/` (for example, `extensions\CrtIntegration\AWSSDK.Extensions.CrtIntegration.dll`). Each subfolder contains only the extension DLL and its third-party dependencies - transitive `AWSSDK` service DLLs remain in the root directory and are not duplicated. There is no impact for customers installing the SDK via NuGet, which is the recommended installation method as described in our [developer guide](https://docs.aws.amazon.com/sdk-for-net/v4/developer-guide/net-dg-install-assemblies.html).
	* Update `System.Text.Json` dependency to `8.0.6` (for `net472` and `netstandard2.0` frameworks)

### 4.0.240.0 (2026-04-29 18:16 UTC)
* Account (4.0.4.0)
	* Adds AccountState in the response for the GetAccountInformation API. Each state represents a specific phase in the account lifecycle. Use this information to manage account access, automate workflows, or trigger actions based on account state changes.
* BedrockAgentCore (4.0.21.0)
	* Adds batch evaluation for running evaluators against multiple agent sessions with server-side orchestration, AI-powered recommendations for optimizing system prompts and tool descriptions, and AB testing with controlled traffic splitting and statistical significance reporting
* BedrockAgentCoreControl (4.0.31.0)
	* Adds configuration bundles for versioned, immutable agent configuration snapshots with branch-based lineage
* CloudFront (4.0.14.0)
	* Amazon CloudFront now supports cache tag. Tag objects via response headers and invalidate all matching objects in a single request, replacing manual URL tracking and broad wildcards.
* Deadline (4.0.19.0)
	* Adds support for rtx-pro-server-6000 GPU accelerator for service-managed fleets.
* ECR (4.0.13.4)
	* Removes support for registry policy V1
* GameLift (4.0.10.0)
	* Amazon GameLift Servers adds a new DescribeContainerGroupPortMappings API for container fleets, making it easy to discover which connection ports map to your container ports without needing to remotely access the compute.
* MediaPackageV2 (4.0.12.0)
	* This feature adds configuration for specifying SCTE marker handling and allow greater control over generated manifest and segment URIs
* Transfer (4.0.9.0)
	* This launch will increase the limits for customers to list the contents from the remote directories from 10k to 200k.
* WorkSpacesWeb (4.0.9.0)
	* Allow admins to configure IPv6 ranges on IP Access Settings.

### 4.0.239.0 (2026-04-27 19:22 UTC)
* ApplicationSignals (4.0.8.0)
	* Application Signals now supports creating composite Service Level Objectives on Service Operations. Users can now create service SLO on multiple operations.
* BillingConductor (4.0.5.0)
	* Add support for Passthrough pricing plan
* CloudWatchLogs (4.0.22.0)
	* Adds support for selecting all logs sources and types in a single association.
* GameLiftStreams (4.0.7.11)
	* Adds Proton 10.0-4 to the list of runtime environment options available when creating an Amazon GameLift Streams application
* Glue (4.0.28.0)
	* Addition of AdditionalAuditContext to GetPartition, GetPartitions, GetTableVersion, and GetTableVersions
* IVS (4.0.4.0)
	* Adds tags parameter to the CreateAdConfiguration operation
* KeyManagementService (4.0.10.0)
	* KMS GetKeyLastUsage API provides information on the last successful cryptographic operation performed on KMS keys. This new API provides KMS customers with the last timestamp, CloudTrail eventId, and the cryptographic operation that was performed on the key.
* Mgn (4.0.6.0)
	* Added network modernization support, enabling customers to edit, resize, merge, and split VPCs and subnets during migration while retaining functional, non-conflicting IP addresses.
* Omics (4.0.8.0)
	* Enable Public Internet or VPC configuration to BatchRun
* OpenSearchService (4.0.19.0)
	* Amazon OpenSearch Service now supports JWKS URL configuration for JWT authentication
* SageMaker (4.0.53.0)
	* Updated API documentation for endpoint MetricsConfig. Added details on supported metric publish frequencies and clarified how EnableEnhancedMetrics controls utilization and invocation metric behavior.
* WorkSpaces (4.0.11.0)
	* Added support for Protocol as modified resource and added update failure as modification state
* Core 4.0.5.0
	* Add TracerProvider.GetTracer() method overload that accepts Attributes to use to create the Tracer.

### 4.0.238.0 (2026-04-24 18:27 UTC)
* BedrockAgentCoreControl (4.0.30.0)
	* Added support for configuring identity providers and inbound authorizers within a private VPC for AWS Bedrock AgentCore, enabling secure network connection without public internet access
* CloudWatchLogs (4.0.21.0)
	* Adding nextToken and maxItems to the GetQueryResults API.
* Connect (4.0.43.0)
	* Amazon Connect is expanding attachment capabilities to give customers greater flexibility and control. Currently limited to predefined file types, the new feature will allow contact center administrators to customize which file extensions and sizes are supported across chat, email, tasks, and cases.
* ConnectHealth (4.0.1.0)
	* Corrected CreateWebAppConfiguration documentation. Adding slash as an allowed character for the Ambient documentation agent to allow pronoun specifications.
* DynamoDBStreams (4.0.4.27)
	* Remove max-retries from DynamoDB Streams service and depend on values applied in the `AWSSDK.Core` package.
* DynamoDBv2 (4.0.17.11)
	* Remove max-retries from DynamoDB service and depend on values applied in the `AWSSDK.Core` package.
* Evs (4.0.7.0)
	* EVS now supports i7i.metal-24xl EC2 bare metal instance type, delivering high random IOPS performance with real-time latency, ideal for IO intensive and latency-sensitive workloads such as transactional databases, real-time analytics, and AI ML pre-processing.
* Transfer (4.0.8.0)
	* AWS Transfer Family now support configurable IP address types for Web Apps of type VPC, enabling customers to select IPv4-only or dual-stack (IPv4 and IPv6) configurations based on their network requirements.
* Core 4.0.4.0
	* Cache compiled Regex instances in Partition and RegionEndpoint for endpoint resolution performance
	* Implements the updated Retry Behavior behind a feature flag (AWS_NEW_RETRIES_2026).
	* All service and extension packages updated to require new Core

### 4.0.237.0 (2026-04-23 18:19 UTC)
* DataZone (4.0.26.0)
	* Releasing For LakehouseProperties attributes in the Connections API's
* IoTManagedIntegrations (4.0.7.0)
	* Adds "Status" field to provisioning profile operation response types, giving users visibility into the readiness of a provisioning profile to be used for device provisioning.
* OpenSearchService (4.0.18.0)
	* Amazon OpenSearch UI applications now support cross-Region domain association, enabling you to connect OpenSearch Dashboards in one AWS Region to OpenSearch domains in other Regions within the same partition for centralized data visualization.
* PCS (4.0.13.9)
	* This release adds support for Slurm 25.11 with expedited requeue enabled by default for jobs failing due to node issues, configurable requeue delay, health checks at node startup only, and unauthenticated HTTP endpoints disabled by default for improved security.

### 4.0.236.0 (2026-04-22 18:23 UTC)
* Batch (4.0.9.0)
	* Support of S3Files volume type, container start and stop timeouts.
* BedrockAgentCore (4.0.20.0)
	* Adds support for Amazon Bedrock AgentCore Harness data plane APIs, enabling customers to invoke managed agent loops and execute commands on live agent sessions with streaming responses.
* BedrockAgentCoreControl (4.0.29.0)
	* Adds support for Amazon Bedrock AgentCore Harness control plane APIs, enabling customers to create, manage, and configure managed agent loops with customizable models, tools, memory, and isolated execution environments.
* EC2 (4.0.85.0)
	* Managed resource visibility settings control whether resources that AWS services provision on your behalf within your AWS account appear in your Amazon console views and API list operations.
* ECS (4.0.20.0)
	* GPU health monitoring and auto-repair for ECS Managed Instances
* EMRServerless (4.0.9.0)
	* This release adds support for Spark connect sessions starting with release label emr-7.13.0.
* IoTWireless (4.0.6.0)
	* Enable customers to optionally specify a desired confidence level for Cellular and WiFi position estimates. Customers can use this to trade off confidence level and radius of uncertainty based on their needs.
* IVS (4.0.3.0)
	* Adds support for Amazon IVS server-side ad insertion
* Lambda (4.0.15.0)
	* Add Ruby 4.0 (ruby4.0) support to AWS Lambda.
* OpenSearchService (4.0.17.0)
	* Adds support for RollbackServiceSoftwareUpdate API
* OSIS (4.0.5.0)
	* Update the pipeline configuration body character limit for the CreatePipeline API call.
* S3 (4.0.22.0)
	* This release adds five additional checksum algorithms for S3 data integrity (MD5, SHA-512, XXHash3, XXHash64, XXHash128) and support for S3 Inventory on directory buckets (S3 Express One Zone).
* S3Control (4.0.11.0)
	* This release adds support for five additional checksum algorithms for data integrity checking in Amazon S3 - MD5, SHA-512, XXHash3, XXHash64, and XXHash128.
* Core 4.0.3.32
	* [Breaking Change] DefaultAWSCredentialsIdentityResolver implements IDisposable now. Most users will be unaffected since the static GetCredentials() or GetCredentialsAsync() methods are being called.
	* Fix credential resolution issue under high concurrency where multiple threads simultaneously walked the credential chain causing initial service calls to fail.
	* Use MD5.HashData() on .NET 8+ to reduce allocations in CryptoUtil.ComputeMD5Hash.
	* All service and extension packages updated to require new Core

### 4.0.235.0 (2026-04-21 20:12 UTC)
* CognitoIdentityProvider (4.0.8.0)
	* Adding dutch language support for Cognito Managed Login and Terms on Console
* ComprehendMedical (4.0.3.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* ComputeOptimizer (4.0.5.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.0. The SDK will prioritize its most performant protocol.
* ComputeOptimizerAutomation (4.0.1.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.0. The SDK will prioritize its most performant protocol.
* GameLift (4.0.9.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* MarketplaceEntitlementService (4.0.5.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.
* NetworkFirewall (4.0.11.0)
	* Support for new types of partner managed rulegroups for Network Firewall Service
* SageMaker (4.0.52.0)
	* SageMaker AI now supports generative AI inference recommendations. Provide your model and workload, and SageMaker AI optimizes configurations, benchmarks them on real GPUs, and returns deployment-ready recommendations with validated metrics, accelerating the path to production from weeks to hours.
* Snowball (4.0.2.0)
	* This release adds Smithy RPC v2 CBOR as an additional protocol alongside the existing AWS JSON 1.1. The SDK will prioritize its most performant protocol.

### 4.0.234.0 (2026-04-20 18:24 UTC)
* ApplicationSignals (4.0.7.0)
	* Releasing Second phase of SLO Recommendations where you can create recommended SLOs out-of-the box using CreateSLO API
* BedrockAgentCoreControl (4.0.28.0)
	* Supporting listingMode for AgentCore Gateway MCP server targets
* EC2 (4.0.84.0)
	* Added Transit Gateway Integration into AWS Client VPN.
* Evs (4.0.6.0)
	* Amazon EVS now allows you to create connectors to your vCenter appliances and create Windows Server entitlements for virtual machines running in your EVS environments
* GuardDuty (4.0.18.2)
	* Expanded support for new suppression rule fields.
* Kafka (4.0.8.0)
	* Amazon MSK Replicator now supports data migration from external Apache Kafka clusters to Amazon MSK Express brokers. This release adds SaslScram authentication with TLS encryption, enhanced consumer offset synchronization, and customer log forwarding for troubleshooting.
* LocationService (4.0.4.0)
	* This release adds support for new Job APIs for bulk workloads. The initial job type supported is Address Validation. The new APIs added are StartJob, CancelJob, ListJobs, and GetJob.
* ObservabilityAdmin (4.0.10.0)
	* Enablement for Security Hub v2 via Observability Admin Telemetry Rule for account and organization level.
* Core 4.0.3.31
	* Revert internal CI change for generating SDK ZIP artifacts

### 4.0.233.0 (2026-04-17 18:15 UTC)
* CleanRooms (4.0.16.0)
	* This release adds support for configurable spark properties for Cleanrooms PySpark workloads.
* Connect (4.0.42.0)
	* Fixes in SDK for customers using TestCase APIs
* ConnectCampaignsV2 (4.0.7.0)
	* This release adds support for campaign entry limits configuration and hourly refresh frequency in Amazon Connect Outbound Campaigns.
* GroundStation (4.0.4.0)
	* Adds support for updating contacts, listing antennas, and listing ground station reservations. New API operations - UpdateContact, ListContactVersions, DescribeContactVersion, ListAntennas, and ListGroundStationReservations.
* Imagebuilder (4.0.10.0)
	* ImportDiskImage API adds registerImageOptions for Secure Boot control and custom UEFI data. It adds windowsConfiguration for selecting a specific edition from multi-image .wim files during ISO import.
* Neptune (4.0.5.11)
	* Improving Documentation for Neptune
* QuickSight (4.0.19.0)
	* Public release of dashboard customization summary, S3 Tables data source type, Athena cross-account connector, custom sorting for controls, and AI-powered analysis generation.
* SageMaker (4.0.51.0)
	* Adds support for providing NetworkInterface for efa enabled instances and Simplified cluster creation for Slurm-orchestrated clusters with optional Lifecycle Script (LCS) configuration.
* SecurityToken (4.0.6.0)
	* The STS client now supports configuring SigV4a through the auth scheme preference setting. SigV4a uses asymmetric cryptography, enabling customers using long-term IAM credentials to continue making STS API calls even when a region is isolated from the partition leader.
* Extensions.CloudFront.Signers (4.0.1.0)
	* `AmazonCloudFrontUrlSigner` and `AmazonCloudFrontCookieSigner` now support ECDSA private keys in addition to RSA. The key type is detected automatically, so no API changes are required (https://github.com/aws/aws-sdk-net/issues/4304)
	* A `Hash-Algorithm` query parameter (for URLs) or `CloudFront-Hash-Algorithm` attribute (for cookies) is included in the output with the algorithm used to create the signature.
	* Signing methods now accept an optional `HashAlgorithmName` parameter, enabling `SHA-256` signatures for RSA keys. Existing callers that omit the parameter continue to use `SHA-1` for backwards compatibility (https://github.com/aws/aws-sdk-net/issues/4345)
	* Updated `BouncyCastle.Cryptography` dependency from version `2.4.0` to `2.6.2`

### 4.0.232.0 (2026-04-16 18:15 UTC)
* AppStream (4.0.9.0)
	* Add content redirection to Update Stack
* AutoScaling (4.0.10.0)
	* This release adds support for specifying Availability Zone IDs as an alternative to Availability Zone names when creating or updating Auto Scaling groups.
* BedrockAgentCore (4.0.19.0)
	* Introducing NamespacePath in AgentCore Memory to support hierarchical prefix based memory record retrieval.
* CloudWatch (4.0.9.4)
	* Update documentation of alarm mute rules start and end date fields
* CloudWatchLogs (4.0.20.0)
	* Endpoint update for CloudWatch Logs Streaming APIs.
* CognitoIdentityProvider (4.0.7.0)
	* Adds support for passkey-based multi-factor authentication in Cognito User Pools. Users can authenticate securely using FIDO2-compliant passkeys with user verification, enabling passwordless MFA flows while maintaining backward compatibility with password-based authentication
* Connect (4.0.41.0)
	* This release updates the Amazon Connect Rules CRUD APIs to support a new EventSourceName - OnEmailAnalysisAvailable. Use this event source to trigger rules when conversational analytics results are available for email contacts.
* ConnectCases (4.0.13.0)
	* Added error handling for service quota limits
* CustomerProfiles (4.0.11.0)
	* Amazon Connect Customer Profiles adds RecommenderSchema CRUD APIs for custom ML training columns. CreateRecommender and CreateRecommenderFilter now accept optional RecommenderSchemaName.
* DataZone (4.0.25.0)
	* Launching SMUS IAM domain SDK support
* DevOpsAgent (4.0.3.0)
	* Deprecate the userId from the Chat operations. This update also removes  support of AllowVendedLogDeliveryForResource API from AWS SDKs.
* Drs (4.0.4.0)
	* Updating regex for identification of AWS Regions.
* DynamoDBv2 (4.0.17.9)
	* [BugFix] Fix DynamoDB AOT/trim issue on PropertyStorage Validate.
* MediaConvert (4.0.17.0)
	* Adds support for Elemental Inference powered smart crop feature, enabling video verticalization
* RDS (4.0.20.0)
	* Adds a new DescribeServerlessV2PlatformVersions API to describe platform version properties for Aurora Serverless v2. Also introduces a new valid maintenance action value for serverless platform version updates.
* S3 (4.0.21.2)
	* Update customization hook used in GetLifecycleConfigurationOutput.
* Extensions.Logging.Log4NetAdaptor (4.0.1.0)
	* Updated log4net dependency from 3.0.1 to 3.3.0 to resolve known moderate severity vulnerability (GHSA-4f7c-pmjv-c25w)
* Core 4.0.3.30
	* Update docs on GetCredentials and GetCredentialsAsync to clarify background refresh behavior

### 4.0.231.0 (2026-04-13 18:21 UTC)
* CustomerProfiles (4.0.10.0)
	* This release introduces changes to SegmentDefinition APIs to support sorting by attributes.
* Deadline (4.0.18.0)
	* Adds GetMonitorSettings and UpdateMonitorSettings APIs to Deadline Cloud. Enables reading and writing monitor settings as key-value pairs (up to 64 keys per monitor). UpdateMonitorSettings supports upsert and delete (via empty value) semantics and is idempotent.
* Glue (4.0.27.9)
	* AWS Glue now defaults to Glue version 5.1 for newly created jobs if the Glue version is not specified in the request, and UpdateJob now preserves the existing Glue version of a job when the Glue version is not specified in the update request.
* Interconnect (4.0.0.0)
	* Initial release of AWS Interconnect -- a managed private connectivity service that enables you to create high-speed network connections between your AWS Virtual Private Clouds (VPCs) and your VPCs on other public clouds or your on-premise networks.
* Macie2 (4.0.3.0)
	* This release adds an optional expectedBucketOwner field to the Macie S3 export configuration, allowing customers to verify bucket ownership before Macie writes results to the destination bucket.
* SecurityHub (4.0.9.0)
	* Provide organizational unit scoping capability for GetFindingsV2, GetFindingStatisticsV2, GetResourcesV2, GetResourcesStatisticsV2 APIs.

### 4.0.230.0 (2026-04-10 18:22 UTC)
* Connect (4.0.40.0)
	* Conversational Analytics for Email
* DevOpsAgent (4.0.2.0)
	* Devops Agent now supports associate Splunk, Datadog and custom MCP server to an Agent Space.
* ECS (4.0.19.0)
	* Minor updates to exceptions for completeness
* Imagebuilder (4.0.9.0)
	* Image pipelines can now automatically apply tags to images they create. Set the imageTags property when creating or updating your pipelines to get started.
* MediaConvert (4.0.16.0)
	* Adds support for MV-HEVC video output and clear lead for AV1 DRM output.
* ObservabilityAdmin (4.0.9.0)
	* CloudWatch Observability Admin adds support for multi-region telemetry evaluation and telemetry enablement rules.
* RTBFabric (4.0.4.0)
	* Adds optional health check configuration for Responder Gateways with ASG Managed Endpoints. When provided, RTB Fabric continuously probes customers' instance IPs and routes traffic only to healthy ones, reducing errors during deployments, scaling events, and instance failures.
* SageMaker (4.0.50.0)
	* Support new SageMaker StartClusterHealthCheck API for on-demand DHC on Hyperpod EKS cluster. Support updated CreateCluster, UpdateCluster, DescribeCluster, BatchAddClusterNodes APIs for flexible instance group on HyperPod cluster
* Core 4.0.3.29
	* Fixed adaptive retry mode to adjust client send rate when retries are disabled.
	* All service and extension packages updated to require new Core

### 4.0.229.0 (2026-04-09 18:27 UTC)
* BCMDashboards (4.0.3.0)
	* Scheduled email reports of Billing and Cost Management Dashboards
* BedrockAgentCore (4.0.18.0)
	* Introducing support for SearchRegistryRecords API on AgentCoreRegistry
* BedrockAgentCoreControl (4.0.27.0)
	* Initial release for CRUDL in AgentCore Registry Service
* MediaConnect (4.0.7.0)
	* Adds support for MediaLive Channel-type Router Inputs.
* RedshiftDataAPIService (4.0.4.0)
	* The BatchExecuteStatement API now supports named SQL parameters, enabling secure batch queries with parameterized values. This enhancement helps prevent SQL injection vulnerabilities and improves query reusability.
* SageMaker (4.0.49.0)
	* Release support for g7e instance types for SageMaker HyperPod

### 4.0.228.0 (2026-04-08 20:03 UTC)
* Backup (4.0.11.0)
	* Adding EKS specific backup vault notification types for AWS Backup.
* Drs (4.0.3.0)
	* This changes adds support for modifying the replication configuration to support data replication using IPv6.
* ECR (4.0.13.0)
	* Add UnableToListUpstreamImageReferrersException in ListImageReferrers
* IVSRealTime (4.0.7.0)
	* Adds support for Amazon IVS real-time streaming redundant ingest.
* MarketplaceDiscovery (4.0.0.0)
	* AWS Marketplace Discovery API provides an interface that enables programmatic access to the AWS Marketplace catalog, including searching and browsing listings, retrieving product details and fulfillment options, and accessing public and private offer pricing and terms.
* MediaLive (4.0.19.0)
	* MediaLive is adding support for MediaConnect Router by supporting a new output type called MEDIACONNECT ROUTER. This new output type will provide seamless encrypted transport between your MediaLive channel and MediaConnect Router.
* Outposts (4.0.6.0)
	* Add AWS Outposts APIs to view renewal pricing options and submit renewal requests for Outpost contracts

### 4.0.227.0 (2026-04-07 18:24 UTC)
* AccessAnalyzer (4.0.6.0)
	* Revert previous additions of API changes.
* BedrockAgentCore (4.0.17.0)
	* This release includes support for 1) InvokeBrowser API, enabling OS-level control of AgentCore Browser Tool sessions through mouse actions, keyboard input, and screenshots. 2) Added documentation noting that empty sessions are automatically deleted after one day in the ListSessions API.
* Braket (4.0.5.0)
	* Added support for t3, g6, and g6e instance types for Hybrid Jobs.
* Connect (4.0.39.0)
	* The voice enhancement mode used by the agent can now be viewed on the contact record via the DescribeContact api.
* DataSync (4.0.10.0)
	* Allow IAM role ARNs with IAM Paths for "SecretAccessRoleArn" field in "CustomSecretConfig"
* DataZone (4.0.24.0)
	* Update Configurations and registerS3AccessGrantLocation as public attributes for cfn
* EC2 (4.0.83.0)
	* EC2 Capacity Manager adds new dimensions for grouping and filtering capacity metrics, including tag-based dimensions and Account Name.
* ECS (4.0.18.0)
	* This release provides the functionality of mounting Amazon S3 Files to Amazon ECS tasks by adding support for the new S3FilesVolumeConfiguration parameter in ECS RegisterTaskDefinition API.
* EKS (4.0.15.0)
	* EKS MNG WarmPool feature to support ASG WarmPool feature.
* Lambda (4.0.14.0)
	* Launching Lambda integration with S3 Files as a new file system configuration.
* Outposts (4.0.5.0)
	* This change allows listAssets to surface pending and non-compute asset information. Adds the INSTALLING asset state enum and the STORAGE, POWERSHELF, SWITCH, and NETWORKING AssetTypes.
* RTBFabric (4.0.3.0)
	* AWS RTB Fabric External Responder gateways now support HTTP in addition to HTTPS for inbound external links. Gateways can accept bid requests on port 80 or serve both protocols simultaneously via listener configuration, giving customers flexible transport options for their bidding infrastructure
* S3 (4.0.21.0)
	* Updated list of the valid AWS Region values for the LocationConstraint parameter for general purpose buckets.
* S3Files (4.0.0.0)
	* Support for S3 Files, a new shared file system that connects any AWS compute directly with your data in Amazon S3. It provides fast, direct access to all of your S3 data as files with full file system semantics and low-latency performance, without your data ever leaving S3.

### 4.0.226.0 (2026-04-06 18:29 UTC)
* AccessAnalyzer (4.0.5.0)
	* Brookie helps customers preview the impact of SCPs before deployment using historical access activity. It evaluates attached policies and proposed policy updates using collected access activity through CloudTrail authorization events and reports where currently allowed access will be denied.
* Deadline (4.0.17.0)
	* Added 8 batch APIs (BatchGetJob, BatchGetStep, BatchGetTask, BatchGetSession, BatchGetSessionAction, BatchGetWorker, BatchUpdateJob, BatchUpdateTask) for bulk operations. Monitors can now use an Identity Center instance in a different region via the identityCenterRegion parameter.
* DLM (4.0.3.0)
	* This release adds support for Fast Snapshot Restore AvailabilityZone Ids in Amazon Data Lifecycle Manager EBS snapshot lifecycle policies.
* GeoMaps (4.0.5.4)
	* This release updates API reference documentation for Amazon Location Service Maps APIs to reflect regional restrictions for Grab Maps users
* GuardDuty (4.0.18.0)
	* Migrated to Smithy. No functional changes
* Lightsail (4.0.7.0)
	* This release adds support for the Asia Pacific (Malaysia) (ap-southeast-5) Region.
* MediaTailor (4.0.7.0)
	* This change adds support for Tagging the resource types Programs and Prefetch Schedules
* QConnect (4.0.9.0)
	* Added optional originRequestId parameter to SendMessageRequest and ListSpans response in Amazon Q in Connect to support request tracing across service boundaries.
* Transfer (4.0.7.0)
	* AWS Transfer Family Connectors now support IPv6 connectivity, enabling outbound connections to remote SFTP or AS2 servers using IPv4-only or dual-stack (IPv4 and IPv6) configurations based on network requirements.
* Core 4.0.3.28
	* Added unified platform map for cross-platform API documentation generation
	* All service and extension packages updated to require new Core

### 4.0.225.0 (2026-04-03 18:16 UTC)
* Bedrock (4.0.25.0)
	* Amazon Bedrock Guardrails enforcement configuration APIs now support selective guarding controls for system prompts as well as user and assistant messages, along with SDK support for Amazon Bedrock resource policy APIs.
* BedrockAgent (4.0.8.0)
	* Added strict parameter to ToolSpecification to allow users to enforce strict JSON schema adherence for tool input schemas.
* BedrockAgentCoreControl (4.0.26.1)
	* Documentation Update for Adds support for three-legged (Authorization Code grant type) OAuth along with predefined MCP tool schema configuration for Amazon Bedrock AgentCore gateway MCP server targets.
* CloudWatchLogs (4.0.19.0)
	* Added queryDuration, bytesScanned, and userIdentity fields to the QueryInfo response object returned by DescribeQueries. Customers can now view detailed query cost information including who ran the query, how long it took, and the volume of data scanned.
* Imagebuilder (4.0.8.0)
	* Updated pagination token validation for ListContainerRecipes API to support maximum size of 65K characters
* Lightsail (4.0.6.0)
	* Add support for tagging of Alarm resource type
* MediaLive (4.0.18.0)
	* AWS Elemental MediaLive released a new features that allows customers to use HLG 2020 as a color space for AV1 video codec.
* Organizations (4.0.11.3)
	* Updates close Account quota for member accounts in an Organization.
* PaymentCryptography (4.0.8.0)
	* Adds optional support to retrieve previously generated import and export tokens to simplify import and export functions
* Core 4.0.3.27
	* Fix issue with unexpected exceptions when disposing event stream responses
	* Fix rendering of <list>, <item>, <term>, and <description> XML doc tags in generated API reference documentation.
	* All service and extension packages updated to require new Core

### 4.0.224.0 (2026-04-02 18:18 UTC)
* AppStream (4.0.8.0)
	* Amazon WorkSpaces Applications now supports drain mode for instances in multi-session fleets. This capability allows administrators to instruct individual fleet instances to stop accepting new user sessions while allowing existing sessions to continue uninterrupted.
* BedrockAgentCoreControl (4.0.26.0)
	* Adds support for three-legged (Authorization Code grant type) OAuth along with predefined MCP tool schema configuration for Amazon Bedrock AgentCore gateway MCP server targets.
* BedrockDataAutomation (4.0.8.0)
	* Data Automation Library is a BDA capability that lets you create reusable entity resources to improve extraction accuracy. Libraries support Custom Vocabulary entities that enhance speech recognition for audio and video content with domain-specific terminology shared across projects
* BedrockRuntime (4.0.17.0)
	* Relax ToolUseId pattern to allow dots and colons
* CloudWatch (4.0.9.0)
	* CloudWatch now supports OTel enrichment to make vended metrics for supported AWS resources queryable via PromQL with resource ARN and tag labels, and PromQL alarms for metrics ingested via the OTLP endpoint with multi-contributor evaluation.
* CloudWatchLogs (4.0.18.0)
	* We are pleased to announce that our logs transformation csv processor now has a destination field, allowing you to specify under which parent node parsed columns be placed under.
* Connect (4.0.38.0)
	* Include CUSTOMER to evaluation target and participant role. Support Korean, Japanese and Simplified Chinese in evaluation forms.
* Deadline (4.0.16.0)
	* AWS Deadline Cloud now supports configurable scheduling on each queue. The scheduling configuration controls how workers are distributed across jobs.
* GameLift (4.0.8.0)
	* Amazon GameLift Servers now includes a ComputeName field in game session API responses, making it easier to identify which compute is hosting a game session without cross-referencing IP addresses.
* GeoPlaces (4.0.4.14)
	* This release updates API reference documentation for Amazon Location Service Places APIs to reflect regional restrictions for Grab Maps users in ReverseGeocode, Suggest, SearchText, and GetPlace operations
* Pricing (4.0.4.0)
	* This release increases the MaxResults parameter of the GetAttributeValues API from 100 to 10000.

### 4.0.223.0 (2026-04-01 18:20 UTC)
* Bedrock (4.0.24.0)
	* Adds support for Bedrock Batch Inference Job Progress Monitoring
* BedrockAgentCore (4.0.16.0)
	* Added the ability to filter out empty sessions when listing sessions. Customers can now retrieve only sessions that still contain events, eliminating the need to check each session individually. No changes required for existing integrations.
* BedrockAgentCoreControl (4.0.25.0)
	* Adds support for VPC egress private endpoints for Amazon Bedrock AgentCore gateway targets, enabling private connectivity through managed VPC Lattice resources. Also adds IAM credential provider for gateway targets, enabling IAM-based authentication to target endpoints
* ECS (4.0.17.0)
	* Amazon ECS now supports Managed Daemons with dedicated APIs for registering daemon task definitions, creating daemons, and managing daemon deployments.
* ElastiCache (4.0.3.0)
	* Updated SnapshotRetentionLimit documentation for ServerlessCache to correctly describe the parameter as number of days (max 35) instead of number of snapshots.
* Elasticsearch (4.0.5.0)
	* Adding Policy-Min-TLS-1-2-RFC9151-FIPS-2024-08 as TLS Policy in Supported Regions
* GeoRoutes (4.0.3.0)
	* This release makes RoutingBoundary optional in CalculateRouteMatrix, set StopDuration with a maximum value of 49999 for CalculateRoutes, set TrailerCount with a maximum value of 4, and introduces region restrictions for Grab Maps users.
* MedicalImaging (4.0.6.0)
	* Added new boolean flag to persist metadata updates to all primary image sets in the same study as the requested image set.
* OpenSearchService (4.0.16.0)
	* Adding Policy-Min-TLS-1-2-RFC9151-FIPS-2024-08 as TLS Policy in Supported Regions
* Core 4.0.3.26
	* Fix issue with credentials incorrectly rotating during H2 request stream operations triggering a signature mismatch exception
	* All service and extension packages updated to require new Core

### 4.0.222.1 (2026-03-31 22:21 UTC)
* Core 4.0.3.25
	* Fix signature mismatch issue with request events for bi-directional streaming operations due to signature timestamp rounding issue
	* All service and extension packages updated to require new Core

### 4.0.222.0 (2026-03-31 18:23 UTC)
* CertificateManager (4.0.3.0)
	* Adds support for searching for ACM certificates using the new SearchCertificates API.
* CloudFront (4.0.13.0)
	* This release adds bring your own IP (BYOIP) IPv6 support to CloudFront's CreateAnycastIpList and UpdateAnycastIpList API through the IpamCidrConfigs field.
* DatabaseMigrationService (4.0.8.0)
	* To successfully connect to the IBM DB2 LUW database server, you may need to specify additional security parameters that are passed to the JDBC driver. These parameters are EncryptionAlgorithm and SecurityMechanism. Both parameters accept integer values.
* DataExchange (4.0.5.0)
	* Support Tags for AWS Data Exchange resource Assets
* DataZone (4.0.23.0)
	* Adds environmentConfigurationName field to CreateEnvironmentInput and UpdateEnvironmentInput, so that Domain Owners can now recover orphaned environments by recreating deleted configurations with the same name, and will auto-recover orphaned environments
* DevOpsAgent (4.0.1.0)
	* AWS DevOps Agent service General Availability release.
* EC2 (4.0.82.3)
	* This release updates the examples in the documentation for DescribeRegions and DescribeAvailabilityZones.
* GeoMaps (4.0.5.0)
	* This release expands map customization options with adjustable contour line density, dark mode support for Hybrid and Satellite views, enhanced traffic information across multiple map styles, and transit and truck travel modes for Monochrome and Hybrid map styles.
* KinesisAnalyticsV2 (4.0.3.0)
	* Support for Flink 2.2 in Managed Service for Apache Flink
* MailManager (4.0.5.0)
	* Amazon SES Mail Manager now supports optional TLS policy for accepting unencrypted connections and mTLS authentication for ingress endpoints with configurable trust stores. Two new rule actions are available, Bounce for sending non-delivery reports and Lambda invocation for custom email processing.
* MarketplaceAgreement (4.0.5.0)
	* This release adds 8 new APIs for AWS Marketplace sellers. 4 APIs for Cancellations (Send, List, Get, Cancel action on AgreementCancellationRequest), 3 APIs for Billing Adjustments (BatchCreate, List, Get action on BillingAdjustmentRequest), and 1 API to List Invoices (ListAgreementInvoiceLineItems)
* ObservabilityAdmin (4.0.8.0)
	* This release adds the Bedrock and Security Hub resource types for Omnia Enablement launch for March 31.
* Odb (4.0.6.0)
	* Adds support for EC2 Placement Group integration with ODB Network. The GetOdbNetwork and ListOdbNetworks API responses now include the ec2PlacementGroupIds field.
* OpenSearchService (4.0.15.0)
	* Support RegisterCapability, GetCapability, DeregisterCapability API for AI Assistant feature management for OpenSearch UI Applications
* Organizations (4.0.11.0)
	* Added Path field to Account and OrganizationalUnit objects in AWS Organizations API responses.
* PartnerCentralSelling (4.0.10.0)
	* Adding EURO Currency for MRR Amount
* PinpointSMSVoiceV2 (4.0.7.0)
	* This release adds RCS for Business messaging and Notify support. RCS lets you create and manage agents, send and receive messages in the US and Canada via SendTextMessage API, and configure SMS fallback. Notify lets you send templated OTP messages globally in minutes with no phone number required.
* QuickSight (4.0.18.0)
	* Adds StartAutomationJob and DescribeAutomationJob APIs for automation jobs. Adds three custom permission capabilities that allow admins to control whether users can manage Spaces and chat agents. Adds an OAuthClientCredentials structure to provide OAuth 2.0 client credentials inline to data sources.
* S3 (4.0.20.0)
	* Add Bucket Metrics configuration support to directory buckets
* S3Control (4.0.10.0)
	* Adding an optional auditContext parameter to S3 Access Grants credential vending API GetDataAccess to enable job-level audit correlation in S3 CloudTrail logs
* S3Tables (4.0.10.0)
	* S3 Tables now supports nested types when creating tables. Users can define complex column schemas using struct, list, and map types. These types can be composed together to model complex, hierarchical data structures within table schemas.
* SecurityAgent (4.0.0.0)
	* AWS Security Agent is a service that proactively secures applications throughout the development lifecycle with automated security reviews and on-demand penetration testing.
* Sustainability (4.0.0.0)
	* This is the first release of the AWS Sustainability SDK, which enables customers to access their sustainability impact data via API.

### 4.0.221.0 (2026-03-30 18:27 UTC)
* AppStream (4.0.7.0)
	* Add support for URL Redirection
* AutoScaling (4.0.9.0)
	* Adds support for new instance lifecycle states introduced by the instance lifecycle policy and replace root volume features.
* BedrockAgentCore (4.0.15.0)
	* Adds Ground Truth support for AgentCore Evaluations (Evaluate)
* CloudWatchLogs (4.0.17.0)
	* Adds Lookup Tables to CloudWatch Logs for log enrichment using CSV key-value data with KMS encryption support.
* Deadline (4.0.15.0)
	* AWS Deadline Cloud now supports three new fleet auto scaling settings. With scale out rate, you can configure how quickly workers launch. With worker idle duration, you can set how long workers wait before shutting down. With standby worker count, you can keep idle workers ready for fast job start.
* DevOpsAgent (4.0.0.0)
	* AWS DevOps Agent General Availability.
* ECS (4.0.16.0)
	* Adding Local Storage support for ECS Managed Instances by introducing a new field "localStorageConfiguration" for CreateCapacityProvider and UpdateCapacityProvider APIs.
* GameLift (4.0.7.7)
	* Update CreateScript API documentation.
* LakeFormation (4.0.4.10)
	* Add setSourceIdentity to DataLakeSettings Parameters
* OpenSearchService (4.0.14.0)
	* Added Cluster Insights API's In OpenSearch Service SDK.
* PartnerCentralAccount (4.0.2.0)
	* KYB Supplemental Form enables partners who fail business verification to submit additional details and supporting documentation through a self-service form, triggering an automated re-verification without requiring manual intervention from support teams.
* SageMaker (4.0.48.0)
	* Added support for placement strategy and consolidation for SageMaker inference component endpoints. Customers can now configure how inference component copies are distributed across instances and availability zones (AZs), and enable automatic consolidation to optimizes resource utilization.

### 4.0.220.0 (2026-03-27 18:14 UTC)
* BedrockAgentCore (4.0.14.0)
	* Adding AgentCore Code Interpreter Node.js Runtime Support with an optional runtime field
* BedrockAgentCoreControl (4.0.24.0)
	* Adds support for custom code-based evaluators using customer-managed Lambda functions.
* Neptunedata (4.0.4.6)
	* Minor formatting changes to remove unnecessary symbols.
* Omics (4.0.7.0)
	* AWS HealthOmics now supports VPC networking, allowing users to connect runs to external resources with NAT gateway, AWS VPC resources, and more. New Configuration APIs support configuring VPC settings. StartRun API now accepts networkingMode and configurationName parameters to enable VPC networking.
* Core 4.0.3.24
	* Fixed HttpContentRequestStreamHandle to cancel SerializeToStreamAsync on dispose, preventing background event consumption that could drain the event publisher and cause retries to hang.
	* Fixed SignatureDoesNotMatch errors for event stream requests (e.g., Transcribe Streaming) under concurrency by preventing SDK-level retries for event stream requests. The event publisher is a forward-only stream that cannot be rewound, and the AWS4EventSigner signature chain cannot be reset after events are signed during a failed attempt. Operation-level errors such as throttling are now surfaced to the caller for application-level retry.
	* All service and extension packages updated to require new Core

### 4.0.219.0 (2026-03-26 18:15 UTC)
* BCMDataExports (4.0.3.0)
	* With this release we are providing an option to accounts to have their export delivered to an S3 bucket that is not owned by the account.
* CloudWatchLogs (4.0.16.0)
	* This release adds parameter support to saved queries in CloudWatch Logs Insights. Define reusable query templates with named placeholders, invoke them using start query. Available in Console, CLI and SDK
* ElasticMapReduce (4.0.9.0)
	* Add StepExecutionRoleArn to RunJobFlow API
* SageMaker (4.0.47.0)
	* Release support for ml.r5d.16xlarge instance types for SageMaker HyperPod
* TimestreamInfluxDB (4.0.6.0)
	* Timestream for InfluxDB adds support for customer defined maintenance windows. This allows customers to define maintenance schedule during resource creation and updates
* Core 4.0.3.23
	* Fixed concurrent HTTP/2 event streaming requests (e.g., Amazon Transcribe Streaming) failing with SignatureDoesNotMatch and REFUSED_STREAM errors. The SDK now creates a dedicated HttpClient for each bidirectional event stream request to prevent HTTP/2 multiplexing, which is not supported by services like Amazon Transcribe Streaming that require one connection per stream.
	* All service and extension packages updated to require new Core

### 4.0.218.0 (2026-03-25 18:14 UTC)
* ApiGatewayV2 (4.0.5.0)
	* Added DISABLE IN PROGRESS and DISABLE FAILED Portal statuses.
* ApplicationSignals (4.0.6.0)
	* This release adds support for creating SLOs on RUM appMonitors, Synthetics canaries and services.
* Batch (4.0.8.1)
	* Documentation-only update for AWS Batch.
* MarketplaceAgreement (4.0.4.0)
	* The Variable Payments APIs enable AWS Marketplace Sellers to perform manage their payment requests (send, get, list, cancel).
* Polly (4.0.6.0)
	* Add support for Mu-law and A-law codecs for output format
* S3 (4.0.19.2)
	* Update docs for Amazon.S3.Transfer.ITransferUtility.OpenStreamWithResponse to add performance tips
* Uxc (4.0.0.0)
	* GA release of AccountCustomizations, used to manage account color, visible services, and visible regions settings in the AWS Management Console.
* Core 4.0.3.22
	* Optimize ParameterCollection sorting by leveraging ArrayPool for reduced allocations. 

### 4.0.217.0 (2026-03-24 18:16 UTC)
* BedrockAgentCoreControl (4.0.23.0)
	* Adds SDK support for 1) Persist session state in AgentCore Runtime via filesystemConfigurations in CreateAgentRuntime, UpdateAgentRuntime, and GetAgentRuntime APIs, 2) Optional name-based filtering on AgentCore ListBrowserProfiles API.
* ConnectCases (4.0.12.1)
	* Tags on TagResourceRequest is allowed to contain null values
* GameLift (4.0.7.4)
	* Amazon GameLift Servers launches UDP ping beacons in the Beijing and Ningxia (China) Regions to help measure real-time network latency for multiplayer games. The ListLocations API is now available in these regions to provide endpoint domain and port information as part of the locations list.
* MediaPackageV2 (4.0.11.0)
	* Reduces the minimum allowed value for startOverWindowSeconds from 60 to 0, allowing customers to effectively disable the start-over window.
* OpenSearchServerless (4.0.7.0)
	* Adds support for updating the vector options field for existing collections.
* PCS (4.0.13.0)
	* This release adds support for custom slurmdbd and cgroup configuration in AWS PCS. Customers can now specify slurmdbd and cgroup settings to configure database accounting and reporting for their HPC workloads, and control resource allocation and limits for compute jobs.
* RDS (4.0.19.0)
	* Adds support in Aurora PostgreSQL serverless databases for express configuration based creation through WithExpressConfiguration in CreateDbCluster API, and for restoring clusters using RestoreDBClusterToPointInTime and RestoreDBClusterFromSnapshot APIs.
* Extensions.CborProtocol (4.0.0.29)
	* Unmarshall  null values in CBOR maps.

### 4.0.216.0 (2026-03-23 18:18 UTC)
* Batch (4.0.8.0)
	* AWS Batch AMI Visibility feature support. Adds read-only batchImageStatus to Ec2Configuration to provide visibility on the status of Batch-vended AMIs used by Compute Environments.
* ConnectCases (4.0.12.0)
	* You can now use the UpdateRelatedItem API to update the content of comments and custom related items associated with a case.
* DynamoDBv2 (4.0.17.1)
	* Fix Key Expression issue with renamable sort keys.
	* Extend Expression Builder for Projection expressions.
* Lightsail (4.0.5.0)
	* Add support for tagging of ContactMethod resource type
* Omics (4.0.6.0)
	* Adds support for batch workflow runs in Amazon Omics, enabling users to submit, manage, and monitor multiple runs as a single batch. Includes APIs to create, cancel, and delete batches, track submission statuses and counts, list runs within a batch, and configure default settings.
* Core 4.0.3.21
	* Render <important> and <note> XML doc tags as styled noteblock divs in the SDK reference documentation generator.

### 4.0.215.0 (2026-03-20 18:24 UTC)
* Backup (4.0.10.14)
	* Fix Typo for S3Backup Options ( S3BackupACLs to BackupACLs)
* DynamoDBv2 (4.0.17.0)
	* Adding ReplicaArn to ReplicaDescription of a global table replica
* OpenSearchService (4.0.13.0)
	* Added support for Amazon Managed Service for Prometheus (AMP) as a connected data source in OpenSearch UI. Now users can analyze Prometheus metrics in OpenSearch UI without data copy.
* VerifiedPermissions (4.0.7.0)
	* Adds support for Policy Store Aliases, Policy Names, and Policy Template Names. These are customizable identifiers that can be used in place of Policy Store ids, Policy ids, and Policy Template ids respectively in Amazon Verified Permissions APIs.

### 4.0.214.0 (2026-03-19 20:24 UTC)
* Batch (4.0.7.0)
	* AWS Batch now supports quota management, enabling administrators to allocate shared compute resources across teams and projects through quota shares with capacity limits, resource-sharing strategies, and priority-based preemption - currently available for SageMaker Training job queues.
* BedrockAgentCore (4.0.13.0)
	* This release includes SDK support for the following new features on AgentCore Built In Tools.  1. Enterprise Policies for AgentCore Browser Tool. 2. Root CA Configuration Support for AgentCore Browser Tool and Code Interpreter. 3. API changes to AgentCore Browser Profile APIs
* BedrockAgentCoreControl (4.0.22.0)
	* Adds support for the following new features. 1. Enterprise Policies support for AgentCore Browser Tool. 2. Root CA Configuration support for AgentCore Browser Tool and Code Interpreter.
* DynamoDBv2 (4.0.16.0)
	* [Breaking Change] Fix DynamoDB property converter precedence when a global converter is registered.
	* Adds support for ReturnConsumedCapacity on Query/Scan DocumentClient.
* EC2 (4.0.82.0)
	* Amazon EC2 Fleet instant mode now supports launching instances into Interruptible Capacity Reservations, enabling customers to use spare capacity shared by Capacity Reservation owners within their AWS Organization.
* ObservabilityAdmin (4.0.7.0)
	* Adding a new field in the CreateCentralizationRuleForOrganization, UpdateCentralizationRuleForOrganization API and updating the GetCentralizationRuleForOrganization API response to include the new field
* Polly (4.0.5.0)
	* Added bi-directional streaming functionality through a new API, StartSpeechSynthesisStream. This API allows streaming input text through inbound events and receiving audio as part of an output stream simultaneously.
* Core 4.0.3.20
	* Fixed AssumeRoleWithWebIdentityCredentialsOptions.ProxySettings being ignored sometimes.

### 4.0.213.0 (2026-03-18 18:57 UTC)
* DSQL (4.0.9.0)
	* Add configurable token expiry duration to DSQLAuthTokenGenerator. New overloads accept a TimeSpan parameter to set token lifetime, with validation between 0 and 7 days. Default remains 15 minutes for backwards compatibility.
* EC2 (4.0.81.0)
	* The DescribeInstanceTypes API now returns default connection tracking timeout values for TCP, UDP, and UDP stream via the new connectionTrackingConfiguration field on NetworkInfo.
* MediaConvert (4.0.15.0)
	* This update adds additional bitrate options for Dolby AC-4 audio outputs.
* SageMakerRuntimeHTTP2 (4.0.0.1)
	* Add support for SageMakerRuntimeHTTP2 bidirectional streaming. This is only supported in .NET8
* Core 4.0.3.19
	* Add DocumentJsonConverter to fix System.Text.Json serialization of Document types. Document's IEnumerable interfaces caused STJ to treat it as a collection, throwing InvalidDocumentTypeConversionException.
	* Add support for event headers for event stream based APIs used in services like SageMakerRuntimeHttp2.
	* All service and extension packages updated to require new Core

### 4.0.212.0 (2026-03-17 18:18 UTC)
* BedrockAgentCoreControl (4.0.21.0)
	* Deprecating namespaces field and adding namespaceTemplates.
* ElasticMapReduce (4.0.8.0)
	* Add S3LoggingConfiguration to Control LogUploads
* Glue (4.0.27.0)
	* Provide approval to overwrite existing Lake Formation permissions on all child resources with the default permissions specified in 'CreateTableDefaultPermissions' and 'CreateDatabaseDefaultPermissions' when updating catalog. Allowed values are ["Accept","Deny"] .

### 4.0.211.1 (2026-03-16 21:26 UTC)
* Extensions.Bedrock.MEAI (4.0.6.1)
	* Revert: Update `IChatClient` with latest `BedrockRuntime` / M.E.AI (adding support for multi-modal tool returns and citations with URIs)

### 4.0.211.0 (2026-03-16 18:24 UTC)
* Bedrock (4.0.23.0)
	* You can now generate policy scenarios on demand using the new GENERATE POLICY SCENARIOS build workflow type. Scenarios will no longer be automatically generated during INGEST CONTENT, REFINE POLICY, and IMPORT POLICY workflows, resulting in faster completion times for these operations.
* BedrockAgentCore (4.0.12.0)
	* Provide support to perform deterministic operations on agent runtime through shell command executions via the new InvokeAgentRuntimeCommand API
* BedrockAgentCoreControl (4.0.20.0)
	* Supporting hosting of public ECR Container Images in AgentCore Runtime
* ECS (4.0.15.0)
	* Amazon ECS now supports configuring whether tags are propagated to the EC2 Instance Metadata Service (IMDS) for instances launched by the Managed Instances capacity provider. This gives customers control over tag visibility in IMDS when using ECS Managed Instances.
* Extensions.Bedrock.MEAI (4.0.6.0)
	* Update `IChatClient` with latest `BedrockRuntime` / M.E.AI (adding support for multi-modal tool returns and citations with URIs)

### 4.0.210.0 (2026-03-13 18:18 UTC)
* APIGateway (4.0.6.0)
	* API Gateway now supports an additional security policy "SecurityPolicy-TLS13-1-2-FIPS-PFS-PQ-2025-09" for REST APIs and custom domain names. The new policy is compliant with TLS 1.3, Federal Information Processing Standards (FIPS), Perfect Forward Secrecy (PFS), and post-quantum (PQ) cryptography
* ConfigService (4.0.7.0)
	* Fix pagination support for DescribeConformancePackCompliance, and update OrganizationConfigRule InputParameters max length to match ConfigRule.
* Connect (4.0.37.0)
	* Deprecating PredefinedNotificationID field
* GameLiftStreams (4.0.7.0)
	* Feature launch that enables customers to connect streaming sessions to their own VPCs running in AWS.
* Glue (4.0.26.0)
	* Add QuerySessionContext to BatchGetPartitionRequest
* IVSRealTime (4.0.6.0)
	* Updates maximum reconnect window seconds from 60 to 300 for participant replication
* MediaConvert (4.0.14.0)
	* This update adds support for Dolby AC-4 audio output, frame rate conversion between non-Dolby Vision inputs to Dolby Vision outputs, and clear lead CMAF HLS output.
* MediaLive (4.0.17.3)
	* Documents the VideoDescription.ScalingBehavior.SMART(underscore)CROP enum value.
* Mgn (4.0.5.0)
	* Network Migration APIs are now publicly available for direct programmatic access. Customers can now call Network Migration APIs directly without going through AWS Transform (ATX), enabling automation, integration with existing tools, and self-service migration workflows.
* QuickSight (4.0.17.0)
	* The change adds a new capability named ManageSharedFolders in Custom Permissions
* Core 4.0.3.18
	* Update InstanceProfileAWSCredentials to fix flaky test (no change in functionality for existing customers)

### 4.0.209.0 (2026-03-12 18:24 UTC)
* DataSync (4.0.9.0)
	* DataSync's 3 location types, Hadoop Distributed File System (HDFS), FSx for Windows File Server (FSx Windows), and FSx for NetApp ONTAP (FSx ONTAP) now have credentials managed via Secrets Manager, which may be encrypted with service keys or be configured to use customer-managed keys or secret.
* ECR (4.0.12.0)
	* Add Chainguard to PTC upstreamRegistry enum
* S3 (4.0.19.0)
	* Adds support for account regional namespaces for general purpose buckets. The account regional namespace is a reserved subdivision of the global bucket namespace where only your account can create general purpose buckets.
* Core 4.0.3.17
	* Fix XmlUnmarshallerContext to handle unexpected HTML response (https://github.com/aws/aws-sdk-net/issues/4346)
	* All service and extension packages updated to require new Core

### 4.0.208.0 (2026-03-11 18:42 UTC)
* CustomerProfiles (4.0.9.0)
	* Today, Amazon Connect is announcing the ability to filter (include or exclude) recommendations based on properties of items and interactions.
* EKS (4.0.14.0)
	* Adds support for a new tier in controlPlaneScalingConfig on EKS Clusters.
* Polly (4.0.4.0)
	* Added support for the new voices - Ambre (fr-FR), Beatrice (it-IT), Florian (fr-FR), Lennart (de-DE), Lorenzo (it-IT) and Tiffany (en-US). They are available as a Generative voices only.
* SageMaker (4.0.46.0)
	* SageMaker training plans allow you to extend your existing training plans to avoid workload interruptions without workload reconfiguration. When a training plan is approaching expiration, you can extend it directly through the SageMaker AI console or programmatically using the API or AWS CLI.
* SimpleDBv2 (4.0.0.0)
	* Introduced Amazon SimpleDB export functionality enabling domain data export to S3 in JSON format. Added three new APIs StartDomainExport, GetExport, and ListExports via SimpleDBv2 service. Supports cross-region exports and KMS encryption.
* WorkSpaces (4.0.10.0)
	* Added WINDOWS SERVER 2025 OperatingSystemName.

### 4.0.207.0 (2026-03-10 18:16 UTC)
* BedrockAgentCoreControl (4.0.19.0)
	* Adding first class support for AG-UI protocol in AgentCore Runtime.
* ConnectCases (4.0.11.0)
	* Added functionality for the Required and Hidden case rule types to be conditionally evaluated on up to 5 conditions.
* DatabaseMigrationService (4.0.7.12)
	* Not need to include to any release notes. The only change is to correct LoadTimeout unit from milliseconds to seconds in RedshiftSettings
* Kafka (4.0.7.0)
	* Add dual stack endpoint to SDK
* LexModelsV2 (4.0.6.0)
	* This release introduces a new generative AI feature called Lex Bot Analyzer. This feature leverage AI to analyze the bot configuration against AWS Lex best practices to identify configuration issues and provides recommendations.

### 4.0.206.0 (2026-03-09 18:30 UTC)
* IdentityManagement (4.0.9.9)
	* Added support for CloudWatch Logs long-term API keys, currently available in Preview
* Mgn (4.0.4.0)
	* Adds support for new storeSnapshotOnLocalZone field in ReplicationConfiguration and updateReplicationConfiguration
* OpenSearchService (4.0.12.0)
	* This change enables cross-account and cross-region access for DataSources. Customers can now define access policies on their datasources to allow other AWS accounts to access and query their data.
* Route53GlobalResolver (4.0.1.0)
	* Adds support for dual stack Global Resolvers and Dictionary-based Domain Generation Firewall Advanced Protection.
* Core 4.0.3.16
	* Enable deterministic builds and embed untracked sources in NuGet packages (https://github.com/aws/aws-sdk-net/pull/4337)
	* Set request.Content in AWSQuery marshallers to avoid redundant parameter serialization (Fix: https://github.com/aws/aws-sdk-net/issues/1922).
	* All service and extension packages updated to require new Core

### 4.0.205.0 (2026-03-06 21:45 UTC)
* AppIntegrationsService (4.0.5.0)
	* This release adds support for webhooks, allowing customers to create an Event Integration with a webhook source.
* BCMDataExports (4.0.2.0)
	* Fixed wrong endpoint resolutions in few regions. Added AWS CFN resource schema for BCM Data Exports. Added max value validation for pagination parameter. Fixed ARN format validation for BCM Data Exports resources. Updated size constraints for table properties. Added AccessDeniedException error.
* Bedrock (4.0.22.0)
	* Amazon Bedrock Guardrails account-level enforcement APIs now support lists for model inclusion and exclusion from guardrail enforcement.
* BedrockAgentCoreControl (4.0.18.0)
	* Adds support for streaming memory records in AgentCore Memory
* Connect (4.0.36.0)
	* Amazon Connect now supports the ability to programmatically configure and run automated tests for contact center experiences for Chat. Integrate testing into CICD pipelines, run multiple tests at scale, and retrieve results via API to automate validation of chat interactions and workflows.
* Deadline (4.0.14.0)
	* AWS Deadline Cloud now supports cost scale factors for farms, enabling studios to adjust reported costs to reflect their actual rendering economics. Adjusted costs are reflected in Deadline Cloud's Usage Explorer and Budgets.
* GameLiftStreams (4.0.6.0)
	* Added new Gen6 stream classes based on the EC2 G6f instance family. These stream classes provide cost-optimized options for streaming well-optimized or lower-fidelity games on Windows environments.
* SimpleEmailV2 (4.0.12.0)
	* Adds support for longer email message header values, increasing the maximum length from 870 to 995 characters for RFC 5322 compliance.

### 4.0.204.0 (2026-03-05 21:02 UTC)
* ConnectHealth (4.0.0.0)
	* Connect-Health SDK is AWS's unified SDK for the Amazon Connect Health offering. It allows healthcare developers to integrate purpose-built agents - such as patient insights, ambient documentation, and medical coding - into their existing applications, including EHRs, telehealth, and revenue cycle.
* EC2 (4.0.80.0)
	* Added metadata field to CapacityAllocation.
* GuardDuty (4.0.17.0)
	* Added MALICIOUS FILE to IndicatorType enum in MDC Sequence
* MPA (4.0.4.0)
	* Updates to multi-party approval (MPA) service to add support for approval team baseline operations.
* SageMaker (4.0.45.0)
	* Adds support for S3 Bucket Ownership validation for SageMaker Managed MLflow.
* SavingsPlans (4.0.5.0)
	* Added support for OpenSearch and Neptune Analytics to Database Savings Plans.

### 4.0.203.0 (2026-03-04 19:19 UTC)
* Connect (4.0.35.0)
	* Added support for configuring additional email addresses on queues in Amazon Connect. Agents can now select an outbound email address and associate additional email addresses for replying to or initiating emails.
* ElasticBeanstalk (4.0.3.0)
	* As part of this release, Beanstalk introduce a new info type - analyze for request environment info and retrieve environment info operations. When customers request an Al analysis, Elastic Beanstalk runs a script on an instance in their environment and returns an analysis of events, health and logs.
* Elasticsearch (4.0.4.0)
	* Adds support for DeploymentStrategyOptions.
* GameLift (4.0.7.0)
	* Amazon GameLift Servers now offers DDoS protection for Linux-based EC2 and Container Fleets on SDKv5. The player gateway proxy relay network provides traffic validation, per-player rate limiting, and game server IP address obfuscation all with negligible added latency and no additional cost.
* OpenSearchService (4.0.11.0)
	* Adding support for DeploymentStrategyOptions
* QuickSight (4.0.16.0)
	* Added several new values for Capabilities, increased visual limit per sheet from previous limit to 75, renamed Quick Suite to Quick in several places.

### 4.0.202.0 (2026-03-03 20:07 UTC)
* BedrockAgentCoreControl (4.0.17.0)
	* Support for AgentCore Policy GA
* CloudWatchLogs (4.0.15.0)
	* CloudWatch Logs updates- Added support for the PutBearerTokenAuthentication API to enable or disable bearer token authentication on a log group. For more information, see CloudWatch Logs API documentation.
* DataZone (4.0.22.0)
	* Adding QueryGraph operation to DataZone SDK
* PartnerCentralChannel (4.0.1.0)
	* Adds the Resold Unified Operations support plan and removes the Resold Business support plan in the CreateRelationship and UpdateRelationship APIs
* SageMaker (4.0.44.0)
	* This release adds b300 and g7e instance types for SageMaker inference endpoints.

### 4.0.201.0 (2026-02-27 19:15 UTC)
* ARCRegionswitch (4.0.5.0)
	* Post-Recovery Workflows enable customers to maintain comprehensive disaster recovery automation. This allows customer SREs and leadership to have complete recovery orchestration from failover through post-recovery preparation, ensuring Regions remain ready for subsequent recovery events.
* AWSHealth (4.0.5.0)
	* Updates the regex for validating availabilityZone strings used in the describe events filters.
* Batch (4.0.6.0)
	* This feature allows customers to specify the minimum time (in minutes) that AWS Batch keeps instances running in a compute environment after all jobs on the instance complete
* Bedrock (4.0.21.0)
	* Added four new model lifecycle date fields, startOfLifeTime, endOfLifeTime, legacyTime, and publicExtendedAccessTime. Adds support for using the Converse API with Bedrock Batch inference jobs.
* CognitoIdentityProvider (4.0.6.0)
	* Cognito is introducing a two-secret rotation model for app clients, enabling seamless credential rotation without downtime. Dedicated APIs support passing in a custom secret. Custom secrets need to be at least 24 characters. This eliminates reconfiguration needs and reduces security risks.
* Connect (4.0.34.0)
	* Deprecate EvaluationReviewMetadata's CreatedBy and CreatedTime, add EvaluationReviewMetadata's RequestedBy and RequestedTime
* CustomerProfiles (4.0.8.0)
	* This release introduces an optional SourcePriority parameter to the ProfileObjectType APIs, allowing you to control the precedence of object types when ingesting data from multiple sources. Additionally, WebAnalytics and Device have been added as new StandardIdentifier values.
* KeyspacesStreams (4.0.3.0)
	* Added support for Change Data Capture (CDC) streams with Duration DataType.
* Odb (4.0.5.0)
	* ODB Networking Route Management is a feature improvement which allows for implicit creation and deletion of EC2 Routes in the Peer Network Route Table designated by the customer via new optional input. This feature release is combined with Multiple App-VPC functionality for ODB Network Peering(s).
* RAM (4.0.4.0)
	* Resource owners can now specify ResourceShareConfiguration request parameter for CreateResourceShare API including RetainSharingOnAccountLeaveOrganization boolean parameter
* TranscribeStreaming (4.0.6.0)
	* AWS Transcribe Streaming now supports specifying a resumption window for the stream through the SessionResumeWindow parameter, allowing customers to reconnect to their streams for a longer duration beyond stream start time.

### 4.0.200.0 (2026-02-26 19:15 UTC)
* AWSMarketplaceMetering (4.0.4.0)
	* Added LicenseArn to ResolveCustomer response and BatchMeterUsage usage records. BatchMeterUsage now accepts LicenseArn in each UsageRecord to report usage at the license level. Added InvalidLicenseException error response for invalid license parameters.
* BackupGateway (4.0.3.0)
	* This release updates GetGateway API to include deprecationDate and softwareVersion in the response, enabling customers to track gateway software versions and upcoming deprecation dates.
* EC2 (4.0.79.0)
	* Add c8id, m8id and hpc8a instance types.
* ECS (4.0.14.0)
	* Adding support for Capacity Reservations for ECS Managed Instances by introducing a new "capacityOptionType" value of "RESERVED" and new field "capacityReservations" for CreateCapacityProvider and UpdateCapacityProvider APIs.
* MarketplaceEntitlementService (4.0.4.0)
	* Added License Arn as a new optional filter for GetEntitlements and LicenseArn field in each entitlement in the response.
* SecurityHub (4.0.8.0)
	* Security Hub added EXTENDED PLAN integration type to DescribeProductsV2 and added metadata.product.vendor name GroupBy support to GetFindingStatisticsV2

### 4.0.199.0 (2026-02-25 21:00 UTC)
* Batch (4.0.5.2)
	* AWS Batch documentation update for service job capacity units.
* EC2 (4.0.78.0)
	* Add support for EC2 Capacity Blocks in Local Zones.
* ECR (4.0.11.0)
	* Update repository name regex to comply with OCI Distribution Specification
* Neptune (4.0.5.0)
	* Neptune global clusters now supports tags
* WAFV2 (4.0.8.0)
	* AWS WAF now supports GetTopPathStatisticsByTraffic that provides aggregated statistics on the top URI paths accessed by bot traffic. Use this operation to see which paths receive the most bot traffic, identify the specific bots accessing them, and filter by category, organization, or bot name.
* Extensions.CloudFront.Signers (4.0.0.26)
	* Fixed JSON injection vulnerability in Cloudfront signed URL and cookie policy generation

### 4.0.198.0 (2026-02-24 19:17 UTC)
* CloudWatch (4.0.8.0)
	* This release adds the APIs (PutAlarmMuteRule, ListAlarmMuteRules, GetAlarmMuteRule and DeleteAlarmMuteRule) to manage a new Cloudwatch resource, AlarmMuteRules. AlarmMuteRules allow customers to temporarily mute alarm notifications during expected downtime periods.
* EC2 (4.0.77.0)
	* Adds httpTokensEnforced property to ModifyInstanceMetadataDefaults API. Set per account or manage organization-wide using declarative policies to prevent IMDSv1-enabled instance launch and block attempts to enable IMDSv1 on existing IMDSv2-only instances.
* Elasticsearch (4.0.3.0)
	* Fixed HTTP binding for DescribeDomainAutoTunes API to correctly pass request parameters as query parameters in the HTTP request.
* ElementalInference (4.0.0.0)
	* Initial GA launch for AWS Elemental Inference including capabilities of Smart Crop and Live Event Clipping
* MediaLive (4.0.17.0)
	* AWS Elemental MediaLive - Added support for Elemental Inference for Smart Cropping and Clipping features for MediaLive.
* ObservabilityAdmin (4.0.6.0)
	* Adding a new field in the CreateCentralizationRuleForOrganization, UpdateCentralizationRuleForOrganization API and updating the GetCentralizationRuleForOrganization API response to include the new field
* OpenSearchService (4.0.10.0)
	* Fixed HTTP binding for DescribeDomainAutoTunes API to correctly pass request parameters as query parameters in the HTTP request.
* PartnerCentralSelling (4.0.9.0)
	* Added support for filtering opportunities by target close date in the ListOpportunities API. You can now filter results to return opportunities with a target close date before or after a specified date, enabling more precise opportunity searches based on expected closure timelines.

### 4.0.197.0 (2026-02-23 19:15 UTC)
* Bedrock (4.0.20.0)
	* Automated Reasoning checks in Amazon Bedrock Guardrails now support fidelity report generation. The new workflow type assesses policy coverage and accuracy against customer documents. The GetAutomatedReasoningPolicyBuildWorkflowResultAssets API adds support for the three new asset types.
* ConnectCases (4.0.10.0)
	* SearchCases API can now accept 25 fields in the request and response as opposed to the previous limit of 10. DeleteField's hard limit of 100 fields per domain has been lifted.
* ControlCatalog (4.0.4.11)
	* Updated ExemptedPrincipalArns parameter documentation for improved accuracy
* DataZone (4.0.21.0)
	* Add workflow properties support to connections APIs
* DynamoDBv2 (4.0.15.0)
	* This change supports the creation of multi-account global tables. It adds one new arguments to UpdateTable, GlobalTableSettingsReplicationMode.
* MediaTailor (4.0.6.0)
	* Updated endpoint rule set for dualstack endpoints. Added a new opt-in option to log raw ad decision server requests for Playback Configurations.
* QuickSight (4.0.15.0)
	* Adds support for SEMISTRUCT to InputColumn Type
* Wickr (4.0.1.0)
	* AWS Wickr now provides APIs to manage your Wickr OpenTDF integration. These APIs enable you to test and save your OpenTDF configuration allowing you to manage rooms based on Trusted Data Format attributes.
* Core 4.0.3.15
	* Optimize MemoryStream Base64 serialization in JSON marshallers (Fix: https://github.com/aws/aws-sdk-net/issues/1922).
	* All service and extension packages updated to require new Core

### 4.0.196.0 (2026-02-20 20:48 UTC)
* AppStream (4.0.6.0)
	* Adding new attribute to disable IMDS v1 APIs for fleet, Image Builder and AppBlockBuilder instances.
* DynamoDBv2 (4.0.14.1)
	* Fix regression in V4 where `Scan` operation could not be invoked with a `FilterExpression` (https://github.com/aws/aws-sdk-net/issues/4324)
* ECS (4.0.13.0)
	* Migrated to Smithy. No functional changes
* SageMakerRuntime (4.0.2.0)
	* Added support for S3OutputPathExtension and Filename parameters to the InvokeEndpointAsync API to allow users to customize the S3 output path and file name for async inference response payloads.
* SignerData (4.0.0.0)
	* This release introduces AWS Signer Data Plane SDK client supporting GetRevocationStatus API. The new client enables AWS PrivateLink connectivity with both private DNS and VPC endpoint URLs.
* SimpleSystemsManagement (4.0.7.0)
	* Add support for AssociationDispatchAssumeRole in AWS SSM State Manager.
* TrustedAdvisor (4.0.3.0)
	* Adding a new enum attribute(statusReason) to TrustedAdvisorAPI response. This attribute explains reasoning behind check status for certain specific scenarios.

### 4.0.195.0 (2026-02-19 19:31 UTC)
* BCMDashboards (4.0.2.0)
	* The Billing and Cost Management GetDashboard API now returns identifier for each widget, enabling users to uniquely identify widgets within their dashboards.
* ECR (4.0.10.0)
	* Adds multiple artifact types filter support in ListImageReferrers API.
* PcaConnectorScep (4.0.3.0)
	* AWS Private CA Connector for SCEP now supports AWS PrivateLink, allowing your clients to request certificates from within your Amazon Virtual Private Cloud (VPC) without traversing the public internet. With this launch, you can create VPC endpoints to connect to your SCEP connector privately.

### 4.0.194.0 (2026-02-18 19:27 UTC)
* CleanRooms (4.0.15.0)
	* This release adds support for federated catalogs in Athena-sourced configured tables.
* CloudWatchEvidently (Removed)
	* Amazon CloudWatch Evidently has been removed from the SDK because it has been discontinued.
* Connect (4.0.33.1)
	* Correcting in-app notifications API documentation.
* IoTAnalytics (Removed)
	* Amazon IoT Analytics has been removed from the SDK because it has been discontinued.

### 4.0.193.0 (2026-02-17 19:55 UTC)
* EC2 (4.0.76.0)
	* Add Operator field to CreatePlacementGroup and DescribePlacementGroup APIs.
* ManagedGrafana (4.0.3.0)
	* This release updates Amazon Managed Grafana's APIs to support customer managed KMS keys.
* RDS (4.0.18.0)
	* Adds support for the StorageEncryptionType field to specify encryption type for DB clusters, DB instances, snapshots, automated backups, and global clusters.
* WorkSpacesWeb (4.0.8.0)
	* Adds support for branding customization without requiring a custom wallpaper.

### 4.0.192.0 (2026-02-16 19:35 UTC)
* ARCRegionswitch (4.0.4.1)
	* Clarify documentation on ARC Region Switch start-plan-execution operation
* EC2 (4.0.75.1)
	* Documentation updates for EC2 Secondary Networks
* ECR (4.0.9.6)
	* Adds support for enabling blob mounting, and removes support for Clair based image scanning
* Kafka (4.0.6.0)
	* Amazon MSK now supports dual-stack connectivity (IPv4 and IPv6) for existing MSK clusters. You can enable dual-stack on existing clusters by specifying the NetworkType parameter in updateConnectivity API.
* KeyManagementService (4.0.9.0)
	* Added support for Decrypt and ReEncrypt API's to use dry run feature without ciphertext for authorization validation
* QConnect (4.0.8.0)
	* Update MessageType enum to include missing types.

### 4.0.191.0 (2026-02-13 19:18 UTC)
* CloudWatch (4.0.7.0)
	* Adding new evaluation states that provides information about the alarm evaluation process. Evaluation error Indicates configuration errors in alarm setup that require review and correction. Evaluation failure Indicates temporary CloudWatch issues.
* Connect (4.0.33.0)
	* API release for headerr notifications in the admin website. APIs allow customers to publish brief messages (including URLs) to a specified audience, and a new header icon will indicate when unread messages are available.
* EC2 (4.0.75.0)
	* This release adds geography information to EC2 region and availability zone APIs. DescribeRegions now includes a Geography field, while DescribeAvailabilityZones includes both Geography and SubGeography fields, enabling better geographic classification for AWS regions and zones.
* Inspector2 (4.0.9.0)
	* Added .Net 10 (dotnet10) and Node 24.x (node24.x) runtime support for lambda package scanning
* S3 (4.0.18.6)
	* Fix AmazonS3Uri class to correctly handle UTF-8 encoded characters
* SageMaker (4.0.43.0)
	* Enable g7e instance type support for SageMaker Processing, and enable single file configuration provisioning for HyperPod Slurm, where customers have the option to use HyperPod API to provide the provisioning parameters.

### 4.0.190.0 (2026-02-12 19:17 UTC)
* EC2 (4.0.74.0)
	* Launching nested virtualization. This feature allows you to run nested VMs inside virtual (non-bare metal) EC2 instances.

### 4.0.189.0 (2026-02-11 19:38 UTC)
* Batch (4.0.5.0)
	* Add support for listing jobs by share identifier and getting snapshots of active capacity utilization by job queue and share.
* EC2 (4.0.73.0)
	* R8i instances powered by custom Intel Xeon 6 processors available only on AWS with sustained all-core 3.9 GHz turbo frequency
* EKS (4.0.13.0)
	* This release adds support for Windows Server 2025 in Amazon EKS Managed Node Groups.
* KafkaConnect (4.0.5.0)
	* Support configurable upper limits on task count during autoscaling operations via maxAutoscalingTaskCount parameter.
* S3 (4.0.18.5)
	* Fix MPU in transfer utility for objects larger than 80GB
* S3Tables (4.0.9.0)
	* S3 Tables now supports setting partition specifications and sort orders on tables. Partition specs allow users to define how data is organized using transform functions. Sort order configurations enable users to specify sort directions and null ordering preferences for optimized data layout.
* Core 4.0.3.14
	* Update documentation for `MaxErrorRetry` to call out different default value for `DynamoDB`

### 4.0.188.0 (2026-02-10 19:23 UTC)
* BedrockAgentCore (4.0.11.0)
	* Added AgentCore browser proxy configuration support, allowing routing of browser traffic through HTTP and HTTPS proxy servers with authentication and bypass rules.
* Connect (4.0.32.0)
	* Amazon Connect now supports per-channel auto-accept and After Contact Work (ACW) timeouts. Configure agents with auto-accept and ACW timeout settings for chat, tasks, emails, and callbacks. Use the new UpdateUserConfig API to manage these settings.
* EKS (4.0.12.0)
	* Introducing an optional policy field, an IAM policy applied to pod identity associations in addition to IAM role policies. When specified, pod permissions are the intersection of IAM role policies and the policy field, ensuring the principle of least privilege.
* Kafka (4.0.5.0)
	* Amazon MSK adds three new APIs, CreateTopic, UpdateTopic, and DeleteTopic for managing Kafka topics in your MSK clusters.
* RDS (4.0.17.0)
	* This release adds backup configuration for RDS and Aurora restores, letting customers set backup retention period and preferred backup window during restore. It also enables viewing backup settings when describing snapshots or automated backups for instances and clusters.
* S3 (4.0.18.4)
	* Cleanup S3 code generation infrastructure after completing the S3 generation.
* Core 4.0.3.13
	* Add internal attribute to mark interfaces in `Core` that can be updated without backwards incompatibility issues

### 4.0.187.0 (2026-02-09 20:25 UTC)
* ConnectCampaignsV2 (4.0.6.0)
	* Add the missing event type for WhatsApp
* EC2 (4.0.72.0)
	* Amazon Secondary Networks is a networking feature that provides high-performance, low-latency connectivity for specialized workloads.
* EKS (4.0.11.0)
	* Amazon EKS adds a new DescribeUpdate update type, VendedLogsUpdate, to support an integration between EKS Auto Mode and Amazon CloudWatch Vended Logs.
* Imagebuilder (4.0.7.0)
	* EC2 Image Builder now supports wildcard patterns in lifecycle policies with recipes and enhances the experience of tag-scoped policies.
* LakeFormation (4.0.4.3)
	* Allow cross account v5 in put data lake settings
* Neptunedata (4.0.4.0)
	* Added edgeOnlyLoad boolean parameter to Neptune bulk load request. When TRUE, files are loaded in order without scanning. When FALSE (default), the loader scans files first, then loads vertex files before edge files automatically.
* PCS (4.0.12.0)
	* Introduces RESUMING state for clusters, compute node groups, and queues.
* Transfer (4.0.6.1)
	* This release adds a documentation update for MdnResponse of type "ASYNC"

### 4.0.186.0 (2026-02-06 19:18 UTC)
* BedrockDataAutomationRuntime (4.0.5.0)
	* Add OutputConfiguration to InvokeDataAutomation input and output to support S3 output
* Deadline (4.0.13.0)
	* Adds support for tagging jobs during job creation
* IoTManagedIntegrations (4.0.6.0)
	* Adding support for Custom(General) Authorization in managed integrations for AWS IoT Device Management cloud connectors.
* PartnerCentralSelling (4.0.8.0)
	* Releasing AWS Opportunity Snapshots for SDK release.
* S3 (4.0.18.3)
	* Generate S3 Enumerations.
* SageMaker (4.0.42.0)
	* Adding g7e instance support in Sagemaker Training

### 4.0.185.0 (2026-02-05 19:17 UTC)
* ARCRegionswitch (4.0.4.0)
	* Updates documentation for ARC Region switch and provides stronger validation for Amazon Aurora Global Database execution block parameters.
* Athena (4.0.4.0)
	* Reduces the minimum TargetDpus to create or update capacity reservations from 24 to 4.
* BedrockAgentCore (4.0.10.0)
	* Support Browser profile persistence (cookies and local storage) across sessions for AgentCore Browser.
* BedrockAgentCoreControl (4.0.16.0)
	* Support Browser profile persistence (cookies and local storage) across sessions for AgentCore Browser.
* Glue (4.0.25.0)
	* This release adds the capability to easily create custom AWS Glue connections to data sources with REST APIs.
* MediaLive (4.0.16.0)
	* Outputs using the AV1 codec in CMAF Ingest output groups in MediaLive now have the ability to specify a target bit depth of 8 or 10.
* NeptuneGraph (4.0.2.14)
	* Minor neptune-graph documentation changes
* RAM (4.0.3.0)
	* Added ListSourceAssociations API. Allows RAM resource share owners to list source associations that determine which sources can access resources through service principal associations. Supports filtering by resource share ARN, source ID, source type, or status, with pagination.
* Transfer (4.0.6.0)
	* Adds support for the customer to send custom HTTP headers and configure an AS2 Connector to receive Asynchronous MDNs from their trading partner
* WorkSpaces (4.0.9.0)
	* Added support for 12 new graphics-optimized compute types - Graphics.g6 (xlarge, 2xlarge, 4xlarge, 8xlarge, 16xlarge), Graphics.gr6 (4xlarge, 8xlarge), Graphics.g6f (large, xlarge, 2xlarge, 4xlarge), and Graphics.gr6f (4xlarge).

### 4.0.184.0 (2026-02-04 19:16 UTC)
* BedrockRuntime (4.0.16.0)
	* Added support for structured outputs to Converse and ConverseStream APIs.
* ConnectCases (4.0.9.0)
	* Amazon Connect Cases now supports larger, multi-line text fields with up to 4,100 characters. Administrators can use the Admin UI to select the appropriate configuration (single-line or multi-line) on a per-field basis, improving case documentation capabilities.
* EKS (4.0.10.4)
	* Update delete cluster description
* MediaLive (4.0.15.0)
	* AWS Elemental MediaLive now supports SRT listener mode for inputs and outputs, in addition to the existing SRT caller mode.
* Redshift (4.0.6.4)
	* We have increased the maximum duration for a deferred maintenance window from 45 days to 60 days for Amazon Redshift provisioned clusters. This enhancement provides customers with greater flexibility in scheduling patching and maintenance activities while also maintaining security compliance.
* WorkSpacesWeb (4.0.7.0)
	* Support for configuring and managing custom domain names for WorkSpaces Secure Browser portals.

### 4.0.183.0 (2026-02-03 19:25 UTC)
* Batch (4.0.4.0)
	* AWS Batch Array Job Visibility feature support. Includes new statusSummaryLastUpdatedAt for array job parent DescribeJobs responses for the last time the statusSummary was updated. Includes both statusSummary and statusSummaryLastUpdatedAt in ListJobs responses for array job parents.
* DynamoDBv2 (4.0.14.0)
	* This change supports the creation of multi-account global tables. It adds two new arguments to CreateTable, GlobalTableSourceArn and GlobalTableSettingsReplicationMode. DescribeTable is also updated to include information about GlobalTableSettingsReplicationMode.
* GeoMaps (4.0.4.0)
	* Added support for optional style parameters in maps, including 3D terrain and 3D Buildings
* Kinesis (4.0.8.0)
	* Adds StreamId parameter to AWS Kinesis Data Streams APIs that is reserved for future use.
* MarketplaceCatalog (4.0.5.0)
	* Adds support for Catalog API us-east-1 dualstack endpoint catalog-marketplace.us-east-1.api.aws
* Organizations (4.0.10.7)
	* Updated the CloseAccount description.
* S3 (4.0.18.2)
	* Generate PutBucketVersioning, GetBucketVersioning, and UpdateBucketMetadataInventoryTableConfiguration
* SSOAdmin (4.0.5.0)
	* Added new Region management APIs to support multi-Region replication in IAM Identity Center.

### 4.0.182.0 (2026-02-02 19:17 UTC)
* BedrockAgentCoreControl (4.0.15.0)
	* Adds tagging support for AgentCore Evaluations (evaluator and online evaluation config)
* CloudFront (4.0.12.0)
	* Add OriginMTLS support to CloudFront Distribution APIs
* MPA (4.0.3.0)
	* Updates to multi-party approval (MPA) service to add support for multi-factor authentication (MFA) for voting operations.

### 4.0.181.0 (2026-01-30 19:23 UTC)
* Connect (4.0.31.0)
	* This release adds Estimated Wait Time support to the GetContactMetrics API for Amazon Connect.
* DynamoDBv2 (4.0.13.0)
	* Add support for DynamoDbUpdateBehavior for operations.
* QuickSight (4.0.14.0)
	* Improve SessionTag usage guidelines in the GenerateEmbedURLForAnonymousUser API documentation. Update the GetIdentityContext document with the region support context.

### 4.0.180.0 (2026-01-29 19:38 UTC)
* EC2 (4.0.71.0)
	* G7e instances feature up to 8 NVIDIA RTX PRO 6000 Blackwell Server Edition GPUs with 768 GB of memory and 5th generation Intel Xeon Scalable processors. Supporting up to 192 vCPUs, 1600 Gbps networking bandwidth with EFA, up to 2 TiB of system memory, and up to 15.2 TB of local NVMe SSD storage.
* GameLift (4.0.6.0)
	* Amazon GameLift Servers now supports automatic scaling to and from zero instances based on game session activity. Fleets scale down to zero following a defined period of no game session activity and scale up from zero when game sessions are requested, providing an option for cost optimization.
* S3 (4.0.18.1)
	* Generate PutObject, GetObject, UploadPart, WriteGetObjectResponse, GetObjectTorrent.
	* [Breaking Change] WriteOffsetBytes on PutObjectRequest changed from int to int? to be consistent with the nullability changes in V4.
	* [Breaking Change] TagCount on GetObjectResponse changed from int to int? to be consistent with the nullability changes in V4.
	* SSEKMSKeyId, SSECustomerAlgorithm, SSECustomerKeyMD5 properties were added to UploadPartResponse.
	* Expires was added to both PutObjectRequest and InitiateMultipartUploadRequest.
* Core 4.0.3.12
	* Update `AssumeRoleAWSCredentials` and `AssumeRoleWithWebIdentityCredentials` to dynamically use a 5-minute preempt expiry if the requested role session duration is less than 20 minutes (to prevent the SDK from refreshing credentials unnecessarily) - https://github.com/aws/aws-sdk-net/issues/4313
	* All service and extension packages updated to require new Core

### 4.0.179.0 (2026-01-28 19:27 UTC)
* CognitoIdentityProvider (4.0.5.0)
	* This release adds support for a new lambda trigger to transform federated user attributes during the authentication with external identity providers on Cognito Managed Login.
* Connect (4.0.30.0)
	* Adds support for filtering search results based on tags assigned to contacts.
* DynamoDBv2 (4.0.12.0)
	* Add Request Object Pattern and Expression-Based for DynamoDB Document Model.
* EC2 (4.0.70.0)
	* SearchTransitGatewayRoutes API response now includes a NextToken field, enabling pagination when retrieving large sets of transit gateway routes. Pass the returned NextToken value in subsequent requests to retrieve the next page of results.
* Lambda (4.0.13.0)
	* We are launching ESM Metrics and logging for Kafka ESM to allow customers to monitor Kafka event processing using CloudWatch Metrics and Logs.
* MediaConnect (4.0.6.0)
	* This release adds support for NDI flow sources in AWS Elemental MediaConnect. You can now send content to your MediaConnect transport streams directly from your NDI environment using the new NDI source type. Also adds support for LARGE 4X flow size, which can be used when creating CDI JPEG-XS flows.
* MediaConvert (4.0.13.0)
	* This release adds a follow source mode for audio output channel count, an AES audio frame wrapping option for MXF outputs, and an option to signal DolbyVision compatibility using the SUPPLEMENTAL-CODECS tag in HLS manifests.
* S3 (4.0.18.0)
	* Adds support for the UpdateObjectEncryption API to change the server-side encryption type of objects in general purpose buckets.
* S3Control (4.0.9.0)
	* Adds support for the UpdateObjectEncryption API to change the server-side encryption type of objects in general purpose buckets.

### 4.0.178.0 (2026-01-27 19:24 UTC)
* Connect (4.0.29.0)
	* Added support for task attachments. The StartTaskContact API now accepts file attachments, enabling customers to include files (.csv, .doc, .docx, .heic, .jfif, .jpeg, .jpg, .mov, .mp4, .pdf, .png, .ppt, .pptx, .rtf, .txt, etc.) when creating Task contacts. Supports up to 5 attachments per task.
* Deadline (4.0.12.0)
	* AWS Deadline Cloud now supports editing job names and descriptions after submission.
* EC2 (4.0.69.0)
	* Releasing new EC2 instances. C8gb and M8gb with highest EBS performance, M8gn with 600 Gbps network bandwidth, X8aedz and M8azn with 5GHz AMD processors, X8i with Intel Xeon 6 processors and up to 6TB memory, and Mac-m4max with Apple M4 Max chip for 25 percent faster builds.
* MediaLive (4.0.14.0)
	* AWS Elemental MediaLive released two new features that allows customers 1) to set Output Timecode for AV1 encoder, 2) to set a Custom Epoch for CMAF Ingest and MediaPackage V2 output groups when using Pipeline Locking or Disabled Locking modes.
* SageMaker (4.0.41.0)
	* Idle resource sharing enables teams to borrow unused compute resources in your SageMaker HyperPod cluster. This capability maximizes resource utilization by allowing teams to borrow idle compute capacity beyond their allocated compute quotas.
* Extensions.Bedrock.MEAI (4.0.5.6)
	* Fixed AOT compilation issue where Dictionary<string, object?> type was not registered in BedrockJsonContext, causing GetTypeInfo lookups to fail at runtime.

### 4.0.177.0 (2026-01-26 19:40 UTC)
* CloudWatchEvidently (4.0.3.0)
	* Deprecate all Evidently API for AWS CloudWatch Evidently deprecation
* ConnectCases (4.0.8.0)
	* Amazon Connect now enables you to use tag-based access controls to define who can access specific cases. You can associate tags with case templates and configure security profiles to determine which users can access cases with those tags.
* EC2 (4.0.68.0)
	* DescribeInstanceTypes API response now includes an additionalFlexibleNetworkInterfaces field, the number of interfaces attachable to an instance when using flexible Elastic Network Adapter (ENA) queues in addition to the base number specified by maximumNetworkInterfaces.
* GroundStation (4.0.3.0)
	* Adds support for AWS Ground Station Telemetry.
* Core 4.0.3.11
	* Remove `InternalsVisibleTo` reference to renamed project in `AssemblyInfo` file

### 4.0.176.0 (2026-01-23 19:25 UTC)
* Connect (4.0.28.0)
	* Amazon Connect now offers public APIs to programmatically configure and run automated tests for contact center experiences. Integrate testing into CICD pipelines, run multiple tests at scale, and retrieve results via API to automate validation of voice interactions and workflows.
* DataZone (4.0.20.0)
	* Added api for deleting data export configuration for a domain
* QConnect (4.0.7.0)
	* Fixes incorrect types in the UpdateAssistantAIAgent API request, adds MESSAGE to TargetType enum, and other minor changes.

### 4.0.175.0 (2026-01-22 19:21 UTC)
* AutoScaling (4.0.8.0)
	* This release adds support for Amazon EC2 Auto Scaling group deletion protection
* AWSHealth (4.0.4.0)
	* Updates the lower range for the maxResults request property for DescribeAffectedEntities, DescribeAffectedEntitiesForOrganization, DescribeEvents, and DescribeEventsForOrganization API request properties.
* AWSMarketplaceMetering (4.0.3.8)
	* Customer Identifier parameter deprecation date has been removed. For new implementations, we recommend using the CustomerAWSAccountID. Your current integration will continue to work. When updating your implementation, consider migrating to CustomerAWSAccountID for improved integration.
* Budgets (4.0.9.0)
	* Add Budget FilterExpression and Metrics fields to DescribeBudgetPerformanceHistory to support more granular filtering options.
* DynamoDBv2 (4.0.11.0)
	* Adds additional waiters to Amazon DynamoDB.
* EC2 (4.0.67.0)
	* Add better support for fractional GPU instances in DescribeInstanceTypes API. The new fields, logicalGpuCount, gpuPartitionSize, and workload array enable better GPU resource selection and filtering for both full and fractional GPU instance types.
* GameLift (4.0.5.0)
	* Amazon GameLift Servers Realtime now supports Node.js 24.x runtime on the Amazon Linux 2023 operating system.
* GuardDuty (4.0.16.0)
	* Adding new enum value for ScanStatusReason
* VerifiedPermissions (4.0.6.1)
	* Adding documentation to user guide and API documentation for how customers can create new encrypted policy stores by passing in their customer managed key during policy store creation.

### 4.0.174.0 (2026-01-21 19:19 UTC)
* BedrockAgentCore (4.0.9.0)
	* Supports custom browser extensions for AgentCore Browser and increased message payloads up to 100KB per message in an Event for AgentCore Memory
* ConfigService (4.0.6.0)
	* AWS Config Conformance Packs now support tag-on-create through PutConformancePack API.
* EC2 (4.0.66.0)
	* Added support of multiple EBS cards. New EbsCardIndex parameter enables attaching volumes to specific EBS cards on supported instance types for improved storage performance.
* QuickSight (4.0.13.0)
	* Added documentation and model for sheet layout groups - allows sheet elements to be grouped, Added documentation and the feature enables admins to have granular control over connectors under actions, Updated API documentation for PDF Export in Snapshot Export APIs

### 4.0.173.0 (2026-01-20 19:53 UTC)
* AutoScaling (4.0.7.0)
	* This release adds support for three new filters when describing scaling activities, StartTimeLowerBound, StartTimeUpperBound, and Status.
* BedrockRuntime (4.0.15.0)
	* Added support for extended prompt caching with one hour TTL.
* Keyspaces (4.0.3.0)
	* Adds support for managing table pre-warming in Amazon Keyspaces (for Apache Cassandra)
* Odb (4.0.4.0)
	* Adds support for associating and disassociating IAM roles with Autonomous VM cluster resources through the AssociateIamRoleToResource and DisassociateIamRoleFromResource APIs. The GetCloudAutonomousVmCluster and ListCloudAutonomousVmClusters API responses now include the iamRoles field.
* VerifiedPermissions (4.0.6.0)
	* Amazon Verified Permissions now supports encryption of resources by a customer managed KMS key. Customers can now create new encrypted policy stores by passing in their customer managed key during policy store creation.
* WorkspacesInstances (4.0.3.0)
	* Added billing configuration support for WorkSpaces Instances with monthly and hourly billing modes, including new filtering capabilities for instance type searches.
* Core 4.0.3.10
	* Add MaxStaleConnectionRetries to Amazon.Runtime.ClientConfig to allow users to customize the amount of retries available for stale connections.
	* Update the retry behavior of the SDK to automatically retry on stale connections (e.g Broken pipe), which do not count against the standard retry amount.
	* All service and extension packages updated to require new Core

### 4.0.172.0 (2026-01-16 19:27 UTC)
* Connect (4.0.27.0)
	* Adds support to allow customers to create form with Dispute configuration
* DataZone (4.0.19.0)
	* This release adds support for numeric filtering and complex free-text searches cases for the Search and SearchListings APIs.
* Glacier (4.0.3.4)
	* Documentation updates for Amazon Glacier's maintenance mode
* LaunchWizard (4.0.3.0)
	* Added UpdateDeployment, ListDeploymentPatternVersions and GetDeploymentPatternVersion APIs for Launch Wizard
* ResourceExplorer2 (4.0.3.0)
	* Added ViewName to View-related responses and ServiceViewName to GetServiceView response.
* SageMaker (4.0.40.2)
	* Adding security consideration comments for lcc accessing execution role under root access

### 4.0.171.0 (2026-01-15 19:19 UTC)
* CleanRooms (4.0.14.0)
	* This release adds support for parameters in PySpark analysis templates.
* Deadline (4.0.11.0)
	* AWS Deadline Cloud now supports tagging Budget resources with ABAC for permissions management and selecting up to 16 filter values in the monitor and Search API.
* EC2 (4.0.65.3)
	* This release includes documentation updates to support up to four Elastic Volume modifications per Amazon EBS volume within a rolling 24-hour period.
* ECS (4.0.12.0)
	* Adds support for configuring FIPS in AWS GovCloud (US) Regions via a new ECS Capacity Provider field fipsEnabled. When enabled, instances launched by the capacity provider will use a FIPS-140 enabled AMI. Instances will use FIPS-140 compliant cryptographic modules and AWS FIPS endpoints.
* Evs (4.0.5.0)
	* A new GetVersions API has been added to retrieve VCF, ESX versions, and EC2 instances provided by Amazon EVS. The CreateEnvironment API now allows you to select a VCF version and the CreateEnvironmentHost API introduces a optional esxVersion parameter.
* LakeFormation (4.0.4.0)
	* API Changes for GTCForLocation feature. Includes a new API, GetTemporaryDataLocationCredentials and updates to the APIs RegisterResource and UpdateResource
* OpenSearchServerless (4.0.6.0)
	* Collection groups in Amazon OpenSearch Serverless enables to organize multiple collections and enable compute resource sharing across collections with different KMS keys. This shared compute model reduces costs by eliminating the need for separate OpenSearch Compute Units (OCUs) for each KMS key.
* QConnect (4.0.6.0)
	* Fix inference configuration shapes for the CreateAIPrompt and UpdateAIPrompt APIs, Modify Text Length Limit for SendMessage API
* S3 (4.0.17.2)
	* Generate paginators for S3
* Core 4.0.3.9
	* Add default constructors for all generated service exceptions
	* For .NET 8+ targets use ExceptionDispatchInfo.Throw when rethrowing inner HTTP exceptions to preserve original exception context
	* Updating partitions.json file.
	* All service and extension packages updated to require new Core

### 4.0.170.0 (2026-01-14 19:21 UTC)
* Connect (4.0.26.0)
	* Amazon Connect makes it easier to manage contact center operating hours by enabling automated scheduling for recurring events like holidays and maintenance windows. Set up recurring patterns (weekly, monthly, etc.) or link to another hours of operation to inherit overrides.
* CostExplorer (4.0.11.2)
	* Cost Categories added support to BillingView data filter expressions through the new costCategories parameter, enabling users to filter billing views by AWS Cost Categories for more granular cost management and allocation.
* EKS (4.0.10.0)
	* Added support for BOTTLEROCKET NVIDIA FIPS AMIs to AMI types in US regions.
* RDS (4.0.16.0)
	* no feature changes. model migrated to Smithy
* Redshift (4.0.6.0)
	* Adds support for enabling extra compute resources for automatic optimization during create and modify operations in Amazon Redshift clusters.
* RedshiftServerless (4.0.4.0)
	* Adds support for enabling extra compute resources for automatic optimization during create and update operations in Amazon Redshift Serverless workgroups.
* SocialMessaging (4.0.4.0)
	* This release clarifies WhatsApp template operations as a resource-authenticated operation via the parent WhatsApp Business Account. It also introduces new parameters for parameter format, CTA URL link tracking, and template body examples, and increases the phone number ID length.

### 4.0.169.0 (2026-01-13 19:20 UTC)
* Bedrock (4.0.19.0)
	* This change will increase TestCase guardContent input size from 1024 to 2028 characters and PolicyBuildDocumentDescription from 2000 to 4000 characters
* DataZone (4.0.18.0)
	* Adds support for IAM role subscriptions to Glue table listings via CreateSubscriptionRequest API. Also adds owningIamPrincipalArn filter to List APIs and subscriptionGrantCreationMode parameter to subscription target APIs for controlling grant creation behavior.

### 4.0.168.0 (2026-01-12 19:24 UTC)
* Billing (4.0.6.0)
	* Cost Categories filtering support to BillingView data filter expressions through the new costCategories parameter, enabling users to filter billing views by AWS Cost Categories for more granular cost management and allocation.
* IoTManagedIntegrations (4.0.5.0)
	* This release introduces WiFi Simple Setup (WSS) enabling device provisioning via barcode scanning with automated network discovery, authentication, and credential provisioning. Additionally, it introduces 2P Device Capability Rediscovery for updating hub-managed device capabilities post-onboarding.
* S3 (4.0.17.1)
	* Generate GetBucketWebsite, PutBucketWebsite, and DeleteBucketWebsite
* SageMaker (4.0.40.0)
	* Added ultraServerType to the UltraServerInfo structure to support server type identification for SageMaker HyperPod

### 4.0.167.0 (2026-01-09 19:18 UTC)
* BedrockAgentCoreControl (4.0.14.0)
	* Adds optional field "view" to GetMemory API input to give customers control over whether CMK encrypted data such as strategy decryption or override prompts is returned or not.
* CloudFront (4.0.11.0)
	* Added EntityLimitExceeded exception handling to the following API operations AssociateDistributionWebACL, AssociateDistributionTenantWebACL, UpdateDistributionWithStagingConfig
* Glue (4.0.24.0)
	* Adding MaterializedViews task run APIs
* MediaLive (4.0.13.0)
	* MediaPackage v2 output groups in MediaLive can now accept one additional destination for single pipeline channels and up to two additional destinations for standard channels. MediaPackage v2 destinations now support sending to cross region MediaPackage channels.
* S3 (4.0.17.0)
	* Added MaxInMemoryParts property to the Amazon.S3.Transfer.TransferUtilityOpenStreamRequest class for controlling memory usage during multipart downloads
	* Added PartSize property to the Amazon.S3.Transfer.BaseDownloadRequest class for configuring multipart download part sizes
	* Added MultipartDownloadType enum and property to the Amazon.S3.Transfer.BaseDownloadRequest class for selecting download strategy
	* Fix signature calculation error when using the Content-Language header in S3 requests (e.g., PutObjectRequest)
	* Added UploadInitiatedEvent, UploadCompletedEvent, and UploadFailedEvent events to the Amazon.S3.Transfer.TransferUtility.Upload operation for non-multipart uploads.
	* Added UploadInitiatedEvent, UploadCompletedEvent, and UploadFailedEvent events to the Amazon.S3.Transfer.TransferUtility.Upload operation for multipart uploads.
	* Generate PutBucketLogging and GetBucketLogging.
	* Added DownloadDirectoryWithResponse methods to the Amazon.S3.Transfer.ITransferUtility interface. The new operations support downloading directories using multipart download for files and return response metadata.
	* Added UploadWithResponse and UploadWithResponseAsync methods to the Amazon.S3.Transfer.ITransferUtility interface that return response metadata information.
	* Added DownloadDirectoryInitiatedEvent, DownloadDirectoryCompletedEvent, and DownloadDirectoryFailedEvent events to the Amazon.S3.Transfer.ITransferUtility.DownloadDirectory operation.
	* BREAKING CHANGE: A security fix has been applied to the Transfer Utility Download Directory command which now checks if the directory is case-sensitive before proceeding with the download. This prevents potential overwriting of files in case-insensitive file systems. If you would like to revert to the previous behavior, you can set the 'SkipDirectoryCaseSensitivityCheck' property on the 'TransferUtilityConfig' to true.
	* Added OpenStreamWithResponse method to the Amazon.S3.Transfer.ITransferUtility interface. The new operation supports downloading in parallel parts of the S3 object in the background while reading from the stream for improved performance.
	* Added DownloadWithResponse method to the Amazon.S3.Transfer.ITransferUtility interface. The new operation supports downloading in parallel parts of the S3 object to a file for improved performance.
	* Added UploadDirectoryWithResponse method to the Amazon.S3.Transfer.ITransferUtility interface.
	* Added DownloadInitiatedEvent, DownloadCompletedEvent, and DownloadFailedEvent events to the Amazon.S3.Transfer.TransferUtility.Download operation.
	* Added UploadDirectoryInitiatedEvent, UploadDirectoryCompletedEvent, and UploadDirectoryFailedEvent events to the Amazon.S3.Transfer.ITransferUtility.UploadDirectory operation.
	* Fixed recursive property definition in the Amazon.S3.Transfer.TransferUtility internal Logger implementation
	* Added ContentLanguage property to the header collection of the Amazon.S3.Model.GetObjectResponse class.
	* Added FailurePolicy property to the Amazon.S3.Transfer.TransferUtilityDownloadDirectoryRequest class to allow configuration of failure handling behavior during directory downloads. The default behavior is set to abort on failure. Users can now choose to either abort the entire operation or continue downloading remaining files when a failure occurs.
	* Added ObjectDownloadFailedEvent event to the Amazon.S3.Transfer.TransferUtility.DownloadDirectory operation to notify users when an individual file download fails during a directory download operation. This event provides details about the failed download, including the original request, the specific file request and the exception encountered.
	* Added FailurePolicy property to the Amazon.S3.Transfer.TransferUtilityUploadDirectoryRequest class to allow configuration of failure handling behavior during directory uploads. The default behavior is set to abort on failure. Users can now choose to either abort the entire operation or continue uploading remaining files when a failure occurs.
	* Added ObjectUploadFailedEvent event to the Amazon.S3.Transfer.TransferUtility.UploadDirectory operation to notify users when an individual file upload fails during a directory upload operation. This event provides details about the failed upload, including the original request, the specific file request and the exception encountered.
* TranscribeService (4.0.5.0)
	* Adds waiters to Amazon Transcribe.

### 4.0.166.0 (2026-01-07 19:16 UTC)
* WorkSpaces (4.0.8.0)
	* Add StateMessage and ProgressPercentage fields to DescribeCustomWorkspaceImageImport API response.
* Core 4.0.3.8
	* Revert [Added ServiceFullName to IServiceMetadata](https://github.com/aws/aws-sdk-net/pull/4266/changes/00ec2fca1e84da1a42bc815f0a1de0b4c912b323) as it caused other service packages to throw an exception.
	* All service and extension packages updated to require new Core

### 4.0.165.0 (2026-01-06 19:15 UTC)
* CostExplorer (4.0.11.0)
	* This release updates existing reservation recommendations API to support deployment model.
* EMRServerless (4.0.8.0)
	* Added support for enabling disk encryption using customer managed AWS KMS keys to CreateApplication, UpdateApplication and StartJobRun APIs.

### 4.0.164.0 (2026-01-05 19:15 UTC)
* CleanRoomsML (4.0.8.0)
	* AWS Clean Rooms ML now supports advanced Spark configurations to optimize SQL performance when creating an MLInputChannel or an audience generation job.
* Core 4.0.3.7
	* Added ServiceFullName to IServiceMetadata
	* All service and extension packages updated to require new Core

### 4.0.163.0 (2026-01-02 19:19 UTC)
* CleanRooms (4.0.13.0)
	* Added support for publishing detailed metrics to CloudWatch for operational monitoring of collaborations, including query performance and resource utilization.
* DSQL (4.0.8.5)
	* Add missing overloads to the async versions of the `GenerateDbConnect` and `GenerateDbConnectAdmin` methods (https://github.com/aws/aws-sdk-net/issues/3123)
* IdentityStore (4.0.5.0)
	* This change introduces "Roles" attribute for User entities supported by AWS Identity Store SDK.
* RDS (4.0.15.3)
	* Add missing overloads to the async versions of the `GenerateAuthToken` method (https://github.com/aws/aws-sdk-net/issues/3123)
* S3 (4.0.16.2)
	* Generate DeleteObjects, DeleteObject and DeleteObjectTagging operations
	* [Breaking Change] IfMatchSize in Amazon.S3.Model.DeleteObjectRequest has been changed to nullable to be consistent with the nullability changes in V4.
* SimpleNotificationService (4.0.2.11)
	* Update `Amazon.SimpleNotificationService.Util.Message.ParseMessage` method not to throw an exception when handling FIFO topics (https://github.com/aws/aws-sdk-net/issues/3000)

