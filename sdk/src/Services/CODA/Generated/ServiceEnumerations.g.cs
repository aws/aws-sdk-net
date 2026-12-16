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

namespace Amazon.CODA
{
    /// <summary>
    /// Constants used for properties of type CapabilityType.
    /// </summary>
    public class CapabilityType : ConstantClass
    {
        /// <summary>
        /// Constant DELEGATION_AND_ACCESS for CapabilityType
        /// </summary>
        public static readonly CapabilityType DELEGATION_AND_ACCESS = new CapabilityType("DELEGATION_AND_ACCESS");

        /// <summary>
        /// Constant DELEGATION_ONLY for CapabilityType
        /// </summary>
        public static readonly CapabilityType DELEGATION_ONLY = new CapabilityType("DELEGATION_ONLY");

        /// <summary>
        /// Constructs a custom CapabilityType for a value not among the defined constants.
        /// </summary>
        public CapabilityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CapabilityType FindValue(string value)
        {
            return FindValue<CapabilityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CapabilityType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DelegationAcknowledgment.
    /// </summary>
    public class DelegationAcknowledgment : ConstantClass
    {
        /// <summary>
        /// Constant POLICY_AND_SCOPE_REVIEWED for DelegationAcknowledgment
        /// </summary>
        public static readonly DelegationAcknowledgment POLICY_AND_SCOPE_REVIEWED = new DelegationAcknowledgment("POLICY_AND_SCOPE_REVIEWED");

        /// <summary>
        /// Constructs a custom DelegationAcknowledgment for a value not among the defined constants.
        /// </summary>
        public DelegationAcknowledgment(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DelegationAcknowledgment FindValue(string value)
        {
            return FindValue<DelegationAcknowledgment>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DelegationAcknowledgment(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DelegationDirection.
    /// </summary>
    public class DelegationDirection : ConstantClass
    {
        /// <summary>
        /// Constant INCOMING for DelegationDirection
        /// </summary>
        public static readonly DelegationDirection INCOMING = new DelegationDirection("INCOMING");

        /// <summary>
        /// Constant OUTGOING for DelegationDirection
        /// </summary>
        public static readonly DelegationDirection OUTGOING = new DelegationDirection("OUTGOING");

        /// <summary>
        /// Constructs a custom DelegationDirection for a value not among the defined constants.
        /// </summary>
        public DelegationDirection(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DelegationDirection FindValue(string value)
        {
            return FindValue<DelegationDirection>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DelegationDirection(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DelegationStatus.
    /// </summary>
    public class DelegationStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACCEPTED for DelegationStatus
        /// </summary>
        public static readonly DelegationStatus ACCEPTED = new DelegationStatus("ACCEPTED");

        /// <summary>
        /// Constant CANCELLED for DelegationStatus
        /// </summary>
        public static readonly DelegationStatus CANCELLED = new DelegationStatus("CANCELLED");

        /// <summary>
        /// Constant EXPIRED for DelegationStatus
        /// </summary>
        public static readonly DelegationStatus EXPIRED = new DelegationStatus("EXPIRED");

        /// <summary>
        /// Constant REJECTED for DelegationStatus
        /// </summary>
        public static readonly DelegationStatus REJECTED = new DelegationStatus("REJECTED");

        /// <summary>
        /// Constant REQUESTED for DelegationStatus
        /// </summary>
        public static readonly DelegationStatus REQUESTED = new DelegationStatus("REQUESTED");

        /// <summary>
        /// Constant REQUEST_EXPIRED for DelegationStatus
        /// </summary>
        public static readonly DelegationStatus REQUEST_EXPIRED = new DelegationStatus("REQUEST_EXPIRED");

        /// <summary>
        /// Constant REVOKED for DelegationStatus
        /// </summary>
        public static readonly DelegationStatus REVOKED = new DelegationStatus("REVOKED");

        /// <summary>
        /// Constant SUSPENDED for DelegationStatus
        /// </summary>
        public static readonly DelegationStatus SUSPENDED = new DelegationStatus("SUSPENDED");

        /// <summary>
        /// Constructs a custom DelegationStatus for a value not among the defined constants.
        /// </summary>
        public DelegationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DelegationStatus FindValue(string value)
        {
            return FindValue<DelegationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DelegationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FilterComparison.
    /// </summary>
    public class FilterComparison : ConstantClass
    {
        /// <summary>
        /// Constant CONTAINS for FilterComparison
        /// </summary>
        public static readonly FilterComparison CONTAINS = new FilterComparison("CONTAINS");

        /// <summary>
        /// Constant EQUALS for FilterComparison
        /// </summary>
        public static readonly FilterComparison EQUALS = new FilterComparison("EQUALS");

        /// <summary>
        /// Constructs a custom FilterComparison for a value not among the defined constants.
        /// </summary>
        public FilterComparison(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FilterComparison FindValue(string value)
        {
            return FindValue<FilterComparison>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FilterComparison(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GrantStatus.
    /// </summary>
    public class GrantStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for GrantStatus
        /// </summary>
        public static readonly GrantStatus ACTIVE = new GrantStatus("ACTIVE");

        /// <summary>
        /// Constant FAILED for GrantStatus
        /// </summary>
        public static readonly GrantStatus FAILED = new GrantStatus("FAILED");

        /// <summary>
        /// Constant INACTIVE for GrantStatus
        /// </summary>
        public static readonly GrantStatus INACTIVE = new GrantStatus("INACTIVE");

        /// <summary>
        /// Constant REVOKED for GrantStatus
        /// </summary>
        public static readonly GrantStatus REVOKED = new GrantStatus("REVOKED");

        /// <summary>
        /// Constant SUSPENDED for GrantStatus
        /// </summary>
        public static readonly GrantStatus SUSPENDED = new GrantStatus("SUSPENDED");

        /// <summary>
        /// Constructs a custom GrantStatus for a value not among the defined constants.
        /// </summary>
        public GrantStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GrantStatus FindValue(string value)
        {
            return FindValue<GrantStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GrantStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GrantType.
    /// </summary>
    public class GrantType : ConstantClass
    {
        /// <summary>
        /// Constant DELEGATION_AND_ACCESS for GrantType
        /// </summary>
        public static readonly GrantType DELEGATION_AND_ACCESS = new GrantType("DELEGATION_AND_ACCESS");

        /// <summary>
        /// Constant DELEGATION_ONLY for GrantType
        /// </summary>
        public static readonly GrantType DELEGATION_ONLY = new GrantType("DELEGATION_ONLY");

        /// <summary>
        /// Constructs a custom GrantType for a value not among the defined constants.
        /// </summary>
        public GrantType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GrantType FindValue(string value)
        {
            return FindValue<GrantType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GrantType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OwnerType.
    /// </summary>
    public class OwnerType : ConstantClass
    {
        /// <summary>
        /// Constant AWS_MANAGED for OwnerType
        /// </summary>
        public static readonly OwnerType AWS_MANAGED = new OwnerType("AWS_MANAGED");

        /// <summary>
        /// Constant SERVICE_PROVIDER for OwnerType
        /// </summary>
        public static readonly OwnerType SERVICE_PROVIDER = new OwnerType("SERVICE_PROVIDER");

        /// <summary>
        /// Constructs a custom OwnerType for a value not among the defined constants.
        /// </summary>
        public OwnerType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OwnerType FindValue(string value)
        {
            return FindValue<OwnerType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OwnerType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ParameterSource.
    /// </summary>
    public class ParameterSource : ConstantClass
    {
        /// <summary>
        /// Constant SERVICE_PROVIDER for ParameterSource
        /// </summary>
        public static readonly ParameterSource SERVICE_PROVIDER = new ParameterSource("SERVICE_PROVIDER");

        /// <summary>
        /// Constructs a custom ParameterSource for a value not among the defined constants.
        /// </summary>
        public ParameterSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ParameterSource FindValue(string value)
        {
            return FindValue<ParameterSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ParameterSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ParameterType.
    /// </summary>
    public class ParameterType : ConstantClass
    {
        /// <summary>
        /// Constant BOOLEAN for ParameterType
        /// </summary>
        public static readonly ParameterType BOOLEAN = new ParameterType("BOOLEAN");

        /// <summary>
        /// Constant NUMBER for ParameterType
        /// </summary>
        public static readonly ParameterType NUMBER = new ParameterType("NUMBER");

        /// <summary>
        /// Constant STRING for ParameterType
        /// </summary>
        public static readonly ParameterType STRING = new ParameterType("STRING");

        /// <summary>
        /// Constructs a custom ParameterType for a value not among the defined constants.
        /// </summary>
        public ParameterType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ParameterType FindValue(string value)
        {
            return FindValue<ParameterType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ParameterType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RenewalStatus.
    /// </summary>
    public class RenewalStatus : ConstantClass
    {
        /// <summary>
        /// Constant PENDING_RENEWAL for RenewalStatus
        /// </summary>
        public static readonly RenewalStatus PENDING_RENEWAL = new RenewalStatus("PENDING_RENEWAL");

        /// <summary>
        /// Constant RENEWAL_REJECTED for RenewalStatus
        /// </summary>
        public static readonly RenewalStatus RENEWAL_REJECTED = new RenewalStatus("RENEWAL_REJECTED");

        /// <summary>
        /// Constant RENEWAL_REQUEST_EXPIRED for RenewalStatus
        /// </summary>
        public static readonly RenewalStatus RENEWAL_REQUEST_EXPIRED = new RenewalStatus("RENEWAL_REQUEST_EXPIRED");

        /// <summary>
        /// Constant RENEWED for RenewalStatus
        /// </summary>
        public static readonly RenewalStatus RENEWED = new RenewalStatus("RENEWED");

        /// <summary>
        /// Constructs a custom RenewalStatus for a value not among the defined constants.
        /// </summary>
        public RenewalStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RenewalStatus FindValue(string value)
        {
            return FindValue<RenewalStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RenewalStatus(string value)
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
        /// Constant ACCESS_GROUP for ResourceType
        /// </summary>
        public static readonly ResourceType ACCESS_GROUP = new ResourceType("ACCESS_GROUP");

        /// <summary>
        /// Constant CAPABILITY for ResourceType
        /// </summary>
        public static readonly ResourceType CAPABILITY = new ResourceType("CAPABILITY");

        /// <summary>
        /// Constant CAPABILITY_GRANT for ResourceType
        /// </summary>
        public static readonly ResourceType CAPABILITY_GRANT = new ResourceType("CAPABILITY_GRANT");

        /// <summary>
        /// Constant CAPABILITY_GRANT_ASSOCIATION for ResourceType
        /// </summary>
        public static readonly ResourceType CAPABILITY_GRANT_ASSOCIATION = new ResourceType("CAPABILITY_GRANT_ASSOCIATION");

        /// <summary>
        /// Constant DELEGATION for ResourceType
        /// </summary>
        public static readonly ResourceType DELEGATION = new ResourceType("DELEGATION");

        /// <summary>
        /// Constant LINKED_ACCOUNT for ResourceType
        /// </summary>
        public static readonly ResourceType LINKED_ACCOUNT = new ResourceType("LINKED_ACCOUNT");

        /// <summary>
        /// Constant PACKAGE for ResourceType
        /// </summary>
        public static readonly ResourceType PACKAGE = new ResourceType("PACKAGE");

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
}
