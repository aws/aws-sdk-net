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

namespace Amazon.Continuum
{
    /// <summary>
    /// Constants used for properties of type ArtifactHttpMethod.
    /// </summary>
    public class ArtifactHttpMethod : ConstantClass
    {
        /// <summary>
        /// Constant DELETE for ArtifactHttpMethod
        /// </summary>
        public static readonly ArtifactHttpMethod DELETE = new ArtifactHttpMethod("DELETE");

        /// <summary>
        /// Constant GET for ArtifactHttpMethod
        /// </summary>
        public static readonly ArtifactHttpMethod GET = new ArtifactHttpMethod("GET");

        /// <summary>
        /// Constant HEAD for ArtifactHttpMethod
        /// </summary>
        public static readonly ArtifactHttpMethod HEAD = new ArtifactHttpMethod("HEAD");

        /// <summary>
        /// Constant OPTIONS for ArtifactHttpMethod
        /// </summary>
        public static readonly ArtifactHttpMethod OPTIONS = new ArtifactHttpMethod("OPTIONS");

        /// <summary>
        /// Constant PATCH for ArtifactHttpMethod
        /// </summary>
        public static readonly ArtifactHttpMethod PATCH = new ArtifactHttpMethod("PATCH");

        /// <summary>
        /// Constant POST for ArtifactHttpMethod
        /// </summary>
        public static readonly ArtifactHttpMethod POST = new ArtifactHttpMethod("POST");

        /// <summary>
        /// Constant PUT for ArtifactHttpMethod
        /// </summary>
        public static readonly ArtifactHttpMethod PUT = new ArtifactHttpMethod("PUT");

