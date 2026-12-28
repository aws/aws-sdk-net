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

namespace Amazon.KiroAdmin
{
    /// <summary>
    /// Constants used for properties of type AssignmentCategory.
    /// </summary>
    public class AssignmentCategory : ConstantClass
    {
        /// <summary>
        /// Constant CREDIT_POOL for AssignmentCategory
        /// </summary>
        public static readonly AssignmentCategory CREDIT_POOL = new AssignmentCategory("CREDIT_POOL");

        /// <summary>
        /// Constant SUBSCRIPTION for AssignmentCategory
        /// </summary>
        public static readonly AssignmentCategory SUBSCRIPTION = new AssignmentCategory("SUBSCRIPTION");

        /// <summary>
        /// Constructs a custom AssignmentCategory for a value not among the defined constants.
        /// </summary>
        public AssignmentCategory(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssignmentCategory FindValue(string value)
        {
            return FindValue<AssignmentCategory>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssignmentCategory(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssignmentType.
    /// </summary>
    public class AssignmentType : ConstantClass
    {
        /// <summary>
        /// Constant ASSIGN_PRINCIPAL for AssignmentType
        /// </summary>
        public static readonly AssignmentType ASSIGN_PRINCIPAL = new AssignmentType("ASSIGN_PRINCIPAL");

        /// <summary>
        /// Constant CREATE_POOL for AssignmentType
        /// </summary>
        public static readonly AssignmentType CREATE_POOL = new AssignmentType("CREATE_POOL");

        /// <summary>
        /// Constructs a custom AssignmentType for a value not among the defined constants.
        /// </summary>
        public AssignmentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssignmentType FindValue(string value)
        {
            return FindValue<AssignmentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssignmentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BatchDescribeErrorCode.
    /// </summary>
    public class BatchDescribeErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant INTERNAL_FAILURE for BatchDescribeErrorCode
        /// </summary>
        public static readonly BatchDescribeErrorCode INTERNAL_FAILURE = new BatchDescribeErrorCode("INTERNAL_FAILURE");

        /// <summary>
        /// Constant NOT_FOUND for BatchDescribeErrorCode
        /// </summary>
        public static readonly BatchDescribeErrorCode NOT_FOUND = new BatchDescribeErrorCode("NOT_FOUND");

        /// <summary>
        /// Constructs a custom BatchDescribeErrorCode for a value not among the defined constants.
        /// </summary>
        public BatchDescribeErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BatchDescribeErrorCode FindValue(string value)
        {
            return FindValue<BatchDescribeErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BatchDescribeErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CreditPurchaseSource.
    /// </summary>
    public class CreditPurchaseSource : ConstantClass
    {
        /// <summary>
        /// Constant MANUAL for CreditPurchaseSource
        /// </summary>
        public static readonly CreditPurchaseSource MANUAL = new CreditPurchaseSource("MANUAL");

        /// <summary>
        /// Constructs a custom CreditPurchaseSource for a value not among the defined constants.
        /// </summary>
        public CreditPurchaseSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CreditPurchaseSource FindValue(string value)
        {
            return FindValue<CreditPurchaseSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CreditPurchaseSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CreditPurchaseStatus.
    /// </summary>
    public class CreditPurchaseStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for CreditPurchaseStatus
        /// </summary>
        public static readonly CreditPurchaseStatus ACTIVE = new CreditPurchaseStatus("ACTIVE");

        /// <summary>
        /// Constant CANCELLED for CreditPurchaseStatus
        /// </summary>
        public static readonly CreditPurchaseStatus CANCELLED = new CreditPurchaseStatus("CANCELLED");

        /// <summary>
        /// Constructs a custom CreditPurchaseStatus for a value not among the defined constants.
        /// </summary>
        public CreditPurchaseStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CreditPurchaseStatus FindValue(string value)
        {
            return FindValue<CreditPurchaseStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CreditPurchaseStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeletionMode.
    /// </summary>
    public class DeletionMode : ConstantClass
    {
        /// <summary>
        /// Constant END_OF_PERIOD for DeletionMode
        /// </summary>
        public static readonly DeletionMode END_OF_PERIOD = new DeletionMode("END_OF_PERIOD");

        /// <summary>
        /// Constant IMMEDIATE for DeletionMode
        /// </summary>
        public static readonly DeletionMode IMMEDIATE = new DeletionMode("IMMEDIATE");

        /// <summary>
        /// Constructs a custom DeletionMode for a value not among the defined constants.
        /// </summary>
        public DeletionMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeletionMode FindValue(string value)
        {
            return FindValue<DeletionMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeletionMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeletionScope.
    /// </summary>
    public class DeletionScope : ConstantClass
    {
        /// <summary>
        /// Constant PRINCIPAL for DeletionScope
        /// </summary>
        public static readonly DeletionScope PRINCIPAL = new DeletionScope("PRINCIPAL");

        /// <summary>
        /// Constant RECONCILE_STALE for DeletionScope
        /// </summary>
        public static readonly DeletionScope RECONCILE_STALE = new DeletionScope("RECONCILE_STALE");

        /// <summary>
        /// Constructs a custom DeletionScope for a value not among the defined constants.
        /// </summary>
        public DeletionScope(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeletionScope FindValue(string value)
        {
            return FindValue<DeletionScope>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeletionScope(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PaymentModel.
    /// </summary>
    public class PaymentModel : ConstantClass
    {
        /// <summary>
        /// Constant POSTPAID for PaymentModel
        /// </summary>
        public static readonly PaymentModel POSTPAID = new PaymentModel("POSTPAID");

        /// <summary>
        /// Constant PREPAID for PaymentModel
        /// </summary>
        public static readonly PaymentModel PREPAID = new PaymentModel("PREPAID");

        /// <summary>
        /// Constructs a custom PaymentModel for a value not among the defined constants.
        /// </summary>
        public PaymentModel(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PaymentModel FindValue(string value)
        {
            return FindValue<PaymentModel>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PaymentModel(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrincipalType.
    /// </summary>
    public class PrincipalType : ConstantClass
    {
        /// <summary>
        /// Constant GROUP for PrincipalType
        /// </summary>
        public static readonly PrincipalType GROUP = new PrincipalType("GROUP");

        /// <summary>
        /// Constant USER for PrincipalType
        /// </summary>
        public static readonly PrincipalType USER = new PrincipalType("USER");

        /// <summary>
        /// Constructs a custom PrincipalType for a value not among the defined constants.
        /// </summary>
        public PrincipalType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrincipalType FindValue(string value)
        {
            return FindValue<PrincipalType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrincipalType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ProfileStatus.
    /// </summary>
    public class ProfileStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ProfileStatus
        /// </summary>
        public static readonly ProfileStatus ACTIVE = new ProfileStatus("ACTIVE");

        /// <summary>
        /// Constant CREATE_FAILED for ProfileStatus
        /// </summary>
        public static readonly ProfileStatus CREATE_FAILED = new ProfileStatus("CREATE_FAILED");

        /// <summary>
        /// Constant CREATING for ProfileStatus
        /// </summary>
        public static readonly ProfileStatus CREATING = new ProfileStatus("CREATING");

        /// <summary>
        /// Constant DELETE_FAILED for ProfileStatus
        /// </summary>
        public static readonly ProfileStatus DELETE_FAILED = new ProfileStatus("DELETE_FAILED");

        /// <summary>
        /// Constant DELETING for ProfileStatus
        /// </summary>
        public static readonly ProfileStatus DELETING = new ProfileStatus("DELETING");

        /// <summary>
        /// Constant UPDATE_FAILED for ProfileStatus
        /// </summary>
        public static readonly ProfileStatus UPDATE_FAILED = new ProfileStatus("UPDATE_FAILED");

        /// <summary>
        /// Constant UPDATING for ProfileStatus
        /// </summary>
        public static readonly ProfileStatus UPDATING = new ProfileStatus("UPDATING");

        /// <summary>
        /// Constructs a custom ProfileStatus for a value not among the defined constants.
        /// </summary>
        public ProfileStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ProfileStatus FindValue(string value)
        {
            return FindValue<ProfileStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ProfileStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationsWithReferencesPreference.
    /// </summary>
    public class RecommendationsWithReferencesPreference : ConstantClass
    {
        /// <summary>
        /// Constant ALLOW for RecommendationsWithReferencesPreference
        /// </summary>
        public static readonly RecommendationsWithReferencesPreference ALLOW = new RecommendationsWithReferencesPreference("ALLOW");

        /// <summary>
        /// Constant BLOCK for RecommendationsWithReferencesPreference
        /// </summary>
        public static readonly RecommendationsWithReferencesPreference BLOCK = new RecommendationsWithReferencesPreference("BLOCK");

        /// <summary>
        /// Constructs a custom RecommendationsWithReferencesPreference for a value not among the defined constants.
        /// </summary>
        public RecommendationsWithReferencesPreference(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationsWithReferencesPreference FindValue(string value)
        {
            return FindValue<RecommendationsWithReferencesPreference>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationsWithReferencesPreference(string value)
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
        /// Constant CREDIT for ResourceType
        /// </summary>
        public static readonly ResourceType CREDIT = new ResourceType("CREDIT");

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
    /// Constants used for properties of type SubscriptionStartType.
    /// </summary>
    public class SubscriptionStartType : ConstantClass
    {
        /// <summary>
        /// Constant ADMIN for SubscriptionStartType
        /// </summary>
        public static readonly SubscriptionStartType ADMIN = new SubscriptionStartType("ADMIN");

        /// <summary>
        /// Constant JUST_IN_TIME for SubscriptionStartType
        /// </summary>
        public static readonly SubscriptionStartType JUST_IN_TIME = new SubscriptionStartType("JUST_IN_TIME");

        /// <summary>
        /// Constructs a custom SubscriptionStartType for a value not among the defined constants.
        /// </summary>
        public SubscriptionStartType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SubscriptionStartType FindValue(string value)
        {
            return FindValue<SubscriptionStartType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SubscriptionStartType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SubscriptionType.
    /// </summary>
    public class SubscriptionType : ConstantClass
    {
        /// <summary>
        /// Constant CREDIT_POOL for SubscriptionType
        /// </summary>
        public static readonly SubscriptionType CREDIT_POOL = new SubscriptionType("CREDIT_POOL");

        /// <summary>
        /// Constant KIRO_POWER for SubscriptionType
        /// </summary>
        public static readonly SubscriptionType KIRO_POWER = new SubscriptionType("KIRO_POWER");

        /// <summary>
        /// Constant KIRO_PRO for SubscriptionType
        /// </summary>
        public static readonly SubscriptionType KIRO_PRO = new SubscriptionType("KIRO_PRO");

        /// <summary>
        /// Constant KIRO_PRO_MAX for SubscriptionType
        /// </summary>
        public static readonly SubscriptionType KIRO_PRO_MAX = new SubscriptionType("KIRO_PRO_MAX");

        /// <summary>
        /// Constant KIRO_PRO_PLUS for SubscriptionType
        /// </summary>
        public static readonly SubscriptionType KIRO_PRO_PLUS = new SubscriptionType("KIRO_PRO_PLUS");

        /// <summary>
        /// Constructs a custom SubscriptionType for a value not among the defined constants.
        /// </summary>
        public SubscriptionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SubscriptionType FindValue(string value)
        {
            return FindValue<SubscriptionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SubscriptionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UsageLimitScope.
    /// </summary>
    public class UsageLimitScope : ConstantClass
    {
        /// <summary>
        /// Constant GROUP for UsageLimitScope
        /// </summary>
        public static readonly UsageLimitScope GROUP = new UsageLimitScope("GROUP");

        /// <summary>
        /// Constant POOL for UsageLimitScope
        /// </summary>
        public static readonly UsageLimitScope POOL = new UsageLimitScope("POOL");

        /// <summary>
        /// Constant USER for UsageLimitScope
        /// </summary>
        public static readonly UsageLimitScope USER = new UsageLimitScope("USER");

        /// <summary>
        /// Constructs a custom UsageLimitScope for a value not among the defined constants.
        /// </summary>
        public UsageLimitScope(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UsageLimitScope FindValue(string value)
        {
            return FindValue<UsageLimitScope>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UsageLimitScope(string value)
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
        /// Constant ExceededResourceLimit for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason ExceededResourceLimit = new ValidationExceptionReason("ExceededResourceLimit");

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
}
