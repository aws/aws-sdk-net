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
using Amazon.Runtime;

namespace Amazon.MarketplaceDiscovery
{
    /// <summary>
    /// Constants used for properties of type ApiAuthorizationType.
    /// </summary>
    public class ApiAuthorizationType : ConstantClass
    {
        /// <summary>
        /// Constant API_KEY for ApiAuthorizationType
        /// </summary>
        public static readonly ApiAuthorizationType API_KEY = new ApiAuthorizationType("API_KEY");

        /// <summary>
        /// Constant OAUTH2 for ApiAuthorizationType
        /// </summary>
        public static readonly ApiAuthorizationType OAUTH2 = new ApiAuthorizationType("OAUTH2");

        /// <summary>
        /// Constant PAYMENT_TOKEN for ApiAuthorizationType
        /// </summary>
        public static readonly ApiAuthorizationType PAYMENT_TOKEN = new ApiAuthorizationType("PAYMENT_TOKEN");

        /// <summary>
        /// Constructs a custom ApiAuthorizationType for a value not among the defined constants.
        /// </summary>
        public ApiAuthorizationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApiAuthorizationType FindValue(string value)
        {
            return FindValue<ApiAuthorizationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApiAuthorizationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApiEndpointSchemaType.
    /// </summary>
    public class ApiEndpointSchemaType : ConstantClass
    {
        /// <summary>
        /// Constant OPEN_API for ApiEndpointSchemaType
        /// </summary>
        public static readonly ApiEndpointSchemaType OPEN_API = new ApiEndpointSchemaType("OPEN_API");

        /// <summary>
        /// Constant SMITHY_AST for ApiEndpointSchemaType
        /// </summary>
        public static readonly ApiEndpointSchemaType SMITHY_AST = new ApiEndpointSchemaType("SMITHY_AST");

        /// <summary>
        /// Constructs a custom ApiEndpointSchemaType for a value not among the defined constants.
        /// </summary>
        public ApiEndpointSchemaType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApiEndpointSchemaType FindValue(string value)
        {
            return FindValue<ApiEndpointSchemaType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApiEndpointSchemaType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApiEndpointType.
    /// </summary>
    public class ApiEndpointType : ConstantClass
    {
        /// <summary>
        /// Constant DYNAMIC for ApiEndpointType
        /// </summary>
        public static readonly ApiEndpointType DYNAMIC = new ApiEndpointType("DYNAMIC");

        /// <summary>
        /// Constant STATIC for ApiEndpointType
        /// </summary>
        public static readonly ApiEndpointType STATIC = new ApiEndpointType("STATIC");

        /// <summary>
        /// Constructs a custom ApiEndpointType for a value not among the defined constants.
        /// </summary>
        public ApiEndpointType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApiEndpointType FindValue(string value)
        {
            return FindValue<ApiEndpointType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApiEndpointType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApiIntegrationProtocolType.
    /// </summary>
    public class ApiIntegrationProtocolType : ConstantClass
    {
        /// <summary>
        /// Constant A2A for ApiIntegrationProtocolType
        /// </summary>
        public static readonly ApiIntegrationProtocolType A2A = new ApiIntegrationProtocolType("A2A");

        /// <summary>
        /// Constant MCP for ApiIntegrationProtocolType
        /// </summary>
        public static readonly ApiIntegrationProtocolType MCP = new ApiIntegrationProtocolType("MCP");

        /// <summary>
        /// Constructs a custom ApiIntegrationProtocolType for a value not among the defined constants.
        /// </summary>
        public ApiIntegrationProtocolType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApiIntegrationProtocolType FindValue(string value)
        {
            return FindValue<ApiIntegrationProtocolType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApiIntegrationProtocolType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApiPaymentProtocol.
    /// </summary>
    public class ApiPaymentProtocol : ConstantClass
    {
        /// <summary>
        /// Constant X402 for ApiPaymentProtocol
        /// </summary>
        public static readonly ApiPaymentProtocol X402 = new ApiPaymentProtocol("X402");

        /// <summary>
        /// Constructs a custom ApiPaymentProtocol for a value not among the defined constants.
        /// </summary>
        public ApiPaymentProtocol(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApiPaymentProtocol FindValue(string value)
        {
            return FindValue<ApiPaymentProtocol>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApiPaymentProtocol(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApiQuickLaunchStatus.
    /// </summary>
    public class ApiQuickLaunchStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for ApiQuickLaunchStatus
        /// </summary>
        public static readonly ApiQuickLaunchStatus DISABLED = new ApiQuickLaunchStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for ApiQuickLaunchStatus
        /// </summary>
        public static readonly ApiQuickLaunchStatus ENABLED = new ApiQuickLaunchStatus("ENABLED");

        /// <summary>
        /// Constructs a custom ApiQuickLaunchStatus for a value not among the defined constants.
        /// </summary>
        public ApiQuickLaunchStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApiQuickLaunchStatus FindValue(string value)
        {
            return FindValue<ApiQuickLaunchStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApiQuickLaunchStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ApiType.
    /// </summary>
    public class ApiType : ConstantClass
    {
        /// <summary>
        /// Constant AGENT for ApiType
        /// </summary>
        public static readonly ApiType AGENT = new ApiType("AGENT");

        /// <summary>
        /// Constant GUARDRAIL for ApiType
        /// </summary>
        public static readonly ApiType GUARDRAIL = new ApiType("GUARDRAIL");

        /// <summary>
        /// Constant KNOWLEDGE_BASE for ApiType
        /// </summary>
        public static readonly ApiType KNOWLEDGE_BASE = new ApiType("KNOWLEDGE_BASE");

        /// <summary>
        /// Constant MCP_SERVER for ApiType
        /// </summary>
        public static readonly ApiType MCP_SERVER = new ApiType("MCP_SERVER");

        /// <summary>
        /// Constant OTHER for ApiType
        /// </summary>
        public static readonly ApiType OTHER = new ApiType("OTHER");

        /// <summary>
        /// Constructs a custom ApiType for a value not among the defined constants.
        /// </summary>
        public ApiType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ApiType FindValue(string value)
        {
            return FindValue<ApiType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ApiType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BatchGetErrorCode.
    /// </summary>
    public class BatchGetErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant INTERNAL_SERVICE_ERROR for BatchGetErrorCode
        /// </summary>
        public static readonly BatchGetErrorCode INTERNAL_SERVICE_ERROR = new BatchGetErrorCode("INTERNAL_SERVICE_ERROR");

        /// <summary>
        /// Constant RESOURCE_NOT_FOUND for BatchGetErrorCode
        /// </summary>
        public static readonly BatchGetErrorCode RESOURCE_NOT_FOUND = new BatchGetErrorCode("RESOURCE_NOT_FOUND");

        /// <summary>
        /// Constructs a custom BatchGetErrorCode for a value not among the defined constants.
        /// </summary>
        public BatchGetErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BatchGetErrorCode FindValue(string value)
        {
            return FindValue<BatchGetErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BatchGetErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BillingPeriodType.
    /// </summary>
    public class BillingPeriodType : ConstantClass
    {
        /// <summary>
        /// Constant Monthly for BillingPeriodType
        /// </summary>
        public static readonly BillingPeriodType Monthly = new BillingPeriodType("Monthly");

        /// <summary>
        /// Constructs a custom BillingPeriodType for a value not among the defined constants.
        /// </summary>
        public BillingPeriodType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BillingPeriodType FindValue(string value)
        {
            return FindValue<BillingPeriodType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BillingPeriodType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CaseStudyResourceType.
    /// </summary>
    public class CaseStudyResourceType : ConstantClass
    {
        /// <summary>
        /// Constant CASE_STUDY_WEBSITE for CaseStudyResourceType
        /// </summary>
        public static readonly CaseStudyResourceType CASE_STUDY_WEBSITE = new CaseStudyResourceType("CASE_STUDY_WEBSITE");

        /// <summary>
        /// Constructs a custom CaseStudyResourceType for a value not among the defined constants.
        /// </summary>
        public CaseStudyResourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CaseStudyResourceType FindValue(string value)
        {
            return FindValue<CaseStudyResourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CaseStudyResourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeployedOnAwsStatus.
    /// </summary>
    public class DeployedOnAwsStatus : ConstantClass
    {
        /// <summary>
        /// Constant DEPLOYED for DeployedOnAwsStatus
        /// </summary>
        public static readonly DeployedOnAwsStatus DEPLOYED = new DeployedOnAwsStatus("DEPLOYED");

        /// <summary>
        /// Constant NOT_APPLICABLE for DeployedOnAwsStatus
        /// </summary>
        public static readonly DeployedOnAwsStatus NOT_APPLICABLE = new DeployedOnAwsStatus("NOT_APPLICABLE");

        /// <summary>
        /// Constant NOT_DEPLOYED for DeployedOnAwsStatus
        /// </summary>
        public static readonly DeployedOnAwsStatus NOT_DEPLOYED = new DeployedOnAwsStatus("NOT_DEPLOYED");

        /// <summary>
        /// Constructs a custom DeployedOnAwsStatus for a value not among the defined constants.
        /// </summary>
        public DeployedOnAwsStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeployedOnAwsStatus FindValue(string value)
        {
            return FindValue<DeployedOnAwsStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeployedOnAwsStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DimensionLabelType.
    /// </summary>
    public class DimensionLabelType : ConstantClass
    {
        /// <summary>
        /// Constant Region for DimensionLabelType
        /// </summary>
        public static readonly DimensionLabelType Region = new DimensionLabelType("Region");

        /// <summary>
        /// Constant SagemakerOption for DimensionLabelType
        /// </summary>
        public static readonly DimensionLabelType SagemakerOption = new DimensionLabelType("SagemakerOption");

        /// <summary>
        /// Constructs a custom DimensionLabelType for a value not among the defined constants.
        /// </summary>
        public DimensionLabelType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DimensionLabelType FindValue(string value)
        {
            return FindValue<DimensionLabelType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DimensionLabelType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FulfillmentOptionType.
    /// </summary>
    public class FulfillmentOptionType : ConstantClass
    {
        /// <summary>
        /// Constant AMAZON_MACHINE_IMAGE for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType AMAZON_MACHINE_IMAGE = new FulfillmentOptionType("AMAZON_MACHINE_IMAGE");

        /// <summary>
        /// Constant API for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType API = new FulfillmentOptionType("API");

        /// <summary>
        /// Constant AWS_VPC_SSE_CONNECT for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType AWS_VPC_SSE_CONNECT = new FulfillmentOptionType("AWS_VPC_SSE_CONNECT");

        /// <summary>
        /// Constant CLOUDFORMATION_TEMPLATE for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType CLOUDFORMATION_TEMPLATE = new FulfillmentOptionType("CLOUDFORMATION_TEMPLATE");

        /// <summary>
        /// Constant CONTAINER for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType CONTAINER = new FulfillmentOptionType("CONTAINER");

        /// <summary>
        /// Constant DATA_AS_A_SERVICE for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType DATA_AS_A_SERVICE = new FulfillmentOptionType("DATA_AS_A_SERVICE");

        /// <summary>
        /// Constant DATA_EXCHANGE for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType DATA_EXCHANGE = new FulfillmentOptionType("DATA_EXCHANGE");

        /// <summary>
        /// Constant EC2_IMAGE_BUILDER_COMPONENT for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType EC2_IMAGE_BUILDER_COMPONENT = new FulfillmentOptionType("EC2_IMAGE_BUILDER_COMPONENT");

        /// <summary>
        /// Constant ECR_PUBLIC for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType ECR_PUBLIC = new FulfillmentOptionType("ECR_PUBLIC");

        /// <summary>
        /// Constant EKS_ADD_ON for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType EKS_ADD_ON = new FulfillmentOptionType("EKS_ADD_ON");

        /// <summary>
        /// Constant HELM for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType HELM = new FulfillmentOptionType("HELM");

        /// <summary>
        /// Constant PROFESSIONAL_SERVICES for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType PROFESSIONAL_SERVICES = new FulfillmentOptionType("PROFESSIONAL_SERVICES");

        /// <summary>
        /// Constant RTB_MODULE for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType RTB_MODULE = new FulfillmentOptionType("RTB_MODULE");

        /// <summary>
        /// Constant SAAS for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType SAAS = new FulfillmentOptionType("SAAS");

        /// <summary>
        /// Constant SAGEMAKER_ALGORITHM for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType SAGEMAKER_ALGORITHM = new FulfillmentOptionType("SAGEMAKER_ALGORITHM");

        /// <summary>
        /// Constant SAGEMAKER_MODEL for FulfillmentOptionType
        /// </summary>
        public static readonly FulfillmentOptionType SAGEMAKER_MODEL = new FulfillmentOptionType("SAGEMAKER_MODEL");

        /// <summary>
        /// Constructs a custom FulfillmentOptionType for a value not among the defined constants.
        /// </summary>
        public FulfillmentOptionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FulfillmentOptionType FindValue(string value)
        {
            return FindValue<FulfillmentOptionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FulfillmentOptionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LegalDocumentType.
    /// </summary>
    public class LegalDocumentType : ConstantClass
    {
        /// <summary>
        /// Constant CustomDsa for LegalDocumentType
        /// </summary>
        public static readonly LegalDocumentType CustomDsa = new LegalDocumentType("CustomDsa");

        /// <summary>
        /// Constant CustomEula for LegalDocumentType
        /// </summary>
        public static readonly LegalDocumentType CustomEula = new LegalDocumentType("CustomEula");

        /// <summary>
        /// Constant EnterpriseEula for LegalDocumentType
        /// </summary>
        public static readonly LegalDocumentType EnterpriseEula = new LegalDocumentType("EnterpriseEula");

        /// <summary>
        /// Constant StandardDsa for LegalDocumentType
        /// </summary>
        public static readonly LegalDocumentType StandardDsa = new LegalDocumentType("StandardDsa");

        /// <summary>
        /// Constant StandardEula for LegalDocumentType
        /// </summary>
        public static readonly LegalDocumentType StandardEula = new LegalDocumentType("StandardEula");

        /// <summary>
        /// Constructs a custom LegalDocumentType for a value not among the defined constants.
        /// </summary>
        public LegalDocumentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LegalDocumentType FindValue(string value)
        {
            return FindValue<LegalDocumentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LegalDocumentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ListingAttributeType.
    /// </summary>
    public class ListingAttributeType : ConstantClass
    {
        /// <summary>
        /// Constant CASE_STUDY for ListingAttributeType
        /// </summary>
        public static readonly ListingAttributeType CASE_STUDY = new ListingAttributeType("CASE_STUDY");

        /// <summary>
        /// Constant SPECIALIZATION_DETAIL for ListingAttributeType
        /// </summary>
        public static readonly ListingAttributeType SPECIALIZATION_DETAIL = new ListingAttributeType("SPECIALIZATION_DETAIL");

        /// <summary>
        /// Constant TRUST_CENTER_CERTIFICATION for ListingAttributeType
        /// </summary>
        public static readonly ListingAttributeType TRUST_CENTER_CERTIFICATION = new ListingAttributeType("TRUST_CENTER_CERTIFICATION");

        /// <summary>
        /// Constant TRUST_CENTER_CONTROL for ListingAttributeType
        /// </summary>
        public static readonly ListingAttributeType TRUST_CENTER_CONTROL = new ListingAttributeType("TRUST_CENTER_CONTROL");

        /// <summary>
        /// Constant TRUST_CENTER_DOCUMENT for ListingAttributeType
        /// </summary>
        public static readonly ListingAttributeType TRUST_CENTER_DOCUMENT = new ListingAttributeType("TRUST_CENTER_DOCUMENT");

        /// <summary>
        /// Constant TRUST_CENTER_FAQ for ListingAttributeType
        /// </summary>
        public static readonly ListingAttributeType TRUST_CENTER_FAQ = new ListingAttributeType("TRUST_CENTER_FAQ");

        /// <summary>
        /// Constant TRUST_CENTER_SOURCE for ListingAttributeType
        /// </summary>
        public static readonly ListingAttributeType TRUST_CENTER_SOURCE = new ListingAttributeType("TRUST_CENTER_SOURCE");

        /// <summary>
        /// Constant TRUST_CENTER_UPDATE for ListingAttributeType
        /// </summary>
        public static readonly ListingAttributeType TRUST_CENTER_UPDATE = new ListingAttributeType("TRUST_CENTER_UPDATE");

        /// <summary>
        /// Constructs a custom ListingAttributeType for a value not among the defined constants.
        /// </summary>
        public ListingAttributeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ListingAttributeType FindValue(string value)
        {
            return FindValue<ListingAttributeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ListingAttributeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ListingBadgeType.
    /// </summary>
    public class ListingBadgeType : ConstantClass
    {
        /// <summary>
        /// Constant AWS_FREE_TIER for ListingBadgeType
        /// </summary>
        public static readonly ListingBadgeType AWS_FREE_TIER = new ListingBadgeType("AWS_FREE_TIER");

        /// <summary>
        /// Constant DEPLOYED_ON_AWS for ListingBadgeType
        /// </summary>
        public static readonly ListingBadgeType DEPLOYED_ON_AWS = new ListingBadgeType("DEPLOYED_ON_AWS");

        /// <summary>
        /// Constant FREE_TRIAL for ListingBadgeType
        /// </summary>
        public static readonly ListingBadgeType FREE_TRIAL = new ListingBadgeType("FREE_TRIAL");

        /// <summary>
        /// Constant MULTI_PRODUCT for ListingBadgeType
        /// </summary>
        public static readonly ListingBadgeType MULTI_PRODUCT = new ListingBadgeType("MULTI_PRODUCT");

        /// <summary>
        /// Constant QUICK_LAUNCH for ListingBadgeType
        /// </summary>
        public static readonly ListingBadgeType QUICK_LAUNCH = new ListingBadgeType("QUICK_LAUNCH");

        /// <summary>
        /// Constructs a custom ListingBadgeType for a value not among the defined constants.
        /// </summary>
        public ListingBadgeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ListingBadgeType FindValue(string value)
        {
            return FindValue<ListingBadgeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ListingBadgeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PaymentProtocolType.
    /// </summary>
    public class PaymentProtocolType : ConstantClass
    {
        /// <summary>
        /// Constant X402 for PaymentProtocolType
        /// </summary>
        public static readonly PaymentProtocolType X402 = new PaymentProtocolType("X402");

        /// <summary>
        /// Constructs a custom PaymentProtocolType for a value not among the defined constants.
        /// </summary>
        public PaymentProtocolType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PaymentProtocolType FindValue(string value)
        {
            return FindValue<PaymentProtocolType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PaymentProtocolType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PriceProtection.
    /// </summary>
    public class PriceProtection : ConstantClass
    {
        /// <summary>
        /// Constant Disabled for PriceProtection
        /// </summary>
        public static readonly PriceProtection Disabled = new PriceProtection("Disabled");

        /// <summary>
        /// Constant Enabled for PriceProtection
        /// </summary>
        public static readonly PriceProtection Enabled = new PriceProtection("Enabled");

        /// <summary>
        /// Constructs a custom PriceProtection for a value not among the defined constants.
        /// </summary>
        public PriceProtection(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PriceProtection FindValue(string value)
        {
            return FindValue<PriceProtection>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PriceProtection(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PricingModelType.
    /// </summary>
    public class PricingModelType : ConstantClass
    {
        /// <summary>
        /// Constant BYOL for PricingModelType
        /// </summary>
        public static readonly PricingModelType BYOL = new PricingModelType("BYOL");

        /// <summary>
        /// Constant CONTRACT for PricingModelType
        /// </summary>
        public static readonly PricingModelType CONTRACT = new PricingModelType("CONTRACT");

        /// <summary>
        /// Constant FREE for PricingModelType
        /// </summary>
        public static readonly PricingModelType FREE = new PricingModelType("FREE");

        /// <summary>
        /// Constant USAGE for PricingModelType
        /// </summary>
        public static readonly PricingModelType USAGE = new PricingModelType("USAGE");

        /// <summary>
        /// Constructs a custom PricingModelType for a value not among the defined constants.
        /// </summary>
        public PricingModelType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PricingModelType FindValue(string value)
        {
            return FindValue<PricingModelType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PricingModelType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PricingUnitType.
    /// </summary>
    public class PricingUnitType : ConstantClass
    {
        /// <summary>
        /// Constant BANDWIDTH for PricingUnitType
        /// </summary>
        public static readonly PricingUnitType BANDWIDTH = new PricingUnitType("BANDWIDTH");

        /// <summary>
        /// Constant DATA for PricingUnitType
        /// </summary>
        public static readonly PricingUnitType DATA = new PricingUnitType("DATA");

        /// <summary>
        /// Constant HOSTS for PricingUnitType
        /// </summary>
        public static readonly PricingUnitType HOSTS = new PricingUnitType("HOSTS");

        /// <summary>
        /// Constant REQUESTS for PricingUnitType
        /// </summary>
        public static readonly PricingUnitType REQUESTS = new PricingUnitType("REQUESTS");

        /// <summary>
        /// Constant TIERS for PricingUnitType
        /// </summary>
        public static readonly PricingUnitType TIERS = new PricingUnitType("TIERS");

        /// <summary>
        /// Constant UNITS for PricingUnitType
        /// </summary>
        public static readonly PricingUnitType UNITS = new PricingUnitType("UNITS");

        /// <summary>
        /// Constant USERS for PricingUnitType
        /// </summary>
        public static readonly PricingUnitType USERS = new PricingUnitType("USERS");

        /// <summary>
        /// Constructs a custom PricingUnitType for a value not among the defined constants.
        /// </summary>
        public PricingUnitType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PricingUnitType FindValue(string value)
        {
            return FindValue<PricingUnitType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PricingUnitType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PurchaseIndicatorType.
    /// </summary>
    public class PurchaseIndicatorType : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE_FOR_USE_WITHOUT_SUBSCRIPTION for PurchaseIndicatorType
        /// </summary>
        public static readonly PurchaseIndicatorType AVAILABLE_FOR_USE_WITHOUT_SUBSCRIPTION = new PurchaseIndicatorType("AVAILABLE_FOR_USE_WITHOUT_SUBSCRIPTION");

        /// <summary>
        /// Constant NOT_AVAILABLE_FOR_SUBSCRIPTION for PurchaseIndicatorType
        /// </summary>
        public static readonly PurchaseIndicatorType NOT_AVAILABLE_FOR_SUBSCRIPTION = new PurchaseIndicatorType("NOT_AVAILABLE_FOR_SUBSCRIPTION");

        /// <summary>
        /// Constructs a custom PurchaseIndicatorType for a value not among the defined constants.
        /// </summary>
        public PurchaseIndicatorType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PurchaseIndicatorType FindValue(string value)
        {
            return FindValue<PurchaseIndicatorType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PurchaseIndicatorType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PurchaseOptionBadgeType.
    /// </summary>
    public class PurchaseOptionBadgeType : ConstantClass
    {
        /// <summary>
        /// Constant AMENDMENT for PurchaseOptionBadgeType
        /// </summary>
        public static readonly PurchaseOptionBadgeType AMENDMENT = new PurchaseOptionBadgeType("AMENDMENT");

        /// <summary>
        /// Constant AUTO_RENEW for PurchaseOptionBadgeType
        /// </summary>
        public static readonly PurchaseOptionBadgeType AUTO_RENEW = new PurchaseOptionBadgeType("AUTO_RENEW");

        /// <summary>
        /// Constant FUTURE_DATED for PurchaseOptionBadgeType
        /// </summary>
        public static readonly PurchaseOptionBadgeType FUTURE_DATED = new PurchaseOptionBadgeType("FUTURE_DATED");

        /// <summary>
        /// Constant PRIVATE_PRICING for PurchaseOptionBadgeType
        /// </summary>
        public static readonly PurchaseOptionBadgeType PRIVATE_PRICING = new PurchaseOptionBadgeType("PRIVATE_PRICING");

        /// <summary>
        /// Constant REPLACEMENT_OFFER for PurchaseOptionBadgeType
        /// </summary>
        public static readonly PurchaseOptionBadgeType REPLACEMENT_OFFER = new PurchaseOptionBadgeType("REPLACEMENT_OFFER");

        /// <summary>
        /// Constructs a custom PurchaseOptionBadgeType for a value not among the defined constants.
        /// </summary>
        public PurchaseOptionBadgeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PurchaseOptionBadgeType FindValue(string value)
        {
            return FindValue<PurchaseOptionBadgeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PurchaseOptionBadgeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PurchaseOptionFilterType.
    /// </summary>
    public class PurchaseOptionFilterType : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABILITY_STATUS for PurchaseOptionFilterType
        /// </summary>
        public static readonly PurchaseOptionFilterType AVAILABILITY_STATUS = new PurchaseOptionFilterType("AVAILABILITY_STATUS");

        /// <summary>
        /// Constant PRODUCT_ID for PurchaseOptionFilterType
        /// </summary>
        public static readonly PurchaseOptionFilterType PRODUCT_ID = new PurchaseOptionFilterType("PRODUCT_ID");

        /// <summary>
        /// Constant PURCHASE_OPTION_TYPE for PurchaseOptionFilterType
        /// </summary>
        public static readonly PurchaseOptionFilterType PURCHASE_OPTION_TYPE = new PurchaseOptionFilterType("PURCHASE_OPTION_TYPE");

        /// <summary>
        /// Constant SELLER_OF_RECORD_PROFILE_ID for PurchaseOptionFilterType
        /// </summary>
        public static readonly PurchaseOptionFilterType SELLER_OF_RECORD_PROFILE_ID = new PurchaseOptionFilterType("SELLER_OF_RECORD_PROFILE_ID");

        /// <summary>
        /// Constant VISIBILITY_SCOPE for PurchaseOptionFilterType
        /// </summary>
        public static readonly PurchaseOptionFilterType VISIBILITY_SCOPE = new PurchaseOptionFilterType("VISIBILITY_SCOPE");

        /// <summary>
        /// Constructs a custom PurchaseOptionFilterType for a value not among the defined constants.
        /// </summary>
        public PurchaseOptionFilterType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PurchaseOptionFilterType FindValue(string value)
        {
            return FindValue<PurchaseOptionFilterType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PurchaseOptionFilterType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PurchaseOptionType.
    /// </summary>
    public class PurchaseOptionType : ConstantClass
    {
        /// <summary>
        /// Constant OFFER for PurchaseOptionType
        /// </summary>
        public static readonly PurchaseOptionType OFFER = new PurchaseOptionType("OFFER");

        /// <summary>
        /// Constant OFFERSET for PurchaseOptionType
        /// </summary>
        public static readonly PurchaseOptionType OFFERSET = new PurchaseOptionType("OFFERSET");

        /// <summary>
        /// Constant PRINCIPAL_OFFER for PurchaseOptionType
        /// </summary>
        public static readonly PurchaseOptionType PRINCIPAL_OFFER = new PurchaseOptionType("PRINCIPAL_OFFER");

        /// <summary>
        /// Constructs a custom PurchaseOptionType for a value not among the defined constants.
        /// </summary>
        public PurchaseOptionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PurchaseOptionType FindValue(string value)
        {
            return FindValue<PurchaseOptionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PurchaseOptionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RateCardConstraintType.
    /// </summary>
    public class RateCardConstraintType : ConstantClass
    {
        /// <summary>
        /// Constant Allowed for RateCardConstraintType
        /// </summary>
        public static readonly RateCardConstraintType Allowed = new RateCardConstraintType("Allowed");

        /// <summary>
        /// Constant Disallowed for RateCardConstraintType
        /// </summary>
        public static readonly RateCardConstraintType Disallowed = new RateCardConstraintType("Disallowed");

        /// <summary>
        /// Constructs a custom RateCardConstraintType for a value not among the defined constants.
        /// </summary>
        public RateCardConstraintType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RateCardConstraintType FindValue(string value)
        {
            return FindValue<RateCardConstraintType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RateCardConstraintType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceContentType.
    /// </summary>
    public class ResourceContentType : ConstantClass
    {
        /// <summary>
        /// Constant EMAIL for ResourceContentType
        /// </summary>
        public static readonly ResourceContentType EMAIL = new ResourceContentType("EMAIL");

        /// <summary>
        /// Constant LINK for ResourceContentType
        /// </summary>
        public static readonly ResourceContentType LINK = new ResourceContentType("LINK");

        /// <summary>
        /// Constant OTHER for ResourceContentType
        /// </summary>
        public static readonly ResourceContentType OTHER = new ResourceContentType("OTHER");

        /// <summary>
        /// Constant PHONE_NUMBER for ResourceContentType
        /// </summary>
        public static readonly ResourceContentType PHONE_NUMBER = new ResourceContentType("PHONE_NUMBER");

        /// <summary>
        /// Constructs a custom ResourceContentType for a value not among the defined constants.
        /// </summary>
        public ResourceContentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceContentType FindValue(string value)
        {
            return FindValue<ResourceContentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceContentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceType.
    /// </summary>
    public class ResourceType : ConstantClass
    {
        /// <summary>
        /// Constant MANUFACTURER_INSTRUCTIONS for ResourceType
        /// </summary>
        public static readonly ResourceType MANUFACTURER_INSTRUCTIONS = new ResourceType("MANUFACTURER_INSTRUCTIONS");

        /// <summary>
        /// Constant MANUFACTURER_SUPPORT for ResourceType
        /// </summary>
        public static readonly ResourceType MANUFACTURER_SUPPORT = new ResourceType("MANUFACTURER_SUPPORT");

        /// <summary>
        /// Constructs a custom ResourceType for a value not among the defined constants.
        /// </summary>
        public ResourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceType FindValue(string value)
        {
            return FindValue<ResourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReviewSourceId.
    /// </summary>
    public class ReviewSourceId : ConstantClass
    {
        /// <summary>
        /// Constant AWS_MARKETPLACE for ReviewSourceId
        /// </summary>
        public static readonly ReviewSourceId AWS_MARKETPLACE = new ReviewSourceId("AWS_MARKETPLACE");

        /// <summary>
        /// Constant G2 for ReviewSourceId
        /// </summary>
        public static readonly ReviewSourceId G2 = new ReviewSourceId("G2");

        /// <summary>
        /// Constant PEERSPOT for ReviewSourceId
        /// </summary>
        public static readonly ReviewSourceId PEERSPOT = new ReviewSourceId("PEERSPOT");

        /// <summary>
        /// Constructs a custom ReviewSourceId for a value not among the defined constants.
        /// </summary>
        public ReviewSourceId(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReviewSourceId FindValue(string value)
        {
            return FindValue<ReviewSourceId>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReviewSourceId(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SaasQuickLaunchStatus.
    /// </summary>
    public class SaasQuickLaunchStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for SaasQuickLaunchStatus
        /// </summary>
        public static readonly SaasQuickLaunchStatus DISABLED = new SaasQuickLaunchStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for SaasQuickLaunchStatus
        /// </summary>
        public static readonly SaasQuickLaunchStatus ENABLED = new SaasQuickLaunchStatus("ENABLED");

        /// <summary>
        /// Constructs a custom SaasQuickLaunchStatus for a value not among the defined constants.
        /// </summary>
        public SaasQuickLaunchStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SaasQuickLaunchStatus FindValue(string value)
        {
            return FindValue<SaasQuickLaunchStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SaasQuickLaunchStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SearchFacetType.
    /// </summary>
    public class SearchFacetType : ConstantClass
    {
        /// <summary>
        /// Constant AVERAGE_CUSTOMER_RATING for SearchFacetType
        /// </summary>
        public static readonly SearchFacetType AVERAGE_CUSTOMER_RATING = new SearchFacetType("AVERAGE_CUSTOMER_RATING");

        /// <summary>
        /// Constant CATEGORY for SearchFacetType
        /// </summary>
        public static readonly SearchFacetType CATEGORY = new SearchFacetType("CATEGORY");

        /// <summary>
        /// Constant CERTIFICATES for SearchFacetType
        /// </summary>
        public static readonly SearchFacetType CERTIFICATES = new SearchFacetType("CERTIFICATES");

        /// <summary>
        /// Constant DEPLOYED_ON_AWS for SearchFacetType
        /// </summary>
        public static readonly SearchFacetType DEPLOYED_ON_AWS = new SearchFacetType("DEPLOYED_ON_AWS");

        /// <summary>
        /// Constant FULFILLMENT_OPTION_TYPE for SearchFacetType
        /// </summary>
        public static readonly SearchFacetType FULFILLMENT_OPTION_TYPE = new SearchFacetType("FULFILLMENT_OPTION_TYPE");

        /// <summary>
        /// Constant NUMBER_OF_PRODUCTS for SearchFacetType
        /// </summary>
        public static readonly SearchFacetType NUMBER_OF_PRODUCTS = new SearchFacetType("NUMBER_OF_PRODUCTS");

        /// <summary>
        /// Constant PAYMENT_PROTOCOL for SearchFacetType
        /// </summary>
        public static readonly SearchFacetType PAYMENT_PROTOCOL = new SearchFacetType("PAYMENT_PROTOCOL");

        /// <summary>
        /// Constant PRICING_MODEL for SearchFacetType
        /// </summary>
        public static readonly SearchFacetType PRICING_MODEL = new SearchFacetType("PRICING_MODEL");

        /// <summary>
        /// Constant PRICING_UNIT for SearchFacetType
        /// </summary>
        public static readonly SearchFacetType PRICING_UNIT = new SearchFacetType("PRICING_UNIT");

        /// <summary>
        /// Constant PUBLISHER for SearchFacetType
        /// </summary>
        public static readonly SearchFacetType PUBLISHER = new SearchFacetType("PUBLISHER");

        /// <summary>
        /// Constant SELLER_ENGAGEMENT for SearchFacetType
        /// </summary>
        public static readonly SearchFacetType SELLER_ENGAGEMENT = new SearchFacetType("SELLER_ENGAGEMENT");

        /// <summary>
        /// Constant SPECIALIZATION for SearchFacetType
        /// </summary>
        public static readonly SearchFacetType SPECIALIZATION = new SearchFacetType("SPECIALIZATION");

        /// <summary>
        /// Constant SPECIALIZATION_CATEGORY for SearchFacetType
        /// </summary>
        public static readonly SearchFacetType SPECIALIZATION_CATEGORY = new SearchFacetType("SPECIALIZATION_CATEGORY");

        /// <summary>
        /// Constant TRUST_CENTER for SearchFacetType
        /// </summary>
        public static readonly SearchFacetType TRUST_CENTER = new SearchFacetType("TRUST_CENTER");

        /// <summary>
        /// Constructs a custom SearchFacetType for a value not among the defined constants.
        /// </summary>
        public SearchFacetType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SearchFacetType FindValue(string value)
        {
            return FindValue<SearchFacetType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SearchFacetType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SearchFilterType.
    /// </summary>
    public class SearchFilterType : ConstantClass
    {
        /// <summary>
        /// Constant CATEGORY for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType CATEGORY = new SearchFilterType("CATEGORY");

        /// <summary>
        /// Constant CERTIFICATES for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType CERTIFICATES = new SearchFilterType("CERTIFICATES");

        /// <summary>
        /// Constant DEPLOYED_ON_AWS for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType DEPLOYED_ON_AWS = new SearchFilterType("DEPLOYED_ON_AWS");

        /// <summary>
        /// Constant FULFILLMENT_OPTION_TYPE for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType FULFILLMENT_OPTION_TYPE = new SearchFilterType("FULFILLMENT_OPTION_TYPE");

        /// <summary>
        /// Constant MAX_AVERAGE_CUSTOMER_RATING for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType MAX_AVERAGE_CUSTOMER_RATING = new SearchFilterType("MAX_AVERAGE_CUSTOMER_RATING");

        /// <summary>
        /// Constant MIN_AVERAGE_CUSTOMER_RATING for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType MIN_AVERAGE_CUSTOMER_RATING = new SearchFilterType("MIN_AVERAGE_CUSTOMER_RATING");

        /// <summary>
        /// Constant NUMBER_OF_PRODUCTS for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType NUMBER_OF_PRODUCTS = new SearchFilterType("NUMBER_OF_PRODUCTS");

        /// <summary>
        /// Constant PAYMENT_PROTOCOL for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType PAYMENT_PROTOCOL = new SearchFilterType("PAYMENT_PROTOCOL");

        /// <summary>
        /// Constant PRICING_MODEL for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType PRICING_MODEL = new SearchFilterType("PRICING_MODEL");

        /// <summary>
        /// Constant PRICING_UNIT for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType PRICING_UNIT = new SearchFilterType("PRICING_UNIT");

        /// <summary>
        /// Constant PRODUCT_ID for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType PRODUCT_ID = new SearchFilterType("PRODUCT_ID");

        /// <summary>
        /// Constant PUBLISHER for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType PUBLISHER = new SearchFilterType("PUBLISHER");

        /// <summary>
        /// Constant SELLER_ENGAGEMENT for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType SELLER_ENGAGEMENT = new SearchFilterType("SELLER_ENGAGEMENT");

        /// <summary>
        /// Constant SPECIALIZATION for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType SPECIALIZATION = new SearchFilterType("SPECIALIZATION");

        /// <summary>
        /// Constant SPECIALIZATION_CATEGORY for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType SPECIALIZATION_CATEGORY = new SearchFilterType("SPECIALIZATION_CATEGORY");

        /// <summary>
        /// Constant TRUST_CENTER for SearchFilterType
        /// </summary>
        public static readonly SearchFilterType TRUST_CENTER = new SearchFilterType("TRUST_CENTER");

        /// <summary>
        /// Constructs a custom SearchFilterType for a value not among the defined constants.
        /// </summary>
        public SearchFilterType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SearchFilterType FindValue(string value)
        {
            return FindValue<SearchFilterType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SearchFilterType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SearchListingsSortBy.
    /// </summary>
    public class SearchListingsSortBy : ConstantClass
    {
        /// <summary>
        /// Constant AVERAGE_CUSTOMER_RATING for SearchListingsSortBy
        /// </summary>
        public static readonly SearchListingsSortBy AVERAGE_CUSTOMER_RATING = new SearchListingsSortBy("AVERAGE_CUSTOMER_RATING");

        /// <summary>
        /// Constant RELEVANCE for SearchListingsSortBy
        /// </summary>
        public static readonly SearchListingsSortBy RELEVANCE = new SearchListingsSortBy("RELEVANCE");

        /// <summary>
        /// Constructs a custom SearchListingsSortBy for a value not among the defined constants.
        /// </summary>
        public SearchListingsSortBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SearchListingsSortBy FindValue(string value)
        {
            return FindValue<SearchListingsSortBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SearchListingsSortBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SearchListingsSortOrder.
    /// </summary>
    public class SearchListingsSortOrder : ConstantClass
    {
        /// <summary>
        /// Constant ASCENDING for SearchListingsSortOrder
        /// </summary>
        public static readonly SearchListingsSortOrder ASCENDING = new SearchListingsSortOrder("ASCENDING");

        /// <summary>
        /// Constant DESCENDING for SearchListingsSortOrder
        /// </summary>
        public static readonly SearchListingsSortOrder DESCENDING = new SearchListingsSortOrder("DESCENDING");

        /// <summary>
        /// Constructs a custom SearchListingsSortOrder for a value not among the defined constants.
        /// </summary>
        public SearchListingsSortOrder(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SearchListingsSortOrder FindValue(string value)
        {
            return FindValue<SearchListingsSortOrder>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SearchListingsSortOrder(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SelectorType.
    /// </summary>
    public class SelectorType : ConstantClass
    {
        /// <summary>
        /// Constant Duration for SelectorType
        /// </summary>
        public static readonly SelectorType Duration = new SelectorType("Duration");

        /// <summary>
        /// Constructs a custom SelectorType for a value not among the defined constants.
        /// </summary>
        public SelectorType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SelectorType FindValue(string value)
        {
            return FindValue<SelectorType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SelectorType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SellerComplianceDocumentType.
    /// </summary>
    public class SellerComplianceDocumentType : ConstantClass
    {
        /// <summary>
        /// Constant IN_FORM_41 for SellerComplianceDocumentType
        /// </summary>
        public static readonly SellerComplianceDocumentType IN_FORM_41 = new SellerComplianceDocumentType("IN_FORM_41");

        /// <summary>
        /// Constant IN_NO_PERMANENT_ESTABLISHMENT_DECLARATION for SellerComplianceDocumentType
        /// </summary>
        public static readonly SellerComplianceDocumentType IN_NO_PERMANENT_ESTABLISHMENT_DECLARATION = new SellerComplianceDocumentType("IN_NO_PERMANENT_ESTABLISHMENT_DECLARATION");

        /// <summary>
        /// Constant IN_TAX_RESIDENCY_CERTIFICATE for SellerComplianceDocumentType
        /// </summary>
        public static readonly SellerComplianceDocumentType IN_TAX_RESIDENCY_CERTIFICATE = new SellerComplianceDocumentType("IN_TAX_RESIDENCY_CERTIFICATE");

        /// <summary>
        /// Constructs a custom SellerComplianceDocumentType for a value not among the defined constants.
        /// </summary>
        public SellerComplianceDocumentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SellerComplianceDocumentType FindValue(string value)
        {
            return FindValue<SellerComplianceDocumentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SellerComplianceDocumentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SellerEngagementContentType.
    /// </summary>
    public class SellerEngagementContentType : ConstantClass
    {
        /// <summary>
        /// Constant LINK for SellerEngagementContentType
        /// </summary>
        public static readonly SellerEngagementContentType LINK = new SellerEngagementContentType("LINK");

        /// <summary>
        /// Constructs a custom SellerEngagementContentType for a value not among the defined constants.
        /// </summary>
        public SellerEngagementContentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SellerEngagementContentType FindValue(string value)
        {
            return FindValue<SellerEngagementContentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SellerEngagementContentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SellerEngagementType.
    /// </summary>
    public class SellerEngagementType : ConstantClass
    {
        /// <summary>
        /// Constant BUY_NOW for SellerEngagementType
        /// </summary>
        public static readonly SellerEngagementType BUY_NOW = new SellerEngagementType("BUY_NOW");

        /// <summary>
        /// Constant EXPRESS_PRIVATE_OFFER for SellerEngagementType
        /// </summary>
        public static readonly SellerEngagementType EXPRESS_PRIVATE_OFFER = new SellerEngagementType("EXPRESS_PRIVATE_OFFER");

        /// <summary>
        /// Constant REQUEST_FOR_DEMO for SellerEngagementType
        /// </summary>
        public static readonly SellerEngagementType REQUEST_FOR_DEMO = new SellerEngagementType("REQUEST_FOR_DEMO");

        /// <summary>
        /// Constant REQUEST_FOR_PRIVATE_OFFER for SellerEngagementType
        /// </summary>
        public static readonly SellerEngagementType REQUEST_FOR_PRIVATE_OFFER = new SellerEngagementType("REQUEST_FOR_PRIVATE_OFFER");

        /// <summary>
        /// Constant TRY_FOR_FREE for SellerEngagementType
        /// </summary>
        public static readonly SellerEngagementType TRY_FOR_FREE = new SellerEngagementType("TRY_FOR_FREE");

        /// <summary>
        /// Constructs a custom SellerEngagementType for a value not among the defined constants.
        /// </summary>
        public SellerEngagementType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SellerEngagementType FindValue(string value)
        {
            return FindValue<SellerEngagementType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SellerEngagementType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SpecializationType.
    /// </summary>
    public class SpecializationType : ConstantClass
    {
        /// <summary>
        /// Constant INDUSTRY for SpecializationType
        /// </summary>
        public static readonly SpecializationType INDUSTRY = new SpecializationType("INDUSTRY");

        /// <summary>
        /// Constant SERVICES for SpecializationType
        /// </summary>
        public static readonly SpecializationType SERVICES = new SpecializationType("SERVICES");

        /// <summary>
        /// Constant USE_CASE for SpecializationType
        /// </summary>
        public static readonly SpecializationType USE_CASE = new SpecializationType("USE_CASE");

        /// <summary>
        /// Constructs a custom SpecializationType for a value not among the defined constants.
        /// </summary>
        public SpecializationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SpecializationType FindValue(string value)
        {
            return FindValue<SpecializationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SpecializationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TermType.
    /// </summary>
    public class TermType : ConstantClass
    {
        /// <summary>
        /// Constant ByolPricingTerm for TermType
        /// </summary>
        public static readonly TermType ByolPricingTerm = new TermType("ByolPricingTerm");

        /// <summary>
        /// Constant CommitmentTerm for TermType
        /// </summary>
        public static readonly TermType CommitmentTerm = new TermType("CommitmentTerm");

        /// <summary>
        /// Constant ConfigurableUpfrontPricingTerm for TermType
        /// </summary>
        public static readonly TermType ConfigurableUpfrontPricingTerm = new TermType("ConfigurableUpfrontPricingTerm");

        /// <summary>
        /// Constant DiscountPricingTerm for TermType
        /// </summary>
        public static readonly TermType DiscountPricingTerm = new TermType("DiscountPricingTerm");

        /// <summary>
        /// Constant FixedUpfrontPricingTerm for TermType
        /// </summary>
        public static readonly TermType FixedUpfrontPricingTerm = new TermType("FixedUpfrontPricingTerm");

        /// <summary>
        /// Constant FreeTrialPricingTerm for TermType
        /// </summary>
        public static readonly TermType FreeTrialPricingTerm = new TermType("FreeTrialPricingTerm");

        /// <summary>
        /// Constant LegalTerm for TermType
        /// </summary>
        public static readonly TermType LegalTerm = new TermType("LegalTerm");

        /// <summary>
        /// Constant NetPaymentTerm for TermType
        /// </summary>
        public static readonly TermType NetPaymentTerm = new TermType("NetPaymentTerm");

        /// <summary>
        /// Constant PaymentScheduleTerm for TermType
        /// </summary>
        public static readonly TermType PaymentScheduleTerm = new TermType("PaymentScheduleTerm");

        /// <summary>
        /// Constant RecurringPaymentTerm for TermType
        /// </summary>
        public static readonly TermType RecurringPaymentTerm = new TermType("RecurringPaymentTerm");

        /// <summary>
        /// Constant RenewalTerm for TermType
        /// </summary>
        public static readonly TermType RenewalTerm = new TermType("RenewalTerm");

        /// <summary>
        /// Constant SupportTerm for TermType
        /// </summary>
        public static readonly TermType SupportTerm = new TermType("SupportTerm");

        /// <summary>
        /// Constant UsageBasedPricingTerm for TermType
        /// </summary>
        public static readonly TermType UsageBasedPricingTerm = new TermType("UsageBasedPricingTerm");

        /// <summary>
        /// Constant ValidityTerm for TermType
        /// </summary>
        public static readonly TermType ValidityTerm = new TermType("ValidityTerm");

        /// <summary>
        /// Constant VariablePaymentTerm for TermType
        /// </summary>
        public static readonly TermType VariablePaymentTerm = new TermType("VariablePaymentTerm");

        /// <summary>
        /// Constructs a custom TermType for a value not among the defined constants.
        /// </summary>
        public TermType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TermType FindValue(string value)
        {
            return FindValue<TermType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TermType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TrustCenterControlDomain.
    /// </summary>
    public class TrustCenterControlDomain : ConstantClass
    {
        /// <summary>
        /// Constant AI_GOVERNANCE for TrustCenterControlDomain
        /// </summary>
        public static readonly TrustCenterControlDomain AI_GOVERNANCE = new TrustCenterControlDomain("AI_GOVERNANCE");

        /// <summary>
        /// Constant RESILIENCE for TrustCenterControlDomain
        /// </summary>
        public static readonly TrustCenterControlDomain RESILIENCE = new TrustCenterControlDomain("RESILIENCE");

        /// <summary>
        /// Constant SECURITY for TrustCenterControlDomain
        /// </summary>
        public static readonly TrustCenterControlDomain SECURITY = new TrustCenterControlDomain("SECURITY");

        /// <summary>
        /// Constructs a custom TrustCenterControlDomain for a value not among the defined constants.
        /// </summary>
        public TrustCenterControlDomain(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TrustCenterControlDomain FindValue(string value)
        {
            return FindValue<TrustCenterControlDomain>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TrustCenterControlDomain(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TrustCenterDocumentAccessType.
    /// </summary>
    public class TrustCenterDocumentAccessType : ConstantClass
    {
        /// <summary>
        /// Constant DOWNLOAD for TrustCenterDocumentAccessType
        /// </summary>
        public static readonly TrustCenterDocumentAccessType DOWNLOAD = new TrustCenterDocumentAccessType("DOWNLOAD");

        /// <summary>
        /// Constant REQUEST_ACCESS for TrustCenterDocumentAccessType
        /// </summary>
        public static readonly TrustCenterDocumentAccessType REQUEST_ACCESS = new TrustCenterDocumentAccessType("REQUEST_ACCESS");

        /// <summary>
        /// Constant VIEW for TrustCenterDocumentAccessType
        /// </summary>
        public static readonly TrustCenterDocumentAccessType VIEW = new TrustCenterDocumentAccessType("VIEW");

        /// <summary>
        /// Constructs a custom TrustCenterDocumentAccessType for a value not among the defined constants.
        /// </summary>
        public TrustCenterDocumentAccessType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TrustCenterDocumentAccessType FindValue(string value)
        {
            return FindValue<TrustCenterDocumentAccessType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TrustCenterDocumentAccessType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TrustCenterProvider.
    /// </summary>
    public class TrustCenterProvider : ConstantClass
    {
        /// <summary>
        /// Constant DRATA for TrustCenterProvider
        /// </summary>
        public static readonly TrustCenterProvider DRATA = new TrustCenterProvider("DRATA");

        /// <summary>
        /// Constant OTHER for TrustCenterProvider
        /// </summary>
        public static readonly TrustCenterProvider OTHER = new TrustCenterProvider("OTHER");

        /// <summary>
        /// Constant VANTA for TrustCenterProvider
        /// </summary>
        public static readonly TrustCenterProvider VANTA = new TrustCenterProvider("VANTA");

        /// <summary>
        /// Constructs a custom TrustCenterProvider for a value not among the defined constants.
        /// </summary>
        public TrustCenterProvider(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TrustCenterProvider FindValue(string value)
        {
            return FindValue<TrustCenterProvider>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TrustCenterProvider(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ValidationExceptionReason.
    /// </summary>
    public class ValidationExceptionReason : ConstantClass
    {
        /// <summary>
        /// Constant INVALID_PAGINATION_TOKEN for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason INVALID_PAGINATION_TOKEN = new ValidationExceptionReason("INVALID_PAGINATION_TOKEN");

        /// <summary>
        /// Constant MALFORMED_REQUEST_PARAMETERS for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason MALFORMED_REQUEST_PARAMETERS = new ValidationExceptionReason("MALFORMED_REQUEST_PARAMETERS");

        /// <summary>
        /// Constant PAGINATION_LIMIT_EXCEEDED for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason PAGINATION_LIMIT_EXCEEDED = new ValidationExceptionReason("PAGINATION_LIMIT_EXCEEDED");

        /// <summary>
        /// Constructs a custom ValidationExceptionReason for a value not among the defined constants.
        /// </summary>
        public ValidationExceptionReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ValidationExceptionReason FindValue(string value)
        {
            return FindValue<ValidationExceptionReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ValidationExceptionReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type VariablePaymentRequestApprovalStrategy.
    /// </summary>
    public class VariablePaymentRequestApprovalStrategy : ConstantClass
    {
        /// <summary>
        /// Constant AUTO_APPROVE_ON_CREATION for VariablePaymentRequestApprovalStrategy
        /// </summary>
        public static readonly VariablePaymentRequestApprovalStrategy AUTO_APPROVE_ON_CREATION = new VariablePaymentRequestApprovalStrategy("AUTO_APPROVE_ON_CREATION");

        /// <summary>
        /// Constant AUTO_APPROVE_ON_EXPIRATION for VariablePaymentRequestApprovalStrategy
        /// </summary>
        public static readonly VariablePaymentRequestApprovalStrategy AUTO_APPROVE_ON_EXPIRATION = new VariablePaymentRequestApprovalStrategy("AUTO_APPROVE_ON_EXPIRATION");

        /// <summary>
        /// Constant WAIT_FOR_APPROVAL for VariablePaymentRequestApprovalStrategy
        /// </summary>
        public static readonly VariablePaymentRequestApprovalStrategy WAIT_FOR_APPROVAL = new VariablePaymentRequestApprovalStrategy("WAIT_FOR_APPROVAL");

        /// <summary>
        /// Constructs a custom VariablePaymentRequestApprovalStrategy for a value not among the defined constants.
        /// </summary>
        public VariablePaymentRequestApprovalStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VariablePaymentRequestApprovalStrategy FindValue(string value)
        {
            return FindValue<VariablePaymentRequestApprovalStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VariablePaymentRequestApprovalStrategy(string value)
        {
            return FindValue(value);
        }
    }
}
