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

namespace Amazon.CertificateManager
{
    /// <summary>
    /// Constants used for properties of type AccountScopeMode.
    /// </summary>
    public class AccountScopeMode : ConstantClass
    {
        /// <summary>
        /// Constant ALL_ACCOUNTS for AccountScopeMode
        /// </summary>
        public static readonly AccountScopeMode ALL_ACCOUNTS = new AccountScopeMode("ALL_ACCOUNTS");

        /// <summary>
        /// Constant EXCLUDE for AccountScopeMode
        /// </summary>
        public static readonly AccountScopeMode EXCLUDE = new AccountScopeMode("EXCLUDE");

        /// <summary>
        /// Constant INCLUDE for AccountScopeMode
        /// </summary>
        public static readonly AccountScopeMode INCLUDE = new AccountScopeMode("INCLUDE");

        /// <summary>
        /// Constructs a custom AccountScopeMode for a value not among the defined constants.
        /// </summary>
        public AccountScopeMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccountScopeMode FindValue(string value)
        {
            return FindValue<AccountScopeMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccountScopeMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmCertificateArnMatch.
    /// </summary>
    public class AcmCertificateArnMatch : ConstantClass
    {
        /// <summary>
        /// Constant ANY for AcmCertificateArnMatch
        /// </summary>
        public static readonly AcmCertificateArnMatch ANY = new AcmCertificateArnMatch("ANY");

        /// <summary>
        /// Constant CURRENT for AcmCertificateArnMatch
        /// </summary>
        public static readonly AcmCertificateArnMatch CURRENT = new AcmCertificateArnMatch("CURRENT");

        /// <summary>
        /// Constructs a custom AcmCertificateArnMatch for a value not among the defined constants.
        /// </summary>
        public AcmCertificateArnMatch(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmCertificateArnMatch FindValue(string value)
        {
            return FindValue<AcmCertificateArnMatch>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmCertificateArnMatch(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmCertificateExport.
    /// </summary>
    public class AcmCertificateExport : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for AcmCertificateExport
        /// </summary>
        public static readonly AcmCertificateExport DISABLED = new AcmCertificateExport("DISABLED");

        /// <summary>
        /// Constant ENABLED for AcmCertificateExport
        /// </summary>
        public static readonly AcmCertificateExport ENABLED = new AcmCertificateExport("ENABLED");

        /// <summary>
        /// Constructs a custom AcmCertificateExport for a value not among the defined constants.
        /// </summary>
        public AcmCertificateExport(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmCertificateExport FindValue(string value)
        {
            return FindValue<AcmCertificateExport>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmCertificateExport(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmCertificateKeyPairOrigin.
    /// </summary>
    public class AcmCertificateKeyPairOrigin : ConstantClass
    {
        /// <summary>
        /// Constant ACME for AcmCertificateKeyPairOrigin
        /// </summary>
        public static readonly AcmCertificateKeyPairOrigin ACME = new AcmCertificateKeyPairOrigin("ACME");

        /// <summary>
        /// Constant AWS_MANAGED for AcmCertificateKeyPairOrigin
        /// </summary>
        public static readonly AcmCertificateKeyPairOrigin AWS_MANAGED = new AcmCertificateKeyPairOrigin("AWS_MANAGED");

        /// <summary>
        /// Constant CUSTOMER_PROVIDED for AcmCertificateKeyPairOrigin
        /// </summary>
        public static readonly AcmCertificateKeyPairOrigin CUSTOMER_PROVIDED = new AcmCertificateKeyPairOrigin("CUSTOMER_PROVIDED");

        /// <summary>
        /// Constructs a custom AcmCertificateKeyPairOrigin for a value not among the defined constants.
        /// </summary>
        public AcmCertificateKeyPairOrigin(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmCertificateKeyPairOrigin FindValue(string value)
        {
            return FindValue<AcmCertificateKeyPairOrigin>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmCertificateKeyPairOrigin(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmCertificateManagedBy.
    /// </summary>
    public class AcmCertificateManagedBy : ConstantClass
    {
        /// <summary>
        /// Constant CLOUDFRONT for AcmCertificateManagedBy
        /// </summary>
        public static readonly AcmCertificateManagedBy CLOUDFRONT = new AcmCertificateManagedBy("CLOUDFRONT");

        /// <summary>
        /// Constructs a custom AcmCertificateManagedBy for a value not among the defined constants.
        /// </summary>
        public AcmCertificateManagedBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmCertificateManagedBy FindValue(string value)
        {
            return FindValue<AcmCertificateManagedBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmCertificateManagedBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmCertificateStatus.
    /// </summary>
    public class AcmCertificateStatus : ConstantClass
    {
        /// <summary>
        /// Constant EXPIRED for AcmCertificateStatus
        /// </summary>
        public static readonly AcmCertificateStatus EXPIRED = new AcmCertificateStatus("EXPIRED");

        /// <summary>
        /// Constant FAILED for AcmCertificateStatus
        /// </summary>
        public static readonly AcmCertificateStatus FAILED = new AcmCertificateStatus("FAILED");

        /// <summary>
        /// Constant INACTIVE for AcmCertificateStatus
        /// </summary>
        public static readonly AcmCertificateStatus INACTIVE = new AcmCertificateStatus("INACTIVE");

        /// <summary>
        /// Constant ISSUED for AcmCertificateStatus
        /// </summary>
        public static readonly AcmCertificateStatus ISSUED = new AcmCertificateStatus("ISSUED");

        /// <summary>
        /// Constant PENDING_VALIDATION for AcmCertificateStatus
        /// </summary>
        public static readonly AcmCertificateStatus PENDING_VALIDATION = new AcmCertificateStatus("PENDING_VALIDATION");

        /// <summary>
        /// Constant REVOKED for AcmCertificateStatus
        /// </summary>
        public static readonly AcmCertificateStatus REVOKED = new AcmCertificateStatus("REVOKED");

        /// <summary>
        /// Constant VALIDATION_TIMED_OUT for AcmCertificateStatus
        /// </summary>
        public static readonly AcmCertificateStatus VALIDATION_TIMED_OUT = new AcmCertificateStatus("VALIDATION_TIMED_OUT");

        /// <summary>
        /// Constructs a custom AcmCertificateStatus for a value not among the defined constants.
        /// </summary>
        public AcmCertificateStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmCertificateStatus FindValue(string value)
        {
            return FindValue<AcmCertificateStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmCertificateStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmCertificateType.
    /// </summary>
    public class AcmCertificateType : ConstantClass
    {
        /// <summary>
        /// Constant AMAZON_ISSUED for AcmCertificateType
        /// </summary>
        public static readonly AcmCertificateType AMAZON_ISSUED = new AcmCertificateType("AMAZON_ISSUED");

        /// <summary>
        /// Constant IMPORTED for AcmCertificateType
        /// </summary>
        public static readonly AcmCertificateType IMPORTED = new AcmCertificateType("IMPORTED");

        /// <summary>
        /// Constant PRIVATE for AcmCertificateType
        /// </summary>
        public static readonly AcmCertificateType PRIVATE = new AcmCertificateType("PRIVATE");

        /// <summary>
        /// Constructs a custom AcmCertificateType for a value not among the defined constants.
        /// </summary>
        public AcmCertificateType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmCertificateType FindValue(string value)
        {
            return FindValue<AcmCertificateType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmCertificateType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmFailureReason.
    /// </summary>
    public class AcmFailureReason : ConstantClass
    {
        /// <summary>
        /// Constant ADDITIONAL_VERIFICATION_REQUIRED for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason ADDITIONAL_VERIFICATION_REQUIRED = new AcmFailureReason("ADDITIONAL_VERIFICATION_REQUIRED");

        /// <summary>
        /// Constant CAA_ERROR for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason CAA_ERROR = new AcmFailureReason("CAA_ERROR");

        /// <summary>
        /// Constant DOMAIN_NOT_ALLOWED for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason DOMAIN_NOT_ALLOWED = new AcmFailureReason("DOMAIN_NOT_ALLOWED");

        /// <summary>
        /// Constant DOMAIN_VALIDATION_DENIED for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason DOMAIN_VALIDATION_DENIED = new AcmFailureReason("DOMAIN_VALIDATION_DENIED");

        /// <summary>
        /// Constant INVALID_PUBLIC_DOMAIN for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason INVALID_PUBLIC_DOMAIN = new AcmFailureReason("INVALID_PUBLIC_DOMAIN");

        /// <summary>
        /// Constant NO_AVAILABLE_CONTACTS for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason NO_AVAILABLE_CONTACTS = new AcmFailureReason("NO_AVAILABLE_CONTACTS");

        /// <summary>
        /// Constant OTHER for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason OTHER = new AcmFailureReason("OTHER");

        /// <summary>
        /// Constant PCA_ACCESS_DENIED for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason PCA_ACCESS_DENIED = new AcmFailureReason("PCA_ACCESS_DENIED");

        /// <summary>
        /// Constant PCA_INVALID_ARGS for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason PCA_INVALID_ARGS = new AcmFailureReason("PCA_INVALID_ARGS");

        /// <summary>
        /// Constant PCA_INVALID_ARN for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason PCA_INVALID_ARN = new AcmFailureReason("PCA_INVALID_ARN");

        /// <summary>
        /// Constant PCA_INVALID_DURATION for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason PCA_INVALID_DURATION = new AcmFailureReason("PCA_INVALID_DURATION");

        /// <summary>
        /// Constant PCA_INVALID_STATE for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason PCA_INVALID_STATE = new AcmFailureReason("PCA_INVALID_STATE");

        /// <summary>
        /// Constant PCA_LIMIT_EXCEEDED for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason PCA_LIMIT_EXCEEDED = new AcmFailureReason("PCA_LIMIT_EXCEEDED");

        /// <summary>
        /// Constant PCA_NAME_CONSTRAINTS_VALIDATION for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason PCA_NAME_CONSTRAINTS_VALIDATION = new AcmFailureReason("PCA_NAME_CONSTRAINTS_VALIDATION");

        /// <summary>
        /// Constant PCA_REQUEST_FAILED for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason PCA_REQUEST_FAILED = new AcmFailureReason("PCA_REQUEST_FAILED");

        /// <summary>
        /// Constant PCA_RESOURCE_NOT_FOUND for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason PCA_RESOURCE_NOT_FOUND = new AcmFailureReason("PCA_RESOURCE_NOT_FOUND");

        /// <summary>
        /// Constant SLR_NOT_FOUND for AcmFailureReason
        /// </summary>
        public static readonly AcmFailureReason SLR_NOT_FOUND = new AcmFailureReason("SLR_NOT_FOUND");

        /// <summary>
        /// Constructs a custom AcmFailureReason for a value not among the defined constants.
        /// </summary>
        public AcmFailureReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmFailureReason FindValue(string value)
        {
            return FindValue<AcmFailureReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmFailureReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmMetadataCertificateExport.
    /// </summary>
    public class AcmMetadataCertificateExport : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for AcmMetadataCertificateExport
        /// </summary>
        public static readonly AcmMetadataCertificateExport DISABLED = new AcmMetadataCertificateExport("DISABLED");

        /// <summary>
        /// Constant ENABLED for AcmMetadataCertificateExport
        /// </summary>
        public static readonly AcmMetadataCertificateExport ENABLED = new AcmMetadataCertificateExport("ENABLED");

        /// <summary>
        /// Constructs a custom AcmMetadataCertificateExport for a value not among the defined constants.
        /// </summary>
        public AcmMetadataCertificateExport(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmMetadataCertificateExport FindValue(string value)
        {
            return FindValue<AcmMetadataCertificateExport>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmMetadataCertificateExport(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmMetadataRevocationReason.
    /// </summary>
    public class AcmMetadataRevocationReason : ConstantClass
    {
        /// <summary>
        /// Constant AFFILIATION_CHANGED for AcmMetadataRevocationReason
        /// </summary>
        public static readonly AcmMetadataRevocationReason AFFILIATION_CHANGED = new AcmMetadataRevocationReason("AFFILIATION_CHANGED");

        /// <summary>
        /// Constant A_A_COMPROMISE for AcmMetadataRevocationReason
        /// </summary>
        public static readonly AcmMetadataRevocationReason A_A_COMPROMISE = new AcmMetadataRevocationReason("A_A_COMPROMISE");

        /// <summary>
        /// Constant CA_COMPROMISE for AcmMetadataRevocationReason
        /// </summary>
        public static readonly AcmMetadataRevocationReason CA_COMPROMISE = new AcmMetadataRevocationReason("CA_COMPROMISE");

        /// <summary>
        /// Constant CERTIFICATE_HOLD for AcmMetadataRevocationReason
        /// </summary>
        public static readonly AcmMetadataRevocationReason CERTIFICATE_HOLD = new AcmMetadataRevocationReason("CERTIFICATE_HOLD");

        /// <summary>
        /// Constant CESSATION_OF_OPERATION for AcmMetadataRevocationReason
        /// </summary>
        public static readonly AcmMetadataRevocationReason CESSATION_OF_OPERATION = new AcmMetadataRevocationReason("CESSATION_OF_OPERATION");

        /// <summary>
        /// Constant KEY_COMPROMISE for AcmMetadataRevocationReason
        /// </summary>
        public static readonly AcmMetadataRevocationReason KEY_COMPROMISE = new AcmMetadataRevocationReason("KEY_COMPROMISE");

        /// <summary>
        /// Constant PRIVILEGE_WITHDRAWN for AcmMetadataRevocationReason
        /// </summary>
        public static readonly AcmMetadataRevocationReason PRIVILEGE_WITHDRAWN = new AcmMetadataRevocationReason("PRIVILEGE_WITHDRAWN");

        /// <summary>
        /// Constant REMOVE_FROM_CRL for AcmMetadataRevocationReason
        /// </summary>
        public static readonly AcmMetadataRevocationReason REMOVE_FROM_CRL = new AcmMetadataRevocationReason("REMOVE_FROM_CRL");

        /// <summary>
        /// Constant SUPERCEDED for AcmMetadataRevocationReason
        /// </summary>
        public static readonly AcmMetadataRevocationReason SUPERCEDED = new AcmMetadataRevocationReason("SUPERCEDED");

        /// <summary>
        /// Constant SUPERSEDED for AcmMetadataRevocationReason
        /// </summary>
        public static readonly AcmMetadataRevocationReason SUPERSEDED = new AcmMetadataRevocationReason("SUPERSEDED");

        /// <summary>
        /// Constant UNSPECIFIED for AcmMetadataRevocationReason
        /// </summary>
        public static readonly AcmMetadataRevocationReason UNSPECIFIED = new AcmMetadataRevocationReason("UNSPECIFIED");

        /// <summary>
        /// Constructs a custom AcmMetadataRevocationReason for a value not among the defined constants.
        /// </summary>
        public AcmMetadataRevocationReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmMetadataRevocationReason FindValue(string value)
        {
            return FindValue<AcmMetadataRevocationReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmMetadataRevocationReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmMetadataValidationMethod.
    /// </summary>
    public class AcmMetadataValidationMethod : ConstantClass
    {
        /// <summary>
        /// Constant DNS for AcmMetadataValidationMethod
        /// </summary>
        public static readonly AcmMetadataValidationMethod DNS = new AcmMetadataValidationMethod("DNS");

        /// <summary>
        /// Constant EMAIL for AcmMetadataValidationMethod
        /// </summary>
        public static readonly AcmMetadataValidationMethod EMAIL = new AcmMetadataValidationMethod("EMAIL");

        /// <summary>
        /// Constant HTTP for AcmMetadataValidationMethod
        /// </summary>
        public static readonly AcmMetadataValidationMethod HTTP = new AcmMetadataValidationMethod("HTTP");

        /// <summary>
        /// Constructs a custom AcmMetadataValidationMethod for a value not among the defined constants.
        /// </summary>
        public AcmMetadataValidationMethod(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmMetadataValidationMethod FindValue(string value)
        {
            return FindValue<AcmMetadataValidationMethod>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmMetadataValidationMethod(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmRenewalEligibility.
    /// </summary>
    public class AcmRenewalEligibility : ConstantClass
    {
        /// <summary>
        /// Constant ELIGIBLE for AcmRenewalEligibility
        /// </summary>
        public static readonly AcmRenewalEligibility ELIGIBLE = new AcmRenewalEligibility("ELIGIBLE");

        /// <summary>
        /// Constant INELIGIBLE for AcmRenewalEligibility
        /// </summary>
        public static readonly AcmRenewalEligibility INELIGIBLE = new AcmRenewalEligibility("INELIGIBLE");

        /// <summary>
        /// Constructs a custom AcmRenewalEligibility for a value not among the defined constants.
        /// </summary>
        public AcmRenewalEligibility(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmRenewalEligibility FindValue(string value)
        {
            return FindValue<AcmRenewalEligibility>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmRenewalEligibility(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmRenewalStatus.
    /// </summary>
    public class AcmRenewalStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for AcmRenewalStatus
        /// </summary>
        public static readonly AcmRenewalStatus FAILED = new AcmRenewalStatus("FAILED");

        /// <summary>
        /// Constant PENDING_AUTO_RENEWAL for AcmRenewalStatus
        /// </summary>
        public static readonly AcmRenewalStatus PENDING_AUTO_RENEWAL = new AcmRenewalStatus("PENDING_AUTO_RENEWAL");

        /// <summary>
        /// Constant PENDING_VALIDATION for AcmRenewalStatus
        /// </summary>
        public static readonly AcmRenewalStatus PENDING_VALIDATION = new AcmRenewalStatus("PENDING_VALIDATION");

        /// <summary>
        /// Constant SUCCESS for AcmRenewalStatus
        /// </summary>
        public static readonly AcmRenewalStatus SUCCESS = new AcmRenewalStatus("SUCCESS");

        /// <summary>
        /// Constructs a custom AcmRenewalStatus for a value not among the defined constants.
        /// </summary>
        public AcmRenewalStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmRenewalStatus FindValue(string value)
        {
            return FindValue<AcmRenewalStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmRenewalStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmRevocationReason.
    /// </summary>
    public class AcmRevocationReason : ConstantClass
    {
        /// <summary>
        /// Constant AFFILIATION_CHANGED for AcmRevocationReason
        /// </summary>
        public static readonly AcmRevocationReason AFFILIATION_CHANGED = new AcmRevocationReason("AFFILIATION_CHANGED");

        /// <summary>
        /// Constant A_A_COMPROMISE for AcmRevocationReason
        /// </summary>
        public static readonly AcmRevocationReason A_A_COMPROMISE = new AcmRevocationReason("A_A_COMPROMISE");

        /// <summary>
        /// Constant CA_COMPROMISE for AcmRevocationReason
        /// </summary>
        public static readonly AcmRevocationReason CA_COMPROMISE = new AcmRevocationReason("CA_COMPROMISE");

        /// <summary>
        /// Constant CERTIFICATE_HOLD for AcmRevocationReason
        /// </summary>
        public static readonly AcmRevocationReason CERTIFICATE_HOLD = new AcmRevocationReason("CERTIFICATE_HOLD");

        /// <summary>
        /// Constant CESSATION_OF_OPERATION for AcmRevocationReason
        /// </summary>
        public static readonly AcmRevocationReason CESSATION_OF_OPERATION = new AcmRevocationReason("CESSATION_OF_OPERATION");

        /// <summary>
        /// Constant KEY_COMPROMISE for AcmRevocationReason
        /// </summary>
        public static readonly AcmRevocationReason KEY_COMPROMISE = new AcmRevocationReason("KEY_COMPROMISE");

        /// <summary>
        /// Constant PRIVILEGE_WITHDRAWN for AcmRevocationReason
        /// </summary>
        public static readonly AcmRevocationReason PRIVILEGE_WITHDRAWN = new AcmRevocationReason("PRIVILEGE_WITHDRAWN");

        /// <summary>
        /// Constant REMOVE_FROM_CRL for AcmRevocationReason
        /// </summary>
        public static readonly AcmRevocationReason REMOVE_FROM_CRL = new AcmRevocationReason("REMOVE_FROM_CRL");

        /// <summary>
        /// Constant SUPERCEDED for AcmRevocationReason
        /// </summary>
        public static readonly AcmRevocationReason SUPERCEDED = new AcmRevocationReason("SUPERCEDED");

        /// <summary>
        /// Constant SUPERSEDED for AcmRevocationReason
        /// </summary>
        public static readonly AcmRevocationReason SUPERSEDED = new AcmRevocationReason("SUPERSEDED");

        /// <summary>
        /// Constant UNSPECIFIED for AcmRevocationReason
        /// </summary>
        public static readonly AcmRevocationReason UNSPECIFIED = new AcmRevocationReason("UNSPECIFIED");

        /// <summary>
        /// Constructs a custom AcmRevocationReason for a value not among the defined constants.
        /// </summary>
        public AcmRevocationReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmRevocationReason FindValue(string value)
        {
            return FindValue<AcmRevocationReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmRevocationReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmUpdateStatus.
    /// </summary>
    public class AcmUpdateStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for AcmUpdateStatus
        /// </summary>
        public static readonly AcmUpdateStatus FAILED = new AcmUpdateStatus("FAILED");

        /// <summary>
        /// Constant PENDING_DOMAIN_VALIDATION for AcmUpdateStatus
        /// </summary>
        public static readonly AcmUpdateStatus PENDING_DOMAIN_VALIDATION = new AcmUpdateStatus("PENDING_DOMAIN_VALIDATION");

        /// <summary>
        /// Constant SUCCESS for AcmUpdateStatus
        /// </summary>
        public static readonly AcmUpdateStatus SUCCESS = new AcmUpdateStatus("SUCCESS");

        /// <summary>
        /// Constructs a custom AcmUpdateStatus for a value not among the defined constants.
        /// </summary>
        public AcmUpdateStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmUpdateStatus FindValue(string value)
        {
            return FindValue<AcmUpdateStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmUpdateStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmUpdateType.
    /// </summary>
    public class AcmUpdateType : ConstantClass
    {
        /// <summary>
        /// Constant DOMAIN_VALIDATION_METHOD for AcmUpdateType
        /// </summary>
        public static readonly AcmUpdateType DOMAIN_VALIDATION_METHOD = new AcmUpdateType("DOMAIN_VALIDATION_METHOD");

        /// <summary>
        /// Constructs a custom AcmUpdateType for a value not among the defined constants.
        /// </summary>
        public AcmUpdateType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmUpdateType FindValue(string value)
        {
            return FindValue<AcmUpdateType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmUpdateType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmValidationMethod.
    /// </summary>
    public class AcmValidationMethod : ConstantClass
    {
        /// <summary>
        /// Constant DNS for AcmValidationMethod
        /// </summary>
        public static readonly AcmValidationMethod DNS = new AcmValidationMethod("DNS");

        /// <summary>
        /// Constant EMAIL for AcmValidationMethod
        /// </summary>
        public static readonly AcmValidationMethod EMAIL = new AcmValidationMethod("EMAIL");

        /// <summary>
        /// Constant HTTP for AcmValidationMethod
        /// </summary>
        public static readonly AcmValidationMethod HTTP = new AcmValidationMethod("HTTP");

        /// <summary>
        /// Constructs a custom AcmValidationMethod for a value not among the defined constants.
        /// </summary>
        public AcmValidationMethod(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmValidationMethod FindValue(string value)
        {
            return FindValue<AcmValidationMethod>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmValidationMethod(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmeAccountStatus.
    /// </summary>
    public class AcmeAccountStatus : ConstantClass
    {
        /// <summary>
        /// Constant DEACTIVATED for AcmeAccountStatus
        /// </summary>
        public static readonly AcmeAccountStatus DEACTIVATED = new AcmeAccountStatus("DEACTIVATED");

        /// <summary>
        /// Constant REVOKED for AcmeAccountStatus
        /// </summary>
        public static readonly AcmeAccountStatus REVOKED = new AcmeAccountStatus("REVOKED");

        /// <summary>
        /// Constant VALID for AcmeAccountStatus
        /// </summary>
        public static readonly AcmeAccountStatus VALID = new AcmeAccountStatus("VALID");

        /// <summary>
        /// Constructs a custom AcmeAccountStatus for a value not among the defined constants.
        /// </summary>
        public AcmeAccountStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmeAccountStatus FindValue(string value)
        {
            return FindValue<AcmeAccountStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmeAccountStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmeAuthorizationBehavior.
    /// </summary>
    public class AcmeAuthorizationBehavior : ConstantClass
    {
        /// <summary>
        /// Constant PRE_APPROVED for AcmeAuthorizationBehavior
        /// </summary>
        public static readonly AcmeAuthorizationBehavior PRE_APPROVED = new AcmeAuthorizationBehavior("PRE_APPROVED");

        /// <summary>
        /// Constructs a custom AcmeAuthorizationBehavior for a value not among the defined constants.
        /// </summary>
        public AcmeAuthorizationBehavior(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmeAuthorizationBehavior FindValue(string value)
        {
            return FindValue<AcmeAuthorizationBehavior>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmeAuthorizationBehavior(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmeContact.
    /// </summary>
    public class AcmeContact : ConstantClass
    {
        /// <summary>
        /// Constant NOT_REQUIRED for AcmeContact
        /// </summary>
        public static readonly AcmeContact NOT_REQUIRED = new AcmeContact("NOT_REQUIRED");

        /// <summary>
        /// Constant REQUIRED for AcmeContact
        /// </summary>
        public static readonly AcmeContact REQUIRED = new AcmeContact("REQUIRED");

        /// <summary>
        /// Constructs a custom AcmeContact for a value not among the defined constants.
        /// </summary>
        public AcmeContact(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmeContact FindValue(string value)
        {
            return FindValue<AcmeContact>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmeContact(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmeDomainValidationFailureReason.
    /// </summary>
    public class AcmeDomainValidationFailureReason : ConstantClass
    {
        /// <summary>
        /// Constant ACCESS_DENIED for AcmeDomainValidationFailureReason
        /// </summary>
        public static readonly AcmeDomainValidationFailureReason ACCESS_DENIED = new AcmeDomainValidationFailureReason("ACCESS_DENIED");

        /// <summary>
        /// Constant DOMAIN_MISMATCH for AcmeDomainValidationFailureReason
        /// </summary>
        public static readonly AcmeDomainValidationFailureReason DOMAIN_MISMATCH = new AcmeDomainValidationFailureReason("DOMAIN_MISMATCH");

        /// <summary>
        /// Constant DOMAIN_NOT_ALLOWED for AcmeDomainValidationFailureReason
        /// </summary>
        public static readonly AcmeDomainValidationFailureReason DOMAIN_NOT_ALLOWED = new AcmeDomainValidationFailureReason("DOMAIN_NOT_ALLOWED");

        /// <summary>
        /// Constant ENDPOINT_NOT_ACTIVE for AcmeDomainValidationFailureReason
        /// </summary>
        public static readonly AcmeDomainValidationFailureReason ENDPOINT_NOT_ACTIVE = new AcmeDomainValidationFailureReason("ENDPOINT_NOT_ACTIVE");

        /// <summary>
        /// Constant HOSTED_ZONE_NOT_FOUND for AcmeDomainValidationFailureReason
        /// </summary>
        public static readonly AcmeDomainValidationFailureReason HOSTED_ZONE_NOT_FOUND = new AcmeDomainValidationFailureReason("HOSTED_ZONE_NOT_FOUND");

        /// <summary>
        /// Constant INTERNAL_FAILURE for AcmeDomainValidationFailureReason
        /// </summary>
        public static readonly AcmeDomainValidationFailureReason INTERNAL_FAILURE = new AcmeDomainValidationFailureReason("INTERNAL_FAILURE");

        /// <summary>
        /// Constant INVALID_CHANGE_BATCH for AcmeDomainValidationFailureReason
        /// </summary>
        public static readonly AcmeDomainValidationFailureReason INVALID_CHANGE_BATCH = new AcmeDomainValidationFailureReason("INVALID_CHANGE_BATCH");

        /// <summary>
        /// Constant INVALID_PUBLIC_DOMAIN for AcmeDomainValidationFailureReason
        /// </summary>
        public static readonly AcmeDomainValidationFailureReason INVALID_PUBLIC_DOMAIN = new AcmeDomainValidationFailureReason("INVALID_PUBLIC_DOMAIN");

        /// <summary>
        /// Constant TIMED_OUT for AcmeDomainValidationFailureReason
        /// </summary>
        public static readonly AcmeDomainValidationFailureReason TIMED_OUT = new AcmeDomainValidationFailureReason("TIMED_OUT");

        /// <summary>
        /// Constructs a custom AcmeDomainValidationFailureReason for a value not among the defined constants.
        /// </summary>
        public AcmeDomainValidationFailureReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmeDomainValidationFailureReason FindValue(string value)
        {
            return FindValue<AcmeDomainValidationFailureReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmeDomainValidationFailureReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmeDomainValidationStatus.
    /// </summary>
    public class AcmeDomainValidationStatus : ConstantClass
    {
        /// <summary>
        /// Constant DELETING for AcmeDomainValidationStatus
        /// </summary>
        public static readonly AcmeDomainValidationStatus DELETING = new AcmeDomainValidationStatus("DELETING");

        /// <summary>
        /// Constant INVALID for AcmeDomainValidationStatus
        /// </summary>
        public static readonly AcmeDomainValidationStatus INVALID = new AcmeDomainValidationStatus("INVALID");

        /// <summary>
        /// Constant VALID for AcmeDomainValidationStatus
        /// </summary>
        public static readonly AcmeDomainValidationStatus VALID = new AcmeDomainValidationStatus("VALID");

        /// <summary>
        /// Constant VALIDATING for AcmeDomainValidationStatus
        /// </summary>
        public static readonly AcmeDomainValidationStatus VALIDATING = new AcmeDomainValidationStatus("VALIDATING");

        /// <summary>
        /// Constructs a custom AcmeDomainValidationStatus for a value not among the defined constants.
        /// </summary>
        public AcmeDomainValidationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmeDomainValidationStatus FindValue(string value)
        {
            return FindValue<AcmeDomainValidationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmeDomainValidationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AcmeEndpointStatus.
    /// </summary>
    public class AcmeEndpointStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for AcmeEndpointStatus
        /// </summary>
        public static readonly AcmeEndpointStatus ACTIVE = new AcmeEndpointStatus("ACTIVE");

        /// <summary>
        /// Constant CREATING for AcmeEndpointStatus
        /// </summary>
        public static readonly AcmeEndpointStatus CREATING = new AcmeEndpointStatus("CREATING");

        /// <summary>
        /// Constant DELETING for AcmeEndpointStatus
        /// </summary>
        public static readonly AcmeEndpointStatus DELETING = new AcmeEndpointStatus("DELETING");

        /// <summary>
        /// Constant FAILED for AcmeEndpointStatus
        /// </summary>
        public static readonly AcmeEndpointStatus FAILED = new AcmeEndpointStatus("FAILED");

        /// <summary>
        /// Constructs a custom AcmeEndpointStatus for a value not among the defined constants.
        /// </summary>
        public AcmeEndpointStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AcmeEndpointStatus FindValue(string value)
        {
            return FindValue<AcmeEndpointStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AcmeEndpointStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CertificateExport.
    /// </summary>
    public class CertificateExport : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for CertificateExport
        /// </summary>
        public static readonly CertificateExport DISABLED = new CertificateExport("DISABLED");

        /// <summary>
        /// Constant ENABLED for CertificateExport
        /// </summary>
        public static readonly CertificateExport ENABLED = new CertificateExport("ENABLED");

        /// <summary>
        /// Constructs a custom CertificateExport for a value not among the defined constants.
        /// </summary>
        public CertificateExport(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CertificateExport FindValue(string value)
        {
            return FindValue<CertificateExport>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CertificateExport(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CertificateHealthSeverity.
    /// </summary>
    public class CertificateHealthSeverity : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for CertificateHealthSeverity
        /// </summary>
        public static readonly CertificateHealthSeverity CRITICAL = new CertificateHealthSeverity("CRITICAL");

        /// <summary>
        /// Constant HEALTHY for CertificateHealthSeverity
        /// </summary>
        public static readonly CertificateHealthSeverity HEALTHY = new CertificateHealthSeverity("HEALTHY");

        /// <summary>
        /// Constant HIGH for CertificateHealthSeverity
        /// </summary>
        public static readonly CertificateHealthSeverity HIGH = new CertificateHealthSeverity("HIGH");

        /// <summary>
        /// Constant INFORMATIONAL for CertificateHealthSeverity
        /// </summary>
        public static readonly CertificateHealthSeverity INFORMATIONAL = new CertificateHealthSeverity("INFORMATIONAL");

        /// <summary>
        /// Constant LOW for CertificateHealthSeverity
        /// </summary>
        public static readonly CertificateHealthSeverity LOW = new CertificateHealthSeverity("LOW");

        /// <summary>
        /// Constant MEDIUM for CertificateHealthSeverity
        /// </summary>
        public static readonly CertificateHealthSeverity MEDIUM = new CertificateHealthSeverity("MEDIUM");

        /// <summary>
        /// Constant NOT_APPLICABLE for CertificateHealthSeverity
        /// </summary>
        public static readonly CertificateHealthSeverity NOT_APPLICABLE = new CertificateHealthSeverity("NOT_APPLICABLE");

        /// <summary>
        /// Constant NOT_EVALUATED for CertificateHealthSeverity
        /// </summary>
        public static readonly CertificateHealthSeverity NOT_EVALUATED = new CertificateHealthSeverity("NOT_EVALUATED");

        /// <summary>
        /// Constructs a custom CertificateHealthSeverity for a value not among the defined constants.
        /// </summary>
        public CertificateHealthSeverity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CertificateHealthSeverity FindValue(string value)
        {
            return FindValue<CertificateHealthSeverity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CertificateHealthSeverity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CertificateKeyPairOrigin.
    /// </summary>
    public class CertificateKeyPairOrigin : ConstantClass
    {
        /// <summary>
        /// Constant ACME for CertificateKeyPairOrigin
        /// </summary>
        public static readonly CertificateKeyPairOrigin ACME = new CertificateKeyPairOrigin("ACME");

        /// <summary>
        /// Constant AWS_MANAGED for CertificateKeyPairOrigin
        /// </summary>
        public static readonly CertificateKeyPairOrigin AWS_MANAGED = new CertificateKeyPairOrigin("AWS_MANAGED");

        /// <summary>
        /// Constant CUSTOMER_PROVIDED for CertificateKeyPairOrigin
        /// </summary>
        public static readonly CertificateKeyPairOrigin CUSTOMER_PROVIDED = new CertificateKeyPairOrigin("CUSTOMER_PROVIDED");

        /// <summary>
        /// Constructs a custom CertificateKeyPairOrigin for a value not among the defined constants.
        /// </summary>
        public CertificateKeyPairOrigin(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CertificateKeyPairOrigin FindValue(string value)
        {
            return FindValue<CertificateKeyPairOrigin>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CertificateKeyPairOrigin(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CertificateManagedBy.
    /// </summary>
    public class CertificateManagedBy : ConstantClass
    {
        /// <summary>
        /// Constant CLOUDFRONT for CertificateManagedBy
        /// </summary>
        public static readonly CertificateManagedBy CLOUDFRONT = new CertificateManagedBy("CLOUDFRONT");

        /// <summary>
        /// Constructs a custom CertificateManagedBy for a value not among the defined constants.
        /// </summary>
        public CertificateManagedBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CertificateManagedBy FindValue(string value)
        {
            return FindValue<CertificateManagedBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CertificateManagedBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CertificateStatus.
    /// </summary>
    public class CertificateStatus : ConstantClass
    {
        /// <summary>
        /// Constant EXPIRED for CertificateStatus
        /// </summary>
        public static readonly CertificateStatus EXPIRED = new CertificateStatus("EXPIRED");

        /// <summary>
        /// Constant FAILED for CertificateStatus
        /// </summary>
        public static readonly CertificateStatus FAILED = new CertificateStatus("FAILED");

        /// <summary>
        /// Constant INACTIVE for CertificateStatus
        /// </summary>
        public static readonly CertificateStatus INACTIVE = new CertificateStatus("INACTIVE");

        /// <summary>
        /// Constant ISSUED for CertificateStatus
        /// </summary>
        public static readonly CertificateStatus ISSUED = new CertificateStatus("ISSUED");

        /// <summary>
        /// Constant PENDING_VALIDATION for CertificateStatus
        /// </summary>
        public static readonly CertificateStatus PENDING_VALIDATION = new CertificateStatus("PENDING_VALIDATION");

        /// <summary>
        /// Constant REVOKED for CertificateStatus
        /// </summary>
        public static readonly CertificateStatus REVOKED = new CertificateStatus("REVOKED");

        /// <summary>
        /// Constant VALIDATION_TIMED_OUT for CertificateStatus
        /// </summary>
        public static readonly CertificateStatus VALIDATION_TIMED_OUT = new CertificateStatus("VALIDATION_TIMED_OUT");

        /// <summary>
        /// Constructs a custom CertificateStatus for a value not among the defined constants.
        /// </summary>
        public CertificateStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CertificateStatus FindValue(string value)
        {
            return FindValue<CertificateStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CertificateStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CertificateTransparencyLoggingPreference.
    /// </summary>
    public class CertificateTransparencyLoggingPreference : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for CertificateTransparencyLoggingPreference
        /// </summary>
        public static readonly CertificateTransparencyLoggingPreference DISABLED = new CertificateTransparencyLoggingPreference("DISABLED");

        /// <summary>
        /// Constant ENABLED for CertificateTransparencyLoggingPreference
        /// </summary>
        public static readonly CertificateTransparencyLoggingPreference ENABLED = new CertificateTransparencyLoggingPreference("ENABLED");

        /// <summary>
        /// Constructs a custom CertificateTransparencyLoggingPreference for a value not among the defined constants.
        /// </summary>
        public CertificateTransparencyLoggingPreference(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CertificateTransparencyLoggingPreference FindValue(string value)
        {
            return FindValue<CertificateTransparencyLoggingPreference>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CertificateTransparencyLoggingPreference(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CertificateType.
    /// </summary>
    public class CertificateType : ConstantClass
    {
        /// <summary>
        /// Constant AMAZON_ISSUED for CertificateType
        /// </summary>
        public static readonly CertificateType AMAZON_ISSUED = new CertificateType("AMAZON_ISSUED");

        /// <summary>
        /// Constant IMPORTED for CertificateType
        /// </summary>
        public static readonly CertificateType IMPORTED = new CertificateType("IMPORTED");

        /// <summary>
        /// Constant PRIVATE for CertificateType
        /// </summary>
        public static readonly CertificateType PRIVATE = new CertificateType("PRIVATE");

        /// <summary>
        /// Constructs a custom CertificateType for a value not among the defined constants.
        /// </summary>
        public CertificateType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CertificateType FindValue(string value)
        {
            return FindValue<CertificateType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CertificateType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CertificateUsage.
    /// </summary>
    public class CertificateUsage : ConstantClass
    {
        /// <summary>
        /// Constant CLIENT_AND_SERVER_AUTH for CertificateUsage
        /// </summary>
        public static readonly CertificateUsage CLIENT_AND_SERVER_AUTH = new CertificateUsage("CLIENT_AND_SERVER_AUTH");

        /// <summary>
        /// Constant CLIENT_AUTH_ONLY for CertificateUsage
        /// </summary>
        public static readonly CertificateUsage CLIENT_AUTH_ONLY = new CertificateUsage("CLIENT_AUTH_ONLY");

        /// <summary>
        /// Constructs a custom CertificateUsage for a value not among the defined constants.
        /// </summary>
        public CertificateUsage(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CertificateUsage FindValue(string value)
        {
            return FindValue<CertificateUsage>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CertificateUsage(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ComparisonOperator.
    /// </summary>
    public class ComparisonOperator : ConstantClass
    {
        /// <summary>
        /// Constant CONTAINS for ComparisonOperator
        /// </summary>
        public static readonly ComparisonOperator CONTAINS = new ComparisonOperator("CONTAINS");

        /// <summary>
        /// Constant EQUALS for ComparisonOperator
        /// </summary>
        public static readonly ComparisonOperator EQUALS = new ComparisonOperator("EQUALS");

        /// <summary>
        /// Constructs a custom ComparisonOperator for a value not among the defined constants.
        /// </summary>
        public ComparisonOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ComparisonOperator FindValue(string value)
        {
            return FindValue<ComparisonOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ComparisonOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DomainMatch.
    /// </summary>
    public class DomainMatch : ConstantClass
    {
        /// <summary>
        /// Constant CONTAINS for DomainMatch
        /// </summary>
        public static readonly DomainMatch CONTAINS = new DomainMatch("CONTAINS");

        /// <summary>
        /// Constant EQUALS for DomainMatch
        /// </summary>
        public static readonly DomainMatch EQUALS = new DomainMatch("EQUALS");

        /// <summary>
        /// Constant IN_DOMAIN for DomainMatch
        /// </summary>
        public static readonly DomainMatch IN_DOMAIN = new DomainMatch("IN_DOMAIN");

        /// <summary>
        /// Constructs a custom DomainMatch for a value not among the defined constants.
        /// </summary>
        public DomainMatch(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DomainMatch FindValue(string value)
        {
            return FindValue<DomainMatch>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DomainMatch(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DomainScopeOption.
    /// </summary>
    public class DomainScopeOption : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for DomainScopeOption
        /// </summary>
        public static readonly DomainScopeOption DISABLED = new DomainScopeOption("DISABLED");

        /// <summary>
        /// Constant ENABLED for DomainScopeOption
        /// </summary>
        public static readonly DomainScopeOption ENABLED = new DomainScopeOption("ENABLED");

        /// <summary>
        /// Constructs a custom DomainScopeOption for a value not among the defined constants.
        /// </summary>
        public DomainScopeOption(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DomainScopeOption FindValue(string value)
        {
            return FindValue<DomainScopeOption>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DomainScopeOption(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DomainStatus.
    /// </summary>
    public class DomainStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for DomainStatus
        /// </summary>
        public static readonly DomainStatus FAILED = new DomainStatus("FAILED");

        /// <summary>
        /// Constant PENDING_VALIDATION for DomainStatus
        /// </summary>
        public static readonly DomainStatus PENDING_VALIDATION = new DomainStatus("PENDING_VALIDATION");

        /// <summary>
        /// Constant SUCCESS for DomainStatus
        /// </summary>
        public static readonly DomainStatus SUCCESS = new DomainStatus("SUCCESS");

        /// <summary>
        /// Constructs a custom DomainStatus for a value not among the defined constants.
        /// </summary>
        public DomainStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DomainStatus FindValue(string value)
        {
            return FindValue<DomainStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DomainStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExtendedKeyUsageName.
    /// </summary>
    public class ExtendedKeyUsageName : ConstantClass
    {
        /// <summary>
        /// Constant ANY for ExtendedKeyUsageName
        /// </summary>
        public static readonly ExtendedKeyUsageName ANY = new ExtendedKeyUsageName("ANY");

        /// <summary>
        /// Constant CODE_SIGNING for ExtendedKeyUsageName
        /// </summary>
        public static readonly ExtendedKeyUsageName CODE_SIGNING = new ExtendedKeyUsageName("CODE_SIGNING");

        /// <summary>
        /// Constant CUSTOM for ExtendedKeyUsageName
        /// </summary>
        public static readonly ExtendedKeyUsageName CUSTOM = new ExtendedKeyUsageName("CUSTOM");

        /// <summary>
        /// Constant EMAIL_PROTECTION for ExtendedKeyUsageName
        /// </summary>
        public static readonly ExtendedKeyUsageName EMAIL_PROTECTION = new ExtendedKeyUsageName("EMAIL_PROTECTION");

        /// <summary>
        /// Constant IPSEC_END_SYSTEM for ExtendedKeyUsageName
        /// </summary>
        public static readonly ExtendedKeyUsageName IPSEC_END_SYSTEM = new ExtendedKeyUsageName("IPSEC_END_SYSTEM");

        /// <summary>
        /// Constant IPSEC_TUNNEL for ExtendedKeyUsageName
        /// </summary>
        public static readonly ExtendedKeyUsageName IPSEC_TUNNEL = new ExtendedKeyUsageName("IPSEC_TUNNEL");

        /// <summary>
        /// Constant IPSEC_USER for ExtendedKeyUsageName
        /// </summary>
        public static readonly ExtendedKeyUsageName IPSEC_USER = new ExtendedKeyUsageName("IPSEC_USER");

        /// <summary>
        /// Constant NONE for ExtendedKeyUsageName
        /// </summary>
        public static readonly ExtendedKeyUsageName NONE = new ExtendedKeyUsageName("NONE");

        /// <summary>
        /// Constant OCSP_SIGNING for ExtendedKeyUsageName
        /// </summary>
        public static readonly ExtendedKeyUsageName OCSP_SIGNING = new ExtendedKeyUsageName("OCSP_SIGNING");

        /// <summary>
        /// Constant TIME_STAMPING for ExtendedKeyUsageName
        /// </summary>
        public static readonly ExtendedKeyUsageName TIME_STAMPING = new ExtendedKeyUsageName("TIME_STAMPING");

        /// <summary>
        /// Constant TLS_WEB_CLIENT_AUTHENTICATION for ExtendedKeyUsageName
        /// </summary>
        public static readonly ExtendedKeyUsageName TLS_WEB_CLIENT_AUTHENTICATION = new ExtendedKeyUsageName("TLS_WEB_CLIENT_AUTHENTICATION");

        /// <summary>
        /// Constant TLS_WEB_SERVER_AUTHENTICATION for ExtendedKeyUsageName
        /// </summary>
        public static readonly ExtendedKeyUsageName TLS_WEB_SERVER_AUTHENTICATION = new ExtendedKeyUsageName("TLS_WEB_SERVER_AUTHENTICATION");

        /// <summary>
        /// Constructs a custom ExtendedKeyUsageName for a value not among the defined constants.
        /// </summary>
        public ExtendedKeyUsageName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExtendedKeyUsageName FindValue(string value)
        {
            return FindValue<ExtendedKeyUsageName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExtendedKeyUsageName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FailureReason.
    /// </summary>
    public class FailureReason : ConstantClass
    {
        /// <summary>
        /// Constant ADDITIONAL_VERIFICATION_REQUIRED for FailureReason
        /// </summary>
        public static readonly FailureReason ADDITIONAL_VERIFICATION_REQUIRED = new FailureReason("ADDITIONAL_VERIFICATION_REQUIRED");

        /// <summary>
        /// Constant CAA_ERROR for FailureReason
        /// </summary>
        public static readonly FailureReason CAA_ERROR = new FailureReason("CAA_ERROR");

        /// <summary>
        /// Constant DOMAIN_NOT_ALLOWED for FailureReason
        /// </summary>
        public static readonly FailureReason DOMAIN_NOT_ALLOWED = new FailureReason("DOMAIN_NOT_ALLOWED");

        /// <summary>
        /// Constant DOMAIN_VALIDATION_DENIED for FailureReason
        /// </summary>
        public static readonly FailureReason DOMAIN_VALIDATION_DENIED = new FailureReason("DOMAIN_VALIDATION_DENIED");

        /// <summary>
        /// Constant INVALID_PUBLIC_DOMAIN for FailureReason
        /// </summary>
        public static readonly FailureReason INVALID_PUBLIC_DOMAIN = new FailureReason("INVALID_PUBLIC_DOMAIN");

        /// <summary>
        /// Constant NO_AVAILABLE_CONTACTS for FailureReason
        /// </summary>
        public static readonly FailureReason NO_AVAILABLE_CONTACTS = new FailureReason("NO_AVAILABLE_CONTACTS");

        /// <summary>
        /// Constant OTHER for FailureReason
        /// </summary>
        public static readonly FailureReason OTHER = new FailureReason("OTHER");

        /// <summary>
        /// Constant PCA_ACCESS_DENIED for FailureReason
        /// </summary>
        public static readonly FailureReason PCA_ACCESS_DENIED = new FailureReason("PCA_ACCESS_DENIED");

        /// <summary>
        /// Constant PCA_INVALID_ARGS for FailureReason
        /// </summary>
        public static readonly FailureReason PCA_INVALID_ARGS = new FailureReason("PCA_INVALID_ARGS");

        /// <summary>
        /// Constant PCA_INVALID_ARN for FailureReason
        /// </summary>
        public static readonly FailureReason PCA_INVALID_ARN = new FailureReason("PCA_INVALID_ARN");

        /// <summary>
        /// Constant PCA_INVALID_DURATION for FailureReason
        /// </summary>
        public static readonly FailureReason PCA_INVALID_DURATION = new FailureReason("PCA_INVALID_DURATION");

        /// <summary>
        /// Constant PCA_INVALID_STATE for FailureReason
        /// </summary>
        public static readonly FailureReason PCA_INVALID_STATE = new FailureReason("PCA_INVALID_STATE");

        /// <summary>
        /// Constant PCA_LIMIT_EXCEEDED for FailureReason
        /// </summary>
        public static readonly FailureReason PCA_LIMIT_EXCEEDED = new FailureReason("PCA_LIMIT_EXCEEDED");

        /// <summary>
        /// Constant PCA_NAME_CONSTRAINTS_VALIDATION for FailureReason
        /// </summary>
        public static readonly FailureReason PCA_NAME_CONSTRAINTS_VALIDATION = new FailureReason("PCA_NAME_CONSTRAINTS_VALIDATION");

        /// <summary>
        /// Constant PCA_REQUEST_FAILED for FailureReason
        /// </summary>
        public static readonly FailureReason PCA_REQUEST_FAILED = new FailureReason("PCA_REQUEST_FAILED");

        /// <summary>
        /// Constant PCA_RESOURCE_NOT_FOUND for FailureReason
        /// </summary>
        public static readonly FailureReason PCA_RESOURCE_NOT_FOUND = new FailureReason("PCA_RESOURCE_NOT_FOUND");

        /// <summary>
        /// Constant SLR_NOT_FOUND for FailureReason
        /// </summary>
        public static readonly FailureReason SLR_NOT_FOUND = new FailureReason("SLR_NOT_FOUND");

        /// <summary>
        /// Constructs a custom FailureReason for a value not among the defined constants.
        /// </summary>
        public FailureReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FailureReason FindValue(string value)
        {
            return FindValue<FailureReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FailureReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FindingReason.
    /// </summary>
    public class FindingReason : ConstantClass
    {
        /// <summary>
        /// Constant EXPIRED_NOT_IN_USE for FindingReason
        /// </summary>
        public static readonly FindingReason EXPIRED_NOT_IN_USE = new FindingReason("EXPIRED_NOT_IN_USE");

        /// <summary>
        /// Constant NOT_IN_USE for FindingReason
        /// </summary>
        public static readonly FindingReason NOT_IN_USE = new FindingReason("NOT_IN_USE");

        /// <summary>
        /// Constant USAGE_NOT_OBSERVABLE for FindingReason
        /// </summary>
        public static readonly FindingReason USAGE_NOT_OBSERVABLE = new FindingReason("USAGE_NOT_OBSERVABLE");

        /// <summary>
        /// Constructs a custom FindingReason for a value not among the defined constants.
        /// </summary>
        public FindingReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FindingReason FindValue(string value)
        {
            return FindValue<FindingReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FindingReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FindingRuleId.
    /// </summary>
    public class FindingRuleId : ConstantClass
    {
        /// <summary>
        /// Constant ACM_RENEWAL_OVERDUE for FindingRuleId
        /// </summary>
        public static readonly FindingRuleId ACM_RENEWAL_OVERDUE = new FindingRuleId("ACM_RENEWAL_OVERDUE");

        /// <summary>
        /// Constant EXPIRED_CERTIFICATE_IN_USE for FindingRuleId
        /// </summary>
        public static readonly FindingRuleId EXPIRED_CERTIFICATE_IN_USE = new FindingRuleId("EXPIRED_CERTIFICATE_IN_USE");

        /// <summary>
        /// Constant EXPIRING_SOON for FindingRuleId
        /// </summary>
        public static readonly FindingRuleId EXPIRING_SOON = new FindingRuleId("EXPIRING_SOON");

        /// <summary>
        /// Constant NO_USAGE_EVIDENCE for FindingRuleId
        /// </summary>
        public static readonly FindingRuleId NO_USAGE_EVIDENCE = new FindingRuleId("NO_USAGE_EVIDENCE");

        /// <summary>
        /// Constant NO_VALID_CERTIFICATE for FindingRuleId
        /// </summary>
        public static readonly FindingRuleId NO_VALID_CERTIFICATE = new FindingRuleId("NO_VALID_CERTIFICATE");

        /// <summary>
        /// Constructs a custom FindingRuleId for a value not among the defined constants.
        /// </summary>
        public FindingRuleId(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FindingRuleId FindValue(string value)
        {
            return FindValue<FindingRuleId>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FindingRuleId(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FindingSeverity.
    /// </summary>
    public class FindingSeverity : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for FindingSeverity
        /// </summary>
        public static readonly FindingSeverity CRITICAL = new FindingSeverity("CRITICAL");

        /// <summary>
        /// Constant HIGH for FindingSeverity
        /// </summary>
        public static readonly FindingSeverity HIGH = new FindingSeverity("HIGH");

        /// <summary>
        /// Constant INFORMATIONAL for FindingSeverity
        /// </summary>
        public static readonly FindingSeverity INFORMATIONAL = new FindingSeverity("INFORMATIONAL");

        /// <summary>
        /// Constant LOW for FindingSeverity
        /// </summary>
        public static readonly FindingSeverity LOW = new FindingSeverity("LOW");

        /// <summary>
        /// Constant MEDIUM for FindingSeverity
        /// </summary>
        public static readonly FindingSeverity MEDIUM = new FindingSeverity("MEDIUM");

        /// <summary>
        /// Constructs a custom FindingSeverity for a value not among the defined constants.
        /// </summary>
        public FindingSeverity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FindingSeverity FindValue(string value)
        {
            return FindValue<FindingSeverity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FindingSeverity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InventoryAggregate.
    /// </summary>
    public class InventoryAggregate : ConstantClass
    {
        /// <summary>
        /// Constant EXPIRY_WINDOW for InventoryAggregate
        /// </summary>
        public static readonly InventoryAggregate EXPIRY_WINDOW = new InventoryAggregate("EXPIRY_WINDOW");

        /// <summary>
        /// Constant HIGHEST_FINDING_SEVERITY for InventoryAggregate
        /// </summary>
        public static readonly InventoryAggregate HIGHEST_FINDING_SEVERITY = new InventoryAggregate("HIGHEST_FINDING_SEVERITY");

        /// <summary>
        /// Constant IN_USE for InventoryAggregate
        /// </summary>
        public static readonly InventoryAggregate IN_USE = new InventoryAggregate("IN_USE");

        /// <summary>
        /// Constant ISSUANCE_TYPE for InventoryAggregate
        /// </summary>
        public static readonly InventoryAggregate ISSUANCE_TYPE = new InventoryAggregate("ISSUANCE_TYPE");

        /// <summary>
        /// Constant KEY_ALGORITHM for InventoryAggregate
        /// </summary>
        public static readonly InventoryAggregate KEY_ALGORITHM = new InventoryAggregate("KEY_ALGORITHM");

        /// <summary>
        /// Constant REGION for InventoryAggregate
        /// </summary>
        public static readonly InventoryAggregate REGION = new InventoryAggregate("REGION");

        /// <summary>
        /// Constructs a custom InventoryAggregate for a value not among the defined constants.
        /// </summary>
        public InventoryAggregate(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InventoryAggregate FindValue(string value)
        {
            return FindValue<InventoryAggregate>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InventoryAggregate(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InventoryAggregateStatus.
    /// </summary>
    public class InventoryAggregateStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETE for InventoryAggregateStatus
        /// </summary>
        public static readonly InventoryAggregateStatus COMPLETE = new InventoryAggregateStatus("COMPLETE");

        /// <summary>
        /// Constant FAILED for InventoryAggregateStatus
        /// </summary>
        public static readonly InventoryAggregateStatus FAILED = new InventoryAggregateStatus("FAILED");

        /// <summary>
        /// Constructs a custom InventoryAggregateStatus for a value not among the defined constants.
        /// </summary>
        public InventoryAggregateStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InventoryAggregateStatus FindValue(string value)
        {
            return FindValue<InventoryAggregateStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InventoryAggregateStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InventoryAssociationStatus.
    /// </summary>
    public class InventoryAssociationStatus : ConstantClass
    {
        /// <summary>
        /// Constant CURRENT for InventoryAssociationStatus
        /// </summary>
        public static readonly InventoryAssociationStatus CURRENT = new InventoryAssociationStatus("CURRENT");

        /// <summary>
        /// Constant REPLACED for InventoryAssociationStatus
        /// </summary>
        public static readonly InventoryAssociationStatus REPLACED = new InventoryAssociationStatus("REPLACED");

        /// <summary>
        /// Constructs a custom InventoryAssociationStatus for a value not among the defined constants.
        /// </summary>
        public InventoryAssociationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InventoryAssociationStatus FindValue(string value)
        {
            return FindValue<InventoryAssociationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InventoryAssociationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InventoryCertificateType.
    /// </summary>
    public class InventoryCertificateType : ConstantClass
    {
        /// <summary>
        /// Constant ACME for InventoryCertificateType
        /// </summary>
        public static readonly InventoryCertificateType ACME = new InventoryCertificateType("ACME");

        /// <summary>
        /// Constant IMPORTED for InventoryCertificateType
        /// </summary>
        public static readonly InventoryCertificateType IMPORTED = new InventoryCertificateType("IMPORTED");

        /// <summary>
        /// Constant OTHER for InventoryCertificateType
        /// </summary>
        public static readonly InventoryCertificateType OTHER = new InventoryCertificateType("OTHER");

        /// <summary>
        /// Constant PRIVATE_TLS for InventoryCertificateType
        /// </summary>
        public static readonly InventoryCertificateType PRIVATE_TLS = new InventoryCertificateType("PRIVATE_TLS");

        /// <summary>
        /// Constant PUBLIC_TLS for InventoryCertificateType
        /// </summary>
        public static readonly InventoryCertificateType PUBLIC_TLS = new InventoryCertificateType("PUBLIC_TLS");

        /// <summary>
        /// Constructs a custom InventoryCertificateType for a value not among the defined constants.
        /// </summary>
        public InventoryCertificateType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InventoryCertificateType FindValue(string value)
        {
            return FindValue<InventoryCertificateType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InventoryCertificateType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InventoryHighestFindingSeverityGroupBy.
    /// </summary>
    public class InventoryHighestFindingSeverityGroupBy : ConstantClass
    {
        /// <summary>
        /// Constant CERTIFICATE_TYPE for InventoryHighestFindingSeverityGroupBy
        /// </summary>
        public static readonly InventoryHighestFindingSeverityGroupBy CERTIFICATE_TYPE = new InventoryHighestFindingSeverityGroupBy("CERTIFICATE_TYPE");

        /// <summary>
        /// Constructs a custom InventoryHighestFindingSeverityGroupBy for a value not among the defined constants.
        /// </summary>
        public InventoryHighestFindingSeverityGroupBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InventoryHighestFindingSeverityGroupBy FindValue(string value)
        {
            return FindValue<InventoryHighestFindingSeverityGroupBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InventoryHighestFindingSeverityGroupBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InventoryKeyAlgorithm.
    /// </summary>
    public class InventoryKeyAlgorithm : ConstantClass
    {
        /// <summary>
        /// Constant EC_prime256v1 for InventoryKeyAlgorithm
        /// </summary>
        public static readonly InventoryKeyAlgorithm EC_prime256v1 = new InventoryKeyAlgorithm("EC_prime256v1");

        /// <summary>
        /// Constant EC_secp384r1 for InventoryKeyAlgorithm
        /// </summary>
        public static readonly InventoryKeyAlgorithm EC_secp384r1 = new InventoryKeyAlgorithm("EC_secp384r1");

        /// <summary>
        /// Constant EC_secp521r1 for InventoryKeyAlgorithm
        /// </summary>
        public static readonly InventoryKeyAlgorithm EC_secp521r1 = new InventoryKeyAlgorithm("EC_secp521r1");

        /// <summary>
        /// Constant ED25519 for InventoryKeyAlgorithm
        /// </summary>
        public static readonly InventoryKeyAlgorithm ED25519 = new InventoryKeyAlgorithm("ED25519");

        /// <summary>
        /// Constant ED448 for InventoryKeyAlgorithm
        /// </summary>
        public static readonly InventoryKeyAlgorithm ED448 = new InventoryKeyAlgorithm("ED448");

        /// <summary>
        /// Constant OTHER for InventoryKeyAlgorithm
        /// </summary>
        public static readonly InventoryKeyAlgorithm OTHER = new InventoryKeyAlgorithm("OTHER");

        /// <summary>
        /// Constant RSA_1024 for InventoryKeyAlgorithm
        /// </summary>
        public static readonly InventoryKeyAlgorithm RSA_1024 = new InventoryKeyAlgorithm("RSA_1024");

        /// <summary>
        /// Constant RSA_2048 for InventoryKeyAlgorithm
        /// </summary>
        public static readonly InventoryKeyAlgorithm RSA_2048 = new InventoryKeyAlgorithm("RSA_2048");

        /// <summary>
        /// Constant RSA_3072 for InventoryKeyAlgorithm
        /// </summary>
        public static readonly InventoryKeyAlgorithm RSA_3072 = new InventoryKeyAlgorithm("RSA_3072");

        /// <summary>
        /// Constant RSA_4096 for InventoryKeyAlgorithm
        /// </summary>
        public static readonly InventoryKeyAlgorithm RSA_4096 = new InventoryKeyAlgorithm("RSA_4096");

        /// <summary>
        /// Constructs a custom InventoryKeyAlgorithm for a value not among the defined constants.
        /// </summary>
        public InventoryKeyAlgorithm(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InventoryKeyAlgorithm FindValue(string value)
        {
            return FindValue<InventoryKeyAlgorithm>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InventoryKeyAlgorithm(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InventoryNotificationChannel.
    /// </summary>
    public class InventoryNotificationChannel : ConstantClass
    {
        /// <summary>
        /// Constant SNS for InventoryNotificationChannel
        /// </summary>
        public static readonly InventoryNotificationChannel SNS = new InventoryNotificationChannel("SNS");

        /// <summary>
        /// Constructs a custom InventoryNotificationChannel for a value not among the defined constants.
        /// </summary>
        public InventoryNotificationChannel(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InventoryNotificationChannel FindValue(string value)
        {
            return FindValue<InventoryNotificationChannel>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InventoryNotificationChannel(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InventoryNotificationDeliveryStatusCode.
    /// </summary>
    public class InventoryNotificationDeliveryStatusCode : ConstantClass
    {
        /// <summary>
        /// Constant DELIVERED for InventoryNotificationDeliveryStatusCode
        /// </summary>
        public static readonly InventoryNotificationDeliveryStatusCode DELIVERED = new InventoryNotificationDeliveryStatusCode("DELIVERED");

        /// <summary>
        /// Constant DELIVERY_FAILED for InventoryNotificationDeliveryStatusCode
        /// </summary>
        public static readonly InventoryNotificationDeliveryStatusCode DELIVERY_FAILED = new InventoryNotificationDeliveryStatusCode("DELIVERY_FAILED");

        /// <summary>
        /// Constant PENDING_VERIFICATION for InventoryNotificationDeliveryStatusCode
        /// </summary>
        public static readonly InventoryNotificationDeliveryStatusCode PENDING_VERIFICATION = new InventoryNotificationDeliveryStatusCode("PENDING_VERIFICATION");

        /// <summary>
        /// Constant VERIFICATION_FAILED for InventoryNotificationDeliveryStatusCode
        /// </summary>
        public static readonly InventoryNotificationDeliveryStatusCode VERIFICATION_FAILED = new InventoryNotificationDeliveryStatusCode("VERIFICATION_FAILED");

        /// <summary>
        /// Constant VERIFIED for InventoryNotificationDeliveryStatusCode
        /// </summary>
        public static readonly InventoryNotificationDeliveryStatusCode VERIFIED = new InventoryNotificationDeliveryStatusCode("VERIFIED");

        /// <summary>
        /// Constructs a custom InventoryNotificationDeliveryStatusCode for a value not among the defined constants.
        /// </summary>
        public InventoryNotificationDeliveryStatusCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InventoryNotificationDeliveryStatusCode FindValue(string value)
        {
            return FindValue<InventoryNotificationDeliveryStatusCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InventoryNotificationDeliveryStatusCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InventoryNotificationFrequency.
    /// </summary>
    public class InventoryNotificationFrequency : ConstantClass
    {
        /// <summary>
        /// Constant DAILY for InventoryNotificationFrequency
        /// </summary>
        public static readonly InventoryNotificationFrequency DAILY = new InventoryNotificationFrequency("DAILY");

        /// <summary>
        /// Constant ONCE for InventoryNotificationFrequency
        /// </summary>
        public static readonly InventoryNotificationFrequency ONCE = new InventoryNotificationFrequency("ONCE");

        /// <summary>
        /// Constant WEEKLY for InventoryNotificationFrequency
        /// </summary>
        public static readonly InventoryNotificationFrequency WEEKLY = new InventoryNotificationFrequency("WEEKLY");

        /// <summary>
        /// Constructs a custom InventoryNotificationFrequency for a value not among the defined constants.
        /// </summary>
        public InventoryNotificationFrequency(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InventoryNotificationFrequency FindValue(string value)
        {
            return FindValue<InventoryNotificationFrequency>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InventoryNotificationFrequency(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InventorySortOrder.
    /// </summary>
    public class InventorySortOrder : ConstantClass
    {
        /// <summary>
        /// Constant ASCENDING for InventorySortOrder
        /// </summary>
        public static readonly InventorySortOrder ASCENDING = new InventorySortOrder("ASCENDING");

        /// <summary>
        /// Constant DESCENDING for InventorySortOrder
        /// </summary>
        public static readonly InventorySortOrder DESCENDING = new InventorySortOrder("DESCENDING");

        /// <summary>
        /// Constructs a custom InventorySortOrder for a value not among the defined constants.
        /// </summary>
        public InventorySortOrder(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InventorySortOrder FindValue(string value)
        {
            return FindValue<InventorySortOrder>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InventorySortOrder(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InventoryStatus.
    /// </summary>
    public class InventoryStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for InventoryStatus
        /// </summary>
        public static readonly InventoryStatus DISABLED = new InventoryStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for InventoryStatus
        /// </summary>
        public static readonly InventoryStatus ENABLED = new InventoryStatus("ENABLED");

        /// <summary>
        /// Constructs a custom InventoryStatus for a value not among the defined constants.
        /// </summary>
        public InventoryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InventoryStatus FindValue(string value)
        {
            return FindValue<InventoryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InventoryStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InventoryTier.
    /// </summary>
    public class InventoryTier : ConstantClass
    {
        /// <summary>
        /// Constant ESSENTIALS for InventoryTier
        /// </summary>
        public static readonly InventoryTier ESSENTIALS = new InventoryTier("ESSENTIALS");

        /// <summary>
        /// Constant PRO for InventoryTier
        /// </summary>
        public static readonly InventoryTier PRO = new InventoryTier("PRO");

        /// <summary>
        /// Constructs a custom InventoryTier for a value not among the defined constants.
        /// </summary>
        public InventoryTier(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InventoryTier FindValue(string value)
        {
            return FindValue<InventoryTier>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InventoryTier(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InventoryTierStatus.
    /// </summary>
    public class InventoryTierStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for InventoryTierStatus
        /// </summary>
        public static readonly InventoryTierStatus ACTIVE = new InventoryTierStatus("ACTIVE");

        /// <summary>
        /// Constant PENDING for InventoryTierStatus
        /// </summary>
        public static readonly InventoryTierStatus PENDING = new InventoryTierStatus("PENDING");

        /// <summary>
        /// Constructs a custom InventoryTierStatus for a value not among the defined constants.
        /// </summary>
        public InventoryTierStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InventoryTierStatus FindValue(string value)
        {
            return FindValue<InventoryTierStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InventoryTierStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InventoryUsageStatus.
    /// </summary>
    public class InventoryUsageStatus : ConstantClass
    {
        /// <summary>
        /// Constant IN_USE for InventoryUsageStatus
        /// </summary>
        public static readonly InventoryUsageStatus IN_USE = new InventoryUsageStatus("IN_USE");

        /// <summary>
        /// Constant NOT_IN_USE for InventoryUsageStatus
        /// </summary>
        public static readonly InventoryUsageStatus NOT_IN_USE = new InventoryUsageStatus("NOT_IN_USE");

        /// <summary>
        /// Constructs a custom InventoryUsageStatus for a value not among the defined constants.
        /// </summary>
        public InventoryUsageStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InventoryUsageStatus FindValue(string value)
        {
            return FindValue<InventoryUsageStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InventoryUsageStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IssuanceType.
    /// </summary>
    public class IssuanceType : ConstantClass
    {
        /// <summary>
        /// Constant AMAZON_ISSUED for IssuanceType
        /// </summary>
        public static readonly IssuanceType AMAZON_ISSUED = new IssuanceType("AMAZON_ISSUED");

        /// <summary>
        /// Constant EXTERNAL for IssuanceType
        /// </summary>
        public static readonly IssuanceType EXTERNAL = new IssuanceType("EXTERNAL");

        /// <summary>
        /// Constant IMPORTED for IssuanceType
        /// </summary>
        public static readonly IssuanceType IMPORTED = new IssuanceType("IMPORTED");

        /// <summary>
        /// Constant PRIVATE_CA_DIRECT for IssuanceType
        /// </summary>
        public static readonly IssuanceType PRIVATE_CA_DIRECT = new IssuanceType("PRIVATE_CA_DIRECT");

        /// <summary>
        /// Constant PRIVATE_CA_ISSUED for IssuanceType
        /// </summary>
        public static readonly IssuanceType PRIVATE_CA_ISSUED = new IssuanceType("PRIVATE_CA_ISSUED");

        /// <summary>
        /// Constructs a custom IssuanceType for a value not among the defined constants.
        /// </summary>
        public IssuanceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IssuanceType FindValue(string value)
        {
            return FindValue<IssuanceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IssuanceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type KeyAlgorithm.
    /// </summary>
    public class KeyAlgorithm : ConstantClass
    {
        /// <summary>
        /// Constant EC_prime256v1 for KeyAlgorithm
        /// </summary>
        public static readonly KeyAlgorithm EC_prime256v1 = new KeyAlgorithm("EC_prime256v1");

        /// <summary>
        /// Constant EC_secp384r1 for KeyAlgorithm
        /// </summary>
        public static readonly KeyAlgorithm EC_secp384r1 = new KeyAlgorithm("EC_secp384r1");

        /// <summary>
        /// Constant EC_secp521r1 for KeyAlgorithm
        /// </summary>
        public static readonly KeyAlgorithm EC_secp521r1 = new KeyAlgorithm("EC_secp521r1");

        /// <summary>
        /// Constant RSA_1024 for KeyAlgorithm
        /// </summary>
        public static readonly KeyAlgorithm RSA_1024 = new KeyAlgorithm("RSA_1024");

        /// <summary>
        /// Constant RSA_2048 for KeyAlgorithm
        /// </summary>
        public static readonly KeyAlgorithm RSA_2048 = new KeyAlgorithm("RSA_2048");

        /// <summary>
        /// Constant RSA_3072 for KeyAlgorithm
        /// </summary>
        public static readonly KeyAlgorithm RSA_3072 = new KeyAlgorithm("RSA_3072");

        /// <summary>
        /// Constant RSA_4096 for KeyAlgorithm
        /// </summary>
        public static readonly KeyAlgorithm RSA_4096 = new KeyAlgorithm("RSA_4096");

        /// <summary>
        /// Constructs a custom KeyAlgorithm for a value not among the defined constants.
        /// </summary>
        public KeyAlgorithm(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static KeyAlgorithm FindValue(string value)
        {
            return FindValue<KeyAlgorithm>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator KeyAlgorithm(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type KeyUsageName.
    /// </summary>
    public class KeyUsageName : ConstantClass
    {
        /// <summary>
        /// Constant ANY for KeyUsageName
        /// </summary>
        public static readonly KeyUsageName ANY = new KeyUsageName("ANY");

        /// <summary>
        /// Constant CERTIFICATE_SIGNING for KeyUsageName
        /// </summary>
        public static readonly KeyUsageName CERTIFICATE_SIGNING = new KeyUsageName("CERTIFICATE_SIGNING");

        /// <summary>
        /// Constant CRL_SIGNING for KeyUsageName
        /// </summary>
        public static readonly KeyUsageName CRL_SIGNING = new KeyUsageName("CRL_SIGNING");

        /// <summary>
        /// Constant CUSTOM for KeyUsageName
        /// </summary>
        public static readonly KeyUsageName CUSTOM = new KeyUsageName("CUSTOM");

        /// <summary>
        /// Constant DATA_ENCIPHERMENT for KeyUsageName
        /// </summary>
        public static readonly KeyUsageName DATA_ENCIPHERMENT = new KeyUsageName("DATA_ENCIPHERMENT");

        /// <summary>
        /// Constant DECIPHER_ONLY for KeyUsageName
        /// </summary>
        public static readonly KeyUsageName DECIPHER_ONLY = new KeyUsageName("DECIPHER_ONLY");

        /// <summary>
        /// Constant DIGITAL_SIGNATURE for KeyUsageName
        /// </summary>
        public static readonly KeyUsageName DIGITAL_SIGNATURE = new KeyUsageName("DIGITAL_SIGNATURE");

        /// <summary>
        /// Constant ENCIPHER_ONLY for KeyUsageName
        /// </summary>
        public static readonly KeyUsageName ENCIPHER_ONLY = new KeyUsageName("ENCIPHER_ONLY");

        /// <summary>
        /// Constant KEY_AGREEMENT for KeyUsageName
        /// </summary>
        public static readonly KeyUsageName KEY_AGREEMENT = new KeyUsageName("KEY_AGREEMENT");

        /// <summary>
        /// Constant KEY_ENCIPHERMENT for KeyUsageName
        /// </summary>
        public static readonly KeyUsageName KEY_ENCIPHERMENT = new KeyUsageName("KEY_ENCIPHERMENT");

        /// <summary>
        /// Constant NON_REPUDIATION for KeyUsageName
        /// </summary>
        public static readonly KeyUsageName NON_REPUDIATION = new KeyUsageName("NON_REPUDIATION");

        /// <summary>
        /// Constructs a custom KeyUsageName for a value not among the defined constants.
        /// </summary>
        public KeyUsageName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static KeyUsageName FindValue(string value)
        {
            return FindValue<KeyUsageName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator KeyUsageName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LifecycleManagementStatus.
    /// </summary>
    public class LifecycleManagementStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for LifecycleManagementStatus
        /// </summary>
        public static readonly LifecycleManagementStatus DISABLED = new LifecycleManagementStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for LifecycleManagementStatus
        /// </summary>
        public static readonly LifecycleManagementStatus ENABLED = new LifecycleManagementStatus("ENABLED");

        /// <summary>
        /// Constructs a custom LifecycleManagementStatus for a value not among the defined constants.
        /// </summary>
        public LifecycleManagementStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LifecycleManagementStatus FindValue(string value)
        {
            return FindValue<LifecycleManagementStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LifecycleManagementStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MaterialType.
    /// </summary>
    public class MaterialType : ConstantClass
    {
        /// <summary>
        /// Constant X509_CERTIFICATE for MaterialType
        /// </summary>
        public static readonly MaterialType X509_CERTIFICATE = new MaterialType("X509_CERTIFICATE");

        /// <summary>
        /// Constructs a custom MaterialType for a value not among the defined constants.
        /// </summary>
        public MaterialType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MaterialType FindValue(string value)
        {
            return FindValue<MaterialType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MaterialType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrevalidationType.
    /// </summary>
    public class PrevalidationType : ConstantClass
    {
        /// <summary>
        /// Constant DNS for PrevalidationType
        /// </summary>
        public static readonly PrevalidationType DNS = new PrevalidationType("DNS");

        /// <summary>
        /// Constant DNS_PREVALIDATION for PrevalidationType
        /// </summary>
        public static readonly PrevalidationType DNS_PREVALIDATION = new PrevalidationType("DNS_PREVALIDATION");

        /// <summary>
        /// Constructs a custom PrevalidationType for a value not among the defined constants.
        /// </summary>
        public PrevalidationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrevalidationType FindValue(string value)
        {
            return FindValue<PrevalidationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrevalidationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrivateCaCertificateAuthorityRelationship.
    /// </summary>
    public class PrivateCaCertificateAuthorityRelationship : ConstantClass
    {
        /// <summary>
        /// Constant CA_CERTIFICATE for PrivateCaCertificateAuthorityRelationship
        /// </summary>
        public static readonly PrivateCaCertificateAuthorityRelationship CA_CERTIFICATE = new PrivateCaCertificateAuthorityRelationship("CA_CERTIFICATE");

        /// <summary>
        /// Constant ISSUED_BY for PrivateCaCertificateAuthorityRelationship
        /// </summary>
        public static readonly PrivateCaCertificateAuthorityRelationship ISSUED_BY = new PrivateCaCertificateAuthorityRelationship("ISSUED_BY");

        /// <summary>
        /// Constructs a custom PrivateCaCertificateAuthorityRelationship for a value not among the defined constants.
        /// </summary>
        public PrivateCaCertificateAuthorityRelationship(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrivateCaCertificateAuthorityRelationship FindValue(string value)
        {
            return FindValue<PrivateCaCertificateAuthorityRelationship>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrivateCaCertificateAuthorityRelationship(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrivateCaCertificateAuthorityStatus.
    /// </summary>
    public class PrivateCaCertificateAuthorityStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for PrivateCaCertificateAuthorityStatus
        /// </summary>
        public static readonly PrivateCaCertificateAuthorityStatus ACTIVE = new PrivateCaCertificateAuthorityStatus("ACTIVE");

        /// <summary>
        /// Constant CREATING for PrivateCaCertificateAuthorityStatus
        /// </summary>
        public static readonly PrivateCaCertificateAuthorityStatus CREATING = new PrivateCaCertificateAuthorityStatus("CREATING");

        /// <summary>
        /// Constant DELETED for PrivateCaCertificateAuthorityStatus
        /// </summary>
        public static readonly PrivateCaCertificateAuthorityStatus DELETED = new PrivateCaCertificateAuthorityStatus("DELETED");

        /// <summary>
        /// Constant DISABLED for PrivateCaCertificateAuthorityStatus
        /// </summary>
        public static readonly PrivateCaCertificateAuthorityStatus DISABLED = new PrivateCaCertificateAuthorityStatus("DISABLED");

        /// <summary>
        /// Constant EXPIRED for PrivateCaCertificateAuthorityStatus
        /// </summary>
        public static readonly PrivateCaCertificateAuthorityStatus EXPIRED = new PrivateCaCertificateAuthorityStatus("EXPIRED");

        /// <summary>
        /// Constant FAILED for PrivateCaCertificateAuthorityStatus
        /// </summary>
        public static readonly PrivateCaCertificateAuthorityStatus FAILED = new PrivateCaCertificateAuthorityStatus("FAILED");

        /// <summary>
        /// Constant PENDING_CERTIFICATE for PrivateCaCertificateAuthorityStatus
        /// </summary>
        public static readonly PrivateCaCertificateAuthorityStatus PENDING_CERTIFICATE = new PrivateCaCertificateAuthorityStatus("PENDING_CERTIFICATE");

        /// <summary>
        /// Constructs a custom PrivateCaCertificateAuthorityStatus for a value not among the defined constants.
        /// </summary>
        public PrivateCaCertificateAuthorityStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrivateCaCertificateAuthorityStatus FindValue(string value)
        {
            return FindValue<PrivateCaCertificateAuthorityStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrivateCaCertificateAuthorityStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrivateCaCertificateAuthorityType.
    /// </summary>
    public class PrivateCaCertificateAuthorityType : ConstantClass
    {
        /// <summary>
        /// Constant ROOT for PrivateCaCertificateAuthorityType
        /// </summary>
        public static readonly PrivateCaCertificateAuthorityType ROOT = new PrivateCaCertificateAuthorityType("ROOT");

        /// <summary>
        /// Constant SUBORDINATE for PrivateCaCertificateAuthorityType
        /// </summary>
        public static readonly PrivateCaCertificateAuthorityType SUBORDINATE = new PrivateCaCertificateAuthorityType("SUBORDINATE");

        /// <summary>
        /// Constructs a custom PrivateCaCertificateAuthorityType for a value not among the defined constants.
        /// </summary>
        public PrivateCaCertificateAuthorityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrivateCaCertificateAuthorityType FindValue(string value)
        {
            return FindValue<PrivateCaCertificateAuthorityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrivateCaCertificateAuthorityType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrivateCaCertificateAuthorityUsageMode.
    /// </summary>
    public class PrivateCaCertificateAuthorityUsageMode : ConstantClass
    {
        /// <summary>
        /// Constant GENERAL_PURPOSE for PrivateCaCertificateAuthorityUsageMode
        /// </summary>
        public static readonly PrivateCaCertificateAuthorityUsageMode GENERAL_PURPOSE = new PrivateCaCertificateAuthorityUsageMode("GENERAL_PURPOSE");

        /// <summary>
        /// Constant SHORT_LIVED_CERTIFICATE for PrivateCaCertificateAuthorityUsageMode
        /// </summary>
        public static readonly PrivateCaCertificateAuthorityUsageMode SHORT_LIVED_CERTIFICATE = new PrivateCaCertificateAuthorityUsageMode("SHORT_LIVED_CERTIFICATE");

        /// <summary>
        /// Constructs a custom PrivateCaCertificateAuthorityUsageMode for a value not among the defined constants.
        /// </summary>
        public PrivateCaCertificateAuthorityUsageMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrivateCaCertificateAuthorityUsageMode FindValue(string value)
        {
            return FindValue<PrivateCaCertificateAuthorityUsageMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrivateCaCertificateAuthorityUsageMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrivateCaCrlType.
    /// </summary>
    public class PrivateCaCrlType : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETE for PrivateCaCrlType
        /// </summary>
        public static readonly PrivateCaCrlType COMPLETE = new PrivateCaCrlType("COMPLETE");

        /// <summary>
        /// Constant PARTITIONED for PrivateCaCrlType
        /// </summary>
        public static readonly PrivateCaCrlType PARTITIONED = new PrivateCaCrlType("PARTITIONED");

        /// <summary>
        /// Constructs a custom PrivateCaCrlType for a value not among the defined constants.
        /// </summary>
        public PrivateCaCrlType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrivateCaCrlType FindValue(string value)
        {
            return FindValue<PrivateCaCrlType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrivateCaCrlType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrivateCaKeyStorageSecurityStandard.
    /// </summary>
    public class PrivateCaKeyStorageSecurityStandard : ConstantClass
    {
        /// <summary>
        /// Constant CCPC_LEVEL_1_OR_HIGHER for PrivateCaKeyStorageSecurityStandard
        /// </summary>
        public static readonly PrivateCaKeyStorageSecurityStandard CCPC_LEVEL_1_OR_HIGHER = new PrivateCaKeyStorageSecurityStandard("CCPC_LEVEL_1_OR_HIGHER");

        /// <summary>
        /// Constant FIPS_140_2_LEVEL_2_OR_HIGHER for PrivateCaKeyStorageSecurityStandard
        /// </summary>
        public static readonly PrivateCaKeyStorageSecurityStandard FIPS_140_2_LEVEL_2_OR_HIGHER = new PrivateCaKeyStorageSecurityStandard("FIPS_140_2_LEVEL_2_OR_HIGHER");

        /// <summary>
        /// Constant FIPS_140_2_LEVEL_3_OR_HIGHER for PrivateCaKeyStorageSecurityStandard
        /// </summary>
        public static readonly PrivateCaKeyStorageSecurityStandard FIPS_140_2_LEVEL_3_OR_HIGHER = new PrivateCaKeyStorageSecurityStandard("FIPS_140_2_LEVEL_3_OR_HIGHER");

        /// <summary>
        /// Constructs a custom PrivateCaKeyStorageSecurityStandard for a value not among the defined constants.
        /// </summary>
        public PrivateCaKeyStorageSecurityStandard(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrivateCaKeyStorageSecurityStandard FindValue(string value)
        {
            return FindValue<PrivateCaKeyStorageSecurityStandard>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrivateCaKeyStorageSecurityStandard(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrivateCaMetadataCertificateAuthorityStatus.
    /// </summary>
    public class PrivateCaMetadataCertificateAuthorityStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for PrivateCaMetadataCertificateAuthorityStatus
        /// </summary>
        public static readonly PrivateCaMetadataCertificateAuthorityStatus ACTIVE = new PrivateCaMetadataCertificateAuthorityStatus("ACTIVE");

        /// <summary>
        /// Constant CREATING for PrivateCaMetadataCertificateAuthorityStatus
        /// </summary>
        public static readonly PrivateCaMetadataCertificateAuthorityStatus CREATING = new PrivateCaMetadataCertificateAuthorityStatus("CREATING");

        /// <summary>
        /// Constant DELETED for PrivateCaMetadataCertificateAuthorityStatus
        /// </summary>
        public static readonly PrivateCaMetadataCertificateAuthorityStatus DELETED = new PrivateCaMetadataCertificateAuthorityStatus("DELETED");

        /// <summary>
        /// Constant DISABLED for PrivateCaMetadataCertificateAuthorityStatus
        /// </summary>
        public static readonly PrivateCaMetadataCertificateAuthorityStatus DISABLED = new PrivateCaMetadataCertificateAuthorityStatus("DISABLED");

        /// <summary>
        /// Constant EXPIRED for PrivateCaMetadataCertificateAuthorityStatus
        /// </summary>
        public static readonly PrivateCaMetadataCertificateAuthorityStatus EXPIRED = new PrivateCaMetadataCertificateAuthorityStatus("EXPIRED");

        /// <summary>
        /// Constant FAILED for PrivateCaMetadataCertificateAuthorityStatus
        /// </summary>
        public static readonly PrivateCaMetadataCertificateAuthorityStatus FAILED = new PrivateCaMetadataCertificateAuthorityStatus("FAILED");

        /// <summary>
        /// Constant PENDING_CERTIFICATE for PrivateCaMetadataCertificateAuthorityStatus
        /// </summary>
        public static readonly PrivateCaMetadataCertificateAuthorityStatus PENDING_CERTIFICATE = new PrivateCaMetadataCertificateAuthorityStatus("PENDING_CERTIFICATE");

        /// <summary>
        /// Constructs a custom PrivateCaMetadataCertificateAuthorityStatus for a value not among the defined constants.
        /// </summary>
        public PrivateCaMetadataCertificateAuthorityStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrivateCaMetadataCertificateAuthorityStatus FindValue(string value)
        {
            return FindValue<PrivateCaMetadataCertificateAuthorityStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrivateCaMetadataCertificateAuthorityStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrivateCaRevocationReason.
    /// </summary>
    public class PrivateCaRevocationReason : ConstantClass
    {
        /// <summary>
        /// Constant AFFILIATION_CHANGED for PrivateCaRevocationReason
        /// </summary>
        public static readonly PrivateCaRevocationReason AFFILIATION_CHANGED = new PrivateCaRevocationReason("AFFILIATION_CHANGED");

        /// <summary>
        /// Constant A_A_COMPROMISE for PrivateCaRevocationReason
        /// </summary>
        public static readonly PrivateCaRevocationReason A_A_COMPROMISE = new PrivateCaRevocationReason("A_A_COMPROMISE");

        /// <summary>
        /// Constant CERTIFICATE_AUTHORITY_COMPROMISE for PrivateCaRevocationReason
        /// </summary>
        public static readonly PrivateCaRevocationReason CERTIFICATE_AUTHORITY_COMPROMISE = new PrivateCaRevocationReason("CERTIFICATE_AUTHORITY_COMPROMISE");

        /// <summary>
        /// Constant CESSATION_OF_OPERATION for PrivateCaRevocationReason
        /// </summary>
        public static readonly PrivateCaRevocationReason CESSATION_OF_OPERATION = new PrivateCaRevocationReason("CESSATION_OF_OPERATION");

        /// <summary>
        /// Constant KEY_COMPROMISE for PrivateCaRevocationReason
        /// </summary>
        public static readonly PrivateCaRevocationReason KEY_COMPROMISE = new PrivateCaRevocationReason("KEY_COMPROMISE");

        /// <summary>
        /// Constant PRIVILEGE_WITHDRAWN for PrivateCaRevocationReason
        /// </summary>
        public static readonly PrivateCaRevocationReason PRIVILEGE_WITHDRAWN = new PrivateCaRevocationReason("PRIVILEGE_WITHDRAWN");

        /// <summary>
        /// Constant SUPERSEDED for PrivateCaRevocationReason
        /// </summary>
        public static readonly PrivateCaRevocationReason SUPERSEDED = new PrivateCaRevocationReason("SUPERSEDED");

        /// <summary>
        /// Constant UNSPECIFIED for PrivateCaRevocationReason
        /// </summary>
        public static readonly PrivateCaRevocationReason UNSPECIFIED = new PrivateCaRevocationReason("UNSPECIFIED");

        /// <summary>
        /// Constructs a custom PrivateCaRevocationReason for a value not among the defined constants.
        /// </summary>
        public PrivateCaRevocationReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrivateCaRevocationReason FindValue(string value)
        {
            return FindValue<PrivateCaRevocationReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrivateCaRevocationReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrivateCaS3ObjectAcl.
    /// </summary>
    public class PrivateCaS3ObjectAcl : ConstantClass
    {
        /// <summary>
        /// Constant BUCKET_OWNER_FULL_CONTROL for PrivateCaS3ObjectAcl
        /// </summary>
        public static readonly PrivateCaS3ObjectAcl BUCKET_OWNER_FULL_CONTROL = new PrivateCaS3ObjectAcl("BUCKET_OWNER_FULL_CONTROL");

        /// <summary>
        /// Constant PUBLIC_READ for PrivateCaS3ObjectAcl
        /// </summary>
        public static readonly PrivateCaS3ObjectAcl PUBLIC_READ = new PrivateCaS3ObjectAcl("PUBLIC_READ");

        /// <summary>
        /// Constructs a custom PrivateCaS3ObjectAcl for a value not among the defined constants.
        /// </summary>
        public PrivateCaS3ObjectAcl(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrivateCaS3ObjectAcl FindValue(string value)
        {
            return FindValue<PrivateCaS3ObjectAcl>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrivateCaS3ObjectAcl(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ProvisioningStatus.
    /// </summary>
    public class ProvisioningStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for ProvisioningStatus
        /// </summary>
        public static readonly ProvisioningStatus DISABLED = new ProvisioningStatus("DISABLED");

        /// <summary>
        /// Constant DISABLING for ProvisioningStatus
        /// </summary>
        public static readonly ProvisioningStatus DISABLING = new ProvisioningStatus("DISABLING");

        /// <summary>
        /// Constant ENABLED for ProvisioningStatus
        /// </summary>
        public static readonly ProvisioningStatus ENABLED = new ProvisioningStatus("ENABLED");

        /// <summary>
        /// Constant ENABLING for ProvisioningStatus
        /// </summary>
        public static readonly ProvisioningStatus ENABLING = new ProvisioningStatus("ENABLING");

        /// <summary>
        /// Constant FAILED for ProvisioningStatus
        /// </summary>
        public static readonly ProvisioningStatus FAILED = new ProvisioningStatus("FAILED");

        /// <summary>
        /// Constructs a custom ProvisioningStatus for a value not among the defined constants.
        /// </summary>
        public ProvisioningStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ProvisioningStatus FindValue(string value)
        {
            return FindValue<ProvisioningStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ProvisioningStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ProvisioningStatusReasonCode.
    /// </summary>
    public class ProvisioningStatusReasonCode : ConstantClass
    {
        /// <summary>
        /// Constant INTERNAL_FAILURE for ProvisioningStatusReasonCode
        /// </summary>
        public static readonly ProvisioningStatusReasonCode INTERNAL_FAILURE = new ProvisioningStatusReasonCode("INTERNAL_FAILURE");

        /// <summary>
        /// Constant TRUSTED_ACCESS_DISABLED for ProvisioningStatusReasonCode
        /// </summary>
        public static readonly ProvisioningStatusReasonCode TRUSTED_ACCESS_DISABLED = new ProvisioningStatusReasonCode("TRUSTED_ACCESS_DISABLED");

        /// <summary>
        /// Constructs a custom ProvisioningStatusReasonCode for a value not among the defined constants.
        /// </summary>
        public ProvisioningStatusReasonCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ProvisioningStatusReasonCode FindValue(string value)
        {
            return FindValue<ProvisioningStatusReasonCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ProvisioningStatusReasonCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PublicKeyAlgorithm.
    /// </summary>
    public class PublicKeyAlgorithm : ConstantClass
    {
        /// <summary>
        /// Constant EC_prime256v1 for PublicKeyAlgorithm
        /// </summary>
        public static readonly PublicKeyAlgorithm EC_prime256v1 = new PublicKeyAlgorithm("EC_prime256v1");

        /// <summary>
        /// Constant EC_secp384r1 for PublicKeyAlgorithm
        /// </summary>
        public static readonly PublicKeyAlgorithm EC_secp384r1 = new PublicKeyAlgorithm("EC_secp384r1");

        /// <summary>
        /// Constant RSA_2048 for PublicKeyAlgorithm
        /// </summary>
        public static readonly PublicKeyAlgorithm RSA_2048 = new PublicKeyAlgorithm("RSA_2048");

        /// <summary>
        /// Constructs a custom PublicKeyAlgorithm for a value not among the defined constants.
        /// </summary>
        public PublicKeyAlgorithm(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PublicKeyAlgorithm FindValue(string value)
        {
            return FindValue<PublicKeyAlgorithm>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PublicKeyAlgorithm(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecordType.
    /// </summary>
    public class RecordType : ConstantClass
    {
        /// <summary>
        /// Constant CNAME for RecordType
        /// </summary>
        public static readonly RecordType CNAME = new RecordType("CNAME");

        /// <summary>
        /// Constructs a custom RecordType for a value not among the defined constants.
        /// </summary>
        public RecordType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecordType FindValue(string value)
        {
            return FindValue<RecordType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecordType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RegionalScopeMode.
    /// </summary>
    public class RegionalScopeMode : ConstantClass
    {
        /// <summary>
        /// Constant ALL_REGIONS for RegionalScopeMode
        /// </summary>
        public static readonly RegionalScopeMode ALL_REGIONS = new RegionalScopeMode("ALL_REGIONS");

        /// <summary>
        /// Constant EXCLUDE for RegionalScopeMode
        /// </summary>
        public static readonly RegionalScopeMode EXCLUDE = new RegionalScopeMode("EXCLUDE");

        /// <summary>
        /// Constant INCLUDE for RegionalScopeMode
        /// </summary>
        public static readonly RegionalScopeMode INCLUDE = new RegionalScopeMode("INCLUDE");

        /// <summary>
        /// Constructs a custom RegionalScopeMode for a value not among the defined constants.
        /// </summary>
        public RegionalScopeMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RegionalScopeMode FindValue(string value)
        {
            return FindValue<RegionalScopeMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RegionalScopeMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RelatedResourceType.
    /// </summary>
    public class RelatedResourceType : ConstantClass
    {
        /// <summary>
        /// Constant ACM_CERTIFICATE for RelatedResourceType
        /// </summary>
        public static readonly RelatedResourceType ACM_CERTIFICATE = new RelatedResourceType("ACM_CERTIFICATE");

        /// <summary>
        /// Constant PCA_CERTIFICATE for RelatedResourceType
        /// </summary>
        public static readonly RelatedResourceType PCA_CERTIFICATE = new RelatedResourceType("PCA_CERTIFICATE");

        /// <summary>
        /// Constant PCA_CERTIFICATE_AUTHORITY for RelatedResourceType
        /// </summary>
        public static readonly RelatedResourceType PCA_CERTIFICATE_AUTHORITY = new RelatedResourceType("PCA_CERTIFICATE_AUTHORITY");

        /// <summary>
        /// Constructs a custom RelatedResourceType for a value not among the defined constants.
        /// </summary>
        public RelatedResourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RelatedResourceType FindValue(string value)
        {
            return FindValue<RelatedResourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RelatedResourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RenewalEligibility.
    /// </summary>
    public class RenewalEligibility : ConstantClass
    {
        /// <summary>
        /// Constant ELIGIBLE for RenewalEligibility
        /// </summary>
        public static readonly RenewalEligibility ELIGIBLE = new RenewalEligibility("ELIGIBLE");

        /// <summary>
        /// Constant INELIGIBLE for RenewalEligibility
        /// </summary>
        public static readonly RenewalEligibility INELIGIBLE = new RenewalEligibility("INELIGIBLE");

        /// <summary>
        /// Constructs a custom RenewalEligibility for a value not among the defined constants.
        /// </summary>
        public RenewalEligibility(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RenewalEligibility FindValue(string value)
        {
            return FindValue<RenewalEligibility>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RenewalEligibility(string value)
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
        /// Constant FAILED for RenewalStatus
        /// </summary>
        public static readonly RenewalStatus FAILED = new RenewalStatus("FAILED");

        /// <summary>
        /// Constant PENDING_AUTO_RENEWAL for RenewalStatus
        /// </summary>
        public static readonly RenewalStatus PENDING_AUTO_RENEWAL = new RenewalStatus("PENDING_AUTO_RENEWAL");

        /// <summary>
        /// Constant PENDING_VALIDATION for RenewalStatus
        /// </summary>
        public static readonly RenewalStatus PENDING_VALIDATION = new RenewalStatus("PENDING_VALIDATION");

        /// <summary>
        /// Constant SUCCESS for RenewalStatus
        /// </summary>
        public static readonly RenewalStatus SUCCESS = new RenewalStatus("SUCCESS");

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
    /// Constants used for properties of type RevocationReason.
    /// </summary>
    public class RevocationReason : ConstantClass
    {
        /// <summary>
        /// Constant AFFILIATION_CHANGED for RevocationReason
        /// </summary>
        public static readonly RevocationReason AFFILIATION_CHANGED = new RevocationReason("AFFILIATION_CHANGED");

        /// <summary>
        /// Constant A_A_COMPROMISE for RevocationReason
        /// </summary>
        public static readonly RevocationReason A_A_COMPROMISE = new RevocationReason("A_A_COMPROMISE");

        /// <summary>
        /// Constant CA_COMPROMISE for RevocationReason
        /// </summary>
        public static readonly RevocationReason CA_COMPROMISE = new RevocationReason("CA_COMPROMISE");

        /// <summary>
        /// Constant CERTIFICATE_HOLD for RevocationReason
        /// </summary>
        public static readonly RevocationReason CERTIFICATE_HOLD = new RevocationReason("CERTIFICATE_HOLD");

        /// <summary>
        /// Constant CESSATION_OF_OPERATION for RevocationReason
        /// </summary>
        public static readonly RevocationReason CESSATION_OF_OPERATION = new RevocationReason("CESSATION_OF_OPERATION");

        /// <summary>
        /// Constant KEY_COMPROMISE for RevocationReason
        /// </summary>
        public static readonly RevocationReason KEY_COMPROMISE = new RevocationReason("KEY_COMPROMISE");

        /// <summary>
        /// Constant PRIVILEGE_WITHDRAWN for RevocationReason
        /// </summary>
        public static readonly RevocationReason PRIVILEGE_WITHDRAWN = new RevocationReason("PRIVILEGE_WITHDRAWN");

        /// <summary>
        /// Constant REMOVE_FROM_CRL for RevocationReason
        /// </summary>
        public static readonly RevocationReason REMOVE_FROM_CRL = new RevocationReason("REMOVE_FROM_CRL");

        /// <summary>
        /// Constant SUPERCEDED for RevocationReason
        /// </summary>
        public static readonly RevocationReason SUPERCEDED = new RevocationReason("SUPERCEDED");

        /// <summary>
        /// Constant SUPERSEDED for RevocationReason
        /// </summary>
        public static readonly RevocationReason SUPERSEDED = new RevocationReason("SUPERSEDED");

        /// <summary>
        /// Constant UNSPECIFIED for RevocationReason
        /// </summary>
        public static readonly RevocationReason UNSPECIFIED = new RevocationReason("UNSPECIFIED");

        /// <summary>
        /// Constructs a custom RevocationReason for a value not among the defined constants.
        /// </summary>
        public RevocationReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RevocationReason FindValue(string value)
        {
            return FindValue<RevocationReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RevocationReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RootHierarchyType.
    /// </summary>
    public class RootHierarchyType : ConstantClass
    {
        /// <summary>
        /// Constant N2_AMAZON_MANAGED for RootHierarchyType
        /// </summary>
        public static readonly RootHierarchyType N2_AMAZON_MANAGED = new RootHierarchyType("N2_AMAZON_MANAGED");

        /// <summary>
        /// Constant N2_SFG2_AMAZON_MANAGED for RootHierarchyType
        /// </summary>
        public static readonly RootHierarchyType N2_SFG2_AMAZON_MANAGED = new RootHierarchyType("N2_SFG2_AMAZON_MANAGED");

        /// <summary>
        /// Constructs a custom RootHierarchyType for a value not among the defined constants.
        /// </summary>
        public RootHierarchyType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RootHierarchyType FindValue(string value)
        {
            return FindValue<RootHierarchyType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RootHierarchyType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SearchCertificatesSortBy.
    /// </summary>
    public class SearchCertificatesSortBy : ConstantClass
    {
        /// <summary>
        /// Constant ACME_ACCOUNT_ID for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy ACME_ACCOUNT_ID = new SearchCertificatesSortBy("ACME_ACCOUNT_ID");

        /// <summary>
        /// Constant ACME_ENDPOINT_ARN for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy ACME_ENDPOINT_ARN = new SearchCertificatesSortBy("ACME_ENDPOINT_ARN");

        /// <summary>
        /// Constant CERTIFICATE_ARN for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy CERTIFICATE_ARN = new SearchCertificatesSortBy("CERTIFICATE_ARN");

        /// <summary>
        /// Constant CERTIFICATE_KEY_PAIR_ORIGIN for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy CERTIFICATE_KEY_PAIR_ORIGIN = new SearchCertificatesSortBy("CERTIFICATE_KEY_PAIR_ORIGIN");

        /// <summary>
        /// Constant COMMON_NAME for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy COMMON_NAME = new SearchCertificatesSortBy("COMMON_NAME");

        /// <summary>
        /// Constant CREATED_AT for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy CREATED_AT = new SearchCertificatesSortBy("CREATED_AT");

        /// <summary>
        /// Constant EXPORTED for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy EXPORTED = new SearchCertificatesSortBy("EXPORTED");

        /// <summary>
        /// Constant EXPORT_OPTION for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy EXPORT_OPTION = new SearchCertificatesSortBy("EXPORT_OPTION");

        /// <summary>
        /// Constant IMPORTED_AT for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy IMPORTED_AT = new SearchCertificatesSortBy("IMPORTED_AT");

        /// <summary>
        /// Constant IN_USE for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy IN_USE = new SearchCertificatesSortBy("IN_USE");

        /// <summary>
        /// Constant ISSUED_AT for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy ISSUED_AT = new SearchCertificatesSortBy("ISSUED_AT");

        /// <summary>
        /// Constant KEY_ALGORITHM for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy KEY_ALGORITHM = new SearchCertificatesSortBy("KEY_ALGORITHM");

        /// <summary>
        /// Constant MANAGED_BY for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy MANAGED_BY = new SearchCertificatesSortBy("MANAGED_BY");

        /// <summary>
        /// Constant NOT_AFTER for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy NOT_AFTER = new SearchCertificatesSortBy("NOT_AFTER");

        /// <summary>
        /// Constant NOT_BEFORE for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy NOT_BEFORE = new SearchCertificatesSortBy("NOT_BEFORE");

        /// <summary>
        /// Constant RENEWAL_ELIGIBILITY for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy RENEWAL_ELIGIBILITY = new SearchCertificatesSortBy("RENEWAL_ELIGIBILITY");

        /// <summary>
        /// Constant RENEWAL_STATUS for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy RENEWAL_STATUS = new SearchCertificatesSortBy("RENEWAL_STATUS");

        /// <summary>
        /// Constant REVOKED_AT for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy REVOKED_AT = new SearchCertificatesSortBy("REVOKED_AT");

        /// <summary>
        /// Constant STATUS for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy STATUS = new SearchCertificatesSortBy("STATUS");

        /// <summary>
        /// Constant TYPE for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy TYPE = new SearchCertificatesSortBy("TYPE");

        /// <summary>
        /// Constant VALIDATION_METHOD for SearchCertificatesSortBy
        /// </summary>
        public static readonly SearchCertificatesSortBy VALIDATION_METHOD = new SearchCertificatesSortBy("VALIDATION_METHOD");

        /// <summary>
        /// Constructs a custom SearchCertificatesSortBy for a value not among the defined constants.
        /// </summary>
        public SearchCertificatesSortBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SearchCertificatesSortBy FindValue(string value)
        {
            return FindValue<SearchCertificatesSortBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SearchCertificatesSortBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SearchCertificatesSortOrder.
    /// </summary>
    public class SearchCertificatesSortOrder : ConstantClass
    {
        /// <summary>
        /// Constant ASCENDING for SearchCertificatesSortOrder
        /// </summary>
        public static readonly SearchCertificatesSortOrder ASCENDING = new SearchCertificatesSortOrder("ASCENDING");

        /// <summary>
        /// Constant DESCENDING for SearchCertificatesSortOrder
        /// </summary>
        public static readonly SearchCertificatesSortOrder DESCENDING = new SearchCertificatesSortOrder("DESCENDING");

        /// <summary>
        /// Constructs a custom SearchCertificatesSortOrder for a value not among the defined constants.
        /// </summary>
        public SearchCertificatesSortOrder(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SearchCertificatesSortOrder FindValue(string value)
        {
            return FindValue<SearchCertificatesSortOrder>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SearchCertificatesSortOrder(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SortBy.
    /// </summary>
    public class SortBy : ConstantClass
    {
        /// <summary>
        /// Constant CREATED_AT for SortBy
        /// </summary>
        public static readonly SortBy CREATED_AT = new SortBy("CREATED_AT");

        /// <summary>
        /// Constructs a custom SortBy for a value not among the defined constants.
        /// </summary>
        public SortBy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SortBy FindValue(string value)
        {
            return FindValue<SortBy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SortBy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SortField.
    /// </summary>
    public class SortField : ConstantClass
    {
        /// <summary>
        /// Constant HIGHEST_FINDING_SEVERITY for SortField
        /// </summary>
        public static readonly SortField HIGHEST_FINDING_SEVERITY = new SortField("HIGHEST_FINDING_SEVERITY");

        /// <summary>
        /// Constant NOT_AFTER for SortField
        /// </summary>
        public static readonly SortField NOT_AFTER = new SortField("NOT_AFTER");

        /// <summary>
        /// Constant NOT_BEFORE for SortField
        /// </summary>
        public static readonly SortField NOT_BEFORE = new SortField("NOT_BEFORE");

        /// <summary>
        /// Constant SUBJECT for SortField
        /// </summary>
        public static readonly SortField SUBJECT = new SortField("SUBJECT");

        /// <summary>
        /// Constant USAGE_COUNT for SortField
        /// </summary>
        public static readonly SortField USAGE_COUNT = new SortField("USAGE_COUNT");

        /// <summary>
        /// Constructs a custom SortField for a value not among the defined constants.
        /// </summary>
        public SortField(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SortField FindValue(string value)
        {
            return FindValue<SortField>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SortField(string value)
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
    /// Constants used for properties of type TimeType.
    /// </summary>
    public class TimeType : ConstantClass
    {
        /// <summary>
        /// Constant DAYS for TimeType
        /// </summary>
        public static readonly TimeType DAYS = new TimeType("DAYS");

        /// <summary>
        /// Constant HOURS for TimeType
        /// </summary>
        public static readonly TimeType HOURS = new TimeType("HOURS");

        /// <summary>
        /// Constant MINUTES for TimeType
        /// </summary>
        public static readonly TimeType MINUTES = new TimeType("MINUTES");

        /// <summary>
        /// Constructs a custom TimeType for a value not among the defined constants.
        /// </summary>
        public TimeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TimeType FindValue(string value)
        {
            return FindValue<TimeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TimeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TotalCountRelation.
    /// </summary>
    public class TotalCountRelation : ConstantClass
    {
        /// <summary>
        /// Constant AT_LEAST for TotalCountRelation
        /// </summary>
        public static readonly TotalCountRelation AT_LEAST = new TotalCountRelation("AT_LEAST");

        /// <summary>
        /// Constant EXACT for TotalCountRelation
        /// </summary>
        public static readonly TotalCountRelation EXACT = new TotalCountRelation("EXACT");

        /// <summary>
        /// Constructs a custom TotalCountRelation for a value not among the defined constants.
        /// </summary>
        public TotalCountRelation(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TotalCountRelation FindValue(string value)
        {
            return FindValue<TotalCountRelation>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TotalCountRelation(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UpdateStatus.
    /// </summary>
    public class UpdateStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for UpdateStatus
        /// </summary>
        public static readonly UpdateStatus FAILED = new UpdateStatus("FAILED");

        /// <summary>
        /// Constant PENDING_DOMAIN_VALIDATION for UpdateStatus
        /// </summary>
        public static readonly UpdateStatus PENDING_DOMAIN_VALIDATION = new UpdateStatus("PENDING_DOMAIN_VALIDATION");

        /// <summary>
        /// Constant SUCCESS for UpdateStatus
        /// </summary>
        public static readonly UpdateStatus SUCCESS = new UpdateStatus("SUCCESS");

        /// <summary>
        /// Constructs a custom UpdateStatus for a value not among the defined constants.
        /// </summary>
        public UpdateStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UpdateStatus FindValue(string value)
        {
            return FindValue<UpdateStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UpdateStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UpdateType.
    /// </summary>
    public class UpdateType : ConstantClass
    {
        /// <summary>
        /// Constant DOMAIN_VALIDATION_METHOD for UpdateType
        /// </summary>
        public static readonly UpdateType DOMAIN_VALIDATION_METHOD = new UpdateType("DOMAIN_VALIDATION_METHOD");

        /// <summary>
        /// Constructs a custom UpdateType for a value not among the defined constants.
        /// </summary>
        public UpdateType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UpdateType FindValue(string value)
        {
            return FindValue<UpdateType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UpdateType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type UsageTargetResourceType.
    /// </summary>
    public class UsageTargetResourceType : ConstantClass
    {
        /// <summary>
        /// Constant EKS_POD for UsageTargetResourceType
        /// </summary>
        public static readonly UsageTargetResourceType EKS_POD = new UsageTargetResourceType("EKS_POD");

        /// <summary>
        /// Constant HOST for UsageTargetResourceType
        /// </summary>
        public static readonly UsageTargetResourceType HOST = new UsageTargetResourceType("HOST");

        /// <summary>
        /// Constructs a custom UsageTargetResourceType for a value not among the defined constants.
        /// </summary>
        public UsageTargetResourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static UsageTargetResourceType FindValue(string value)
        {
            return FindValue<UsageTargetResourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator UsageTargetResourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ValidationMethod.
    /// </summary>
    public class ValidationMethod : ConstantClass
    {
        /// <summary>
        /// Constant DNS for ValidationMethod
        /// </summary>
        public static readonly ValidationMethod DNS = new ValidationMethod("DNS");

        /// <summary>
        /// Constant EMAIL for ValidationMethod
        /// </summary>
        public static readonly ValidationMethod EMAIL = new ValidationMethod("EMAIL");

        /// <summary>
        /// Constant HTTP for ValidationMethod
        /// </summary>
        public static readonly ValidationMethod HTTP = new ValidationMethod("HTTP");

        /// <summary>
        /// Constructs a custom ValidationMethod for a value not among the defined constants.
        /// </summary>
        public ValidationMethod(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ValidationMethod FindValue(string value)
        {
            return FindValue<ValidationMethod>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ValidationMethod(string value)
        {
            return FindValue(value);
        }
    }
}
