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

namespace Amazon.AppMonetization
{
    /// <summary>
    /// Constants used for properties of type AdditionalAppEligibility.
    /// </summary>
    public class AdditionalAppEligibility : ConstantClass
    {
        /// <summary>
        /// Constant ELIGIBLE for AdditionalAppEligibility
        /// </summary>
        public static readonly AdditionalAppEligibility ELIGIBLE = new AdditionalAppEligibility("ELIGIBLE");

        /// <summary>
        /// Constant IDENTITY_PENDING for AdditionalAppEligibility
        /// </summary>
        public static readonly AdditionalAppEligibility IDENTITY_PENDING = new AdditionalAppEligibility("IDENTITY_PENDING");

        /// <summary>
        /// Constant ONBOARDING_INCOMPLETE for AdditionalAppEligibility
        /// </summary>
        public static readonly AdditionalAppEligibility ONBOARDING_INCOMPLETE = new AdditionalAppEligibility("ONBOARDING_INCOMPLETE");

        /// <summary>
        /// Constant REGISTRATION_FAILED for AdditionalAppEligibility
        /// </summary>
        public static readonly AdditionalAppEligibility REGISTRATION_FAILED = new AdditionalAppEligibility("REGISTRATION_FAILED");

        /// <summary>
        /// Constructs a custom AdditionalAppEligibility for a value not among the defined constants.
        /// </summary>
        public AdditionalAppEligibility(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AdditionalAppEligibility FindValue(string value)
        {
            return FindValue<AdditionalAppEligibility>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AdditionalAppEligibility(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AggregationFunction.
    /// </summary>
    public class AggregationFunction : ConstantClass
    {
        /// <summary>
        /// Constant COUNT for AggregationFunction
        /// </summary>
        public static readonly AggregationFunction COUNT = new AggregationFunction("COUNT");

        /// <summary>
        /// Constant MAX for AggregationFunction
        /// </summary>
        public static readonly AggregationFunction MAX = new AggregationFunction("MAX");

        /// <summary>
        /// Constant SUM for AggregationFunction
        /// </summary>
        public static readonly AggregationFunction SUM = new AggregationFunction("SUM");

        /// <summary>
        /// Constructs a custom AggregationFunction for a value not among the defined constants.
        /// </summary>
        public AggregationFunction(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AggregationFunction FindValue(string value)
        {
            return FindValue<AggregationFunction>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AggregationFunction(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AppPaymentRegistrationStatus.
    /// </summary>
    public class AppPaymentRegistrationStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for AppPaymentRegistrationStatus
        /// </summary>
        public static readonly AppPaymentRegistrationStatus ACTIVE = new AppPaymentRegistrationStatus("ACTIVE");

        /// <summary>
        /// Constant FAILED for AppPaymentRegistrationStatus
        /// </summary>
        public static readonly AppPaymentRegistrationStatus FAILED = new AppPaymentRegistrationStatus("FAILED");

        /// <summary>
        /// Constant PENDING for AppPaymentRegistrationStatus
        /// </summary>
        public static readonly AppPaymentRegistrationStatus PENDING = new AppPaymentRegistrationStatus("PENDING");

        /// <summary>
        /// Constructs a custom AppPaymentRegistrationStatus for a value not among the defined constants.
        /// </summary>
        public AppPaymentRegistrationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AppPaymentRegistrationStatus FindValue(string value)
        {
            return FindValue<AppPaymentRegistrationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AppPaymentRegistrationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AppStatus.
    /// </summary>
    public class AppStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for AppStatus
        /// </summary>
        public static readonly AppStatus ACTIVE = new AppStatus("ACTIVE");

        /// <summary>
        /// Constant DELETED for AppStatus
        /// </summary>
        public static readonly AppStatus DELETED = new AppStatus("DELETED");

        /// <summary>
        /// Constructs a custom AppStatus for a value not among the defined constants.
        /// </summary>
        public AppStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AppStatus FindValue(string value)
        {
            return FindValue<AppStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AppStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BillingCycle.
    /// </summary>
    public class BillingCycle : ConstantClass
    {
        /// <summary>
        /// Constant ANNUAL for BillingCycle
        /// </summary>
        public static readonly BillingCycle ANNUAL = new BillingCycle("ANNUAL");

        /// <summary>
        /// Constant MONTHLY for BillingCycle
        /// </summary>
        public static readonly BillingCycle MONTHLY = new BillingCycle("MONTHLY");

        /// <summary>
        /// Constant ONE_TIME for BillingCycle
        /// </summary>
        public static readonly BillingCycle ONE_TIME = new BillingCycle("ONE_TIME");

        /// <summary>
        /// Constructs a custom BillingCycle for a value not among the defined constants.
        /// </summary>
        public BillingCycle(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BillingCycle FindValue(string value)
        {
            return FindValue<BillingCycle>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BillingCycle(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BusinessType.
    /// </summary>
    public class BusinessType : ConstantClass
    {
        /// <summary>
        /// Constant INDIVIDUAL for BusinessType
        /// </summary>
        public static readonly BusinessType INDIVIDUAL = new BusinessType("INDIVIDUAL");

        /// <summary>
        /// Constant REGISTERED_BUSINESS for BusinessType
        /// </summary>
        public static readonly BusinessType REGISTERED_BUSINESS = new BusinessType("REGISTERED_BUSINESS");

        /// <summary>
        /// Constructs a custom BusinessType for a value not among the defined constants.
        /// </summary>
        public BusinessType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BusinessType FindValue(string value)
        {
            return FindValue<BusinessType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BusinessType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ComparableMechanism.
    /// </summary>
    public class ComparableMechanism : ConstantClass
    {
        /// <summary>
        /// Constant FREEMIUM for ComparableMechanism
        /// </summary>
        public static readonly ComparableMechanism FREEMIUM = new ComparableMechanism("FREEMIUM");

        /// <summary>
        /// Constant FREE_CAPPED for ComparableMechanism
        /// </summary>
        public static readonly ComparableMechanism FREE_CAPPED = new ComparableMechanism("FREE_CAPPED");

        /// <summary>
        /// Constant ONE_TIME for ComparableMechanism
        /// </summary>
        public static readonly ComparableMechanism ONE_TIME = new ComparableMechanism("ONE_TIME");

        /// <summary>
        /// Constant PAID_SUB for ComparableMechanism
        /// </summary>
        public static readonly ComparableMechanism PAID_SUB = new ComparableMechanism("PAID_SUB");

        /// <summary>
        /// Constant PER_REQUEST for ComparableMechanism
        /// </summary>
        public static readonly ComparableMechanism PER_REQUEST = new ComparableMechanism("PER_REQUEST");

        /// <summary>
        /// Constructs a custom ComparableMechanism for a value not among the defined constants.
        /// </summary>
        public ComparableMechanism(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ComparableMechanism FindValue(string value)
        {
            return FindValue<ComparableMechanism>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ComparableMechanism(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ComparablesOptIn.
    /// </summary>
    public class ComparablesOptIn : ConstantClass
    {
        /// <summary>
        /// Constant OPTED_IN for ComparablesOptIn
        /// </summary>
        public static readonly ComparablesOptIn OPTED_IN = new ComparablesOptIn("OPTED_IN");

        /// <summary>
        /// Constant OPTED_OUT for ComparablesOptIn
        /// </summary>
        public static readonly ComparablesOptIn OPTED_OUT = new ComparablesOptIn("OPTED_OUT");

        /// <summary>
        /// Constructs a custom ComparablesOptIn for a value not among the defined constants.
        /// </summary>
        public ComparablesOptIn(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ComparablesOptIn FindValue(string value)
        {
            return FindValue<ComparablesOptIn>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ComparablesOptIn(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CostCoverStatus.
    /// </summary>
    public class CostCoverStatus : ConstantClass
    {
        /// <summary>
        /// Constant ARITHMETIC for CostCoverStatus
        /// </summary>
        public static readonly CostCoverStatus ARITHMETIC = new CostCoverStatus("ARITHMETIC");

        /// <summary>
        /// Constant COVERED for CostCoverStatus
        /// </summary>
        public static readonly CostCoverStatus COVERED = new CostCoverStatus("COVERED");

        /// <summary>
        /// Constant MODELED for CostCoverStatus
        /// </summary>
        public static readonly CostCoverStatus MODELED = new CostCoverStatus("MODELED");

        /// <summary>
        /// Constant NOT_CHECKED for CostCoverStatus
        /// </summary>
        public static readonly CostCoverStatus NOT_CHECKED = new CostCoverStatus("NOT_CHECKED");

        /// <summary>
        /// Constructs a custom CostCoverStatus for a value not among the defined constants.
        /// </summary>
        public CostCoverStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CostCoverStatus FindValue(string value)
        {
            return FindValue<CostCoverStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CostCoverStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CostSource.
    /// </summary>
    public class CostSource : ConstantClass
    {
        /// <summary>
        /// Constant ACTUALS for CostSource
        /// </summary>
        public static readonly CostSource ACTUALS = new CostSource("ACTUALS");

        /// <summary>
        /// Constant ESTIMATE for CostSource
        /// </summary>
        public static readonly CostSource ESTIMATE = new CostSource("ESTIMATE");

        /// <summary>
        /// Constant LIVE for CostSource
        /// </summary>
        public static readonly CostSource LIVE = new CostSource("LIVE");

        /// <summary>
        /// Constant NONE for CostSource
        /// </summary>
        public static readonly CostSource NONE = new CostSource("NONE");

        /// <summary>
        /// Constructs a custom CostSource for a value not among the defined constants.
        /// </summary>
        public CostSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CostSource FindValue(string value)
        {
            return FindValue<CostSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CostSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CostType.
    /// </summary>
    public class CostType : ConstantClass
    {
        /// <summary>
        /// Constant ACTUAL for CostType
        /// </summary>
        public static readonly CostType ACTUAL = new CostType("ACTUAL");

        /// <summary>
        /// Constant ESTIMATE for CostType
        /// </summary>
        public static readonly CostType ESTIMATE = new CostType("ESTIMATE");

        /// <summary>
        /// Constructs a custom CostType for a value not among the defined constants.
        /// </summary>
        public CostType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CostType FindValue(string value)
        {
            return FindValue<CostType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CostType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Currency.
    /// </summary>
    public class Currency : ConstantClass
    {
        /// <summary>
        /// Constant USD for Currency
        /// </summary>
        public static readonly Currency USD = new Currency("USD");

        /// <summary>
        /// Constructs a custom Currency for a value not among the defined constants.
        /// </summary>
        public Currency(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Currency FindValue(string value)
        {
            return FindValue<Currency>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Currency(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CustomerSegment.
    /// </summary>
    public class CustomerSegment : ConstantClass
    {
        /// <summary>
        /// Constant CONSUMER for CustomerSegment
        /// </summary>
        public static readonly CustomerSegment CONSUMER = new CustomerSegment("CONSUMER");

        /// <summary>
        /// Constant ENTERPRISE for CustomerSegment
        /// </summary>
        public static readonly CustomerSegment ENTERPRISE = new CustomerSegment("ENTERPRISE");

        /// <summary>
        /// Constant PROSUMER for CustomerSegment
        /// </summary>
        public static readonly CustomerSegment PROSUMER = new CustomerSegment("PROSUMER");

        /// <summary>
        /// Constructs a custom CustomerSegment for a value not among the defined constants.
        /// </summary>
        public CustomerSegment(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CustomerSegment FindValue(string value)
        {
            return FindValue<CustomerSegment>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CustomerSegment(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EntitlementDecision.
    /// </summary>
    public class EntitlementDecision : ConstantClass
    {
        /// <summary>
        /// Constant ALLOW for EntitlementDecision
        /// </summary>
        public static readonly EntitlementDecision ALLOW = new EntitlementDecision("ALLOW");

        /// <summary>
        /// Constant DENY for EntitlementDecision
        /// </summary>
        public static readonly EntitlementDecision DENY = new EntitlementDecision("DENY");

        /// <summary>
        /// Constructs a custom EntitlementDecision for a value not among the defined constants.
        /// </summary>
        public EntitlementDecision(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EntitlementDecision FindValue(string value)
        {
            return FindValue<EntitlementDecision>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EntitlementDecision(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EntitlementReasonCategory.
    /// </summary>
    public class EntitlementReasonCategory : ConstantClass
    {
        /// <summary>
        /// Constant CAPABILITY for EntitlementReasonCategory
        /// </summary>
        public static readonly EntitlementReasonCategory CAPABILITY = new EntitlementReasonCategory("CAPABILITY");

        /// <summary>
        /// Constant SYSTEM for EntitlementReasonCategory
        /// </summary>
        public static readonly EntitlementReasonCategory SYSTEM = new EntitlementReasonCategory("SYSTEM");

        /// <summary>
        /// Constant USAGE for EntitlementReasonCategory
        /// </summary>
        public static readonly EntitlementReasonCategory USAGE = new EntitlementReasonCategory("USAGE");

        /// <summary>
        /// Constructs a custom EntitlementReasonCategory for a value not among the defined constants.
        /// </summary>
        public EntitlementReasonCategory(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EntitlementReasonCategory FindValue(string value)
        {
            return FindValue<EntitlementReasonCategory>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EntitlementReasonCategory(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EntitlementReasonCode.
    /// </summary>
    public class EntitlementReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant ALLOWED for EntitlementReasonCode
        /// </summary>
        public static readonly EntitlementReasonCode ALLOWED = new EntitlementReasonCode("ALLOWED");

        /// <summary>
        /// Constant CAPABILITY_NOT_INCLUDED for EntitlementReasonCode
        /// </summary>
        public static readonly EntitlementReasonCode CAPABILITY_NOT_INCLUDED = new EntitlementReasonCode("CAPABILITY_NOT_INCLUDED");

        /// <summary>
        /// Constant COVERED_BY_PURCHASED_UNITS for EntitlementReasonCode
        /// </summary>
        public static readonly EntitlementReasonCode COVERED_BY_PURCHASED_UNITS = new EntitlementReasonCode("COVERED_BY_PURCHASED_UNITS");

        /// <summary>
        /// Constant NO_QUOTA_RESTRICTION for EntitlementReasonCode
        /// </summary>
        public static readonly EntitlementReasonCode NO_QUOTA_RESTRICTION = new EntitlementReasonCode("NO_QUOTA_RESTRICTION");

        /// <summary>
        /// Constant NO_SUBSCRIPTION for EntitlementReasonCode
        /// </summary>
        public static readonly EntitlementReasonCode NO_SUBSCRIPTION = new EntitlementReasonCode("NO_SUBSCRIPTION");

        /// <summary>
        /// Constant OUT_OF_UNITS for EntitlementReasonCode
        /// </summary>
        public static readonly EntitlementReasonCode OUT_OF_UNITS = new EntitlementReasonCode("OUT_OF_UNITS");

        /// <summary>
        /// Constant OVERAGE_ACCRUING for EntitlementReasonCode
        /// </summary>
        public static readonly EntitlementReasonCode OVERAGE_ACCRUING = new EntitlementReasonCode("OVERAGE_ACCRUING");

        /// <summary>
        /// Constant PAYMENT_PAST_DUE for EntitlementReasonCode
        /// </summary>
        public static readonly EntitlementReasonCode PAYMENT_PAST_DUE = new EntitlementReasonCode("PAYMENT_PAST_DUE");

        /// <summary>
        /// Constant QUOTA_EXCEEDED for EntitlementReasonCode
        /// </summary>
        public static readonly EntitlementReasonCode QUOTA_EXCEEDED = new EntitlementReasonCode("QUOTA_EXCEEDED");

        /// <summary>
        /// Constant SERVICE_DEGRADED for EntitlementReasonCode
        /// </summary>
        public static readonly EntitlementReasonCode SERVICE_DEGRADED = new EntitlementReasonCode("SERVICE_DEGRADED");

        /// <summary>
        /// Constant SUBSCRIPTION_INACTIVE for EntitlementReasonCode
        /// </summary>
        public static readonly EntitlementReasonCode SUBSCRIPTION_INACTIVE = new EntitlementReasonCode("SUBSCRIPTION_INACTIVE");

        /// <summary>
        /// Constant SUBSCRIPTION_SUSPENDED for EntitlementReasonCode
        /// </summary>
        public static readonly EntitlementReasonCode SUBSCRIPTION_SUSPENDED = new EntitlementReasonCode("SUBSCRIPTION_SUSPENDED");

        /// <summary>
        /// Constant WITHIN_QUOTA for EntitlementReasonCode
        /// </summary>
        public static readonly EntitlementReasonCode WITHIN_QUOTA = new EntitlementReasonCode("WITHIN_QUOTA");

        /// <summary>
        /// Constructs a custom EntitlementReasonCode for a value not among the defined constants.
        /// </summary>
        public EntitlementReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EntitlementReasonCode FindValue(string value)
        {
            return FindValue<EntitlementReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EntitlementReasonCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FilterOperator.
    /// </summary>
    public class FilterOperator : ConstantClass
    {
        /// <summary>
        /// Constant EQUALS for FilterOperator
        /// </summary>
        public static readonly FilterOperator EQUALS = new FilterOperator("EQUALS");

        /// <summary>
        /// Constant IN for FilterOperator
        /// </summary>
        public static readonly FilterOperator IN = new FilterOperator("IN");

        /// <summary>
        /// Constant NOT_EQUALS for FilterOperator
        /// </summary>
        public static readonly FilterOperator NOT_EQUALS = new FilterOperator("NOT_EQUALS");

        /// <summary>
        /// Constant NOT_IN for FilterOperator
        /// </summary>
        public static readonly FilterOperator NOT_IN = new FilterOperator("NOT_IN");

        /// <summary>
        /// Constructs a custom FilterOperator for a value not among the defined constants.
        /// </summary>
        public FilterOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FilterOperator FindValue(string value)
        {
            return FindValue<FilterOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FilterOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FreeTierStatus.
    /// </summary>
    public class FreeTierStatus : ConstantClass
    {
        /// <summary>
        /// Constant INCLUDED for FreeTierStatus
        /// </summary>
        public static readonly FreeTierStatus INCLUDED = new FreeTierStatus("INCLUDED");

        /// <summary>
        /// Constant NOT_INCLUDED for FreeTierStatus
        /// </summary>
        public static readonly FreeTierStatus NOT_INCLUDED = new FreeTierStatus("NOT_INCLUDED");

        /// <summary>
        /// Constant TRIAL_SUGGESTED for FreeTierStatus
        /// </summary>
        public static readonly FreeTierStatus TRIAL_SUGGESTED = new FreeTierStatus("TRIAL_SUGGESTED");

        /// <summary>
        /// Constructs a custom FreeTierStatus for a value not among the defined constants.
        /// </summary>
        public FreeTierStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FreeTierStatus FindValue(string value)
        {
            return FindValue<FreeTierStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FreeTierStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FreeTierStatusSource.
    /// </summary>
    public class FreeTierStatusSource : ConstantClass
    {
        /// <summary>
        /// Constant REQUESTED for FreeTierStatusSource
        /// </summary>
        public static readonly FreeTierStatusSource REQUESTED = new FreeTierStatusSource("REQUESTED");

        /// <summary>
        /// Constant SEGMENT_DEFAULT for FreeTierStatusSource
        /// </summary>
        public static readonly FreeTierStatusSource SEGMENT_DEFAULT = new FreeTierStatusSource("SEGMENT_DEFAULT");

        /// <summary>
        /// Constructs a custom FreeTierStatusSource for a value not among the defined constants.
        /// </summary>
        public FreeTierStatusSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FreeTierStatusSource FindValue(string value)
        {
            return FindValue<FreeTierStatusSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FreeTierStatusSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InfraCostSummaryDimension.
    /// </summary>
    public class InfraCostSummaryDimension : ConstantClass
    {
        /// <summary>
        /// Constant SERVICE for InfraCostSummaryDimension
        /// </summary>
        public static readonly InfraCostSummaryDimension SERVICE = new InfraCostSummaryDimension("SERVICE");

        /// <summary>
        /// Constant TIME for InfraCostSummaryDimension
        /// </summary>
        public static readonly InfraCostSummaryDimension TIME = new InfraCostSummaryDimension("TIME");

        /// <summary>
        /// Constant USER for InfraCostSummaryDimension
        /// </summary>
        public static readonly InfraCostSummaryDimension USER = new InfraCostSummaryDimension("USER");

        /// <summary>
        /// Constructs a custom InfraCostSummaryDimension for a value not among the defined constants.
        /// </summary>
        public InfraCostSummaryDimension(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InfraCostSummaryDimension FindValue(string value)
        {
            return FindValue<InfraCostSummaryDimension>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InfraCostSummaryDimension(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MaxTierStatus.
    /// </summary>
    public class MaxTierStatus : ConstantClass
    {
        /// <summary>
        /// Constant INCLUDED for MaxTierStatus
        /// </summary>
        public static readonly MaxTierStatus INCLUDED = new MaxTierStatus("INCLUDED");

        /// <summary>
        /// Constant INCLUDED_AS_REQUESTED for MaxTierStatus
        /// </summary>
        public static readonly MaxTierStatus INCLUDED_AS_REQUESTED = new MaxTierStatus("INCLUDED_AS_REQUESTED");

        /// <summary>
        /// Constant NOT_INCLUDED for MaxTierStatus
        /// </summary>
        public static readonly MaxTierStatus NOT_INCLUDED = new MaxTierStatus("NOT_INCLUDED");

        /// <summary>
        /// Constructs a custom MaxTierStatus for a value not among the defined constants.
        /// </summary>
        public MaxTierStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MaxTierStatus FindValue(string value)
        {
            return FindValue<MaxTierStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MaxTierStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OveragePolicy.
    /// </summary>
    public class OveragePolicy : ConstantClass
    {
        /// <summary>
        /// Constant APPLY_FIXED_OVERAGE for OveragePolicy
        /// </summary>
        public static readonly OveragePolicy APPLY_FIXED_OVERAGE = new OveragePolicy("APPLY_FIXED_OVERAGE");

        /// <summary>
        /// Constant APPLY_TIERED_OVERAGE for OveragePolicy
        /// </summary>
        public static readonly OveragePolicy APPLY_TIERED_OVERAGE = new OveragePolicy("APPLY_TIERED_OVERAGE");

        /// <summary>
        /// Constant NO_OVERAGE_THROTTLE for OveragePolicy
        /// </summary>
        public static readonly OveragePolicy NO_OVERAGE_THROTTLE = new OveragePolicy("NO_OVERAGE_THROTTLE");

        /// <summary>
        /// Constructs a custom OveragePolicy for a value not among the defined constants.
        /// </summary>
        public OveragePolicy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OveragePolicy FindValue(string value)
        {
            return FindValue<OveragePolicy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OveragePolicy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PaymentRegistrationStatus.
    /// </summary>
    public class PaymentRegistrationStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for PaymentRegistrationStatus
        /// </summary>
        public static readonly PaymentRegistrationStatus ACTIVE = new PaymentRegistrationStatus("ACTIVE");

        /// <summary>
        /// Constant FAILED for PaymentRegistrationStatus
        /// </summary>
        public static readonly PaymentRegistrationStatus FAILED = new PaymentRegistrationStatus("FAILED");

        /// <summary>
        /// Constant PENDING for PaymentRegistrationStatus
        /// </summary>
        public static readonly PaymentRegistrationStatus PENDING = new PaymentRegistrationStatus("PENDING");

        /// <summary>
        /// Constructs a custom PaymentRegistrationStatus for a value not among the defined constants.
        /// </summary>
        public PaymentRegistrationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PaymentRegistrationStatus FindValue(string value)
        {
            return FindValue<PaymentRegistrationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PaymentRegistrationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PeriodType.
    /// </summary>
    public class PeriodType : ConstantClass
    {
        /// <summary>
        /// Constant MONTHLY for PeriodType
        /// </summary>
        public static readonly PeriodType MONTHLY = new PeriodType("MONTHLY");

        /// <summary>
        /// Constructs a custom PeriodType for a value not among the defined constants.
        /// </summary>
        public PeriodType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PeriodType FindValue(string value)
        {
            return FindValue<PeriodType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PeriodType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PlanInclusion.
    /// </summary>
    public class PlanInclusion : ConstantClass
    {
        /// <summary>
        /// Constant EXCLUDE for PlanInclusion
        /// </summary>
        public static readonly PlanInclusion EXCLUDE = new PlanInclusion("EXCLUDE");

        /// <summary>
        /// Constant INCLUDE for PlanInclusion
        /// </summary>
        public static readonly PlanInclusion INCLUDE = new PlanInclusion("INCLUDE");

        /// <summary>
        /// Constructs a custom PlanInclusion for a value not among the defined constants.
        /// </summary>
        public PlanInclusion(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PlanInclusion FindValue(string value)
        {
            return FindValue<PlanInclusion>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PlanInclusion(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PlanRecommendationAppType.
    /// </summary>
    public class PlanRecommendationAppType : ConstantClass
    {
        /// <summary>
        /// Constant API_WRAPPER for PlanRecommendationAppType
        /// </summary>
        public static readonly PlanRecommendationAppType API_WRAPPER = new PlanRecommendationAppType("API_WRAPPER");

        /// <summary>
        /// Constant CREATIVE for PlanRecommendationAppType
        /// </summary>
        public static readonly PlanRecommendationAppType CREATIVE = new PlanRecommendationAppType("CREATIVE");

        /// <summary>
        /// Constant DAILY_WORKFLOW for PlanRecommendationAppType
        /// </summary>
        public static readonly PlanRecommendationAppType DAILY_WORKFLOW = new PlanRecommendationAppType("DAILY_WORKFLOW");

        /// <summary>
        /// Constant INFRASTRUCTURE for PlanRecommendationAppType
        /// </summary>
        public static readonly PlanRecommendationAppType INFRASTRUCTURE = new PlanRecommendationAppType("INFRASTRUCTURE");

        /// <summary>
        /// Constant PERIODIC_WORKFLOW for PlanRecommendationAppType
        /// </summary>
        public static readonly PlanRecommendationAppType PERIODIC_WORKFLOW = new PlanRecommendationAppType("PERIODIC_WORKFLOW");

        /// <summary>
        /// Constant POINT_UTILITY for PlanRecommendationAppType
        /// </summary>
        public static readonly PlanRecommendationAppType POINT_UTILITY = new PlanRecommendationAppType("POINT_UTILITY");

        /// <summary>
        /// Constructs a custom PlanRecommendationAppType for a value not among the defined constants.
        /// </summary>
        public PlanRecommendationAppType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PlanRecommendationAppType FindValue(string value)
        {
            return FindValue<PlanRecommendationAppType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PlanRecommendationAppType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PlanRecommendationCostStatus.
    /// </summary>
    public class PlanRecommendationCostStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETE for PlanRecommendationCostStatus
        /// </summary>
        public static readonly PlanRecommendationCostStatus COMPLETE = new PlanRecommendationCostStatus("COMPLETE");

        /// <summary>
        /// Constant INCOMPLETE for PlanRecommendationCostStatus
        /// </summary>
        public static readonly PlanRecommendationCostStatus INCOMPLETE = new PlanRecommendationCostStatus("INCOMPLETE");

        /// <summary>
        /// Constant NOT_CHECKED for PlanRecommendationCostStatus
        /// </summary>
        public static readonly PlanRecommendationCostStatus NOT_CHECKED = new PlanRecommendationCostStatus("NOT_CHECKED");

        /// <summary>
        /// Constructs a custom PlanRecommendationCostStatus for a value not among the defined constants.
        /// </summary>
        public PlanRecommendationCostStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PlanRecommendationCostStatus FindValue(string value)
        {
            return FindValue<PlanRecommendationCostStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PlanRecommendationCostStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PlanStage.
    /// </summary>
    public class PlanStage : ConstantClass
    {
        /// <summary>
        /// Constant DRAFT for PlanStage
        /// </summary>
        public static readonly PlanStage DRAFT = new PlanStage("DRAFT");

        /// <summary>
        /// Constant PUBLISHED for PlanStage
        /// </summary>
        public static readonly PlanStage PUBLISHED = new PlanStage("PUBLISHED");

        /// <summary>
        /// Constructs a custom PlanStage for a value not among the defined constants.
        /// </summary>
        public PlanStage(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PlanStage FindValue(string value)
        {
            return FindValue<PlanStage>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PlanStage(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PricingModel.
    /// </summary>
    public class PricingModel : ConstantClass
    {
        /// <summary>
        /// Constant FLAT for PricingModel
        /// </summary>
        public static readonly PricingModel FLAT = new PricingModel("FLAT");

        /// <summary>
        /// Constant PER_USE for PricingModel
        /// </summary>
        public static readonly PricingModel PER_USE = new PricingModel("PER_USE");

        /// <summary>
        /// Constant PER_USE_SPLIT for PricingModel
        /// </summary>
        public static readonly PricingModel PER_USE_SPLIT = new PricingModel("PER_USE_SPLIT");

        /// <summary>
        /// Constant TIERED for PricingModel
        /// </summary>
        public static readonly PricingModel TIERED = new PricingModel("TIERED");

        /// <summary>
        /// Constructs a custom PricingModel for a value not among the defined constants.
        /// </summary>
        public PricingModel(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PricingModel FindValue(string value)
        {
            return FindValue<PricingModel>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PricingModel(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PricingModelCaveat.
    /// </summary>
    public class PricingModelCaveat : ConstantClass
    {
        /// <summary>
        /// Constant CHECKOUT_DROP_OFF for PricingModelCaveat
        /// </summary>
        public static readonly PricingModelCaveat CHECKOUT_DROP_OFF = new PricingModelCaveat("CHECKOUT_DROP_OFF");

        /// <summary>
        /// Constant CLOSE_CALL for PricingModelCaveat
        /// </summary>
        public static readonly PricingModelCaveat CLOSE_CALL = new PricingModelCaveat("CLOSE_CALL");

        /// <summary>
        /// Constructs a custom PricingModelCaveat for a value not among the defined constants.
        /// </summary>
        public PricingModelCaveat(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PricingModelCaveat FindValue(string value)
        {
            return FindValue<PricingModelCaveat>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PricingModelCaveat(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PricingPreferenceOutcome.
    /// </summary>
    public class PricingPreferenceOutcome : ConstantClass
    {
        /// <summary>
        /// Constant HONORED for PricingPreferenceOutcome
        /// </summary>
        public static readonly PricingPreferenceOutcome HONORED = new PricingPreferenceOutcome("HONORED");

        /// <summary>
        /// Constant NOT_HONORED for PricingPreferenceOutcome
        /// </summary>
        public static readonly PricingPreferenceOutcome NOT_HONORED = new PricingPreferenceOutcome("NOT_HONORED");

        /// <summary>
        /// Constant NOT_REQUESTED for PricingPreferenceOutcome
        /// </summary>
        public static readonly PricingPreferenceOutcome NOT_REQUESTED = new PricingPreferenceOutcome("NOT_REQUESTED");

        /// <summary>
        /// Constructs a custom PricingPreferenceOutcome for a value not among the defined constants.
        /// </summary>
        public PricingPreferenceOutcome(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PricingPreferenceOutcome FindValue(string value)
        {
            return FindValue<PricingPreferenceOutcome>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PricingPreferenceOutcome(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationConfidence.
    /// </summary>
    public class RecommendationConfidence : ConstantClass
    {
        /// <summary>
        /// Constant HIGH for RecommendationConfidence
        /// </summary>
        public static readonly RecommendationConfidence HIGH = new RecommendationConfidence("HIGH");

        /// <summary>
        /// Constant LOW for RecommendationConfidence
        /// </summary>
        public static readonly RecommendationConfidence LOW = new RecommendationConfidence("LOW");

        /// <summary>
        /// Constant MEDIUM for RecommendationConfidence
        /// </summary>
        public static readonly RecommendationConfidence MEDIUM = new RecommendationConfidence("MEDIUM");

        /// <summary>
        /// Constructs a custom RecommendationConfidence for a value not among the defined constants.
        /// </summary>
        public RecommendationConfidence(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationConfidence FindValue(string value)
        {
            return FindValue<RecommendationConfidence>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationConfidence(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationVerdict.
    /// </summary>
    public class RecommendationVerdict : ConstantClass
    {
        /// <summary>
        /// Constant COST_NOT_CHECKED for RecommendationVerdict
        /// </summary>
        public static readonly RecommendationVerdict COST_NOT_CHECKED = new RecommendationVerdict("COST_NOT_CHECKED");

        /// <summary>
        /// Constant COST_ONLY for RecommendationVerdict
        /// </summary>
        public static readonly RecommendationVerdict COST_ONLY = new RecommendationVerdict("COST_ONLY");

        /// <summary>
        /// Constant HEALTHY for RecommendationVerdict
        /// </summary>
        public static readonly RecommendationVerdict HEALTHY = new RecommendationVerdict("HEALTHY");

        /// <summary>
        /// Constant NOT_MONETIZABLE for RecommendationVerdict
        /// </summary>
        public static readonly RecommendationVerdict NOT_MONETIZABLE = new RecommendationVerdict("NOT_MONETIZABLE");

        /// <summary>
        /// Constant THIN_MARGIN for RecommendationVerdict
        /// </summary>
        public static readonly RecommendationVerdict THIN_MARGIN = new RecommendationVerdict("THIN_MARGIN");

        /// <summary>
        /// Constructs a custom RecommendationVerdict for a value not among the defined constants.
        /// </summary>
        public RecommendationVerdict(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationVerdict FindValue(string value)
        {
            return FindValue<RecommendationVerdict>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationVerdict(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RequestScope.
    /// </summary>
    public class RequestScope : ConstantClass
    {
        /// <summary>
        /// Constant Live for RequestScope
        /// </summary>
        public static readonly RequestScope Live = new RequestScope("live");

        /// <summary>
        /// Constant Sandbox for RequestScope
        /// </summary>
        public static readonly RequestScope Sandbox = new RequestScope("sandbox");

        /// <summary>
        /// Constructs a custom RequestScope for a value not among the defined constants.
        /// </summary>
        public RequestScope(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RequestScope FindValue(string value)
        {
            return FindValue<RequestScope>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RequestScope(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RevenueSummaryDimension.
    /// </summary>
    public class RevenueSummaryDimension : ConstantClass
    {
        /// <summary>
        /// Constant PLAN for RevenueSummaryDimension
        /// </summary>
        public static readonly RevenueSummaryDimension PLAN = new RevenueSummaryDimension("PLAN");

        /// <summary>
        /// Constructs a custom RevenueSummaryDimension for a value not among the defined constants.
        /// </summary>
        public RevenueSummaryDimension(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RevenueSummaryDimension FindValue(string value)
        {
            return FindValue<RevenueSummaryDimension>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RevenueSummaryDimension(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ServiceEventStatus.
    /// </summary>
    public class ServiceEventStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACCEPTED for ServiceEventStatus
        /// </summary>
        public static readonly ServiceEventStatus ACCEPTED = new ServiceEventStatus("ACCEPTED");

        /// <summary>
        /// Constructs a custom ServiceEventStatus for a value not among the defined constants.
        /// </summary>
        public ServiceEventStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ServiceEventStatus FindValue(string value)
        {
            return FindValue<ServiceEventStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ServiceEventStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SubscriptionSummaryDimension.
    /// </summary>
    public class SubscriptionSummaryDimension : ConstantClass
    {
        /// <summary>
        /// Constant PLAN for SubscriptionSummaryDimension
        /// </summary>
        public static readonly SubscriptionSummaryDimension PLAN = new SubscriptionSummaryDimension("PLAN");

        /// <summary>
        /// Constant STATUS for SubscriptionSummaryDimension
        /// </summary>
        public static readonly SubscriptionSummaryDimension STATUS = new SubscriptionSummaryDimension("STATUS");

        /// <summary>
        /// Constructs a custom SubscriptionSummaryDimension for a value not among the defined constants.
        /// </summary>
        public SubscriptionSummaryDimension(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SubscriptionSummaryDimension FindValue(string value)
        {
            return FindValue<SubscriptionSummaryDimension>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SubscriptionSummaryDimension(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TaxRegistrationType.
    /// </summary>
    public class TaxRegistrationType : ConstantClass
    {
        /// <summary>
        /// Constant CNPJ for TaxRegistrationType
        /// </summary>
        public static readonly TaxRegistrationType CNPJ = new TaxRegistrationType("CNPJ");

        /// <summary>
        /// Constant CPF for TaxRegistrationType
        /// </summary>
        public static readonly TaxRegistrationType CPF = new TaxRegistrationType("CPF");

        /// <summary>
        /// Constant FEDERAL_EIN for TaxRegistrationType
        /// </summary>
        public static readonly TaxRegistrationType FEDERAL_EIN = new TaxRegistrationType("FEDERAL_EIN");

        /// <summary>
        /// Constant GST for TaxRegistrationType
        /// </summary>
        public static readonly TaxRegistrationType GST = new TaxRegistrationType("GST");

        /// <summary>
        /// Constant NCID for TaxRegistrationType
        /// </summary>
        public static readonly TaxRegistrationType NCID = new TaxRegistrationType("NCID");

        /// <summary>
        /// Constant NIP for TaxRegistrationType
        /// </summary>
        public static readonly TaxRegistrationType NIP = new TaxRegistrationType("NIP");

        /// <summary>
        /// Constant NPWP for TaxRegistrationType
        /// </summary>
        public static readonly TaxRegistrationType NPWP = new TaxRegistrationType("NPWP");

        /// <summary>
        /// Constant RETAIL_DELIVERY_FEE for TaxRegistrationType
        /// </summary>
        public static readonly TaxRegistrationType RETAIL_DELIVERY_FEE = new TaxRegistrationType("RETAIL_DELIVERY_FEE");

        /// <summary>
        /// Constant SALES_USE for TaxRegistrationType
        /// </summary>
        public static readonly TaxRegistrationType SALES_USE = new TaxRegistrationType("SALES_USE");

        /// <summary>
        /// Constant SST for TaxRegistrationType
        /// </summary>
        public static readonly TaxRegistrationType SST = new TaxRegistrationType("SST");

        /// <summary>
        /// Constant TIN for TaxRegistrationType
        /// </summary>
        public static readonly TaxRegistrationType TIN = new TaxRegistrationType("TIN");

        /// <summary>
        /// Constant VAT for TaxRegistrationType
        /// </summary>
        public static readonly TaxRegistrationType VAT = new TaxRegistrationType("VAT");

        /// <summary>
        /// Constant VAT_IOSS for TaxRegistrationType
        /// </summary>
        public static readonly TaxRegistrationType VAT_IOSS = new TaxRegistrationType("VAT_IOSS");

        /// <summary>
        /// Constant VAT_OSS for TaxRegistrationType
        /// </summary>
        public static readonly TaxRegistrationType VAT_OSS = new TaxRegistrationType("VAT_OSS");

        /// <summary>
        /// Constructs a custom TaxRegistrationType for a value not among the defined constants.
        /// </summary>
        public TaxRegistrationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TaxRegistrationType FindValue(string value)
        {
            return FindValue<TaxRegistrationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TaxRegistrationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ThirdPartyCostFrequency.
    /// </summary>
    public class ThirdPartyCostFrequency : ConstantClass
    {
        /// <summary>
        /// Constant MONTHLY for ThirdPartyCostFrequency
        /// </summary>
        public static readonly ThirdPartyCostFrequency MONTHLY = new ThirdPartyCostFrequency("MONTHLY");

        /// <summary>
        /// Constructs a custom ThirdPartyCostFrequency for a value not among the defined constants.
        /// </summary>
        public ThirdPartyCostFrequency(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ThirdPartyCostFrequency FindValue(string value)
        {
            return FindValue<ThirdPartyCostFrequency>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ThirdPartyCostFrequency(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TierSemantics.
    /// </summary>
    public class TierSemantics : ConstantClass
    {
        /// <summary>
        /// Constant GRADUATED for TierSemantics
        /// </summary>
        public static readonly TierSemantics GRADUATED = new TierSemantics("GRADUATED");

        /// <summary>
        /// Constant VOLUME for TierSemantics
        /// </summary>
        public static readonly TierSemantics VOLUME = new TierSemantics("VOLUME");

        /// <summary>
        /// Constructs a custom TierSemantics for a value not among the defined constants.
        /// </summary>
        public TierSemantics(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TierSemantics FindValue(string value)
        {
            return FindValue<TierSemantics>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TierSemantics(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UsageSource.
    /// </summary>
    public class UsageSource : ConstantClass
    {
        /// <summary>
        /// Constant ESTIMATE for UsageSource
        /// </summary>
        public static readonly UsageSource ESTIMATE = new UsageSource("ESTIMATE");

        /// <summary>
        /// Constant MEASURED for UsageSource
        /// </summary>
        public static readonly UsageSource MEASURED = new UsageSource("MEASURED");

        /// <summary>
        /// Constructs a custom UsageSource for a value not among the defined constants.
        /// </summary>
        public UsageSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UsageSource FindValue(string value)
        {
            return FindValue<UsageSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UsageSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UsageSpread.
    /// </summary>
    public class UsageSpread : ConstantClass
    {
        /// <summary>
        /// Constant EXTREME for UsageSpread
        /// </summary>
        public static readonly UsageSpread EXTREME = new UsageSpread("EXTREME");

        /// <summary>
        /// Constant NORMAL for UsageSpread
        /// </summary>
        public static readonly UsageSpread NORMAL = new UsageSpread("NORMAL");

        /// <summary>
        /// Constant SIMILAR for UsageSpread
        /// </summary>
        public static readonly UsageSpread SIMILAR = new UsageSpread("SIMILAR");

        /// <summary>
        /// Constant VARIED for UsageSpread
        /// </summary>
        public static readonly UsageSpread VARIED = new UsageSpread("VARIED");

        /// <summary>
        /// Constructs a custom UsageSpread for a value not among the defined constants.
        /// </summary>
        public UsageSpread(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UsageSpread FindValue(string value)
        {
            return FindValue<UsageSpread>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UsageSpread(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UsageSummaryDimension.
    /// </summary>
    public class UsageSummaryDimension : ConstantClass
    {
        /// <summary>
        /// Constant METRIC for UsageSummaryDimension
        /// </summary>
        public static readonly UsageSummaryDimension METRIC = new UsageSummaryDimension("METRIC");

        /// <summary>
        /// Constant TIME for UsageSummaryDimension
        /// </summary>
        public static readonly UsageSummaryDimension TIME = new UsageSummaryDimension("TIME");

        /// <summary>
        /// Constant USER for UsageSummaryDimension
        /// </summary>
        public static readonly UsageSummaryDimension USER = new UsageSummaryDimension("USER");

        /// <summary>
        /// Constructs a custom UsageSummaryDimension for a value not among the defined constants.
        /// </summary>
        public UsageSummaryDimension(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UsageSummaryDimension FindValue(string value)
        {
            return FindValue<UsageSummaryDimension>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UsageSummaryDimension(string value)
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
        /// Constant CANNOT_PARSE for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason CANNOT_PARSE = new ValidationExceptionReason("CANNOT_PARSE");

        /// <summary>
        /// Constant FIELD_VALIDATION_FAILED for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason FIELD_VALIDATION_FAILED = new ValidationExceptionReason("FIELD_VALIDATION_FAILED");

        /// <summary>
        /// Constant OTHER for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason OTHER = new ValidationExceptionReason("OTHER");

        /// <summary>
        /// Constant UNKNOWN_OPERATION for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason UNKNOWN_OPERATION = new ValidationExceptionReason("UNKNOWN_OPERATION");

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
    /// Constants used for properties of type ValueKind.
    /// </summary>
    public class ValueKind : ConstantClass
    {
        /// <summary>
        /// Constant EXPERIENTIAL for ValueKind
        /// </summary>
        public static readonly ValueKind EXPERIENTIAL = new ValueKind("EXPERIENTIAL");

        /// <summary>
        /// Constant PRODUCTIVITY for ValueKind
        /// </summary>
        public static readonly ValueKind PRODUCTIVITY = new ValueKind("PRODUCTIVITY");

        /// <summary>
        /// Constructs a custom ValueKind for a value not among the defined constants.
        /// </summary>
        public ValueKind(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ValueKind FindValue(string value)
        {
            return FindValue<ValueKind>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ValueKind(string value)
        {
            return FindValue(value);
        }
    }
}
