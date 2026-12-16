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

namespace Amazon.MarketplaceCatalog
{
    /// <summary>
    /// Constants used for properties of type AmiProductSortBy.
    /// </summary>
    public class AmiProductSortBy : ConstantClass
    {
        /// <summary>
        /// Constant EntityId for AmiProductSortBy
        /// </summary>
        public static readonly AmiProductSortBy EntityId = new AmiProductSortBy("EntityId");

        /// <summary>
        /// Constant LastModifiedDate for AmiProductSortBy
        /// </summary>
        public static readonly AmiProductSortBy LastModifiedDate = new AmiProductSortBy("LastModifiedDate");

        /// <summary>
        /// Constant ProductTitle for AmiProductSortBy
        /// </summary>
        public static readonly AmiProductSortBy ProductTitle = new AmiProductSortBy("ProductTitle");

        /// <summary>
        /// Constant Visibility for AmiProductSortBy
        /// </summary>
        public static readonly AmiProductSortBy Visibility = new AmiProductSortBy("Visibility");

        /// <summary>
        /// Constructs a custom AmiProductSortBy for a value not among the defined constants.
        /// </summary>
        public AmiProductSortBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AmiProductSortBy FindValue(string value)
        {
            return FindValue<AmiProductSortBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AmiProductSortBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AmiProductVisibilityString.
    /// </summary>
    public class AmiProductVisibilityString : ConstantClass
    {
        /// <summary>
        /// Constant Draft for AmiProductVisibilityString
        /// </summary>
        public static readonly AmiProductVisibilityString Draft = new AmiProductVisibilityString("Draft");

        /// <summary>
        /// Constant Limited for AmiProductVisibilityString
        /// </summary>
        public static readonly AmiProductVisibilityString Limited = new AmiProductVisibilityString("Limited");

        /// <summary>
        /// Constant Public for AmiProductVisibilityString
        /// </summary>
        public static readonly AmiProductVisibilityString Public = new AmiProductVisibilityString("Public");

        /// <summary>
        /// Constant Restricted for AmiProductVisibilityString
        /// </summary>
        public static readonly AmiProductVisibilityString Restricted = new AmiProductVisibilityString("Restricted");

        /// <summary>
        /// Constructs a custom AmiProductVisibilityString for a value not among the defined constants.
        /// </summary>
        public AmiProductVisibilityString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AmiProductVisibilityString FindValue(string value)
        {
            return FindValue<AmiProductVisibilityString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AmiProductVisibilityString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssessmentResult.
    /// </summary>
    public class AssessmentResult : ConstantClass
    {
        /// <summary>
        /// Constant FAIL for AssessmentResult
        /// </summary>
        public static readonly AssessmentResult FAIL = new AssessmentResult("FAIL");

        /// <summary>
        /// Constant PASS for AssessmentResult
        /// </summary>
        public static readonly AssessmentResult PASS = new AssessmentResult("PASS");

        /// <summary>
        /// Constructs a custom AssessmentResult for a value not among the defined constants.
        /// </summary>
        public AssessmentResult(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssessmentResult FindValue(string value)
        {
            return FindValue<AssessmentResult>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssessmentResult(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChangeStatus.
    /// </summary>
    public class ChangeStatus : ConstantClass
    {
        /// <summary>
        /// Constant APPLYING for ChangeStatus
        /// </summary>
        public static readonly ChangeStatus APPLYING = new ChangeStatus("APPLYING");

        /// <summary>
        /// Constant CANCELLED for ChangeStatus
        /// </summary>
        public static readonly ChangeStatus CANCELLED = new ChangeStatus("CANCELLED");

        /// <summary>
        /// Constant FAILED for ChangeStatus
        /// </summary>
        public static readonly ChangeStatus FAILED = new ChangeStatus("FAILED");

        /// <summary>
        /// Constant PREPARING for ChangeStatus
        /// </summary>
        public static readonly ChangeStatus PREPARING = new ChangeStatus("PREPARING");

        /// <summary>
        /// Constant SUCCEEDED for ChangeStatus
        /// </summary>
        public static readonly ChangeStatus SUCCEEDED = new ChangeStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom ChangeStatus for a value not among the defined constants.
        /// </summary>
        public ChangeStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChangeStatus FindValue(string value)
        {
            return FindValue<ChangeStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChangeStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContainerProductSortBy.
    /// </summary>
    public class ContainerProductSortBy : ConstantClass
    {
        /// <summary>
        /// Constant CompatibleAWSServices for ContainerProductSortBy
        /// </summary>
        public static readonly ContainerProductSortBy CompatibleAWSServices = new ContainerProductSortBy("CompatibleAWSServices");

        /// <summary>
        /// Constant EntityId for ContainerProductSortBy
        /// </summary>
        public static readonly ContainerProductSortBy EntityId = new ContainerProductSortBy("EntityId");

        /// <summary>
        /// Constant LastModifiedDate for ContainerProductSortBy
        /// </summary>
        public static readonly ContainerProductSortBy LastModifiedDate = new ContainerProductSortBy("LastModifiedDate");

        /// <summary>
        /// Constant ProductTitle for ContainerProductSortBy
        /// </summary>
        public static readonly ContainerProductSortBy ProductTitle = new ContainerProductSortBy("ProductTitle");

        /// <summary>
        /// Constant Visibility for ContainerProductSortBy
        /// </summary>
        public static readonly ContainerProductSortBy Visibility = new ContainerProductSortBy("Visibility");

        /// <summary>
        /// Constructs a custom ContainerProductSortBy for a value not among the defined constants.
        /// </summary>
        public ContainerProductSortBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContainerProductSortBy FindValue(string value)
        {
            return FindValue<ContainerProductSortBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContainerProductSortBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContainerProductVisibilityString.
    /// </summary>
    public class ContainerProductVisibilityString : ConstantClass
    {
        /// <summary>
        /// Constant Draft for ContainerProductVisibilityString
        /// </summary>
        public static readonly ContainerProductVisibilityString Draft = new ContainerProductVisibilityString("Draft");

        /// <summary>
        /// Constant Limited for ContainerProductVisibilityString
        /// </summary>
        public static readonly ContainerProductVisibilityString Limited = new ContainerProductVisibilityString("Limited");

        /// <summary>
        /// Constant Public for ContainerProductVisibilityString
        /// </summary>
        public static readonly ContainerProductVisibilityString Public = new ContainerProductVisibilityString("Public");

        /// <summary>
        /// Constant Restricted for ContainerProductVisibilityString
        /// </summary>
        public static readonly ContainerProductVisibilityString Restricted = new ContainerProductVisibilityString("Restricted");

        /// <summary>
        /// Constructs a custom ContainerProductVisibilityString for a value not among the defined constants.
        /// </summary>
        public ContainerProductVisibilityString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContainerProductVisibilityString FindValue(string value)
        {
            return FindValue<ContainerProductVisibilityString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContainerProductVisibilityString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContentRecommendationStatus.
    /// </summary>
    public class ContentRecommendationStatus : ConstantClass
    {
        /// <summary>
        /// Constant GENERATED for ContentRecommendationStatus
        /// </summary>
        public static readonly ContentRecommendationStatus GENERATED = new ContentRecommendationStatus("GENERATED");

        /// <summary>
        /// Constant INSUFFICIENT_CONTEXT for ContentRecommendationStatus
        /// </summary>
        public static readonly ContentRecommendationStatus INSUFFICIENT_CONTEXT = new ContentRecommendationStatus("INSUFFICIENT_CONTEXT");

        /// <summary>
        /// Constructs a custom ContentRecommendationStatus for a value not among the defined constants.
        /// </summary>
        public ContentRecommendationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContentRecommendationStatus FindValue(string value)
        {
            return FindValue<ContentRecommendationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContentRecommendationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ControlAssessmentResult.
    /// </summary>
    public class ControlAssessmentResult : ConstantClass
    {
        /// <summary>
        /// Constant EXEMPTION_PASS for ControlAssessmentResult
        /// </summary>
        public static readonly ControlAssessmentResult EXEMPTION_PASS = new ControlAssessmentResult("EXEMPTION_PASS");

        /// <summary>
        /// Constant FAIL for ControlAssessmentResult
        /// </summary>
        public static readonly ControlAssessmentResult FAIL = new ControlAssessmentResult("FAIL");

        /// <summary>
        /// Constant NOT_EXECUTED for ControlAssessmentResult
        /// </summary>
        public static readonly ControlAssessmentResult NOT_EXECUTED = new ControlAssessmentResult("NOT_EXECUTED");

        /// <summary>
        /// Constant PASS for ControlAssessmentResult
        /// </summary>
        public static readonly ControlAssessmentResult PASS = new ControlAssessmentResult("PASS");

        /// <summary>
        /// Constructs a custom ControlAssessmentResult for a value not among the defined constants.
        /// </summary>
        public ControlAssessmentResult(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ControlAssessmentResult FindValue(string value)
        {
            return FindValue<ControlAssessmentResult>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ControlAssessmentResult(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DataProductSortBy.
    /// </summary>
    public class DataProductSortBy : ConstantClass
    {
        /// <summary>
        /// Constant EntityId for DataProductSortBy
        /// </summary>
        public static readonly DataProductSortBy EntityId = new DataProductSortBy("EntityId");

        /// <summary>
        /// Constant LastModifiedDate for DataProductSortBy
        /// </summary>
        public static readonly DataProductSortBy LastModifiedDate = new DataProductSortBy("LastModifiedDate");

        /// <summary>
        /// Constant ProductTitle for DataProductSortBy
        /// </summary>
        public static readonly DataProductSortBy ProductTitle = new DataProductSortBy("ProductTitle");

        /// <summary>
        /// Constant Visibility for DataProductSortBy
        /// </summary>
        public static readonly DataProductSortBy Visibility = new DataProductSortBy("Visibility");

        /// <summary>
        /// Constructs a custom DataProductSortBy for a value not among the defined constants.
        /// </summary>
        public DataProductSortBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DataProductSortBy FindValue(string value)
        {
            return FindValue<DataProductSortBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DataProductSortBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DataProductVisibilityString.
    /// </summary>
    public class DataProductVisibilityString : ConstantClass
    {
        /// <summary>
        /// Constant Draft for DataProductVisibilityString
        /// </summary>
        public static readonly DataProductVisibilityString Draft = new DataProductVisibilityString("Draft");

        /// <summary>
        /// Constant Limited for DataProductVisibilityString
        /// </summary>
        public static readonly DataProductVisibilityString Limited = new DataProductVisibilityString("Limited");

        /// <summary>
        /// Constant Public for DataProductVisibilityString
        /// </summary>
        public static readonly DataProductVisibilityString Public = new DataProductVisibilityString("Public");

        /// <summary>
        /// Constant Restricted for DataProductVisibilityString
        /// </summary>
        public static readonly DataProductVisibilityString Restricted = new DataProductVisibilityString("Restricted");

        /// <summary>
        /// Constant Unavailable for DataProductVisibilityString
        /// </summary>
        public static readonly DataProductVisibilityString Unavailable = new DataProductVisibilityString("Unavailable");

        /// <summary>
        /// Constructs a custom DataProductVisibilityString for a value not among the defined constants.
        /// </summary>
        public DataProductVisibilityString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DataProductVisibilityString FindValue(string value)
        {
            return FindValue<DataProductVisibilityString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DataProductVisibilityString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExpressPrivateOfferConfigurationSortBy.
    /// </summary>
    public class ExpressPrivateOfferConfigurationSortBy : ConstantClass
    {
        /// <summary>
        /// Constant EntityId for ExpressPrivateOfferConfigurationSortBy
        /// </summary>
        public static readonly ExpressPrivateOfferConfigurationSortBy EntityId = new ExpressPrivateOfferConfigurationSortBy("EntityId");

        /// <summary>
        /// Constant LastModifiedDate for ExpressPrivateOfferConfigurationSortBy
        /// </summary>
        public static readonly ExpressPrivateOfferConfigurationSortBy LastModifiedDate = new ExpressPrivateOfferConfigurationSortBy("LastModifiedDate");

        /// <summary>
        /// Constant ProductId for ExpressPrivateOfferConfigurationSortBy
        /// </summary>
        public static readonly ExpressPrivateOfferConfigurationSortBy ProductId = new ExpressPrivateOfferConfigurationSortBy("ProductId");

        /// <summary>
        /// Constant State for ExpressPrivateOfferConfigurationSortBy
        /// </summary>
        public static readonly ExpressPrivateOfferConfigurationSortBy State = new ExpressPrivateOfferConfigurationSortBy("State");

        /// <summary>
        /// Constructs a custom ExpressPrivateOfferConfigurationSortBy for a value not among the defined constants.
        /// </summary>
        public ExpressPrivateOfferConfigurationSortBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExpressPrivateOfferConfigurationSortBy FindValue(string value)
        {
            return FindValue<ExpressPrivateOfferConfigurationSortBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExpressPrivateOfferConfigurationSortBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExpressPrivateOfferConfigurationStateString.
    /// </summary>
    public class ExpressPrivateOfferConfigurationStateString : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ExpressPrivateOfferConfigurationStateString
        /// </summary>
        public static readonly ExpressPrivateOfferConfigurationStateString ACTIVE = new ExpressPrivateOfferConfigurationStateString("ACTIVE");

        /// <summary>
        /// Constant INACTIVE for ExpressPrivateOfferConfigurationStateString
        /// </summary>
        public static readonly ExpressPrivateOfferConfigurationStateString INACTIVE = new ExpressPrivateOfferConfigurationStateString("INACTIVE");

        /// <summary>
        /// Constructs a custom ExpressPrivateOfferConfigurationStateString for a value not among the defined constants.
        /// </summary>
        public ExpressPrivateOfferConfigurationStateString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExpressPrivateOfferConfigurationStateString FindValue(string value)
        {
            return FindValue<ExpressPrivateOfferConfigurationStateString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExpressPrivateOfferConfigurationStateString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FailureCode.
    /// </summary>
    public class FailureCode : ConstantClass
    {
        /// <summary>
        /// Constant CLIENT_ERROR for FailureCode
        /// </summary>
        public static readonly FailureCode CLIENT_ERROR = new FailureCode("CLIENT_ERROR");

        /// <summary>
        /// Constant SERVER_FAULT for FailureCode
        /// </summary>
        public static readonly FailureCode SERVER_FAULT = new FailureCode("SERVER_FAULT");

        /// <summary>
        /// Constructs a custom FailureCode for a value not among the defined constants.
        /// </summary>
        public FailureCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FailureCode FindValue(string value)
        {
            return FindValue<FailureCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FailureCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Intent.
    /// </summary>
    public class Intent : ConstantClass
    {
        /// <summary>
        /// Constant APPLY for Intent
        /// </summary>
        public static readonly Intent APPLY = new Intent("APPLY");

        /// <summary>
        /// Constant VALIDATE for Intent
        /// </summary>
        public static readonly Intent VALIDATE = new Intent("VALIDATE");

        /// <summary>
        /// Constructs a custom Intent for a value not among the defined constants.
        /// </summary>
        public Intent(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Intent FindValue(string value)
        {
            return FindValue<Intent>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Intent(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ListingFindingStatus.
    /// </summary>
    public class ListingFindingStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAIL for ListingFindingStatus
        /// </summary>
        public static readonly ListingFindingStatus FAIL = new ListingFindingStatus("FAIL");

        /// <summary>
        /// Constant PASS for ListingFindingStatus
        /// </summary>
        public static readonly ListingFindingStatus PASS = new ListingFindingStatus("PASS");

        /// <summary>
        /// Constructs a custom ListingFindingStatus for a value not among the defined constants.
        /// </summary>
        public ListingFindingStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ListingFindingStatus FindValue(string value)
        {
            return FindValue<ListingFindingStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ListingFindingStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ListingQualityTier.
    /// </summary>
    public class ListingQualityTier : ConstantClass
    {
        /// <summary>
        /// Constant BASIC for ListingQualityTier
        /// </summary>
        public static readonly ListingQualityTier BASIC = new ListingQualityTier("BASIC");

        /// <summary>
        /// Constant EXCELLENT for ListingQualityTier
        /// </summary>
        public static readonly ListingQualityTier EXCELLENT = new ListingQualityTier("EXCELLENT");

        /// <summary>
        /// Constant NEEDS_IMPROVEMENT for ListingQualityTier
        /// </summary>
        public static readonly ListingQualityTier NEEDS_IMPROVEMENT = new ListingQualityTier("NEEDS_IMPROVEMENT");

        /// <summary>
        /// Constant STRONG for ListingQualityTier
        /// </summary>
        public static readonly ListingQualityTier STRONG = new ListingQualityTier("STRONG");

        /// <summary>
        /// Constructs a custom ListingQualityTier for a value not among the defined constants.
        /// </summary>
        public ListingQualityTier(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ListingQualityTier FindValue(string value)
        {
            return FindValue<ListingQualityTier>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ListingQualityTier(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MachineLearningProductSortBy.
    /// </summary>
    public class MachineLearningProductSortBy : ConstantClass
    {
        /// <summary>
        /// Constant EntityId for MachineLearningProductSortBy
        /// </summary>
        public static readonly MachineLearningProductSortBy EntityId = new MachineLearningProductSortBy("EntityId");

        /// <summary>
        /// Constant LastModifiedDate for MachineLearningProductSortBy
        /// </summary>
        public static readonly MachineLearningProductSortBy LastModifiedDate = new MachineLearningProductSortBy("LastModifiedDate");

        /// <summary>
        /// Constant ProductTitle for MachineLearningProductSortBy
        /// </summary>
        public static readonly MachineLearningProductSortBy ProductTitle = new MachineLearningProductSortBy("ProductTitle");

        /// <summary>
        /// Constant Visibility for MachineLearningProductSortBy
        /// </summary>
        public static readonly MachineLearningProductSortBy Visibility = new MachineLearningProductSortBy("Visibility");

        /// <summary>
        /// Constructs a custom MachineLearningProductSortBy for a value not among the defined constants.
        /// </summary>
        public MachineLearningProductSortBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MachineLearningProductSortBy FindValue(string value)
        {
            return FindValue<MachineLearningProductSortBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MachineLearningProductSortBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MachineLearningProductVisibilityString.
    /// </summary>
    public class MachineLearningProductVisibilityString : ConstantClass
    {
        /// <summary>
        /// Constant Draft for MachineLearningProductVisibilityString
        /// </summary>
        public static readonly MachineLearningProductVisibilityString Draft = new MachineLearningProductVisibilityString("Draft");

        /// <summary>
        /// Constant Limited for MachineLearningProductVisibilityString
        /// </summary>
        public static readonly MachineLearningProductVisibilityString Limited = new MachineLearningProductVisibilityString("Limited");

        /// <summary>
        /// Constant Public for MachineLearningProductVisibilityString
        /// </summary>
        public static readonly MachineLearningProductVisibilityString Public = new MachineLearningProductVisibilityString("Public");

        /// <summary>
        /// Constant Restricted for MachineLearningProductVisibilityString
        /// </summary>
        public static readonly MachineLearningProductVisibilityString Restricted = new MachineLearningProductVisibilityString("Restricted");

        /// <summary>
        /// Constructs a custom MachineLearningProductVisibilityString for a value not among the defined constants.
        /// </summary>
        public MachineLearningProductVisibilityString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MachineLearningProductVisibilityString FindValue(string value)
        {
            return FindValue<MachineLearningProductVisibilityString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MachineLearningProductVisibilityString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OfferCreatedBySourceString.
    /// </summary>
    public class OfferCreatedBySourceString : ConstantClass
    {
        /// <summary>
        /// Constant AwsMarketplace for OfferCreatedBySourceString
        /// </summary>
        public static readonly OfferCreatedBySourceString AwsMarketplace = new OfferCreatedBySourceString("AwsMarketplace");

        /// <summary>
        /// Constant Seller for OfferCreatedBySourceString
        /// </summary>
        public static readonly OfferCreatedBySourceString Seller = new OfferCreatedBySourceString("Seller");

        /// <summary>
        /// Constructs a custom OfferCreatedBySourceString for a value not among the defined constants.
        /// </summary>
        public OfferCreatedBySourceString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OfferCreatedBySourceString FindValue(string value)
        {
            return FindValue<OfferCreatedBySourceString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OfferCreatedBySourceString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OfferSetSortBy.
    /// </summary>
    public class OfferSetSortBy : ConstantClass
    {
        /// <summary>
        /// Constant EntityId for OfferSetSortBy
        /// </summary>
        public static readonly OfferSetSortBy EntityId = new OfferSetSortBy("EntityId");

        /// <summary>
        /// Constant LastModifiedDate for OfferSetSortBy
        /// </summary>
        public static readonly OfferSetSortBy LastModifiedDate = new OfferSetSortBy("LastModifiedDate");

        /// <summary>
        /// Constant Name for OfferSetSortBy
        /// </summary>
        public static readonly OfferSetSortBy Name = new OfferSetSortBy("Name");

        /// <summary>
        /// Constant ReleaseDate for OfferSetSortBy
        /// </summary>
        public static readonly OfferSetSortBy ReleaseDate = new OfferSetSortBy("ReleaseDate");

        /// <summary>
        /// Constant SolutionId for OfferSetSortBy
        /// </summary>
        public static readonly OfferSetSortBy SolutionId = new OfferSetSortBy("SolutionId");

        /// <summary>
        /// Constant State for OfferSetSortBy
        /// </summary>
        public static readonly OfferSetSortBy State = new OfferSetSortBy("State");

        /// <summary>
        /// Constructs a custom OfferSetSortBy for a value not among the defined constants.
        /// </summary>
        public OfferSetSortBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OfferSetSortBy FindValue(string value)
        {
            return FindValue<OfferSetSortBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OfferSetSortBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OfferSetStateString.
    /// </summary>
    public class OfferSetStateString : ConstantClass
    {
        /// <summary>
        /// Constant Draft for OfferSetStateString
        /// </summary>
        public static readonly OfferSetStateString Draft = new OfferSetStateString("Draft");

        /// <summary>
        /// Constant Released for OfferSetStateString
        /// </summary>
        public static readonly OfferSetStateString Released = new OfferSetStateString("Released");

        /// <summary>
        /// Constructs a custom OfferSetStateString for a value not among the defined constants.
        /// </summary>
        public OfferSetStateString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OfferSetStateString FindValue(string value)
        {
            return FindValue<OfferSetStateString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OfferSetStateString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OfferSortBy.
    /// </summary>
    public class OfferSortBy : ConstantClass
    {
        /// <summary>
        /// Constant AvailabilityEndDate for OfferSortBy
        /// </summary>
        public static readonly OfferSortBy AvailabilityEndDate = new OfferSortBy("AvailabilityEndDate");

        /// <summary>
        /// Constant BuyerAccounts for OfferSortBy
        /// </summary>
        public static readonly OfferSortBy BuyerAccounts = new OfferSortBy("BuyerAccounts");

        /// <summary>
        /// Constant CreatedBySource for OfferSortBy
        /// </summary>
        public static readonly OfferSortBy CreatedBySource = new OfferSortBy("CreatedBySource");

        /// <summary>
        /// Constant EntityId for OfferSortBy
        /// </summary>
        public static readonly OfferSortBy EntityId = new OfferSortBy("EntityId");

        /// <summary>
        /// Constant LastModifiedDate for OfferSortBy
        /// </summary>
        public static readonly OfferSortBy LastModifiedDate = new OfferSortBy("LastModifiedDate");

        /// <summary>
        /// Constant Name for OfferSortBy
        /// </summary>
        public static readonly OfferSortBy Name = new OfferSortBy("Name");

        /// <summary>
        /// Constant OfferSetId for OfferSortBy
        /// </summary>
        public static readonly OfferSortBy OfferSetId = new OfferSortBy("OfferSetId");

        /// <summary>
        /// Constant ProductId for OfferSortBy
        /// </summary>
        public static readonly OfferSortBy ProductId = new OfferSortBy("ProductId");

        /// <summary>
        /// Constant ReleaseDate for OfferSortBy
        /// </summary>
        public static readonly OfferSortBy ReleaseDate = new OfferSortBy("ReleaseDate");

        /// <summary>
        /// Constant ResaleAuthorizationId for OfferSortBy
        /// </summary>
        public static readonly OfferSortBy ResaleAuthorizationId = new OfferSortBy("ResaleAuthorizationId");

        /// <summary>
        /// Constant State for OfferSortBy
        /// </summary>
        public static readonly OfferSortBy State = new OfferSortBy("State");

        /// <summary>
        /// Constant SubsidiaryAuthorizationId for OfferSortBy
        /// </summary>
        public static readonly OfferSortBy SubsidiaryAuthorizationId = new OfferSortBy("SubsidiaryAuthorizationId");

        /// <summary>
        /// Constant TargetAgreementId for OfferSortBy
        /// </summary>
        public static readonly OfferSortBy TargetAgreementId = new OfferSortBy("TargetAgreementId");

        /// <summary>
        /// Constant TargetAgreementIntent for OfferSortBy
        /// </summary>
        public static readonly OfferSortBy TargetAgreementIntent = new OfferSortBy("TargetAgreementIntent");

        /// <summary>
        /// Constant Targeting for OfferSortBy
        /// </summary>
        public static readonly OfferSortBy Targeting = new OfferSortBy("Targeting");

        /// <summary>
        /// Constructs a custom OfferSortBy for a value not among the defined constants.
        /// </summary>
        public OfferSortBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OfferSortBy FindValue(string value)
        {
            return FindValue<OfferSortBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OfferSortBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OfferStateString.
    /// </summary>
    public class OfferStateString : ConstantClass
    {
        /// <summary>
        /// Constant Draft for OfferStateString
        /// </summary>
        public static readonly OfferStateString Draft = new OfferStateString("Draft");

        /// <summary>
        /// Constant Released for OfferStateString
        /// </summary>
        public static readonly OfferStateString Released = new OfferStateString("Released");

        /// <summary>
        /// Constructs a custom OfferStateString for a value not among the defined constants.
        /// </summary>
        public OfferStateString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OfferStateString FindValue(string value)
        {
            return FindValue<OfferStateString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OfferStateString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OfferTargetAgreementIntentString.
    /// </summary>
    public class OfferTargetAgreementIntentString : ConstantClass
    {
        /// <summary>
        /// Constant Amend for OfferTargetAgreementIntentString
        /// </summary>
        public static readonly OfferTargetAgreementIntentString Amend = new OfferTargetAgreementIntentString("Amend");

        /// <summary>
        /// Constant Renew for OfferTargetAgreementIntentString
        /// </summary>
        public static readonly OfferTargetAgreementIntentString Renew = new OfferTargetAgreementIntentString("Renew");

        /// <summary>
        /// Constructs a custom OfferTargetAgreementIntentString for a value not among the defined constants.
        /// </summary>
        public OfferTargetAgreementIntentString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OfferTargetAgreementIntentString FindValue(string value)
        {
            return FindValue<OfferTargetAgreementIntentString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OfferTargetAgreementIntentString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OfferTargetingString.
    /// </summary>
    public class OfferTargetingString : ConstantClass
    {
        /// <summary>
        /// Constant BuyerAccounts for OfferTargetingString
        /// </summary>
        public static readonly OfferTargetingString BuyerAccounts = new OfferTargetingString("BuyerAccounts");

        /// <summary>
        /// Constant CountryCodes for OfferTargetingString
        /// </summary>
        public static readonly OfferTargetingString CountryCodes = new OfferTargetingString("CountryCodes");

        /// <summary>
        /// Constant None for OfferTargetingString
        /// </summary>
        public static readonly OfferTargetingString None = new OfferTargetingString("None");

        /// <summary>
        /// Constant ParticipatingPrograms for OfferTargetingString
        /// </summary>
        public static readonly OfferTargetingString ParticipatingPrograms = new OfferTargetingString("ParticipatingPrograms");

        /// <summary>
        /// Constructs a custom OfferTargetingString for a value not among the defined constants.
        /// </summary>
        public OfferTargetingString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OfferTargetingString FindValue(string value)
        {
            return FindValue<OfferTargetingString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OfferTargetingString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OwnershipType.
    /// </summary>
    public class OwnershipType : ConstantClass
    {
        /// <summary>
        /// Constant SELF for OwnershipType
        /// </summary>
        public static readonly OwnershipType SELF = new OwnershipType("SELF");

        /// <summary>
        /// Constant SHARED for OwnershipType
        /// </summary>
        public static readonly OwnershipType SHARED = new OwnershipType("SHARED");

        /// <summary>
        /// Constructs a custom OwnershipType for a value not among the defined constants.
        /// </summary>
        public OwnershipType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OwnershipType FindValue(string value)
        {
            return FindValue<OwnershipType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OwnershipType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrincipalOfferAcceptanceStrategyString.
    /// </summary>
    public class PrincipalOfferAcceptanceStrategyString : ConstantClass
    {
        /// <summary>
        /// Constant AutoAcceptance for PrincipalOfferAcceptanceStrategyString
        /// </summary>
        public static readonly PrincipalOfferAcceptanceStrategyString AutoAcceptance = new PrincipalOfferAcceptanceStrategyString("AutoAcceptance");

        /// <summary>
        /// Constructs a custom PrincipalOfferAcceptanceStrategyString for a value not among the defined constants.
        /// </summary>
        public PrincipalOfferAcceptanceStrategyString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrincipalOfferAcceptanceStrategyString FindValue(string value)
        {
            return FindValue<PrincipalOfferAcceptanceStrategyString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrincipalOfferAcceptanceStrategyString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrincipalOfferSortBy.
    /// </summary>
    public class PrincipalOfferSortBy : ConstantClass
    {
        /// <summary>
        /// Constant AcceptanceStrategy for PrincipalOfferSortBy
        /// </summary>
        public static readonly PrincipalOfferSortBy AcceptanceStrategy = new PrincipalOfferSortBy("AcceptanceStrategy");

        /// <summary>
        /// Constant AvailabilityEndDate for PrincipalOfferSortBy
        /// </summary>
        public static readonly PrincipalOfferSortBy AvailabilityEndDate = new PrincipalOfferSortBy("AvailabilityEndDate");

        /// <summary>
        /// Constant BuyerAccounts for PrincipalOfferSortBy
        /// </summary>
        public static readonly PrincipalOfferSortBy BuyerAccounts = new PrincipalOfferSortBy("BuyerAccounts");

        /// <summary>
        /// Constant EntityId for PrincipalOfferSortBy
        /// </summary>
        public static readonly PrincipalOfferSortBy EntityId = new PrincipalOfferSortBy("EntityId");

        /// <summary>
        /// Constant LastModifiedDate for PrincipalOfferSortBy
        /// </summary>
        public static readonly PrincipalOfferSortBy LastModifiedDate = new PrincipalOfferSortBy("LastModifiedDate");

        /// <summary>
        /// Constant Name for PrincipalOfferSortBy
        /// </summary>
        public static readonly PrincipalOfferSortBy Name = new PrincipalOfferSortBy("Name");

        /// <summary>
        /// Constant ReleaseDate for PrincipalOfferSortBy
        /// </summary>
        public static readonly PrincipalOfferSortBy ReleaseDate = new PrincipalOfferSortBy("ReleaseDate");

        /// <summary>
        /// Constant State for PrincipalOfferSortBy
        /// </summary>
        public static readonly PrincipalOfferSortBy State = new PrincipalOfferSortBy("State");

        /// <summary>
        /// Constant TargetAgreementId for PrincipalOfferSortBy
        /// </summary>
        public static readonly PrincipalOfferSortBy TargetAgreementId = new PrincipalOfferSortBy("TargetAgreementId");

        /// <summary>
        /// Constant TargetAgreementIntent for PrincipalOfferSortBy
        /// </summary>
        public static readonly PrincipalOfferSortBy TargetAgreementIntent = new PrincipalOfferSortBy("TargetAgreementIntent");

        /// <summary>
        /// Constructs a custom PrincipalOfferSortBy for a value not among the defined constants.
        /// </summary>
        public PrincipalOfferSortBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrincipalOfferSortBy FindValue(string value)
        {
            return FindValue<PrincipalOfferSortBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrincipalOfferSortBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrincipalOfferStateString.
    /// </summary>
    public class PrincipalOfferStateString : ConstantClass
    {
        /// <summary>
        /// Constant Draft for PrincipalOfferStateString
        /// </summary>
        public static readonly PrincipalOfferStateString Draft = new PrincipalOfferStateString("Draft");

        /// <summary>
        /// Constant Released for PrincipalOfferStateString
        /// </summary>
        public static readonly PrincipalOfferStateString Released = new PrincipalOfferStateString("Released");

        /// <summary>
        /// Constructs a custom PrincipalOfferStateString for a value not among the defined constants.
        /// </summary>
        public PrincipalOfferStateString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrincipalOfferStateString FindValue(string value)
        {
            return FindValue<PrincipalOfferStateString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrincipalOfferStateString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrincipalOfferTargetAgreementIntentString.
    /// </summary>
    public class PrincipalOfferTargetAgreementIntentString : ConstantClass
    {
        /// <summary>
        /// Constant Amend for PrincipalOfferTargetAgreementIntentString
        /// </summary>
        public static readonly PrincipalOfferTargetAgreementIntentString Amend = new PrincipalOfferTargetAgreementIntentString("Amend");

        /// <summary>
        /// Constructs a custom PrincipalOfferTargetAgreementIntentString for a value not among the defined constants.
        /// </summary>
        public PrincipalOfferTargetAgreementIntentString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrincipalOfferTargetAgreementIntentString FindValue(string value)
        {
            return FindValue<PrincipalOfferTargetAgreementIntentString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrincipalOfferTargetAgreementIntentString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationSeverity.
    /// </summary>
    public class RecommendationSeverity : ConstantClass
    {
        /// <summary>
        /// Constant ADVISORY for RecommendationSeverity
        /// </summary>
        public static readonly RecommendationSeverity ADVISORY = new RecommendationSeverity("ADVISORY");

        /// <summary>
        /// Constant BLOCKING for RecommendationSeverity
        /// </summary>
        public static readonly RecommendationSeverity BLOCKING = new RecommendationSeverity("BLOCKING");

        /// <summary>
        /// Constructs a custom RecommendationSeverity for a value not among the defined constants.
        /// </summary>
        public RecommendationSeverity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationSeverity FindValue(string value)
        {
            return FindValue<RecommendationSeverity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationSeverity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendedFeatureId.
    /// </summary>
    public class RecommendedFeatureId : ConstantClass
    {
        /// <summary>
        /// Constant FREE_TRIAL for RecommendedFeatureId
        /// </summary>
        public static readonly RecommendedFeatureId FREE_TRIAL = new RecommendedFeatureId("FREE_TRIAL");

        /// <summary>
        /// Constant PROMOTIONAL_MEDIA for RecommendedFeatureId
        /// </summary>
        public static readonly RecommendedFeatureId PROMOTIONAL_MEDIA = new RecommendedFeatureId("PROMOTIONAL_MEDIA");

        /// <summary>
        /// Constant QUICK_LAUNCH for RecommendedFeatureId
        /// </summary>
        public static readonly RecommendedFeatureId QUICK_LAUNCH = new RecommendedFeatureId("QUICK_LAUNCH");

        /// <summary>
        /// Constant REQUEST_A_DEMO for RecommendedFeatureId
        /// </summary>
        public static readonly RecommendedFeatureId REQUEST_A_DEMO = new RecommendedFeatureId("REQUEST_A_DEMO");

        /// <summary>
        /// Constant REQUEST_PRIVATE_OFFER for RecommendedFeatureId
        /// </summary>
        public static readonly RecommendedFeatureId REQUEST_PRIVATE_OFFER = new RecommendedFeatureId("REQUEST_PRIVATE_OFFER");

        /// <summary>
        /// Constructs a custom RecommendedFeatureId for a value not among the defined constants.
        /// </summary>
        public RecommendedFeatureId(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendedFeatureId FindValue(string value)
        {
            return FindValue<RecommendedFeatureId>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendedFeatureId(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendedFeatureStatus.
    /// </summary>
    public class RecommendedFeatureStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAIL for RecommendedFeatureStatus
        /// </summary>
        public static readonly RecommendedFeatureStatus FAIL = new RecommendedFeatureStatus("FAIL");

        /// <summary>
        /// Constant PASS for RecommendedFeatureStatus
        /// </summary>
        public static readonly RecommendedFeatureStatus PASS = new RecommendedFeatureStatus("PASS");

        /// <summary>
        /// Constructs a custom RecommendedFeatureStatus for a value not among the defined constants.
        /// </summary>
        public RecommendedFeatureStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendedFeatureStatus FindValue(string value)
        {
            return FindValue<RecommendedFeatureStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendedFeatureStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResaleAuthorizationResellerRoleString.
    /// </summary>
    public class ResaleAuthorizationResellerRoleString : ConstantClass
    {
        /// <summary>
        /// Constant ChannelPartner for ResaleAuthorizationResellerRoleString
        /// </summary>
        public static readonly ResaleAuthorizationResellerRoleString ChannelPartner = new ResaleAuthorizationResellerRoleString("ChannelPartner");

        /// <summary>
        /// Constant Distributor for ResaleAuthorizationResellerRoleString
        /// </summary>
        public static readonly ResaleAuthorizationResellerRoleString Distributor = new ResaleAuthorizationResellerRoleString("Distributor");

        /// <summary>
        /// Constructs a custom ResaleAuthorizationResellerRoleString for a value not among the defined constants.
        /// </summary>
        public ResaleAuthorizationResellerRoleString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResaleAuthorizationResellerRoleString FindValue(string value)
        {
            return FindValue<ResaleAuthorizationResellerRoleString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResaleAuthorizationResellerRoleString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResaleAuthorizationSortBy.
    /// </summary>
    public class ResaleAuthorizationSortBy : ConstantClass
    {
        /// <summary>
        /// Constant AvailabilityEndDate for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy AvailabilityEndDate = new ResaleAuthorizationSortBy("AvailabilityEndDate");

        /// <summary>
        /// Constant CreatedDate for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy CreatedDate = new ResaleAuthorizationSortBy("CreatedDate");

        /// <summary>
        /// Constant EntityId for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy EntityId = new ResaleAuthorizationSortBy("EntityId");

        /// <summary>
        /// Constant IssuerAccountId for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy IssuerAccountId = new ResaleAuthorizationSortBy("IssuerAccountId");

        /// <summary>
        /// Constant LastModifiedDate for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy LastModifiedDate = new ResaleAuthorizationSortBy("LastModifiedDate");

        /// <summary>
        /// Constant ManufacturerAccountId for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy ManufacturerAccountId = new ResaleAuthorizationSortBy("ManufacturerAccountId");

        /// <summary>
        /// Constant ManufacturerLegalName for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy ManufacturerLegalName = new ResaleAuthorizationSortBy("ManufacturerLegalName");

        /// <summary>
        /// Constant Name for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy Name = new ResaleAuthorizationSortBy("Name");

        /// <summary>
        /// Constant OfferExtendedStatus for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy OfferExtendedStatus = new ResaleAuthorizationSortBy("OfferExtendedStatus");

        /// <summary>
        /// Constant ProductId for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy ProductId = new ResaleAuthorizationSortBy("ProductId");

        /// <summary>
        /// Constant ProductName for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy ProductName = new ResaleAuthorizationSortBy("ProductName");

        /// <summary>
        /// Constant ResellerAccountID for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy ResellerAccountID = new ResaleAuthorizationSortBy("ResellerAccountID");

        /// <summary>
        /// Constant ResellerLegalName for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy ResellerLegalName = new ResaleAuthorizationSortBy("ResellerLegalName");

        /// <summary>
        /// Constant ResellerRole for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy ResellerRole = new ResaleAuthorizationSortBy("ResellerRole");

        /// <summary>
        /// Constant SourceAuthorization for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy SourceAuthorization = new ResaleAuthorizationSortBy("SourceAuthorization");

        /// <summary>
        /// Constant Status for ResaleAuthorizationSortBy
        /// </summary>
        public static readonly ResaleAuthorizationSortBy Status = new ResaleAuthorizationSortBy("Status");

        /// <summary>
        /// Constructs a custom ResaleAuthorizationSortBy for a value not among the defined constants.
        /// </summary>
        public ResaleAuthorizationSortBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResaleAuthorizationSortBy FindValue(string value)
        {
            return FindValue<ResaleAuthorizationSortBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResaleAuthorizationSortBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResaleAuthorizationStatusString.
    /// </summary>
    public class ResaleAuthorizationStatusString : ConstantClass
    {
        /// <summary>
        /// Constant Active for ResaleAuthorizationStatusString
        /// </summary>
        public static readonly ResaleAuthorizationStatusString Active = new ResaleAuthorizationStatusString("Active");

        /// <summary>
        /// Constant Draft for ResaleAuthorizationStatusString
        /// </summary>
        public static readonly ResaleAuthorizationStatusString Draft = new ResaleAuthorizationStatusString("Draft");

        /// <summary>
        /// Constant Restricted for ResaleAuthorizationStatusString
        /// </summary>
        public static readonly ResaleAuthorizationStatusString Restricted = new ResaleAuthorizationStatusString("Restricted");

        /// <summary>
        /// Constructs a custom ResaleAuthorizationStatusString for a value not among the defined constants.
        /// </summary>
        public ResaleAuthorizationStatusString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResaleAuthorizationStatusString FindValue(string value)
        {
            return FindValue<ResaleAuthorizationStatusString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResaleAuthorizationStatusString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SaaSProductSortBy.
    /// </summary>
    public class SaaSProductSortBy : ConstantClass
    {
        /// <summary>
        /// Constant DeliveryOptionTypes for SaaSProductSortBy
        /// </summary>
        public static readonly SaaSProductSortBy DeliveryOptionTypes = new SaaSProductSortBy("DeliveryOptionTypes");

        /// <summary>
        /// Constant EntityId for SaaSProductSortBy
        /// </summary>
        public static readonly SaaSProductSortBy EntityId = new SaaSProductSortBy("EntityId");

        /// <summary>
        /// Constant LastModifiedDate for SaaSProductSortBy
        /// </summary>
        public static readonly SaaSProductSortBy LastModifiedDate = new SaaSProductSortBy("LastModifiedDate");

        /// <summary>
        /// Constant ProductTitle for SaaSProductSortBy
        /// </summary>
        public static readonly SaaSProductSortBy ProductTitle = new SaaSProductSortBy("ProductTitle");

        /// <summary>
        /// Constant Visibility for SaaSProductSortBy
        /// </summary>
        public static readonly SaaSProductSortBy Visibility = new SaaSProductSortBy("Visibility");

        /// <summary>
        /// Constructs a custom SaaSProductSortBy for a value not among the defined constants.
        /// </summary>
        public SaaSProductSortBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SaaSProductSortBy FindValue(string value)
        {
            return FindValue<SaaSProductSortBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SaaSProductSortBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SaaSProductVisibilityString.
    /// </summary>
    public class SaaSProductVisibilityString : ConstantClass
    {
        /// <summary>
        /// Constant Draft for SaaSProductVisibilityString
        /// </summary>
        public static readonly SaaSProductVisibilityString Draft = new SaaSProductVisibilityString("Draft");

        /// <summary>
        /// Constant Limited for SaaSProductVisibilityString
        /// </summary>
        public static readonly SaaSProductVisibilityString Limited = new SaaSProductVisibilityString("Limited");

        /// <summary>
        /// Constant Public for SaaSProductVisibilityString
        /// </summary>
        public static readonly SaaSProductVisibilityString Public = new SaaSProductVisibilityString("Public");

        /// <summary>
        /// Constant Restricted for SaaSProductVisibilityString
        /// </summary>
        public static readonly SaaSProductVisibilityString Restricted = new SaaSProductVisibilityString("Restricted");

        /// <summary>
        /// Constructs a custom SaaSProductVisibilityString for a value not among the defined constants.
        /// </summary>
        public SaaSProductVisibilityString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SaaSProductVisibilityString FindValue(string value)
        {
            return FindValue<SaaSProductVisibilityString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SaaSProductVisibilityString(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SortOrder.
    /// </summary>
    public class SortOrder : ConstantClass
    {
        /// <summary>
        /// Constant ASCENDING for SortOrder
        /// </summary>
        public static readonly SortOrder ASCENDING = new SortOrder("ASCENDING");

        /// <summary>
        /// Constant DESCENDING for SortOrder
        /// </summary>
        public static readonly SortOrder DESCENDING = new SortOrder("DESCENDING");

        /// <summary>
        /// Constructs a custom SortOrder for a value not among the defined constants.
        /// </summary>
        public SortOrder(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SortOrder FindValue(string value)
        {
            return FindValue<SortOrder>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SortOrder(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SubsidiaryAuthorizationSortBy.
    /// </summary>
    public class SubsidiaryAuthorizationSortBy : ConstantClass
    {
        /// <summary>
        /// Constant CreatedDate for SubsidiaryAuthorizationSortBy
        /// </summary>
        public static readonly SubsidiaryAuthorizationSortBy CreatedDate = new SubsidiaryAuthorizationSortBy("CreatedDate");

        /// <summary>
        /// Constant EntityId for SubsidiaryAuthorizationSortBy
        /// </summary>
        public static readonly SubsidiaryAuthorizationSortBy EntityId = new SubsidiaryAuthorizationSortBy("EntityId");

        /// <summary>
        /// Constant LastModifiedDate for SubsidiaryAuthorizationSortBy
        /// </summary>
        public static readonly SubsidiaryAuthorizationSortBy LastModifiedDate = new SubsidiaryAuthorizationSortBy("LastModifiedDate");

        /// <summary>
        /// Constant ResourceId for SubsidiaryAuthorizationSortBy
        /// </summary>
        public static readonly SubsidiaryAuthorizationSortBy ResourceId = new SubsidiaryAuthorizationSortBy("ResourceId");

        /// <summary>
        /// Constant Status for SubsidiaryAuthorizationSortBy
        /// </summary>
        public static readonly SubsidiaryAuthorizationSortBy Status = new SubsidiaryAuthorizationSortBy("Status");

        /// <summary>
        /// Constant SubsidiaryAccountId for SubsidiaryAuthorizationSortBy
        /// </summary>
        public static readonly SubsidiaryAuthorizationSortBy SubsidiaryAccountId = new SubsidiaryAuthorizationSortBy("SubsidiaryAccountId");

        /// <summary>
        /// Constructs a custom SubsidiaryAuthorizationSortBy for a value not among the defined constants.
        /// </summary>
        public SubsidiaryAuthorizationSortBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SubsidiaryAuthorizationSortBy FindValue(string value)
        {
            return FindValue<SubsidiaryAuthorizationSortBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SubsidiaryAuthorizationSortBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SubsidiaryAuthorizationStatusString.
    /// </summary>
    public class SubsidiaryAuthorizationStatusString : ConstantClass
    {
        /// <summary>
        /// Constant Active for SubsidiaryAuthorizationStatusString
        /// </summary>
        public static readonly SubsidiaryAuthorizationStatusString Active = new SubsidiaryAuthorizationStatusString("Active");

        /// <summary>
        /// Constant Draft for SubsidiaryAuthorizationStatusString
        /// </summary>
        public static readonly SubsidiaryAuthorizationStatusString Draft = new SubsidiaryAuthorizationStatusString("Draft");

        /// <summary>
        /// Constant Restricted for SubsidiaryAuthorizationStatusString
        /// </summary>
        public static readonly SubsidiaryAuthorizationStatusString Restricted = new SubsidiaryAuthorizationStatusString("Restricted");

        /// <summary>
        /// Constructs a custom SubsidiaryAuthorizationStatusString for a value not among the defined constants.
        /// </summary>
        public SubsidiaryAuthorizationStatusString(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SubsidiaryAuthorizationStatusString FindValue(string value)
        {
            return FindValue<SubsidiaryAuthorizationStatusString>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SubsidiaryAuthorizationStatusString(string value)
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
        /// Constant CannotParse for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason CannotParse = new ValidationExceptionReason("CannotParse");

        /// <summary>
        /// Constant FieldValidationFailed for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason FieldValidationFailed = new ValidationExceptionReason("FieldValidationFailed");

        /// <summary>
        /// Constant Other for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason Other = new ValidationExceptionReason("Other");

        /// <summary>
        /// Constant UnknownOperation for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason UnknownOperation = new ValidationExceptionReason("UnknownOperation");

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
    /// Constants used for properties of type VerificationSource.
    /// </summary>
    public class VerificationSource : ConstantClass
    {
        /// <summary>
        /// Constant AWS_VERIFIED for VerificationSource
        /// </summary>
        public static readonly VerificationSource AWS_VERIFIED = new VerificationSource("AWS_VERIFIED");

        /// <summary>
        /// Constant SELF_ATTESTED for VerificationSource
        /// </summary>
        public static readonly VerificationSource SELF_ATTESTED = new VerificationSource("SELF_ATTESTED");

        /// <summary>
        /// Constructs a custom VerificationSource for a value not among the defined constants.
        /// </summary>
        public VerificationSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VerificationSource FindValue(string value)
        {
            return FindValue<VerificationSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VerificationSource(string value)
        {
            return FindValue(value);
        }
    }
}