        /// <summary>
        /// Constructs a custom ArtifactHttpMethod for a value not among the defined constants.
        /// </summary>
        public ArtifactHttpMethod(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ArtifactHttpMethod FindValue(string value)
        {
            return FindValue<ArtifactHttpMethod>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ArtifactHttpMethod(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CodeSourceRepositoryProvider.
    /// </summary>
    public class CodeSourceRepositoryProvider : ConstantClass
    {
        /// <summary>
        /// Constant GITHUB for CodeSourceRepositoryProvider
        /// </summary>
        public static readonly CodeSourceRepositoryProvider GITHUB = new CodeSourceRepositoryProvider("GITHUB");

        /// <summary>
        /// Constant GITLAB for CodeSourceRepositoryProvider
        /// </summary>
        public static readonly CodeSourceRepositoryProvider GITLAB = new CodeSourceRepositoryProvider("GITLAB");

        /// <summary>
        /// Constant S3 for CodeSourceRepositoryProvider
        /// </summary>
        public static readonly CodeSourceRepositoryProvider S3 = new CodeSourceRepositoryProvider("S3");

        /// <summary>
        /// Constructs a custom CodeSourceRepositoryProvider for a value not among the defined constants.
        /// </summary>
        public CodeSourceRepositoryProvider(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CodeSourceRepositoryProvider FindValue(string value)
        {
            return FindValue<CodeSourceRepositoryProvider>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CodeSourceRepositoryProvider(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CollectorStatus.
    /// </summary>
    public class CollectorStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for CollectorStatus
        /// </summary>
        public static readonly CollectorStatus ACTIVE = new CollectorStatus("ACTIVE");

        /// <summary>
        /// Constant PENDING_DELETION for CollectorStatus
        /// </summary>
        public static readonly CollectorStatus PENDING_DELETION = new CollectorStatus("PENDING_DELETION");

        /// <summary>
        /// Constructs a custom CollectorStatus for a value not among the defined constants.
        /// </summary>
        public CollectorStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CollectorStatus FindValue(string value)
        {
            return FindValue<CollectorStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CollectorStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CollectorType.
    /// </summary>
    public class CollectorType : ConstantClass
    {
        /// <summary>
        /// Constant AWS_COLLECTOR for CollectorType
        /// </summary>
        public static readonly CollectorType AWS_COLLECTOR = new CollectorType("AWS_COLLECTOR");

        /// <summary>
        /// Constructs a custom CollectorType for a value not among the defined constants.
        /// </summary>
        public CollectorType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CollectorType FindValue(string value)
        {
            return FindValue<CollectorType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CollectorType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DecisionReason.
    /// </summary>
    public class DecisionReason : ConstantClass
    {
        /// <summary>
        /// Constant MALICIOUS_PACKAGE for DecisionReason
        /// </summary>
        public static readonly DecisionReason MALICIOUS_PACKAGE = new DecisionReason("MALICIOUS_PACKAGE");

        /// <summary>
        /// Constant NO_DENY_MATCH for DecisionReason
        /// </summary>
        public static readonly DecisionReason NO_DENY_MATCH = new DecisionReason("NO_DENY_MATCH");

        /// <summary>
        /// Constant POLICY_RULE_MATCHED for DecisionReason
        /// </summary>
        public static readonly DecisionReason POLICY_RULE_MATCHED = new DecisionReason("POLICY_RULE_MATCHED");

        /// <summary>
        /// Constructs a custom DecisionReason for a value not among the defined constants.
        /// </summary>
        public DecisionReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DecisionReason FindValue(string value)
        {
            return FindValue<DecisionReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DecisionReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeliveredChangeRequestState.
    /// </summary>
    public class DeliveredChangeRequestState : ConstantClass
    {
        /// <summary>
        /// Constant CLOSED for DeliveredChangeRequestState
        /// </summary>
        public static readonly DeliveredChangeRequestState CLOSED = new DeliveredChangeRequestState("CLOSED");

        /// <summary>
        /// Constant MERGED for DeliveredChangeRequestState
        /// </summary>
        public static readonly DeliveredChangeRequestState MERGED = new DeliveredChangeRequestState("MERGED");

        /// <summary>
        /// Constant OPEN for DeliveredChangeRequestState
        /// </summary>
        public static readonly DeliveredChangeRequestState OPEN = new DeliveredChangeRequestState("OPEN");

        /// <summary>
        /// Constructs a custom DeliveredChangeRequestState for a value not among the defined constants.
        /// </summary>
        public DeliveredChangeRequestState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeliveredChangeRequestState FindValue(string value)
        {
            return FindValue<DeliveredChangeRequestState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeliveredChangeRequestState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeliveryReason.
    /// </summary>
    public class DeliveryReason : ConstantClass
    {
        /// <summary>
        /// Constant ARTIFACT_READ_FAILED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason ARTIFACT_READ_FAILED = new DeliveryReason("ARTIFACT_READ_FAILED");

        /// <summary>
        /// Constant ARTIFACT_SOURCE_MISMATCH for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason ARTIFACT_SOURCE_MISMATCH = new DeliveryReason("ARTIFACT_SOURCE_MISMATCH");

        /// <summary>
        /// Constant ARTIFACT_SOURCE_MISSING for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason ARTIFACT_SOURCE_MISSING = new DeliveryReason("ARTIFACT_SOURCE_MISSING");

        /// <summary>
        /// Constant BUILD_NOT_FOUND for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason BUILD_NOT_FOUND = new DeliveryReason("BUILD_NOT_FOUND");

        /// <summary>
        /// Constant BUILD_READ_FAILED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason BUILD_READ_FAILED = new DeliveryReason("BUILD_READ_FAILED");

        /// <summary>
        /// Constant BUILD_RESULT_SCOPE_MISMATCH for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason BUILD_RESULT_SCOPE_MISMATCH = new DeliveryReason("BUILD_RESULT_SCOPE_MISMATCH");

        /// <summary>
        /// Constant DELIVERY_NOT_CONFIGURED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason DELIVERY_NOT_CONFIGURED = new DeliveryReason("DELIVERY_NOT_CONFIGURED");

        /// <summary>
        /// Constant DELIVERY_SOURCE_KIND_CHANGED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason DELIVERY_SOURCE_KIND_CHANGED = new DeliveryReason("DELIVERY_SOURCE_KIND_CHANGED");

        /// <summary>
        /// Constant DUPLICATE_LOGICAL_REPOSITORY for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason DUPLICATE_LOGICAL_REPOSITORY = new DeliveryReason("DUPLICATE_LOGICAL_REPOSITORY");

        /// <summary>
        /// Constant DUPLICATE_OR_INVALID_REPOSITORY for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason DUPLICATE_OR_INVALID_REPOSITORY = new DeliveryReason("DUPLICATE_OR_INVALID_REPOSITORY");

        /// <summary>
        /// Constant ENVIRONMENT_DELETED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason ENVIRONMENT_DELETED = new DeliveryReason("ENVIRONMENT_DELETED");

        /// <summary>
        /// Constant ENVIRONMENT_NOT_ACTIVE for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason ENVIRONMENT_NOT_ACTIVE = new DeliveryReason("ENVIRONMENT_NOT_ACTIVE");

        /// <summary>
        /// Constant ENVIRONMENT_NOT_FOUND for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason ENVIRONMENT_NOT_FOUND = new DeliveryReason("ENVIRONMENT_NOT_FOUND");

        /// <summary>
        /// Constant ENVIRONMENT_READ_FAILED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason ENVIRONMENT_READ_FAILED = new DeliveryReason("ENVIRONMENT_READ_FAILED");

        /// <summary>
        /// Constant EXPORT_CREDENTIALS_MISSING for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason EXPORT_CREDENTIALS_MISSING = new DeliveryReason("EXPORT_CREDENTIALS_MISSING");

        /// <summary>
        /// Constant EXPORT_CREDENTIAL_EXPIRY_INVALID for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason EXPORT_CREDENTIAL_EXPIRY_INVALID = new DeliveryReason("EXPORT_CREDENTIAL_EXPIRY_INVALID");

        /// <summary>
        /// Constant EXPORT_DESTINATION_INVALID for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason EXPORT_DESTINATION_INVALID = new DeliveryReason("EXPORT_DESTINATION_INVALID");

        /// <summary>
        /// Constant EXPORT_EXISTING_OBJECT_MISMATCH for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason EXPORT_EXISTING_OBJECT_MISMATCH = new DeliveryReason("EXPORT_EXISTING_OBJECT_MISMATCH");

        /// <summary>
        /// Constant EXPORT_PUT_FAILED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason EXPORT_PUT_FAILED = new DeliveryReason("EXPORT_PUT_FAILED");

        /// <summary>
        /// Constant EXPORT_RECONCILIATION_READ_FAILED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason EXPORT_RECONCILIATION_READ_FAILED = new DeliveryReason("EXPORT_RECONCILIATION_READ_FAILED");

        /// <summary>
        /// Constant EXPORT_ROLE_ASSUMPTION_FAILED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason EXPORT_ROLE_ASSUMPTION_FAILED = new DeliveryReason("EXPORT_ROLE_ASSUMPTION_FAILED");

        /// <summary>
        /// Constant GITHUB_ACCESS_DENIED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITHUB_ACCESS_DENIED = new DeliveryReason("GITHUB_ACCESS_DENIED");

        /// <summary>
        /// Constant GITHUB_ACCESS_LOST for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITHUB_ACCESS_LOST = new DeliveryReason("GITHUB_ACCESS_LOST");

        /// <summary>
        /// Constant GITHUB_BASE_NOT_FOUND for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITHUB_BASE_NOT_FOUND = new DeliveryReason("GITHUB_BASE_NOT_FOUND");

        /// <summary>
        /// Constant GITHUB_BRANCH_CONFLICT for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITHUB_BRANCH_CONFLICT = new DeliveryReason("GITHUB_BRANCH_CONFLICT");

        /// <summary>
        /// Constant GITHUB_BRANCH_CREATION_REFUSED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITHUB_BRANCH_CREATION_REFUSED = new DeliveryReason("GITHUB_BRANCH_CREATION_REFUSED");

        /// <summary>
        /// Constant GITHUB_INSTALLATION_NOT_FOUND for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITHUB_INSTALLATION_NOT_FOUND = new DeliveryReason("GITHUB_INSTALLATION_NOT_FOUND");

        /// <summary>
        /// Constant GITHUB_NOT_FOUND for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITHUB_NOT_FOUND = new DeliveryReason("GITHUB_NOT_FOUND");

        /// <summary>
        /// Constant GITHUB_RATE_LIMITED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITHUB_RATE_LIMITED = new DeliveryReason("GITHUB_RATE_LIMITED");

        /// <summary>
        /// Constant GITHUB_REPOSITORY_CHANGED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITHUB_REPOSITORY_CHANGED = new DeliveryReason("GITHUB_REPOSITORY_CHANGED");

        /// <summary>
        /// Constant GITHUB_REPOSITORY_NOT_FOUND for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITHUB_REPOSITORY_NOT_FOUND = new DeliveryReason("GITHUB_REPOSITORY_NOT_FOUND");

        /// <summary>
        /// Constant GITHUB_REQUEST_FAILED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITHUB_REQUEST_FAILED = new DeliveryReason("GITHUB_REQUEST_FAILED");

        /// <summary>
        /// Constant GITHUB_REQUEST_REJECTED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITHUB_REQUEST_REJECTED = new DeliveryReason("GITHUB_REQUEST_REJECTED");

        /// <summary>
        /// Constant GITHUB_RESPONSE_INVALID for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITHUB_RESPONSE_INVALID = new DeliveryReason("GITHUB_RESPONSE_INVALID");

        /// <summary>
        /// Constant GITLAB_ACCESS_DENIED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITLAB_ACCESS_DENIED = new DeliveryReason("GITLAB_ACCESS_DENIED");

        /// <summary>
        /// Constant GITLAB_BASE_NOT_FOUND for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITLAB_BASE_NOT_FOUND = new DeliveryReason("GITLAB_BASE_NOT_FOUND");

        /// <summary>
        /// Constant GITLAB_BRANCH_CONFLICT for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITLAB_BRANCH_CONFLICT = new DeliveryReason("GITLAB_BRANCH_CONFLICT");

        /// <summary>
        /// Constant GITLAB_BRANCH_PROTECTED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITLAB_BRANCH_PROTECTED = new DeliveryReason("GITLAB_BRANCH_PROTECTED");

        /// <summary>
        /// Constant GITLAB_NOT_FOUND for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITLAB_NOT_FOUND = new DeliveryReason("GITLAB_NOT_FOUND");

        /// <summary>
        /// Constant GITLAB_PROJECT_CHANGED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITLAB_PROJECT_CHANGED = new DeliveryReason("GITLAB_PROJECT_CHANGED");

        /// <summary>
        /// Constant GITLAB_PROJECT_NOT_FOUND for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITLAB_PROJECT_NOT_FOUND = new DeliveryReason("GITLAB_PROJECT_NOT_FOUND");

        /// <summary>
        /// Constant GITLAB_RATE_LIMITED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITLAB_RATE_LIMITED = new DeliveryReason("GITLAB_RATE_LIMITED");

        /// <summary>
        /// Constant GITLAB_REQUEST_FAILED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITLAB_REQUEST_FAILED = new DeliveryReason("GITLAB_REQUEST_FAILED");

        /// <summary>
        /// Constant GITLAB_REQUEST_REJECTED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITLAB_REQUEST_REJECTED = new DeliveryReason("GITLAB_REQUEST_REJECTED");

        /// <summary>
        /// Constant GITLAB_RESPONSE_INVALID for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GITLAB_RESPONSE_INVALID = new DeliveryReason("GITLAB_RESPONSE_INVALID");

        /// <summary>
        /// Constant GREEN_ATTEMPT_NOT_SUCCESSFUL for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GREEN_ATTEMPT_NOT_SUCCESSFUL = new DeliveryReason("GREEN_ATTEMPT_NOT_SUCCESSFUL");

        /// <summary>
        /// Constant GREEN_COMPLETION_NOT_OBSERVED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason GREEN_COMPLETION_NOT_OBSERVED = new DeliveryReason("GREEN_COMPLETION_NOT_OBSERVED");

        /// <summary>
        /// Constant Github_destination_not_enabled for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason Github_destination_not_enabled = new DeliveryReason("github_destination_not_enabled");

        /// <summary>
        /// Constant Gitlab_destination_not_enabled for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason Gitlab_destination_not_enabled = new DeliveryReason("gitlab_destination_not_enabled");

        /// <summary>
        /// Constant INCOMPLETE_SOURCE_REFERENCE for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason INCOMPLETE_SOURCE_REFERENCE = new DeliveryReason("INCOMPLETE_SOURCE_REFERENCE");

        /// <summary>
        /// Constant INVALID_ARCHIVE_DIGEST for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason INVALID_ARCHIVE_DIGEST = new DeliveryReason("INVALID_ARCHIVE_DIGEST");

        /// <summary>
        /// Constant INVALID_ARTIFACT_SOURCE for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason INVALID_ARTIFACT_SOURCE = new DeliveryReason("INVALID_ARTIFACT_SOURCE");

        /// <summary>
        /// Constant INVALID_COMPLETED_MANIFEST for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason INVALID_COMPLETED_MANIFEST = new DeliveryReason("INVALID_COMPLETED_MANIFEST");

        /// <summary>
        /// Constant INVALID_EXPORT_RECEIPT for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason INVALID_EXPORT_RECEIPT = new DeliveryReason("INVALID_EXPORT_RECEIPT");

        /// <summary>
        /// Constant INVALID_GITHUB_PROVENANCE for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason INVALID_GITHUB_PROVENANCE = new DeliveryReason("INVALID_GITHUB_PROVENANCE");

        /// <summary>
        /// Constant INVALID_GITLAB_PROVENANCE for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason INVALID_GITLAB_PROVENANCE = new DeliveryReason("INVALID_GITLAB_PROVENANCE");

        /// <summary>
        /// Constant INVALID_S3_DESTINATION for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason INVALID_S3_DESTINATION = new DeliveryReason("INVALID_S3_DESTINATION");

        /// <summary>
        /// Constant INVALID_SERVICE_RECEIPT for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason INVALID_SERVICE_RECEIPT = new DeliveryReason("INVALID_SERVICE_RECEIPT");

        /// <summary>
        /// Constant INVALID_SOURCE_INVENTORY for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason INVALID_SOURCE_INVENTORY = new DeliveryReason("INVALID_SOURCE_INVENTORY");

        /// <summary>
        /// Constant INVALID_SOURCE_MANIFEST for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason INVALID_SOURCE_MANIFEST = new DeliveryReason("INVALID_SOURCE_MANIFEST");

        /// <summary>
        /// Constant INVALID_SOURCE_REFERENCE for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason INVALID_SOURCE_REFERENCE = new DeliveryReason("INVALID_SOURCE_REFERENCE");

        /// <summary>
        /// Constant ISSUE_INTEGRITY_FAILURE for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason ISSUE_INTEGRITY_FAILURE = new DeliveryReason("ISSUE_INTEGRITY_FAILURE");

        /// <summary>
        /// Constant ISSUE_NOT_FOUND for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason ISSUE_NOT_FOUND = new DeliveryReason("ISSUE_NOT_FOUND");

        /// <summary>
        /// Constant MANIFEST_INVENTORY_MISMATCH for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason MANIFEST_INVENTORY_MISMATCH = new DeliveryReason("MANIFEST_INVENTORY_MISMATCH");

        /// <summary>
        /// Constant MANIFEST_PROVENANCE_CHANGED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason MANIFEST_PROVENANCE_CHANGED = new DeliveryReason("MANIFEST_PROVENANCE_CHANGED");

        /// <summary>
        /// Constant MANIFEST_REPOSITORY_SET_MISMATCH for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason MANIFEST_REPOSITORY_SET_MISMATCH = new DeliveryReason("MANIFEST_REPOSITORY_SET_MISMATCH");

        /// <summary>
        /// Constant MANIFEST_SCOPE_OR_VERSION_MISMATCH for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason MANIFEST_SCOPE_OR_VERSION_MISMATCH = new DeliveryReason("MANIFEST_SCOPE_OR_VERSION_MISMATCH");

        /// <summary>
        /// Constant MISSING_BUILD_RESULT for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason MISSING_BUILD_RESULT = new DeliveryReason("MISSING_BUILD_RESULT");

        /// <summary>
        /// Constant MISSING_COMPLETED_MANIFEST for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason MISSING_COMPLETED_MANIFEST = new DeliveryReason("MISSING_COMPLETED_MANIFEST");

        /// <summary>
        /// Constant MISSING_RESULT_DIGEST for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason MISSING_RESULT_DIGEST = new DeliveryReason("MISSING_RESULT_DIGEST");

        /// <summary>
        /// Constant MISSING_SOURCE_MANIFEST for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason MISSING_SOURCE_MANIFEST = new DeliveryReason("MISSING_SOURCE_MANIFEST");

        /// <summary>
        /// Constant MISSING_SOURCE_TARGET for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason MISSING_SOURCE_TARGET = new DeliveryReason("MISSING_SOURCE_TARGET");

        /// <summary>
        /// Constant PATCH_NOT_APPLICABLE for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason PATCH_NOT_APPLICABLE = new DeliveryReason("PATCH_NOT_APPLICABLE");

        /// <summary>
        /// Constant PATCH_NOT_SELECTED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason PATCH_NOT_SELECTED = new DeliveryReason("PATCH_NOT_SELECTED");

        /// <summary>
        /// Constant PATCH_STORAGE_IDENTITY_MISSING for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason PATCH_STORAGE_IDENTITY_MISSING = new DeliveryReason("PATCH_STORAGE_IDENTITY_MISSING");

        /// <summary>
        /// Constant PATCH_UNSUPPORTED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason PATCH_UNSUPPORTED = new DeliveryReason("PATCH_UNSUPPORTED");

        /// <summary>
        /// Constant PUBLICATION_OUTCOME_UNKNOWN_AFTER_RETRY_LIMIT for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason PUBLICATION_OUTCOME_UNKNOWN_AFTER_RETRY_LIMIT = new DeliveryReason("PUBLICATION_OUTCOME_UNKNOWN_AFTER_RETRY_LIMIT");

        /// <summary>
        /// Constant PUBLISHER_DEADLINE_EXCEEDED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason PUBLISHER_DEADLINE_EXCEEDED = new DeliveryReason("PUBLISHER_DEADLINE_EXCEEDED");

        /// <summary>
        /// Constant Patch_creation_policy_disabled for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason Patch_creation_policy_disabled = new DeliveryReason("patch_creation_policy_disabled");

        /// <summary>
        /// Constant RESULT_COMPLETED_MANIFEST_MISMATCH for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason RESULT_COMPLETED_MANIFEST_MISMATCH = new DeliveryReason("RESULT_COMPLETED_MANIFEST_MISMATCH");

        /// <summary>
        /// Constant RESULT_SOURCE_BINDING_MISMATCH for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason RESULT_SOURCE_BINDING_MISMATCH = new DeliveryReason("RESULT_SOURCE_BINDING_MISMATCH");

        /// <summary>
        /// Constant S3_ACCESS_DENIED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason S3_ACCESS_DENIED = new DeliveryReason("S3_ACCESS_DENIED");

        /// <summary>
        /// Constant S3_SOURCE_PREFIX_OVERLAP for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason S3_SOURCE_PREFIX_OVERLAP = new DeliveryReason("S3_SOURCE_PREFIX_OVERLAP");

        /// <summary>
        /// Constant SERVICE_COPY_DIGEST_MISMATCH for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason SERVICE_COPY_DIGEST_MISMATCH = new DeliveryReason("SERVICE_COPY_DIGEST_MISMATCH");

        /// <summary>
        /// Constant SERVICE_OBJECT_READ_FAILED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason SERVICE_OBJECT_READ_FAILED = new DeliveryReason("SERVICE_OBJECT_READ_FAILED");

        /// <summary>
        /// Constant SERVICE_OBJECT_TOO_LARGE for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason SERVICE_OBJECT_TOO_LARGE = new DeliveryReason("SERVICE_OBJECT_TOO_LARGE");

        /// <summary>
        /// Constant SERVICE_RECEIPT_OUTSIDE_ISSUE for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason SERVICE_RECEIPT_OUTSIDE_ISSUE = new DeliveryReason("SERVICE_RECEIPT_OUTSIDE_ISSUE");

        /// <summary>
        /// Constant SOURCE_INTEGRATION_CHANGED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason SOURCE_INTEGRATION_CHANGED = new DeliveryReason("SOURCE_INTEGRATION_CHANGED");

        /// <summary>
        /// Constant SOURCE_INTEGRATION_INVALID for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason SOURCE_INTEGRATION_INVALID = new DeliveryReason("SOURCE_INTEGRATION_INVALID");

        /// <summary>
        /// Constant SOURCE_INTEGRATION_READ_FAILED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason SOURCE_INTEGRATION_READ_FAILED = new DeliveryReason("SOURCE_INTEGRATION_READ_FAILED");

        /// <summary>
        /// Constant SOURCE_INTEGRATION_UNRESOLVED for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason SOURCE_INTEGRATION_UNRESOLVED = new DeliveryReason("SOURCE_INTEGRATION_UNRESOLVED");

        /// <summary>
        /// Constant SOURCE_OBJECT_DIGEST_MISMATCH for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason SOURCE_OBJECT_DIGEST_MISMATCH = new DeliveryReason("SOURCE_OBJECT_DIGEST_MISMATCH");

        /// <summary>
        /// Constant SOURCE_REFERENCE_OUTSIDE_BUILD for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason SOURCE_REFERENCE_OUTSIDE_BUILD = new DeliveryReason("SOURCE_REFERENCE_OUTSIDE_BUILD");

        /// <summary>
        /// Constant SOURCE_TARGET_BUILD_MISMATCH for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason SOURCE_TARGET_BUILD_MISMATCH = new DeliveryReason("SOURCE_TARGET_BUILD_MISMATCH");

        /// <summary>
        /// Constant UNKNOWN_REPOSITORY for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason UNKNOWN_REPOSITORY = new DeliveryReason("UNKNOWN_REPOSITORY");

        /// <summary>
        /// Constant UNKNOWN_SOURCE_PROVIDER for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason UNKNOWN_SOURCE_PROVIDER = new DeliveryReason("UNKNOWN_SOURCE_PROVIDER");

        /// <summary>
        /// Constant UNSUPPORTED_ENVIRONMENT_SCHEMA for DeliveryReason
        /// </summary>
        public static readonly DeliveryReason UNSUPPORTED_ENVIRONMENT_SCHEMA = new DeliveryReason("UNSUPPORTED_ENVIRONMENT_SCHEMA");

        /// <summary>
        /// Constructs a custom DeliveryReason for a value not among the defined constants.
        /// </summary>
        public DeliveryReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeliveryReason FindValue(string value)
        {
            return FindValue<DeliveryReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeliveryReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeliveryStatus.
    /// </summary>
    public class DeliveryStatus : ConstantClass
    {
        /// <summary>
        /// Constant ABANDONED for DeliveryStatus
        /// </summary>
        public static readonly DeliveryStatus ABANDONED = new DeliveryStatus("ABANDONED");

        /// <summary>
        /// Constant FAILED for DeliveryStatus
        /// </summary>
        public static readonly DeliveryStatus FAILED = new DeliveryStatus("FAILED");

        /// <summary>
        /// Constant PENDING for DeliveryStatus
        /// </summary>
        public static readonly DeliveryStatus PENDING = new DeliveryStatus("PENDING");

        /// <summary>
        /// Constant SKIPPED for DeliveryStatus
        /// </summary>
        public static readonly DeliveryStatus SKIPPED = new DeliveryStatus("SKIPPED");

        /// <summary>
        /// Constant SUCCEEDED for DeliveryStatus
        /// </summary>
        public static readonly DeliveryStatus SUCCEEDED = new DeliveryStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom DeliveryStatus for a value not among the defined constants.
        /// </summary>
        public DeliveryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeliveryStatus FindValue(string value)
        {
            return FindValue<DeliveryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeliveryStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DomainVerificationMethod.
    /// </summary>
    public class DomainVerificationMethod : ConstantClass
    {
        /// <summary>
        /// Constant DNS_TXT for DomainVerificationMethod
        /// </summary>
        public static readonly DomainVerificationMethod DNS_TXT = new DomainVerificationMethod("DNS_TXT");

        /// <summary>
        /// Constant HTTP_ROUTE for DomainVerificationMethod
        /// </summary>
        public static readonly DomainVerificationMethod HTTP_ROUTE = new DomainVerificationMethod("HTTP_ROUTE");

        /// <summary>
        /// Constant PRIVATE_VPC for DomainVerificationMethod
        /// </summary>
        public static readonly DomainVerificationMethod PRIVATE_VPC = new DomainVerificationMethod("PRIVATE_VPC");

        /// <summary>
        /// Constructs a custom DomainVerificationMethod for a value not among the defined constants.
        /// </summary>
        public DomainVerificationMethod(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DomainVerificationMethod FindValue(string value)
        {
            return FindValue<DomainVerificationMethod>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DomainVerificationMethod(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EnforcementMode.
    /// </summary>
    public class EnforcementMode : ConstantClass
    {
        /// <summary>
        /// Constant AUDIT for EnforcementMode
        /// </summary>
        public static readonly EnforcementMode AUDIT = new EnforcementMode("AUDIT");

        /// <summary>
        /// Constant ENFORCE for EnforcementMode
        /// </summary>
        public static readonly EnforcementMode ENFORCE = new EnforcementMode("ENFORCE");

        /// <summary>
        /// Constant NONE for EnforcementMode
        /// </summary>
        public static readonly EnforcementMode NONE = new EnforcementMode("NONE");

        /// <summary>
        /// Constructs a custom EnforcementMode for a value not among the defined constants.
        /// </summary>
        public EnforcementMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EnforcementMode FindValue(string value)
        {
            return FindValue<EnforcementMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EnforcementMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EnvironmentStatus.
    /// </summary>
    public class EnvironmentStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for EnvironmentStatus
        /// </summary>
        public static readonly EnvironmentStatus ACTIVE = new EnvironmentStatus("ACTIVE");

        /// <summary>
        /// Constructs a custom EnvironmentStatus for a value not among the defined constants.
        /// </summary>
        public EnvironmentStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EnvironmentStatus FindValue(string value)
        {
            return FindValue<EnvironmentStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EnvironmentStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExceptionStatus.
    /// </summary>
    public class ExceptionStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ExceptionStatus
        /// </summary>
        public static readonly ExceptionStatus ACTIVE = new ExceptionStatus("ACTIVE");

        /// <summary>
        /// Constant EXPIRED for ExceptionStatus
        /// </summary>
        public static readonly ExceptionStatus EXPIRED = new ExceptionStatus("EXPIRED");

        /// <summary>
        /// Constructs a custom ExceptionStatus for a value not among the defined constants.
        /// </summary>
        public ExceptionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExceptionStatus FindValue(string value)
        {
            return FindValue<ExceptionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExceptionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExploitEffect.
    /// </summary>
    public class ExploitEffect : ConstantClass
    {
        /// <summary>
        /// Constant BEHAVIOR_CHANGED for ExploitEffect
        /// </summary>
        public static readonly ExploitEffect BEHAVIOR_CHANGED = new ExploitEffect("BEHAVIOR_CHANGED");

        /// <summary>
        /// Constant DATA_LEAKED for ExploitEffect
        /// </summary>
        public static readonly ExploitEffect DATA_LEAKED = new ExploitEffect("DATA_LEAKED");

        /// <summary>
        /// Constant ERROR_REVEALED for ExploitEffect
        /// </summary>
        public static readonly ExploitEffect ERROR_REVEALED = new ExploitEffect("ERROR_REVEALED");

        /// <summary>
        /// Constant NO_EFFECT for ExploitEffect
        /// </summary>
        public static readonly ExploitEffect NO_EFFECT = new ExploitEffect("NO_EFFECT");

        /// <summary>
        /// Constructs a custom ExploitEffect for a value not among the defined constants.
        /// </summary>
        public ExploitEffect(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExploitEffect FindValue(string value)
        {
            return FindValue<ExploitEffect>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExploitEffect(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExploitabilityVerdict.
    /// </summary>
    public class ExploitabilityVerdict : ConstantClass
    {
        /// <summary>
        /// Constant EXPLOITABLE for ExploitabilityVerdict
        /// </summary>
        public static readonly ExploitabilityVerdict EXPLOITABLE = new ExploitabilityVerdict("EXPLOITABLE");

        /// <summary>
        /// Constant NOT_EXPLOITABLE for ExploitabilityVerdict
        /// </summary>
        public static readonly ExploitabilityVerdict NOT_EXPLOITABLE = new ExploitabilityVerdict("NOT_EXPLOITABLE");

        /// <summary>
        /// Constant UNCERTAIN for ExploitabilityVerdict
        /// </summary>
        public static readonly ExploitabilityVerdict UNCERTAIN = new ExploitabilityVerdict("UNCERTAIN");

        /// <summary>
        /// Constructs a custom ExploitabilityVerdict for a value not among the defined constants.
        /// </summary>
        public ExploitabilityVerdict(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExploitabilityVerdict FindValue(string value)
        {
            return FindValue<ExploitabilityVerdict>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExploitabilityVerdict(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FindingBlockingReason.
    /// </summary>
    public class FindingBlockingReason : ConstantClass
    {
        /// <summary>
        /// Constant EXCLUDED for FindingBlockingReason
        /// </summary>
        public static readonly FindingBlockingReason EXCLUDED = new FindingBlockingReason("EXCLUDED");

        /// <summary>
        /// Constant MISCLASSIFIED for FindingBlockingReason
        /// </summary>
        public static readonly FindingBlockingReason MISCLASSIFIED = new FindingBlockingReason("MISCLASSIFIED");

        /// <summary>
        /// Constant NONE for FindingBlockingReason
        /// </summary>
        public static readonly FindingBlockingReason NONE = new FindingBlockingReason("NONE");

        /// <summary>
        /// Constant NOT_FEASIBLE for FindingBlockingReason
        /// </summary>
        public static readonly FindingBlockingReason NOT_FEASIBLE = new FindingBlockingReason("NOT_FEASIBLE");

        /// <summary>
        /// Constant PROTECTED for FindingBlockingReason
        /// </summary>
        public static readonly FindingBlockingReason PROTECTED = new FindingBlockingReason("PROTECTED");

        /// <summary>
        /// Constant RISK_MITIGATED for FindingBlockingReason
        /// </summary>
        public static readonly FindingBlockingReason RISK_MITIGATED = new FindingBlockingReason("RISK_MITIGATED");

        /// <summary>
        /// Constant UNREACHABLE for FindingBlockingReason
        /// </summary>
        public static readonly FindingBlockingReason UNREACHABLE = new FindingBlockingReason("UNREACHABLE");

        /// <summary>
        /// Constructs a custom FindingBlockingReason for a value not among the defined constants.
        /// </summary>
        public FindingBlockingReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FindingBlockingReason FindValue(string value)
        {
            return FindValue<FindingBlockingReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FindingBlockingReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FindingDiscardReason.
    /// </summary>
    public class FindingDiscardReason : ConstantClass
    {
        /// <summary>
        /// Constant COMPENSATING_CONTROL_PRESENT for FindingDiscardReason
        /// </summary>
        public static readonly FindingDiscardReason COMPENSATING_CONTROL_PRESENT = new FindingDiscardReason("COMPENSATING_CONTROL_PRESENT");

        /// <summary>
        /// Constant DUPLICATE_OF_CLOSED_ISSUE for FindingDiscardReason
        /// </summary>
        public static readonly FindingDiscardReason DUPLICATE_OF_CLOSED_ISSUE = new FindingDiscardReason("DUPLICATE_OF_CLOSED_ISSUE");

        /// <summary>
        /// Constant DUPLICATE_OF_OPEN_ISSUE for FindingDiscardReason
        /// </summary>
        public static readonly FindingDiscardReason DUPLICATE_OF_OPEN_ISSUE = new FindingDiscardReason("DUPLICATE_OF_OPEN_ISSUE");

        /// <summary>
        /// Constant FALSE_POSITIVE_VALIDATED_AGAINST_CONTEXT for FindingDiscardReason
        /// </summary>
        public static readonly FindingDiscardReason FALSE_POSITIVE_VALIDATED_AGAINST_CONTEXT = new FindingDiscardReason("FALSE_POSITIVE_VALIDATED_AGAINST_CONTEXT");

        /// <summary>
        /// Constant INSUFFICIENT_EVIDENCE for FindingDiscardReason
        /// </summary>
        public static readonly FindingDiscardReason INSUFFICIENT_EVIDENCE = new FindingDiscardReason("INSUFFICIENT_EVIDENCE");

        /// <summary>
        /// Constant OUT_OF_SCOPE for FindingDiscardReason
        /// </summary>
        public static readonly FindingDiscardReason OUT_OF_SCOPE = new FindingDiscardReason("OUT_OF_SCOPE");

        /// <summary>
        /// Constant PROCESSING_FAILED for FindingDiscardReason
        /// </summary>
        public static readonly FindingDiscardReason PROCESSING_FAILED = new FindingDiscardReason("PROCESSING_FAILED");

        /// <summary>
        /// Constant SCANNER_NEEDS_REVIEW for FindingDiscardReason
        /// </summary>
        public static readonly FindingDiscardReason SCANNER_NEEDS_REVIEW = new FindingDiscardReason("SCANNER_NEEDS_REVIEW");

        /// <summary>
        /// Constant SCANNER_VALIDATED_FALSE_POSITIVE for FindingDiscardReason
        /// </summary>
        public static readonly FindingDiscardReason SCANNER_VALIDATED_FALSE_POSITIVE = new FindingDiscardReason("SCANNER_VALIDATED_FALSE_POSITIVE");

        /// <summary>
        /// Constant SOURCE_REPO_NOT_FOUND for FindingDiscardReason
        /// </summary>
        public static readonly FindingDiscardReason SOURCE_REPO_NOT_FOUND = new FindingDiscardReason("SOURCE_REPO_NOT_FOUND");

        /// <summary>
        /// Constructs a custom FindingDiscardReason for a value not among the defined constants.
        /// </summary>
        public FindingDiscardReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FindingDiscardReason FindValue(string value)
        {
            return FindValue<FindingDiscardReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FindingDiscardReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FindingOcsfClass.
    /// </summary>
    public class FindingOcsfClass : ConstantClass
    {
        /// <summary>
        /// Constant APPLICATION_SECURITY_POSTURE_FINDING for FindingOcsfClass
        /// </summary>
        public static readonly FindingOcsfClass APPLICATION_SECURITY_POSTURE_FINDING = new FindingOcsfClass("APPLICATION_SECURITY_POSTURE_FINDING");

        /// <summary>
        /// Constant VULNERABILITY_FINDING for FindingOcsfClass
        /// </summary>
        public static readonly FindingOcsfClass VULNERABILITY_FINDING = new FindingOcsfClass("VULNERABILITY_FINDING");

        /// <summary>
        /// Constructs a custom FindingOcsfClass for a value not among the defined constants.
        /// </summary>
        public FindingOcsfClass(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FindingOcsfClass FindValue(string value)
        {
            return FindValue<FindingOcsfClass>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FindingOcsfClass(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FindingSeverityAdjustment.
    /// </summary>
    public class FindingSeverityAdjustment : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for FindingSeverityAdjustment
        /// </summary>
        public static readonly FindingSeverityAdjustment CRITICAL = new FindingSeverityAdjustment("CRITICAL");

        /// <summary>
        /// Constant HIGH for FindingSeverityAdjustment
        /// </summary>
        public static readonly FindingSeverityAdjustment HIGH = new FindingSeverityAdjustment("HIGH");

        /// <summary>
        /// Constant INFORMATIONAL for FindingSeverityAdjustment
        /// </summary>
        public static readonly FindingSeverityAdjustment INFORMATIONAL = new FindingSeverityAdjustment("INFORMATIONAL");

        /// <summary>
        /// Constant LOW for FindingSeverityAdjustment
        /// </summary>
        public static readonly FindingSeverityAdjustment LOW = new FindingSeverityAdjustment("LOW");

        /// <summary>
        /// Constant MEDIUM for FindingSeverityAdjustment
        /// </summary>
        public static readonly FindingSeverityAdjustment MEDIUM = new FindingSeverityAdjustment("MEDIUM");

        /// <summary>
        /// Constant UNCHANGED for FindingSeverityAdjustment
        /// </summary>
        public static readonly FindingSeverityAdjustment UNCHANGED = new FindingSeverityAdjustment("UNCHANGED");

        /// <summary>
        /// Constructs a custom FindingSeverityAdjustment for a value not among the defined constants.
        /// </summary>
        public FindingSeverityAdjustment(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FindingSeverityAdjustment FindValue(string value)
        {
            return FindValue<FindingSeverityAdjustment>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FindingSeverityAdjustment(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FindingSeverityId.
    /// </summary>
    public class FindingSeverityId : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for FindingSeverityId
        /// </summary>
        public static readonly FindingSeverityId CRITICAL = new FindingSeverityId("CRITICAL");

        /// <summary>
        /// Constant FATAL for FindingSeverityId
        /// </summary>
        public static readonly FindingSeverityId FATAL = new FindingSeverityId("FATAL");

        /// <summary>
        /// Constant HIGH for FindingSeverityId
        /// </summary>
        public static readonly FindingSeverityId HIGH = new FindingSeverityId("HIGH");

        /// <summary>
        /// Constant INFORMATIONAL for FindingSeverityId
        /// </summary>
        public static readonly FindingSeverityId INFORMATIONAL = new FindingSeverityId("INFORMATIONAL");

        /// <summary>
        /// Constant LOW for FindingSeverityId
        /// </summary>
        public static readonly FindingSeverityId LOW = new FindingSeverityId("LOW");

        /// <summary>
        /// Constant MEDIUM for FindingSeverityId
        /// </summary>
        public static readonly FindingSeverityId MEDIUM = new FindingSeverityId("MEDIUM");

        /// <summary>
        /// Constant OTHER for FindingSeverityId
        /// </summary>
        public static readonly FindingSeverityId OTHER = new FindingSeverityId("OTHER");

        /// <summary>
        /// Constant UNKNOWN for FindingSeverityId
        /// </summary>
        public static readonly FindingSeverityId UNKNOWN = new FindingSeverityId("UNKNOWN");

        /// <summary>
        /// Constructs a custom FindingSeverityId for a value not among the defined constants.
        /// </summary>
        public FindingSeverityId(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FindingSeverityId FindValue(string value)
        {
            return FindValue<FindingSeverityId>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FindingSeverityId(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FindingStatus.
    /// </summary>
    public class FindingStatus : ConstantClass
    {
        /// <summary>
        /// Constant CONFIRMED for FindingStatus
        /// </summary>
        public static readonly FindingStatus CONFIRMED = new FindingStatus("CONFIRMED");

        /// <summary>
        /// Constant DISCARDED for FindingStatus
        /// </summary>
        public static readonly FindingStatus DISCARDED = new FindingStatus("DISCARDED");

        /// <summary>
        /// Constant NOT_PURSUED for FindingStatus
        /// </summary>
        public static readonly FindingStatus NOT_PURSUED = new FindingStatus("NOT_PURSUED");

        /// <summary>
        /// Constant SUBMITTED for FindingStatus
        /// </summary>
        public static readonly FindingStatus SUBMITTED = new FindingStatus("SUBMITTED");

        /// <summary>
        /// Constant VALIDATING for FindingStatus
        /// </summary>
        public static readonly FindingStatus VALIDATING = new FindingStatus("VALIDATING");

        /// <summary>
        /// Constructs a custom FindingStatus for a value not among the defined constants.
        /// </summary>
        public FindingStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FindingStatus FindValue(string value)
        {
            return FindValue<FindingStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FindingStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FindingType.
    /// </summary>
    public class FindingType : ConstantClass
    {
        /// <summary>
        /// Constant CONTINUUM_CODE_VULN for FindingType
        /// </summary>
        public static readonly FindingType CONTINUUM_CODE_VULN = new FindingType("CONTINUUM_CODE_VULN");

        /// <summary>
        /// Constant CUSTOMER_CODE_VULN for FindingType
        /// </summary>
        public static readonly FindingType CUSTOMER_CODE_VULN = new FindingType("CUSTOMER_CODE_VULN");

        /// <summary>
        /// Constructs a custom FindingType for a value not among the defined constants.
        /// </summary>
        public FindingType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FindingType FindValue(string value)
        {
            return FindValue<FindingType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FindingType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FindingVerdict.
    /// </summary>
    public class FindingVerdict : ConstantClass
    {
        /// <summary>
        /// Constant BENIGN_TRUE_POSITIVE for FindingVerdict
        /// </summary>
        public static readonly FindingVerdict BENIGN_TRUE_POSITIVE = new FindingVerdict("BENIGN_TRUE_POSITIVE");

        /// <summary>
        /// Constant FALSE_POSITIVE for FindingVerdict
        /// </summary>
        public static readonly FindingVerdict FALSE_POSITIVE = new FindingVerdict("FALSE_POSITIVE");

        /// <summary>
        /// Constant NEEDS_REVIEW for FindingVerdict
        /// </summary>
        public static readonly FindingVerdict NEEDS_REVIEW = new FindingVerdict("NEEDS_REVIEW");

        /// <summary>
        /// Constant TRUE_POSITIVE for FindingVerdict
        /// </summary>
        public static readonly FindingVerdict TRUE_POSITIVE = new FindingVerdict("TRUE_POSITIVE");

        /// <summary>
        /// Constructs a custom FindingVerdict for a value not among the defined constants.
        /// </summary>
        public FindingVerdict(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FindingVerdict FindValue(string value)
        {
            return FindValue<FindingVerdict>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FindingVerdict(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FlowVerdictValue.
    /// </summary>
    public class FlowVerdictValue : ConstantClass
    {
        /// <summary>
        /// Constant CONFIRMED for FlowVerdictValue
        /// </summary>
        public static readonly FlowVerdictValue CONFIRMED = new FlowVerdictValue("CONFIRMED");

        /// <summary>
        /// Constant DENIED for FlowVerdictValue
        /// </summary>
        public static readonly FlowVerdictValue DENIED = new FlowVerdictValue("DENIED");

        /// <summary>
        /// Constant INCONCLUSIVE for FlowVerdictValue
        /// </summary>
        public static readonly FlowVerdictValue INCONCLUSIVE = new FlowVerdictValue("INCONCLUSIVE");

        /// <summary>
        /// Constructs a custom FlowVerdictValue for a value not among the defined constants.
        /// </summary>
        public FlowVerdictValue(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FlowVerdictValue FindValue(string value)
        {
            return FindValue<FlowVerdictValue>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FlowVerdictValue(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FocusMode.
    /// </summary>
    public class FocusMode : ConstantClass
    {
        /// <summary>
        /// Constant COMPREHENSIVE for FocusMode
        /// </summary>
        public static readonly FocusMode COMPREHENSIVE = new FocusMode("COMPREHENSIVE");

        /// <summary>
        /// Constant FOCUSED for FocusMode
        /// </summary>
        public static readonly FocusMode FOCUSED = new FocusMode("FOCUSED");

        /// <summary>
        /// Constructs a custom FocusMode for a value not among the defined constants.
        /// </summary>
        public FocusMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FocusMode FindValue(string value)
        {
            return FindValue<FocusMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FocusMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GitLabTargetType.
    /// </summary>
    public class GitLabTargetType : ConstantClass
    {
        /// <summary>
        /// Constant GROUP for GitLabTargetType
        /// </summary>
        public static readonly GitLabTargetType GROUP = new GitLabTargetType("GROUP");

        /// <summary>
        /// Constant PROJECT for GitLabTargetType
        /// </summary>
        public static readonly GitLabTargetType PROJECT = new GitLabTargetType("PROJECT");

        /// <summary>
        /// Constructs a custom GitLabTargetType for a value not among the defined constants.
        /// </summary>
        public GitLabTargetType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GitLabTargetType FindValue(string value)
        {
            return FindValue<GitLabTargetType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GitLabTargetType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GitLabTokenRotation.
    /// </summary>
    public class GitLabTokenRotation : ConstantClass
    {
        /// <summary>
        /// Constant AUTOMATIC for GitLabTokenRotation
        /// </summary>
        public static readonly GitLabTokenRotation AUTOMATIC = new GitLabTokenRotation("AUTOMATIC");

        /// <summary>
        /// Constant NONE for GitLabTokenRotation
        /// </summary>
        public static readonly GitLabTokenRotation NONE = new GitLabTokenRotation("NONE");

        /// <summary>
        /// Constructs a custom GitLabTokenRotation for a value not among the defined constants.
        /// </summary>
        public GitLabTokenRotation(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GitLabTokenRotation FindValue(string value)
        {
            return FindValue<GitLabTokenRotation>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GitLabTokenRotation(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InspectorSeverity.
    /// </summary>
    public class InspectorSeverity : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for InspectorSeverity
        /// </summary>
        public static readonly InspectorSeverity CRITICAL = new InspectorSeverity("CRITICAL");

        /// <summary>
        /// Constant HIGH for InspectorSeverity
        /// </summary>
        public static readonly InspectorSeverity HIGH = new InspectorSeverity("HIGH");

        /// <summary>
        /// Constant LOW for InspectorSeverity
        /// </summary>
        public static readonly InspectorSeverity LOW = new InspectorSeverity("LOW");

        /// <summary>
        /// Constant MEDIUM for InspectorSeverity
        /// </summary>
        public static readonly InspectorSeverity MEDIUM = new InspectorSeverity("MEDIUM");

        /// <summary>
        /// Constant UNTRIAGED for InspectorSeverity
        /// </summary>
        public static readonly InspectorSeverity UNTRIAGED = new InspectorSeverity("UNTRIAGED");

        /// <summary>
        /// Constructs a custom InspectorSeverity for a value not among the defined constants.
        /// </summary>
        public InspectorSeverity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InspectorSeverity FindValue(string value)
        {
            return FindValue<InspectorSeverity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InspectorSeverity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IntegrationAuthorizationProviderType.
    /// </summary>
    public class IntegrationAuthorizationProviderType : ConstantClass
    {
        /// <summary>
        /// Constant GITHUB for IntegrationAuthorizationProviderType
        /// </summary>
        public static readonly IntegrationAuthorizationProviderType GITHUB = new IntegrationAuthorizationProviderType("GITHUB");

        /// <summary>
        /// Constructs a custom IntegrationAuthorizationProviderType for a value not among the defined constants.
        /// </summary>
        public IntegrationAuthorizationProviderType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IntegrationAuthorizationProviderType FindValue(string value)
        {
            return FindValue<IntegrationAuthorizationProviderType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IntegrationAuthorizationProviderType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IntegrationType.
    /// </summary>
    public class IntegrationType : ConstantClass
    {
        /// <summary>
        /// Constant GITHUB for IntegrationType
        /// </summary>
        public static readonly IntegrationType GITHUB = new IntegrationType("GITHUB");

        /// <summary>
        /// Constant GITLAB for IntegrationType
        /// </summary>
        public static readonly IntegrationType GITLAB = new IntegrationType("GITLAB");

        /// <summary>
        /// Constant S3 for IntegrationType
        /// </summary>
        public static readonly IntegrationType S3 = new IntegrationType("S3");

        /// <summary>
        /// Constructs a custom IntegrationType for a value not among the defined constants.
        /// </summary>
        public IntegrationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IntegrationType FindValue(string value)
        {
            return FindValue<IntegrationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IntegrationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IssueArtifactType.
    /// </summary>
    public class IssueArtifactType : ConstantClass
    {
        /// <summary>
        /// Constant AGENT_COMMUNICATION for IssueArtifactType
        /// </summary>
        public static readonly IssueArtifactType AGENT_COMMUNICATION = new IssueArtifactType("AGENT_COMMUNICATION");

        /// <summary>
        /// Constant DECISION for IssueArtifactType
        /// </summary>
        public static readonly IssueArtifactType DECISION = new IssueArtifactType("DECISION");

        /// <summary>
        /// Constant EVIDENCE for IssueArtifactType
        /// </summary>
        public static readonly IssueArtifactType EVIDENCE = new IssueArtifactType("EVIDENCE");

        /// <summary>
        /// Constant PATCH for IssueArtifactType
        /// </summary>
        public static readonly IssueArtifactType PATCH = new IssueArtifactType("PATCH");

        /// <summary>
        /// Constant REMEDIATION_PROPOSAL for IssueArtifactType
        /// </summary>
        public static readonly IssueArtifactType REMEDIATION_PROPOSAL = new IssueArtifactType("REMEDIATION_PROPOSAL");

        /// <summary>
        /// Constant VALIDATION_EVIDENCE for IssueArtifactType
        /// </summary>
        public static readonly IssueArtifactType VALIDATION_EVIDENCE = new IssueArtifactType("VALIDATION_EVIDENCE");

        /// <summary>
        /// Constructs a custom IssueArtifactType for a value not among the defined constants.
        /// </summary>
        public IssueArtifactType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IssueArtifactType FindValue(string value)
        {
            return FindValue<IssueArtifactType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IssueArtifactType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IssueEvidenceAvailability.
    /// </summary>
    public class IssueEvidenceAvailability : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for IssueEvidenceAvailability
        /// </summary>
        public static readonly IssueEvidenceAvailability AVAILABLE = new IssueEvidenceAvailability("AVAILABLE");

        /// <summary>
        /// Constant NONE for IssueEvidenceAvailability
        /// </summary>
        public static readonly IssueEvidenceAvailability NONE = new IssueEvidenceAvailability("NONE");

        /// <summary>
        /// Constructs a custom IssueEvidenceAvailability for a value not among the defined constants.
        /// </summary>
        public IssueEvidenceAvailability(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IssueEvidenceAvailability FindValue(string value)
        {
            return FindValue<IssueEvidenceAvailability>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IssueEvidenceAvailability(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IssuePatchDeliveryStatus.
    /// </summary>
    public class IssuePatchDeliveryStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for IssuePatchDeliveryStatus
        /// </summary>
        public static readonly IssuePatchDeliveryStatus FAILED = new IssuePatchDeliveryStatus("FAILED");

        /// <summary>
        /// Constant PENDING for IssuePatchDeliveryStatus
        /// </summary>
        public static readonly IssuePatchDeliveryStatus PENDING = new IssuePatchDeliveryStatus("PENDING");

        /// <summary>
        /// Constant SKIPPED for IssuePatchDeliveryStatus
        /// </summary>
        public static readonly IssuePatchDeliveryStatus SKIPPED = new IssuePatchDeliveryStatus("SKIPPED");

        /// <summary>
        /// Constant SUCCEEDED for IssuePatchDeliveryStatus
        /// </summary>
        public static readonly IssuePatchDeliveryStatus SUCCEEDED = new IssuePatchDeliveryStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom IssuePatchDeliveryStatus for a value not among the defined constants.
        /// </summary>
        public IssuePatchDeliveryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IssuePatchDeliveryStatus FindValue(string value)
        {
            return FindValue<IssuePatchDeliveryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IssuePatchDeliveryStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IssuePhase.
    /// </summary>
    public class IssuePhase : ConstantClass
    {
        /// <summary>
        /// Constant PRIORITIZATION for IssuePhase
        /// </summary>
        public static readonly IssuePhase PRIORITIZATION = new IssuePhase("PRIORITIZATION");

        /// <summary>
        /// Constant REMEDIATION for IssuePhase
        /// </summary>
        public static readonly IssuePhase REMEDIATION = new IssuePhase("REMEDIATION");

        /// <summary>
        /// Constant VALIDATION for IssuePhase
        /// </summary>
        public static readonly IssuePhase VALIDATION = new IssuePhase("VALIDATION");

        /// <summary>
        /// Constructs a custom IssuePhase for a value not among the defined constants.
        /// </summary>
        public IssuePhase(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IssuePhase FindValue(string value)
        {
            return FindValue<IssuePhase>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IssuePhase(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IssueSeverity.
    /// </summary>
    public class IssueSeverity : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for IssueSeverity
        /// </summary>
        public static readonly IssueSeverity CRITICAL = new IssueSeverity("CRITICAL");

        /// <summary>
        /// Constant HIGH for IssueSeverity
        /// </summary>
        public static readonly IssueSeverity HIGH = new IssueSeverity("HIGH");

        /// <summary>
        /// Constant LOW for IssueSeverity
        /// </summary>
        public static readonly IssueSeverity LOW = new IssueSeverity("LOW");

        /// <summary>
        /// Constant MEDIUM for IssueSeverity
        /// </summary>
        public static readonly IssueSeverity MEDIUM = new IssueSeverity("MEDIUM");

        /// <summary>
        /// Constructs a custom IssueSeverity for a value not among the defined constants.
        /// </summary>
        public IssueSeverity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IssueSeverity FindValue(string value)
        {
            return FindValue<IssueSeverity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IssueSeverity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IssueStatus.
    /// </summary>
    public class IssueStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for IssueStatus
        /// </summary>
        public static readonly IssueStatus COMPLETED = new IssueStatus("COMPLETED");

        /// <summary>
        /// Constant CREATED for IssueStatus
        /// </summary>
        public static readonly IssueStatus CREATED = new IssueStatus("CREATED");

        /// <summary>
        /// Constant FAILED for IssueStatus
        /// </summary>
        public static readonly IssueStatus FAILED = new IssueStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for IssueStatus
        /// </summary>
        public static readonly IssueStatus IN_PROGRESS = new IssueStatus("IN_PROGRESS");

        /// <summary>
        /// Constructs a custom IssueStatus for a value not among the defined constants.
        /// </summary>
        public IssueStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IssueStatus FindValue(string value)
        {
            return FindValue<IssueStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IssueStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IssueStatusReason.
    /// </summary>
    public class IssueStatusReason : ConstantClass
    {
        /// <summary>
        /// Constant INTERNAL_ERROR for IssueStatusReason
        /// </summary>
        public static readonly IssueStatusReason INTERNAL_ERROR = new IssueStatusReason("INTERNAL_ERROR");

        /// <summary>
        /// Constant REMEDIATION_FAILED for IssueStatusReason
        /// </summary>
        public static readonly IssueStatusReason REMEDIATION_FAILED = new IssueStatusReason("REMEDIATION_FAILED");

        /// <summary>
        /// Constructs a custom IssueStatusReason for a value not among the defined constants.
        /// </summary>
        public IssueStatusReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IssueStatusReason FindValue(string value)
        {
            return FindValue<IssueStatusReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IssueStatusReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type NotPursuedReason.
    /// </summary>
    public class NotPursuedReason : ConstantClass
    {
        /// <summary>
        /// Constant FOCUS_MODE for NotPursuedReason
        /// </summary>
        public static readonly NotPursuedReason FOCUS_MODE = new NotPursuedReason("FOCUS_MODE");

        /// <summary>
        /// Constant ISSUE_BUDGET for NotPursuedReason
        /// </summary>
        public static readonly NotPursuedReason ISSUE_BUDGET = new NotPursuedReason("ISSUE_BUDGET");

        /// <summary>
        /// Constructs a custom NotPursuedReason for a value not among the defined constants.
        /// </summary>
        public NotPursuedReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static NotPursuedReason FindValue(string value)
        {
            return FindValue<NotPursuedReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator NotPursuedReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type OAuthCodeChallengeMethod.
    /// </summary>
    public class OAuthCodeChallengeMethod : ConstantClass
    {
        /// <summary>
        /// Constant S256 for OAuthCodeChallengeMethod
        /// </summary>
        public static readonly OAuthCodeChallengeMethod S256 = new OAuthCodeChallengeMethod("S256");

        /// <summary>
        /// Constructs a custom OAuthCodeChallengeMethod for a value not among the defined constants.
        /// </summary>
        public OAuthCodeChallengeMethod(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static OAuthCodeChallengeMethod FindValue(string value)
        {
            return FindValue<OAuthCodeChallengeMethod>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator OAuthCodeChallengeMethod(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Operator.
    /// </summary>
    public class Operator : ConstantClass
    {
        /// <summary>
        /// Constant AT_LEAST for Operator
        /// </summary>
        public static readonly Operator AT_LEAST = new Operator("AT_LEAST");

        /// <summary>
        /// Constant EQUALS for Operator
        /// </summary>
        public static readonly Operator EQUALS = new Operator("EQUALS");

        /// <summary>
        /// Constant IN for Operator
        /// </summary>
        public static readonly Operator IN = new Operator("IN");

        /// <summary>
        /// Constant MATCHES for Operator
        /// </summary>
        public static readonly Operator MATCHES = new Operator("MATCHES");

        /// <summary>
        /// Constant NOT_EQUALS for Operator
        /// </summary>
        public static readonly Operator NOT_EQUALS = new Operator("NOT_EQUALS");

        /// <summary>
        /// Constant PRESENT for Operator
        /// </summary>
        public static readonly Operator PRESENT = new Operator("PRESENT");

        /// <summary>
        /// Constructs a custom Operator for a value not among the defined constants.
        /// </summary>
        public Operator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Operator FindValue(string value)
        {
            return FindValue<Operator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Operator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PackageAction.
    /// </summary>
    public class PackageAction : ConstantClass
    {
        /// <summary>
        /// Constant ALLOW for PackageAction
        /// </summary>
        public static readonly PackageAction ALLOW = new PackageAction("ALLOW");

        /// <summary>
        /// Constant DENY for PackageAction
        /// </summary>
        public static readonly PackageAction DENY = new PackageAction("DENY");

        /// <summary>
        /// Constructs a custom PackageAction for a value not among the defined constants.
        /// </summary>
        public PackageAction(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PackageAction FindValue(string value)
        {
            return FindValue<PackageAction>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PackageAction(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PatchCreationPolicy.
    /// </summary>
    public class PatchCreationPolicy : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for PatchCreationPolicy
        /// </summary>
        public static readonly PatchCreationPolicy DISABLED = new PatchCreationPolicy("DISABLED");

        /// <summary>
        /// Constant ENABLED for PatchCreationPolicy
        /// </summary>
        public static readonly PatchCreationPolicy ENABLED = new PatchCreationPolicy("ENABLED");

        /// <summary>
        /// Constructs a custom PatchCreationPolicy for a value not among the defined constants.
        /// </summary>
        public PatchCreationPolicy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PatchCreationPolicy FindValue(string value)
        {
            return FindValue<PatchCreationPolicy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PatchCreationPolicy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PatchFormat.
    /// </summary>
    public class PatchFormat : ConstantClass
    {
        /// <summary>
        /// Constant GIT_BINARY_DIFF for PatchFormat
        /// </summary>
        public static readonly PatchFormat GIT_BINARY_DIFF = new PatchFormat("GIT_BINARY_DIFF");

        /// <summary>
        /// Constant GIT_DIFF for PatchFormat
        /// </summary>
        public static readonly PatchFormat GIT_DIFF = new PatchFormat("GIT_DIFF");

        /// <summary>
        /// Constant GIT_MAILBOX_PATCH for PatchFormat
        /// </summary>
        public static readonly PatchFormat GIT_MAILBOX_PATCH = new PatchFormat("GIT_MAILBOX_PATCH");

        /// <summary>
        /// Constructs a custom PatchFormat for a value not among the defined constants.
        /// </summary>
        public PatchFormat(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PatchFormat FindValue(string value)
        {
            return FindValue<PatchFormat>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PatchFormat(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestAuthenticationProviderType.
    /// </summary>
    public class PentestAuthenticationProviderType : ConstantClass
    {
        /// <summary>
        /// Constant AWS_IAM_ROLE for PentestAuthenticationProviderType
        /// </summary>
        public static readonly PentestAuthenticationProviderType AWS_IAM_ROLE = new PentestAuthenticationProviderType("AWS_IAM_ROLE");

        /// <summary>
        /// Constant AWS_LAMBDA for PentestAuthenticationProviderType
        /// </summary>
        public static readonly PentestAuthenticationProviderType AWS_LAMBDA = new PentestAuthenticationProviderType("AWS_LAMBDA");

        /// <summary>
        /// Constant SECRETS_MANAGER for PentestAuthenticationProviderType
        /// </summary>
        public static readonly PentestAuthenticationProviderType SECRETS_MANAGER = new PentestAuthenticationProviderType("SECRETS_MANAGER");

        /// <summary>
        /// Constructs a custom PentestAuthenticationProviderType for a value not among the defined constants.
        /// </summary>
        public PentestAuthenticationProviderType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestAuthenticationProviderType FindValue(string value)
        {
            return FindValue<PentestAuthenticationProviderType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestAuthenticationProviderType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestCleanUpStrategy.
    /// </summary>
    public class PentestCleanUpStrategy : ConstantClass
    {
        /// <summary>
        /// Constant BEST_EFFORT_DELETE for PentestCleanUpStrategy
        /// </summary>
        public static readonly PentestCleanUpStrategy BEST_EFFORT_DELETE = new PentestCleanUpStrategy("BEST_EFFORT_DELETE");

        /// <summary>
        /// Constant RETAIN_ALL for PentestCleanUpStrategy
        /// </summary>
        public static readonly PentestCleanUpStrategy RETAIN_ALL = new PentestCleanUpStrategy("RETAIN_ALL");

        /// <summary>
        /// Constructs a custom PentestCleanUpStrategy for a value not among the defined constants.
        /// </summary>
        public PentestCleanUpStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestCleanUpStrategy FindValue(string value)
        {
            return FindValue<PentestCleanUpStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestCleanUpStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestCodeRemediationJobStatus.
    /// </summary>
    public class PentestCodeRemediationJobStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for PentestCodeRemediationJobStatus
        /// </summary>
        public static readonly PentestCodeRemediationJobStatus COMPLETED = new PentestCodeRemediationJobStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for PentestCodeRemediationJobStatus
        /// </summary>
        public static readonly PentestCodeRemediationJobStatus FAILED = new PentestCodeRemediationJobStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for PentestCodeRemediationJobStatus
        /// </summary>
        public static readonly PentestCodeRemediationJobStatus IN_PROGRESS = new PentestCodeRemediationJobStatus("IN_PROGRESS");

        /// <summary>
        /// Constant NO_CHANGE_REQUIRED for PentestCodeRemediationJobStatus
        /// </summary>
        public static readonly PentestCodeRemediationJobStatus NO_CHANGE_REQUIRED = new PentestCodeRemediationJobStatus("NO_CHANGE_REQUIRED");

        /// <summary>
        /// Constant UNKNOWN for PentestCodeRemediationJobStatus
        /// </summary>
        public static readonly PentestCodeRemediationJobStatus UNKNOWN = new PentestCodeRemediationJobStatus("UNKNOWN");

        /// <summary>
        /// Constructs a custom PentestCodeRemediationJobStatus for a value not among the defined constants.
        /// </summary>
        public PentestCodeRemediationJobStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestCodeRemediationJobStatus FindValue(string value)
        {
            return FindValue<PentestCodeRemediationJobStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestCodeRemediationJobStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestCodeRemediationStrategy.
    /// </summary>
    public class PentestCodeRemediationStrategy : ConstantClass
    {
        /// <summary>
        /// Constant AUTOMATIC for PentestCodeRemediationStrategy
        /// </summary>
        public static readonly PentestCodeRemediationStrategy AUTOMATIC = new PentestCodeRemediationStrategy("AUTOMATIC");

        /// <summary>
        /// Constant DISABLED for PentestCodeRemediationStrategy
        /// </summary>
        public static readonly PentestCodeRemediationStrategy DISABLED = new PentestCodeRemediationStrategy("DISABLED");

        /// <summary>
        /// Constructs a custom PentestCodeRemediationStrategy for a value not among the defined constants.
        /// </summary>
        public PentestCodeRemediationStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestCodeRemediationStrategy FindValue(string value)
        {
            return FindValue<PentestCodeRemediationStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestCodeRemediationStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestCodeRemediationTaskStatus.
    /// </summary>
    public class PentestCodeRemediationTaskStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for PentestCodeRemediationTaskStatus
        /// </summary>
        public static readonly PentestCodeRemediationTaskStatus COMPLETED = new PentestCodeRemediationTaskStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for PentestCodeRemediationTaskStatus
        /// </summary>
        public static readonly PentestCodeRemediationTaskStatus FAILED = new PentestCodeRemediationTaskStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for PentestCodeRemediationTaskStatus
        /// </summary>
        public static readonly PentestCodeRemediationTaskStatus IN_PROGRESS = new PentestCodeRemediationTaskStatus("IN_PROGRESS");

        /// <summary>
        /// Constructs a custom PentestCodeRemediationTaskStatus for a value not among the defined constants.
        /// </summary>
        public PentestCodeRemediationTaskStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestCodeRemediationTaskStatus FindValue(string value)
        {
            return FindValue<PentestCodeRemediationTaskStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestCodeRemediationTaskStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestConfidenceLevel.
    /// </summary>
    public class PentestConfidenceLevel : ConstantClass
    {
        /// <summary>
        /// Constant FALSE_POSITIVE for PentestConfidenceLevel
        /// </summary>
        public static readonly PentestConfidenceLevel FALSE_POSITIVE = new PentestConfidenceLevel("FALSE_POSITIVE");

        /// <summary>
        /// Constant HIGH for PentestConfidenceLevel
        /// </summary>
        public static readonly PentestConfidenceLevel HIGH = new PentestConfidenceLevel("HIGH");

        /// <summary>
        /// Constant LOW for PentestConfidenceLevel
        /// </summary>
        public static readonly PentestConfidenceLevel LOW = new PentestConfidenceLevel("LOW");

        /// <summary>
        /// Constant MEDIUM for PentestConfidenceLevel
        /// </summary>
        public static readonly PentestConfidenceLevel MEDIUM = new PentestConfidenceLevel("MEDIUM");

        /// <summary>
        /// Constant UNCONFIRMED for PentestConfidenceLevel
        /// </summary>
        public static readonly PentestConfidenceLevel UNCONFIRMED = new PentestConfidenceLevel("UNCONFIRMED");

        /// <summary>
        /// Constructs a custom PentestConfidenceLevel for a value not among the defined constants.
        /// </summary>
        public PentestConfidenceLevel(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestConfidenceLevel FindValue(string value)
        {
            return FindValue<PentestConfidenceLevel>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestConfidenceLevel(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestContextType.
    /// </summary>
    public class PentestContextType : ConstantClass
    {
        /// <summary>
        /// Constant CLIENT_ERROR for PentestContextType
        /// </summary>
        public static readonly PentestContextType CLIENT_ERROR = new PentestContextType("CLIENT_ERROR");

        /// <summary>
        /// Constant ERROR for PentestContextType
        /// </summary>
        public static readonly PentestContextType ERROR = new PentestContextType("ERROR");

        /// <summary>
        /// Constant INFO for PentestContextType
        /// </summary>
        public static readonly PentestContextType INFO = new PentestContextType("INFO");

        /// <summary>
        /// Constant WARNING for PentestContextType
        /// </summary>
        public static readonly PentestContextType WARNING = new PentestContextType("WARNING");

        /// <summary>
        /// Constructs a custom PentestContextType for a value not among the defined constants.
        /// </summary>
        public PentestContextType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestContextType FindValue(string value)
        {
            return FindValue<PentestContextType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestContextType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestErrorCode.
    /// </summary>
    public class PentestErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant CLIENT_ERROR for PentestErrorCode
        /// </summary>
        public static readonly PentestErrorCode CLIENT_ERROR = new PentestErrorCode("CLIENT_ERROR");

        /// <summary>
        /// Constant INTERNAL_ERROR for PentestErrorCode
        /// </summary>
        public static readonly PentestErrorCode INTERNAL_ERROR = new PentestErrorCode("INTERNAL_ERROR");

        /// <summary>
        /// Constant STOPPED_BY_USER for PentestErrorCode
        /// </summary>
        public static readonly PentestErrorCode STOPPED_BY_USER = new PentestErrorCode("STOPPED_BY_USER");

        /// <summary>
        /// Constructs a custom PentestErrorCode for a value not among the defined constants.
        /// </summary>
        public PentestErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestErrorCode FindValue(string value)
        {
            return FindValue<PentestErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestFindingStatus.
    /// </summary>
    public class PentestFindingStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACCEPTED for PentestFindingStatus
        /// </summary>
        public static readonly PentestFindingStatus ACCEPTED = new PentestFindingStatus("ACCEPTED");

        /// <summary>
        /// Constant ACTIVE for PentestFindingStatus
        /// </summary>
        public static readonly PentestFindingStatus ACTIVE = new PentestFindingStatus("ACTIVE");

        /// <summary>
        /// Constant FALSE_POSITIVE for PentestFindingStatus
        /// </summary>
        public static readonly PentestFindingStatus FALSE_POSITIVE = new PentestFindingStatus("FALSE_POSITIVE");

        /// <summary>
        /// Constant RESOLVED for PentestFindingStatus
        /// </summary>
        public static readonly PentestFindingStatus RESOLVED = new PentestFindingStatus("RESOLVED");

        /// <summary>
        /// Constructs a custom PentestFindingStatus for a value not among the defined constants.
        /// </summary>
        public PentestFindingStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestFindingStatus FindValue(string value)
        {
            return FindValue<PentestFindingStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestFindingStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestFindingValidationStatus.
    /// </summary>
    public class PentestFindingValidationStatus : ConstantClass
    {
        /// <summary>
        /// Constant CONFIRMED for PentestFindingValidationStatus
        /// </summary>
        public static readonly PentestFindingValidationStatus CONFIRMED = new PentestFindingValidationStatus("CONFIRMED");

        /// <summary>
        /// Constant NOT_REPRODUCED for PentestFindingValidationStatus
        /// </summary>
        public static readonly PentestFindingValidationStatus NOT_REPRODUCED = new PentestFindingValidationStatus("NOT_REPRODUCED");

        /// <summary>
        /// Constant NOT_VALIDATED for PentestFindingValidationStatus
        /// </summary>
        public static readonly PentestFindingValidationStatus NOT_VALIDATED = new PentestFindingValidationStatus("NOT_VALIDATED");

        /// <summary>
        /// Constant VALIDATING for PentestFindingValidationStatus
        /// </summary>
        public static readonly PentestFindingValidationStatus VALIDATING = new PentestFindingValidationStatus("VALIDATING");

        /// <summary>
        /// Constant VALIDATION_FAILED for PentestFindingValidationStatus
        /// </summary>
        public static readonly PentestFindingValidationStatus VALIDATION_FAILED = new PentestFindingValidationStatus("VALIDATION_FAILED");

        /// <summary>
        /// Constructs a custom PentestFindingValidationStatus for a value not among the defined constants.
        /// </summary>
        public PentestFindingValidationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestFindingValidationStatus FindValue(string value)
        {
            return FindValue<PentestFindingValidationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestFindingValidationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestJobStatus.
    /// </summary>
    public class PentestJobStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for PentestJobStatus
        /// </summary>
        public static readonly PentestJobStatus COMPLETED = new PentestJobStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for PentestJobStatus
        /// </summary>
        public static readonly PentestJobStatus FAILED = new PentestJobStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for PentestJobStatus
        /// </summary>
        public static readonly PentestJobStatus IN_PROGRESS = new PentestJobStatus("IN_PROGRESS");

        /// <summary>
        /// Constant STOPPED for PentestJobStatus
        /// </summary>
        public static readonly PentestJobStatus STOPPED = new PentestJobStatus("STOPPED");

        /// <summary>
        /// Constant STOPPING for PentestJobStatus
        /// </summary>
        public static readonly PentestJobStatus STOPPING = new PentestJobStatus("STOPPING");

        /// <summary>
        /// Constructs a custom PentestJobStatus for a value not among the defined constants.
        /// </summary>
        public PentestJobStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestJobStatus FindValue(string value)
        {
            return FindValue<PentestJobStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestJobStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestJobType.
    /// </summary>
    public class PentestJobType : ConstantClass
    {
        /// <summary>
        /// Constant FULL for PentestJobType
        /// </summary>
        public static readonly PentestJobType FULL = new PentestJobType("FULL");

        /// <summary>
        /// Constant REVALIDATION for PentestJobType
        /// </summary>
        public static readonly PentestJobType REVALIDATION = new PentestJobType("REVALIDATION");

        /// <summary>
        /// Constructs a custom PentestJobType for a value not among the defined constants.
        /// </summary>
        public PentestJobType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestJobType FindValue(string value)
        {
            return FindValue<PentestJobType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestJobType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestLogType.
    /// </summary>
    public class PentestLogType : ConstantClass
    {
        /// <summary>
        /// Constant CLOUDWATCH for PentestLogType
        /// </summary>
        public static readonly PentestLogType CLOUDWATCH = new PentestLogType("CLOUDWATCH");

        /// <summary>
        /// Constructs a custom PentestLogType for a value not among the defined constants.
        /// </summary>
        public PentestLogType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestLogType FindValue(string value)
        {
            return FindValue<PentestLogType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestLogType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestNetworkTrafficRuleEffect.
    /// </summary>
    public class PentestNetworkTrafficRuleEffect : ConstantClass
    {
        /// <summary>
        /// Constant ALLOW for PentestNetworkTrafficRuleEffect
        /// </summary>
        public static readonly PentestNetworkTrafficRuleEffect ALLOW = new PentestNetworkTrafficRuleEffect("ALLOW");

        /// <summary>
        /// Constant DENY for PentestNetworkTrafficRuleEffect
        /// </summary>
        public static readonly PentestNetworkTrafficRuleEffect DENY = new PentestNetworkTrafficRuleEffect("DENY");

        /// <summary>
        /// Constructs a custom PentestNetworkTrafficRuleEffect for a value not among the defined constants.
        /// </summary>
        public PentestNetworkTrafficRuleEffect(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestNetworkTrafficRuleEffect FindValue(string value)
        {
            return FindValue<PentestNetworkTrafficRuleEffect>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestNetworkTrafficRuleEffect(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestNetworkTrafficRuleType.
    /// </summary>
    public class PentestNetworkTrafficRuleType : ConstantClass
    {
        /// <summary>
        /// Constant URL for PentestNetworkTrafficRuleType
        /// </summary>
        public static readonly PentestNetworkTrafficRuleType URL = new PentestNetworkTrafficRuleType("URL");

        /// <summary>
        /// Constructs a custom PentestNetworkTrafficRuleType for a value not among the defined constants.
        /// </summary>
        public PentestNetworkTrafficRuleType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestNetworkTrafficRuleType FindValue(string value)
        {
            return FindValue<PentestNetworkTrafficRuleType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestNetworkTrafficRuleType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestRepositoryAccessType.
    /// </summary>
    public class PentestRepositoryAccessType : ConstantClass
    {
        /// <summary>
        /// Constant PRIVATE for PentestRepositoryAccessType
        /// </summary>
        public static readonly PentestRepositoryAccessType PRIVATE = new PentestRepositoryAccessType("PRIVATE");

        /// <summary>
        /// Constant PUBLIC for PentestRepositoryAccessType
        /// </summary>
        public static readonly PentestRepositoryAccessType PUBLIC = new PentestRepositoryAccessType("PUBLIC");

        /// <summary>
        /// Constructs a custom PentestRepositoryAccessType for a value not among the defined constants.
        /// </summary>
        public PentestRepositoryAccessType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestRepositoryAccessType FindValue(string value)
        {
            return FindValue<PentestRepositoryAccessType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestRepositoryAccessType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestResourceType.
    /// </summary>
    public class PentestResourceType : ConstantClass
    {
        /// <summary>
        /// Constant CODE_REPOSITORY for PentestResourceType
        /// </summary>
        public static readonly PentestResourceType CODE_REPOSITORY = new PentestResourceType("CODE_REPOSITORY");

        /// <summary>
        /// Constructs a custom PentestResourceType for a value not among the defined constants.
        /// </summary>
        public PentestResourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestResourceType FindValue(string value)
        {
            return FindValue<PentestResourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestResourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestRiskLevel.
    /// </summary>
    public class PentestRiskLevel : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for PentestRiskLevel
        /// </summary>
        public static readonly PentestRiskLevel CRITICAL = new PentestRiskLevel("CRITICAL");

        /// <summary>
        /// Constant HIGH for PentestRiskLevel
        /// </summary>
        public static readonly PentestRiskLevel HIGH = new PentestRiskLevel("HIGH");

        /// <summary>
        /// Constant INFORMATIONAL for PentestRiskLevel
        /// </summary>
        public static readonly PentestRiskLevel INFORMATIONAL = new PentestRiskLevel("INFORMATIONAL");

        /// <summary>
        /// Constant LOW for PentestRiskLevel
        /// </summary>
        public static readonly PentestRiskLevel LOW = new PentestRiskLevel("LOW");

        /// <summary>
        /// Constant MEDIUM for PentestRiskLevel
        /// </summary>
        public static readonly PentestRiskLevel MEDIUM = new PentestRiskLevel("MEDIUM");

        /// <summary>
        /// Constant UNKNOWN for PentestRiskLevel
        /// </summary>
        public static readonly PentestRiskLevel UNKNOWN = new PentestRiskLevel("UNKNOWN");

        /// <summary>
        /// Constructs a custom PentestRiskLevel for a value not among the defined constants.
        /// </summary>
        public PentestRiskLevel(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestRiskLevel FindValue(string value)
        {
            return FindValue<PentestRiskLevel>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestRiskLevel(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestRiskType.
    /// </summary>
    public class PentestRiskType : ConstantClass
    {
        /// <summary>
        /// Constant ARBITRARY_FILE_UPLOAD for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType ARBITRARY_FILE_UPLOAD = new PentestRiskType("ARBITRARY_FILE_UPLOAD");

        /// <summary>
        /// Constant BUSINESS_LOGIC_VULNERABILITIES for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType BUSINESS_LOGIC_VULNERABILITIES = new PentestRiskType("BUSINESS_LOGIC_VULNERABILITIES");

        /// <summary>
        /// Constant CODE_INJECTION for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType CODE_INJECTION = new PentestRiskType("CODE_INJECTION");

        /// <summary>
        /// Constant COMMAND_INJECTION for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType COMMAND_INJECTION = new PentestRiskType("COMMAND_INJECTION");

        /// <summary>
        /// Constant CROSS_SITE_SCRIPTING for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType CROSS_SITE_SCRIPTING = new PentestRiskType("CROSS_SITE_SCRIPTING");

        /// <summary>
        /// Constant CRYPTOGRAPHIC_VULNERABILITIES for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType CRYPTOGRAPHIC_VULNERABILITIES = new PentestRiskType("CRYPTOGRAPHIC_VULNERABILITIES");

        /// <summary>
        /// Constant DATABASE_ACCESS for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType DATABASE_ACCESS = new PentestRiskType("DATABASE_ACCESS");

        /// <summary>
        /// Constant DATABASE_MODIFICATION for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType DATABASE_MODIFICATION = new PentestRiskType("DATABASE_MODIFICATION");

        /// <summary>
        /// Constant DEFAULT_CREDENTIALS for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType DEFAULT_CREDENTIALS = new PentestRiskType("DEFAULT_CREDENTIALS");

        /// <summary>
        /// Constant DENIAL_OF_SERVICE for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType DENIAL_OF_SERVICE = new PentestRiskType("DENIAL_OF_SERVICE");

        /// <summary>
        /// Constant FILE_ACCESS for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType FILE_ACCESS = new PentestRiskType("FILE_ACCESS");

        /// <summary>
        /// Constant FILE_CREATION for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType FILE_CREATION = new PentestRiskType("FILE_CREATION");

        /// <summary>
        /// Constant FILE_DELETION for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType FILE_DELETION = new PentestRiskType("FILE_DELETION");

        /// <summary>
        /// Constant GRAPHQL_VULNERABILITIES for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType GRAPHQL_VULNERABILITIES = new PentestRiskType("GRAPHQL_VULNERABILITIES");

        /// <summary>
        /// Constant INFORMATION_DISCLOSURE for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType INFORMATION_DISCLOSURE = new PentestRiskType("INFORMATION_DISCLOSURE");

        /// <summary>
        /// Constant INSECURE_DESERIALIZATION for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType INSECURE_DESERIALIZATION = new PentestRiskType("INSECURE_DESERIALIZATION");

        /// <summary>
        /// Constant INSECURE_DIRECT_OBJECT_REFERENCE for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType INSECURE_DIRECT_OBJECT_REFERENCE = new PentestRiskType("INSECURE_DIRECT_OBJECT_REFERENCE");

        /// <summary>
        /// Constant JSON_WEB_TOKEN_VULNERABILITIES for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType JSON_WEB_TOKEN_VULNERABILITIES = new PentestRiskType("JSON_WEB_TOKEN_VULNERABILITIES");

        /// <summary>
        /// Constant LOCAL_FILE_INCLUSION for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType LOCAL_FILE_INCLUSION = new PentestRiskType("LOCAL_FILE_INCLUSION");

        /// <summary>
        /// Constant OTHER for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType OTHER = new PentestRiskType("OTHER");

        /// <summary>
        /// Constant OUTBOUND_SERVICE_REQUEST for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType OUTBOUND_SERVICE_REQUEST = new PentestRiskType("OUTBOUND_SERVICE_REQUEST");

        /// <summary>
        /// Constant PATH_TRAVERSAL for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType PATH_TRAVERSAL = new PentestRiskType("PATH_TRAVERSAL");

        /// <summary>
        /// Constant PRIVILEGE_ESCALATION for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType PRIVILEGE_ESCALATION = new PentestRiskType("PRIVILEGE_ESCALATION");

        /// <summary>
        /// Constant SERVER_SIDE_REQUEST_FORGERY for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType SERVER_SIDE_REQUEST_FORGERY = new PentestRiskType("SERVER_SIDE_REQUEST_FORGERY");

        /// <summary>
        /// Constant SERVER_SIDE_TEMPLATE_INJECTION for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType SERVER_SIDE_TEMPLATE_INJECTION = new PentestRiskType("SERVER_SIDE_TEMPLATE_INJECTION");

        /// <summary>
        /// Constant SQL_INJECTION for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType SQL_INJECTION = new PentestRiskType("SQL_INJECTION");

        /// <summary>
        /// Constant UNKNOWN for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType UNKNOWN = new PentestRiskType("UNKNOWN");

        /// <summary>
        /// Constant XML_EXTERNAL_ENTITY for PentestRiskType
        /// </summary>
        public static readonly PentestRiskType XML_EXTERNAL_ENTITY = new PentestRiskType("XML_EXTERNAL_ENTITY");

        /// <summary>
        /// Constructs a custom PentestRiskType for a value not among the defined constants.
        /// </summary>
        public PentestRiskType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestRiskType FindValue(string value)
        {
            return FindValue<PentestRiskType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestRiskType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestSkillType.
    /// </summary>
    public class PentestSkillType : ConstantClass
    {
        /// <summary>
        /// Constant FINDING_PERSONALIZATION for PentestSkillType
        /// </summary>
        public static readonly PentestSkillType FINDING_PERSONALIZATION = new PentestSkillType("FINDING_PERSONALIZATION");

        /// <summary>
        /// Constant LOGIN_OPTIMIZATION for PentestSkillType
        /// </summary>
        public static readonly PentestSkillType LOGIN_OPTIMIZATION = new PentestSkillType("LOGIN_OPTIMIZATION");

        /// <summary>
        /// Constructs a custom PentestSkillType for a value not among the defined constants.
        /// </summary>
        public PentestSkillType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestSkillType FindValue(string value)
        {
            return FindValue<PentestSkillType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestSkillType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestStepName.
    /// </summary>
    public class PentestStepName : ConstantClass
    {
        /// <summary>
        /// Constant FINALIZING for PentestStepName
        /// </summary>
        public static readonly PentestStepName FINALIZING = new PentestStepName("FINALIZING");

        /// <summary>
        /// Constant PENTEST for PentestStepName
        /// </summary>
        public static readonly PentestStepName PENTEST = new PentestStepName("PENTEST");

        /// <summary>
        /// Constant PREFLIGHT for PentestStepName
        /// </summary>
        public static readonly PentestStepName PREFLIGHT = new PentestStepName("PREFLIGHT");

        /// <summary>
        /// Constant STATIC_ANALYSIS for PentestStepName
        /// </summary>
        public static readonly PentestStepName STATIC_ANALYSIS = new PentestStepName("STATIC_ANALYSIS");

        /// <summary>
        /// Constructs a custom PentestStepName for a value not among the defined constants.
        /// </summary>
        public PentestStepName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestStepName FindValue(string value)
        {
            return FindValue<PentestStepName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestStepName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestStepStatus.
    /// </summary>
    public class PentestStepStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for PentestStepStatus
        /// </summary>
        public static readonly PentestStepStatus COMPLETED = new PentestStepStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for PentestStepStatus
        /// </summary>
        public static readonly PentestStepStatus FAILED = new PentestStepStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for PentestStepStatus
        /// </summary>
        public static readonly PentestStepStatus IN_PROGRESS = new PentestStepStatus("IN_PROGRESS");

        /// <summary>
        /// Constant NOT_STARTED for PentestStepStatus
        /// </summary>
        public static readonly PentestStepStatus NOT_STARTED = new PentestStepStatus("NOT_STARTED");

        /// <summary>
        /// Constant STOPPED for PentestStepStatus
        /// </summary>
        public static readonly PentestStepStatus STOPPED = new PentestStepStatus("STOPPED");

        /// <summary>
        /// Constructs a custom PentestStepStatus for a value not among the defined constants.
        /// </summary>
        public PentestStepStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestStepStatus FindValue(string value)
        {
            return FindValue<PentestStepStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestStepStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestTaskExecutionStatus.
    /// </summary>
    public class PentestTaskExecutionStatus : ConstantClass
    {
        /// <summary>
        /// Constant ABORTED for PentestTaskExecutionStatus
        /// </summary>
        public static readonly PentestTaskExecutionStatus ABORTED = new PentestTaskExecutionStatus("ABORTED");

        /// <summary>
        /// Constant COMPLETED for PentestTaskExecutionStatus
        /// </summary>
        public static readonly PentestTaskExecutionStatus COMPLETED = new PentestTaskExecutionStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for PentestTaskExecutionStatus
        /// </summary>
        public static readonly PentestTaskExecutionStatus FAILED = new PentestTaskExecutionStatus("FAILED");

        /// <summary>
        /// Constant INTERNAL_ERROR for PentestTaskExecutionStatus
        /// </summary>
        public static readonly PentestTaskExecutionStatus INTERNAL_ERROR = new PentestTaskExecutionStatus("INTERNAL_ERROR");

        /// <summary>
        /// Constant IN_PROGRESS for PentestTaskExecutionStatus
        /// </summary>
        public static readonly PentestTaskExecutionStatus IN_PROGRESS = new PentestTaskExecutionStatus("IN_PROGRESS");

        /// <summary>
        /// Constructs a custom PentestTaskExecutionStatus for a value not among the defined constants.
        /// </summary>
        public PentestTaskExecutionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestTaskExecutionStatus FindValue(string value)
        {
            return FindValue<PentestTaskExecutionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestTaskExecutionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestThreatActor.
    /// </summary>
    public class PentestThreatActor : ConstantClass
    {
        /// <summary>
        /// Constant AGENT for PentestThreatActor
        /// </summary>
        public static readonly PentestThreatActor AGENT = new PentestThreatActor("AGENT");

        /// <summary>
        /// Constant CUSTOMER for PentestThreatActor
        /// </summary>
        public static readonly PentestThreatActor CUSTOMER = new PentestThreatActor("CUSTOMER");

        /// <summary>
        /// Constructs a custom PentestThreatActor for a value not among the defined constants.
        /// </summary>
        public PentestThreatActor(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestThreatActor FindValue(string value)
        {
            return FindValue<PentestThreatActor>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestThreatActor(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestThreatModelingStrategy.
    /// </summary>
    public class PentestThreatModelingStrategy : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for PentestThreatModelingStrategy
        /// </summary>
        public static readonly PentestThreatModelingStrategy DISABLED = new PentestThreatModelingStrategy("DISABLED");

        /// <summary>
        /// Constant EVERY_RUN for PentestThreatModelingStrategy
        /// </summary>
        public static readonly PentestThreatModelingStrategy EVERY_RUN = new PentestThreatModelingStrategy("EVERY_RUN");

        /// <summary>
        /// Constant ONCE for PentestThreatModelingStrategy
        /// </summary>
        public static readonly PentestThreatModelingStrategy ONCE = new PentestThreatModelingStrategy("ONCE");

        /// <summary>
        /// Constructs a custom PentestThreatModelingStrategy for a value not among the defined constants.
        /// </summary>
        public PentestThreatModelingStrategy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestThreatModelingStrategy FindValue(string value)
        {
            return FindValue<PentestThreatModelingStrategy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestThreatModelingStrategy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestThreatSeverity.
    /// </summary>
    public class PentestThreatSeverity : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for PentestThreatSeverity
        /// </summary>
        public static readonly PentestThreatSeverity CRITICAL = new PentestThreatSeverity("CRITICAL");

        /// <summary>
        /// Constant HIGH for PentestThreatSeverity
        /// </summary>
        public static readonly PentestThreatSeverity HIGH = new PentestThreatSeverity("HIGH");

        /// <summary>
        /// Constant INFO for PentestThreatSeverity
        /// </summary>
        public static readonly PentestThreatSeverity INFO = new PentestThreatSeverity("INFO");

        /// <summary>
        /// Constant LOW for PentestThreatSeverity
        /// </summary>
        public static readonly PentestThreatSeverity LOW = new PentestThreatSeverity("LOW");

        /// <summary>
        /// Constant MEDIUM for PentestThreatSeverity
        /// </summary>
        public static readonly PentestThreatSeverity MEDIUM = new PentestThreatSeverity("MEDIUM");

        /// <summary>
        /// Constructs a custom PentestThreatSeverity for a value not among the defined constants.
        /// </summary>
        public PentestThreatSeverity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestThreatSeverity FindValue(string value)
        {
            return FindValue<PentestThreatSeverity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestThreatSeverity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PentestThreatStatus.
    /// </summary>
    public class PentestThreatStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISMISSED for PentestThreatStatus
        /// </summary>
        public static readonly PentestThreatStatus DISMISSED = new PentestThreatStatus("DISMISSED");

        /// <summary>
        /// Constant OPEN for PentestThreatStatus
        /// </summary>
        public static readonly PentestThreatStatus OPEN = new PentestThreatStatus("OPEN");

        /// <summary>
        /// Constant RESOLVED for PentestThreatStatus
        /// </summary>
        public static readonly PentestThreatStatus RESOLVED = new PentestThreatStatus("RESOLVED");

        /// <summary>
        /// Constructs a custom PentestThreatStatus for a value not among the defined constants.
        /// </summary>
        public PentestThreatStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PentestThreatStatus FindValue(string value)
        {
            return FindValue<PentestThreatStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PentestThreatStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PolicyEnforcementMode.
    /// </summary>
    public class PolicyEnforcementMode : ConstantClass
    {
        /// <summary>
        /// Constant AUDIT for PolicyEnforcementMode
        /// </summary>
        public static readonly PolicyEnforcementMode AUDIT = new PolicyEnforcementMode("AUDIT");

        /// <summary>
        /// Constant ENFORCE for PolicyEnforcementMode
        /// </summary>
        public static readonly PolicyEnforcementMode ENFORCE = new PolicyEnforcementMode("ENFORCE");

        /// <summary>
        /// Constructs a custom PolicyEnforcementMode for a value not among the defined constants.
        /// </summary>
        public PolicyEnforcementMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PolicyEnforcementMode FindValue(string value)
        {
            return FindValue<PolicyEnforcementMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PolicyEnforcementMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScanFailureStage.
    /// </summary>
    public class ScanFailureStage : ConstantClass
    {
        /// <summary>
        /// Constant BUILDING for ScanFailureStage
        /// </summary>
        public static readonly ScanFailureStage BUILDING = new ScanFailureStage("BUILDING");

        /// <summary>
        /// Constant SCANNING for ScanFailureStage
        /// </summary>
        public static readonly ScanFailureStage SCANNING = new ScanFailureStage("SCANNING");

        /// <summary>
        /// Constant SUBMITTED for ScanFailureStage
        /// </summary>
        public static readonly ScanFailureStage SUBMITTED = new ScanFailureStage("SUBMITTED");

        /// <summary>
        /// Constant WAITING_FOR_BUILD for ScanFailureStage
        /// </summary>
        public static readonly ScanFailureStage WAITING_FOR_BUILD = new ScanFailureStage("WAITING_FOR_BUILD");

        /// <summary>
        /// Constant WAITING_FOR_SCAN for ScanFailureStage
        /// </summary>
        public static readonly ScanFailureStage WAITING_FOR_SCAN = new ScanFailureStage("WAITING_FOR_SCAN");

        /// <summary>
        /// Constructs a custom ScanFailureStage for a value not among the defined constants.
        /// </summary>
        public ScanFailureStage(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScanFailureStage FindValue(string value)
        {
            return FindValue<ScanFailureStage>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScanFailureStage(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScanOrigin.
    /// </summary>
    public class ScanOrigin : ConstantClass
    {
        /// <summary>
        /// Constant MANUAL for ScanOrigin
        /// </summary>
        public static readonly ScanOrigin MANUAL = new ScanOrigin("MANUAL");

        /// <summary>
        /// Constant SCHEDULED for ScanOrigin
        /// </summary>
        public static readonly ScanOrigin SCHEDULED = new ScanOrigin("SCHEDULED");

        /// <summary>
        /// Constructs a custom ScanOrigin for a value not among the defined constants.
        /// </summary>
        public ScanOrigin(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScanOrigin FindValue(string value)
        {
            return FindValue<ScanOrigin>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScanOrigin(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScanStatus.
    /// </summary>
    public class ScanStatus : ConstantClass
    {
        /// <summary>
        /// Constant BUILDING for ScanStatus
        /// </summary>
        public static readonly ScanStatus BUILDING = new ScanStatus("BUILDING");

        /// <summary>
        /// Constant FAILED for ScanStatus
        /// </summary>
        public static readonly ScanStatus FAILED = new ScanStatus("FAILED");

        /// <summary>
        /// Constant SCANNING for ScanStatus
        /// </summary>
        public static readonly ScanStatus SCANNING = new ScanStatus("SCANNING");

        /// <summary>
        /// Constant SUBMITTED for ScanStatus
        /// </summary>
        public static readonly ScanStatus SUBMITTED = new ScanStatus("SUBMITTED");

        /// <summary>
        /// Constant SUCCEEDED for ScanStatus
        /// </summary>
        public static readonly ScanStatus SUCCEEDED = new ScanStatus("SUCCEEDED");

        /// <summary>
        /// Constant WAITING_FOR_BUILD for ScanStatus
        /// </summary>
        public static readonly ScanStatus WAITING_FOR_BUILD = new ScanStatus("WAITING_FOR_BUILD");

        /// <summary>
        /// Constant WAITING_FOR_SCAN for ScanStatus
        /// </summary>
        public static readonly ScanStatus WAITING_FOR_SCAN = new ScanStatus("WAITING_FOR_SCAN");

        /// <summary>
        /// Constructs a custom ScanStatus for a value not among the defined constants.
        /// </summary>
        public ScanStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScanStatus FindValue(string value)
        {
            return FindValue<ScanStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScanStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Signal.
    /// </summary>
    public class Signal : ConstantClass
    {
        /// <summary>
        /// Constant INSPECTOR_SEVERITY for Signal
        /// </summary>
        public static readonly Signal INSPECTOR_SEVERITY = new Signal("INSPECTOR_SEVERITY");

        /// <summary>
        /// Constant KEV for Signal
        /// </summary>
        public static readonly Signal KEV = new Signal("KEV");

        /// <summary>
        /// Constant MALICIOUS for Signal
        /// </summary>
        public static readonly Signal MALICIOUS = new Signal("MALICIOUS");

        /// <summary>
        /// Constant PACKAGE_IDENTITY for Signal
        /// </summary>
        public static readonly Signal PACKAGE_IDENTITY = new Signal("PACKAGE_IDENTITY");

        /// <summary>
        /// Constructs a custom Signal for a value not among the defined constants.
        /// </summary>
        public Signal(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Signal FindValue(string value)
        {
            return FindValue<Signal>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Signal(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SignalAccessLevel.
    /// </summary>
    public class SignalAccessLevel : ConstantClass
    {
        /// <summary>
        /// Constant ANY_AUTHENTICATED for SignalAccessLevel
        /// </summary>
        public static readonly SignalAccessLevel ANY_AUTHENTICATED = new SignalAccessLevel("ANY_AUTHENTICATED");

        /// <summary>
        /// Constant NONE for SignalAccessLevel
        /// </summary>
        public static readonly SignalAccessLevel NONE = new SignalAccessLevel("NONE");

        /// <summary>
        /// Constant PRIVILEGED for SignalAccessLevel
        /// </summary>
        public static readonly SignalAccessLevel PRIVILEGED = new SignalAccessLevel("PRIVILEGED");

        /// <summary>
        /// Constructs a custom SignalAccessLevel for a value not among the defined constants.
        /// </summary>
        public SignalAccessLevel(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SignalAccessLevel FindValue(string value)
        {
            return FindValue<SignalAccessLevel>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SignalAccessLevel(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SignalAttackerGains.
    /// </summary>
    public class SignalAttackerGains : ConstantClass
    {
        /// <summary>
        /// Constant EXECUTE for SignalAttackerGains
        /// </summary>
        public static readonly SignalAttackerGains EXECUTE = new SignalAttackerGains("EXECUTE");

        /// <summary>
        /// Constant MODIFY_COSMETIC for SignalAttackerGains
        /// </summary>
        public static readonly SignalAttackerGains MODIFY_COSMETIC = new SignalAttackerGains("MODIFY_COSMETIC");

        /// <summary>
        /// Constant MODIFY_DATA for SignalAttackerGains
        /// </summary>
        public static readonly SignalAttackerGains MODIFY_DATA = new SignalAttackerGains("MODIFY_DATA");

        /// <summary>
        /// Constant MODIFY_PRIVILEGED for SignalAttackerGains
        /// </summary>
        public static readonly SignalAttackerGains MODIFY_PRIVILEGED = new SignalAttackerGains("MODIFY_PRIVILEGED");

        /// <summary>
        /// Constant NEITHER for SignalAttackerGains
        /// </summary>
        public static readonly SignalAttackerGains NEITHER = new SignalAttackerGains("NEITHER");

        /// <summary>
        /// Constant READ for SignalAttackerGains
        /// </summary>
        public static readonly SignalAttackerGains READ = new SignalAttackerGains("READ");

        /// <summary>
        /// Constructs a custom SignalAttackerGains for a value not among the defined constants.
        /// </summary>
        public SignalAttackerGains(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SignalAttackerGains FindValue(string value)
        {
            return FindValue<SignalAttackerGains>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SignalAttackerGains(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SignalBand.
    /// </summary>
    public class SignalBand : ConstantClass
    {
        /// <summary>
        /// Constant HIGH for SignalBand
        /// </summary>
        public static readonly SignalBand HIGH = new SignalBand("HIGH");

        /// <summary>
        /// Constant LOW for SignalBand
        /// </summary>
        public static readonly SignalBand LOW = new SignalBand("LOW");

        /// <summary>
        /// Constant MODERATE for SignalBand
        /// </summary>
        public static readonly SignalBand MODERATE = new SignalBand("MODERATE");

        /// <summary>
        /// Constant VERY_LOW for SignalBand
        /// </summary>
        public static readonly SignalBand VERY_LOW = new SignalBand("VERY_LOW");

        /// <summary>
        /// Constructs a custom SignalBand for a value not among the defined constants.
        /// </summary>
        public SignalBand(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SignalBand FindValue(string value)
        {
            return FindValue<SignalBand>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SignalBand(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SignalBasis.
    /// </summary>
    public class SignalBasis : ConstantClass
    {
        /// <summary>
        /// Constant CODE for SignalBasis
        /// </summary>
        public static readonly SignalBasis CODE = new SignalBasis("CODE");

        /// <summary>
        /// Constant FINDING for SignalBasis
        /// </summary>
        public static readonly SignalBasis FINDING = new SignalBasis("FINDING");

        /// <summary>
        /// Constant GRAPH for SignalBasis
        /// </summary>
        public static readonly SignalBasis GRAPH = new SignalBasis("GRAPH");

        /// <summary>
        /// Constant INFERRED for SignalBasis
        /// </summary>
        public static readonly SignalBasis INFERRED = new SignalBasis("INFERRED");

        /// <summary>
        /// Constant NO_EVIDENCE_DEFAULT for SignalBasis
        /// </summary>
        public static readonly SignalBasis NO_EVIDENCE_DEFAULT = new SignalBasis("NO_EVIDENCE_DEFAULT");

        /// <summary>
        /// Constructs a custom SignalBasis for a value not among the defined constants.
        /// </summary>
        public SignalBasis(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SignalBasis FindValue(string value)
        {
            return FindValue<SignalBasis>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SignalBasis(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SignalBlastRadius.
    /// </summary>
    public class SignalBlastRadius : ConstantClass
    {
        /// <summary>
        /// Constant CROSS_TENANT for SignalBlastRadius
        /// </summary>
        public static readonly SignalBlastRadius CROSS_TENANT = new SignalBlastRadius("CROSS_TENANT");

        /// <summary>
        /// Constant OTHER_USERS_IN_TENANT for SignalBlastRadius
        /// </summary>
        public static readonly SignalBlastRadius OTHER_USERS_IN_TENANT = new SignalBlastRadius("OTHER_USERS_IN_TENANT");

        /// <summary>
        /// Constant OWN_SCOPE for SignalBlastRadius
        /// </summary>
        public static readonly SignalBlastRadius OWN_SCOPE = new SignalBlastRadius("OWN_SCOPE");

        /// <summary>
        /// Constructs a custom SignalBlastRadius for a value not among the defined constants.
        /// </summary>
        public SignalBlastRadius(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SignalBlastRadius FindValue(string value)
        {
            return FindValue<SignalBlastRadius>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SignalBlastRadius(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SignalDimension.
    /// </summary>
    public class SignalDimension : ConstantClass
    {
        /// <summary>
        /// Constant BLAST_RADIUS for SignalDimension
        /// </summary>
        public static readonly SignalDimension BLAST_RADIUS = new SignalDimension("BLAST_RADIUS");

        /// <summary>
        /// Constant CODE_CONTEXT for SignalDimension
        /// </summary>
        public static readonly SignalDimension CODE_CONTEXT = new SignalDimension("CODE_CONTEXT");

        /// <summary>
        /// Constant EXPLOITABILITY for SignalDimension
        /// </summary>
        public static readonly SignalDimension EXPLOITABILITY = new SignalDimension("EXPLOITABILITY");

        /// <summary>
        /// Constant IMPACT_ASSESSMENT for SignalDimension
        /// </summary>
        public static readonly SignalDimension IMPACT_ASSESSMENT = new SignalDimension("IMPACT_ASSESSMENT");

        /// <summary>
        /// Constant LIKELIHOOD_ASSESSMENT for SignalDimension
        /// </summary>
        public static readonly SignalDimension LIKELIHOOD_ASSESSMENT = new SignalDimension("LIKELIHOOD_ASSESSMENT");

        /// <summary>
        /// Constant NETWORK_EXPOSURE for SignalDimension
        /// </summary>
        public static readonly SignalDimension NETWORK_EXPOSURE = new SignalDimension("NETWORK_EXPOSURE");

        /// <summary>
        /// Constant PRECONDITION for SignalDimension
        /// </summary>
        public static readonly SignalDimension PRECONDITION = new SignalDimension("PRECONDITION");

        /// <summary>
        /// Constructs a custom SignalDimension for a value not among the defined constants.
        /// </summary>
        public SignalDimension(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SignalDimension FindValue(string value)
        {
            return FindValue<SignalDimension>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SignalDimension(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SignalStrength.
    /// </summary>
    public class SignalStrength : ConstantClass
    {
        /// <summary>
        /// Constant MODERATE for SignalStrength
        /// </summary>
        public static readonly SignalStrength MODERATE = new SignalStrength("MODERATE");

        /// <summary>
        /// Constant NONE for SignalStrength
        /// </summary>
        public static readonly SignalStrength NONE = new SignalStrength("NONE");

        /// <summary>
        /// Constant STRONG for SignalStrength
        /// </summary>
        public static readonly SignalStrength STRONG = new SignalStrength("STRONG");

        /// <summary>
        /// Constant WEAK for SignalStrength
        /// </summary>
        public static readonly SignalStrength WEAK = new SignalStrength("WEAK");

        /// <summary>
        /// Constructs a custom SignalStrength for a value not among the defined constants.
        /// </summary>
        public SignalStrength(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SignalStrength FindValue(string value)
        {
            return FindValue<SignalStrength>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SignalStrength(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SignalTargetValue.
    /// </summary>
    public class SignalTargetValue : ConstantClass
    {
        /// <summary>
        /// Constant HIGH for SignalTargetValue
        /// </summary>
        public static readonly SignalTargetValue HIGH = new SignalTargetValue("HIGH");

        /// <summary>
        /// Constant LOW for SignalTargetValue
        /// </summary>
        public static readonly SignalTargetValue LOW = new SignalTargetValue("LOW");

        /// <summary>
        /// Constant MEDIUM for SignalTargetValue
        /// </summary>
        public static readonly SignalTargetValue MEDIUM = new SignalTargetValue("MEDIUM");

        /// <summary>
        /// Constructs a custom SignalTargetValue for a value not among the defined constants.
        /// </summary>
        public SignalTargetValue(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SignalTargetValue FindValue(string value)
        {
            return FindValue<SignalTargetValue>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SignalTargetValue(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type StrideCategory.
    /// </summary>
    public class StrideCategory : ConstantClass
    {
        /// <summary>
        /// Constant DENIAL_OF_SERVICE for StrideCategory
        /// </summary>
        public static readonly StrideCategory DENIAL_OF_SERVICE = new StrideCategory("DENIAL_OF_SERVICE");

        /// <summary>
        /// Constant ELEVATION_OF_PRIVILEGE for StrideCategory
        /// </summary>
        public static readonly StrideCategory ELEVATION_OF_PRIVILEGE = new StrideCategory("ELEVATION_OF_PRIVILEGE");

        /// <summary>
        /// Constant INFORMATION_DISCLOSURE for StrideCategory
        /// </summary>
        public static readonly StrideCategory INFORMATION_DISCLOSURE = new StrideCategory("INFORMATION_DISCLOSURE");

        /// <summary>
        /// Constant REPUDIATION for StrideCategory
        /// </summary>
        public static readonly StrideCategory REPUDIATION = new StrideCategory("REPUDIATION");

        /// <summary>
        /// Constant SPOOFING for StrideCategory
        /// </summary>
        public static readonly StrideCategory SPOOFING = new StrideCategory("SPOOFING");

        /// <summary>
        /// Constant TAMPERING for StrideCategory
        /// </summary>
        public static readonly StrideCategory TAMPERING = new StrideCategory("TAMPERING");

        /// <summary>
        /// Constructs a custom StrideCategory for a value not among the defined constants.
        /// </summary>
        public StrideCategory(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static StrideCategory FindValue(string value)
        {
            return FindValue<StrideCategory>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator StrideCategory(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SupplyChainPolicyType.
    /// </summary>
    public class SupplyChainPolicyType : ConstantClass
    {
        /// <summary>
        /// Constant CUSTOMER_MANAGED for SupplyChainPolicyType
        /// </summary>
        public static readonly SupplyChainPolicyType CUSTOMER_MANAGED = new SupplyChainPolicyType("CUSTOMER_MANAGED");

        /// <summary>
        /// Constant SERVICE_MANAGED for SupplyChainPolicyType
        /// </summary>
        public static readonly SupplyChainPolicyType SERVICE_MANAGED = new SupplyChainPolicyType("SERVICE_MANAGED");

        /// <summary>
        /// Constructs a custom SupplyChainPolicyType for a value not among the defined constants.
        /// </summary>
        public SupplyChainPolicyType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SupplyChainPolicyType FindValue(string value)
        {
            return FindValue<SupplyChainPolicyType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SupplyChainPolicyType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TargetDomainDnsRecordType.
    /// </summary>
    public class TargetDomainDnsRecordType : ConstantClass
    {
        /// <summary>
        /// Constant TXT for TargetDomainDnsRecordType
        /// </summary>
        public static readonly TargetDomainDnsRecordType TXT = new TargetDomainDnsRecordType("TXT");

        /// <summary>
        /// Constructs a custom TargetDomainDnsRecordType for a value not among the defined constants.
        /// </summary>
        public TargetDomainDnsRecordType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TargetDomainDnsRecordType FindValue(string value)
        {
            return FindValue<TargetDomainDnsRecordType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TargetDomainDnsRecordType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TargetDomainStatus.
    /// </summary>
    public class TargetDomainStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for TargetDomainStatus
        /// </summary>
        public static readonly TargetDomainStatus FAILED = new TargetDomainStatus("FAILED");

        /// <summary>
        /// Constant PENDING for TargetDomainStatus
        /// </summary>
        public static readonly TargetDomainStatus PENDING = new TargetDomainStatus("PENDING");

        /// <summary>
        /// Constant UNREACHABLE for TargetDomainStatus
        /// </summary>
        public static readonly TargetDomainStatus UNREACHABLE = new TargetDomainStatus("UNREACHABLE");

        /// <summary>
        /// Constant VERIFIED for TargetDomainStatus
        /// </summary>
        public static readonly TargetDomainStatus VERIFIED = new TargetDomainStatus("VERIFIED");

        /// <summary>
        /// Constructs a custom TargetDomainStatus for a value not among the defined constants.
        /// </summary>
        public TargetDomainStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TargetDomainStatus FindValue(string value)
        {
            return FindValue<TargetDomainStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TargetDomainStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ValidationConfidenceTier.
    /// </summary>
    public class ValidationConfidenceTier : ConstantClass
    {
        /// <summary>
        /// Constant BUILD_PROVEN for ValidationConfidenceTier
        /// </summary>
        public static readonly ValidationConfidenceTier BUILD_PROVEN = new ValidationConfidenceTier("BUILD_PROVEN");

        /// <summary>
        /// Constant RUNTIME_PROVEN for ValidationConfidenceTier
        /// </summary>
        public static readonly ValidationConfidenceTier RUNTIME_PROVEN = new ValidationConfidenceTier("RUNTIME_PROVEN");

        /// <summary>
        /// Constant SOURCE_READ for ValidationConfidenceTier
        /// </summary>
        public static readonly ValidationConfidenceTier SOURCE_READ = new ValidationConfidenceTier("SOURCE_READ");

        /// <summary>
        /// Constant STATIC_PROVEN for ValidationConfidenceTier
        /// </summary>
        public static readonly ValidationConfidenceTier STATIC_PROVEN = new ValidationConfidenceTier("STATIC_PROVEN");

        /// <summary>
        /// Constructs a custom ValidationConfidenceTier for a value not among the defined constants.
        /// </summary>
        public ValidationConfidenceTier(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ValidationConfidenceTier FindValue(string value)
        {
            return FindValue<ValidationConfidenceTier>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ValidationConfidenceTier(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ValidationProofResultChange.
    /// </summary>
    public class ValidationProofResultChange : ConstantClass
    {
        /// <summary>
        /// Constant CREATED for ValidationProofResultChange
        /// </summary>
        public static readonly ValidationProofResultChange CREATED = new ValidationProofResultChange("CREATED");

        /// <summary>
        /// Constant DELETED for ValidationProofResultChange
        /// </summary>
        public static readonly ValidationProofResultChange DELETED = new ValidationProofResultChange("DELETED");

        /// <summary>
        /// Constant MODIFIED for ValidationProofResultChange
        /// </summary>
        public static readonly ValidationProofResultChange MODIFIED = new ValidationProofResultChange("MODIFIED");

        /// <summary>
        /// Constant UNCHANGED for ValidationProofResultChange
        /// </summary>
        public static readonly ValidationProofResultChange UNCHANGED = new ValidationProofResultChange("UNCHANGED");

        /// <summary>
        /// Constructs a custom ValidationProofResultChange for a value not among the defined constants.
        /// </summary>
        public ValidationProofResultChange(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ValidationProofResultChange FindValue(string value)
        {
            return FindValue<ValidationProofResultChange>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ValidationProofResultChange(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ValidationTerminalStatus.
    /// </summary>
    public class ValidationTerminalStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for ValidationTerminalStatus
        /// </summary>
        public static readonly ValidationTerminalStatus COMPLETED = new ValidationTerminalStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for ValidationTerminalStatus
        /// </summary>
        public static readonly ValidationTerminalStatus FAILED = new ValidationTerminalStatus("FAILED");

        /// <summary>
        /// Constant NO_SOURCE_AVAILABLE for ValidationTerminalStatus
        /// </summary>
        public static readonly ValidationTerminalStatus NO_SOURCE_AVAILABLE = new ValidationTerminalStatus("NO_SOURCE_AVAILABLE");

        /// <summary>
        /// Constant PARTIAL for ValidationTerminalStatus
        /// </summary>
        public static readonly ValidationTerminalStatus PARTIAL = new ValidationTerminalStatus("PARTIAL");

        /// <summary>
        /// Constructs a custom ValidationTerminalStatus for a value not among the defined constants.
        /// </summary>
        public ValidationTerminalStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ValidationTerminalStatus FindValue(string value)
        {
            return FindValue<ValidationTerminalStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ValidationTerminalStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type VulnerabilityAnalysisState.
    /// </summary>
    public class VulnerabilityAnalysisState : ConstantClass
    {
        /// <summary>
        /// Constant EXPLOITABLE for VulnerabilityAnalysisState
        /// </summary>
        public static readonly VulnerabilityAnalysisState EXPLOITABLE = new VulnerabilityAnalysisState("EXPLOITABLE");

        /// <summary>
        /// Constant FALSE_POSITIVE for VulnerabilityAnalysisState
        /// </summary>
        public static readonly VulnerabilityAnalysisState FALSE_POSITIVE = new VulnerabilityAnalysisState("FALSE_POSITIVE");

        /// <summary>
        /// Constant IN_TRIAGE for VulnerabilityAnalysisState
        /// </summary>
        public static readonly VulnerabilityAnalysisState IN_TRIAGE = new VulnerabilityAnalysisState("IN_TRIAGE");

        /// <summary>
        /// Constant NOT_AFFECTED for VulnerabilityAnalysisState
        /// </summary>
        public static readonly VulnerabilityAnalysisState NOT_AFFECTED = new VulnerabilityAnalysisState("NOT_AFFECTED");

        /// <summary>
        /// Constant RESOLVED for VulnerabilityAnalysisState
        /// </summary>
        public static readonly VulnerabilityAnalysisState RESOLVED = new VulnerabilityAnalysisState("RESOLVED");

        /// <summary>
        /// Constant RESOLVED_WITH_PEDIGREE for VulnerabilityAnalysisState
        /// </summary>
        public static readonly VulnerabilityAnalysisState RESOLVED_WITH_PEDIGREE = new VulnerabilityAnalysisState("RESOLVED_WITH_PEDIGREE");

        /// <summary>
        /// Constructs a custom VulnerabilityAnalysisState for a value not among the defined constants.
        /// </summary>
        public VulnerabilityAnalysisState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VulnerabilityAnalysisState FindValue(string value)
        {
            return FindValue<VulnerabilityAnalysisState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VulnerabilityAnalysisState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type VulnerabilitySeverity.
    /// </summary>
    public class VulnerabilitySeverity : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for VulnerabilitySeverity
        /// </summary>
        public static readonly VulnerabilitySeverity CRITICAL = new VulnerabilitySeverity("CRITICAL");

        /// <summary>
        /// Constant HIGH for VulnerabilitySeverity
        /// </summary>
        public static readonly VulnerabilitySeverity HIGH = new VulnerabilitySeverity("HIGH");

        /// <summary>
        /// Constant INFO for VulnerabilitySeverity
        /// </summary>
        public static readonly VulnerabilitySeverity INFO = new VulnerabilitySeverity("INFO");

        /// <summary>
        /// Constant LOW for VulnerabilitySeverity
        /// </summary>
        public static readonly VulnerabilitySeverity LOW = new VulnerabilitySeverity("LOW");

        /// <summary>
        /// Constant MEDIUM for VulnerabilitySeverity
        /// </summary>
        public static readonly VulnerabilitySeverity MEDIUM = new VulnerabilitySeverity("MEDIUM");

        /// <summary>
        /// Constant NONE for VulnerabilitySeverity
        /// </summary>
        public static readonly VulnerabilitySeverity NONE = new VulnerabilitySeverity("NONE");

        /// <summary>
        /// Constant UNKNOWN for VulnerabilitySeverity
        /// </summary>
        public static readonly VulnerabilitySeverity UNKNOWN = new VulnerabilitySeverity("UNKNOWN");

        /// <summary>
        /// Constructs a custom VulnerabilitySeverity for a value not among the defined constants.
        /// </summary>
        public VulnerabilitySeverity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VulnerabilitySeverity FindValue(string value)
        {
            return FindValue<VulnerabilitySeverity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VulnerabilitySeverity(string value)
        {
            return FindValue(value);
        }
    }
}
