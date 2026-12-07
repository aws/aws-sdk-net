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

namespace Amazon.IdentityManagement
{
    /// <summary>
    /// Constants used for properties of type AccessAdvisorUsageGranularityType.
    /// </summary>
    public class AccessAdvisorUsageGranularityType : ConstantClass
    {
        /// <summary>
        /// Constant ACTION_LEVEL for AccessAdvisorUsageGranularityType
        /// </summary>
        public static readonly AccessAdvisorUsageGranularityType ACTION_LEVEL = new AccessAdvisorUsageGranularityType("ACTION_LEVEL");

        /// <summary>
        /// Constant SERVICE_LEVEL for AccessAdvisorUsageGranularityType
        /// </summary>
        public static readonly AccessAdvisorUsageGranularityType SERVICE_LEVEL = new AccessAdvisorUsageGranularityType("SERVICE_LEVEL");

        /// <summary>
        /// Constructs a custom AccessAdvisorUsageGranularityType for a value not among the defined constants.
        /// </summary>
        public AccessAdvisorUsageGranularityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessAdvisorUsageGranularityType FindValue(string value)
        {
            return FindValue<AccessAdvisorUsageGranularityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessAdvisorUsageGranularityType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AttachmentType.
    /// </summary>
    public class AttachmentType : ConstantClass
    {
        /// <summary>
        /// Constant Group for AttachmentType
        /// </summary>
        public static readonly AttachmentType Group = new AttachmentType("group");

        /// <summary>
        /// Constant Role for AttachmentType
        /// </summary>
        public static readonly AttachmentType Role = new AttachmentType("role");

        /// <summary>
        /// Constant User for AttachmentType
        /// </summary>
        public static readonly AttachmentType User = new AttachmentType("user");

        /// <summary>
        /// Constructs a custom AttachmentType for a value not among the defined constants.
        /// </summary>
        public AttachmentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AttachmentType FindValue(string value)
        {
            return FindValue<AttachmentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AttachmentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContextKeyTypeEnum.
    /// </summary>
    public class ContextKeyTypeEnum : ConstantClass
    {
        /// <summary>
        /// Constant Binary for ContextKeyTypeEnum
        /// </summary>
        public static readonly ContextKeyTypeEnum Binary = new ContextKeyTypeEnum("binary");

        /// <summary>
        /// Constant BinaryList for ContextKeyTypeEnum
        /// </summary>
        public static readonly ContextKeyTypeEnum BinaryList = new ContextKeyTypeEnum("binaryList");

        /// <summary>
        /// Constant Boolean for ContextKeyTypeEnum
        /// </summary>
        public static readonly ContextKeyTypeEnum Boolean = new ContextKeyTypeEnum("boolean");

        /// <summary>
        /// Constant BooleanList for ContextKeyTypeEnum
        /// </summary>
        public static readonly ContextKeyTypeEnum BooleanList = new ContextKeyTypeEnum("booleanList");

        /// <summary>
        /// Constant Date for ContextKeyTypeEnum
        /// </summary>
        public static readonly ContextKeyTypeEnum Date = new ContextKeyTypeEnum("date");

        /// <summary>
        /// Constant DateList for ContextKeyTypeEnum
        /// </summary>
        public static readonly ContextKeyTypeEnum DateList = new ContextKeyTypeEnum("dateList");

        /// <summary>
        /// Constant Ip for ContextKeyTypeEnum
        /// </summary>
        public static readonly ContextKeyTypeEnum Ip = new ContextKeyTypeEnum("ip");

        /// <summary>
        /// Constant IpList for ContextKeyTypeEnum
        /// </summary>
        public static readonly ContextKeyTypeEnum IpList = new ContextKeyTypeEnum("ipList");

        /// <summary>
        /// Constant Numeric for ContextKeyTypeEnum
        /// </summary>
        public static readonly ContextKeyTypeEnum Numeric = new ContextKeyTypeEnum("numeric");

        /// <summary>
        /// Constant NumericList for ContextKeyTypeEnum
        /// </summary>
        public static readonly ContextKeyTypeEnum NumericList = new ContextKeyTypeEnum("numericList");

        /// <summary>
        /// Constant String for ContextKeyTypeEnum
        /// </summary>
        public static readonly ContextKeyTypeEnum String = new ContextKeyTypeEnum("string");

        /// <summary>
        /// Constant StringList for ContextKeyTypeEnum
        /// </summary>
        public static readonly ContextKeyTypeEnum StringList = new ContextKeyTypeEnum("stringList");

        /// <summary>
        /// Constructs a custom ContextKeyTypeEnum for a value not among the defined constants.
        /// </summary>
        public ContextKeyTypeEnum(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContextKeyTypeEnum FindValue(string value)
        {
            return FindValue<ContextKeyTypeEnum>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContextKeyTypeEnum(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeletionTaskStatusType.
    /// </summary>
    public class DeletionTaskStatusType : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for DeletionTaskStatusType
        /// </summary>
        public static readonly DeletionTaskStatusType FAILED = new DeletionTaskStatusType("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for DeletionTaskStatusType
        /// </summary>
        public static readonly DeletionTaskStatusType IN_PROGRESS = new DeletionTaskStatusType("IN_PROGRESS");

        /// <summary>
        /// Constant NOT_STARTED for DeletionTaskStatusType
        /// </summary>
        public static readonly DeletionTaskStatusType NOT_STARTED = new DeletionTaskStatusType("NOT_STARTED");

        /// <summary>
        /// Constant SUCCEEDED for DeletionTaskStatusType
        /// </summary>
        public static readonly DeletionTaskStatusType SUCCEEDED = new DeletionTaskStatusType("SUCCEEDED");

        /// <summary>
        /// Constructs a custom DeletionTaskStatusType for a value not among the defined constants.
        /// </summary>
        public DeletionTaskStatusType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeletionTaskStatusType FindValue(string value)
        {
            return FindValue<DeletionTaskStatusType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeletionTaskStatusType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EntityType.
    /// </summary>
    public class EntityType : ConstantClass
    {
        /// <summary>
        /// Constant AWSManagedPolicy for EntityType
        /// </summary>
        public static readonly EntityType AWSManagedPolicy = new EntityType("AWSManagedPolicy");

        /// <summary>
        /// Constant Group for EntityType
        /// </summary>
        public static readonly EntityType Group = new EntityType("Group");

        /// <summary>
        /// Constant LocalManagedPolicy for EntityType
        /// </summary>
        public static readonly EntityType LocalManagedPolicy = new EntityType("LocalManagedPolicy");

        /// <summary>
        /// Constant Role for EntityType
        /// </summary>
        public static readonly EntityType Role = new EntityType("Role");

        /// <summary>
        /// Constant User for EntityType
        /// </summary>
        public static readonly EntityType User = new EntityType("User");

        /// <summary>
        /// Constructs a custom EntityType for a value not among the defined constants.
        /// </summary>
        public EntityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EntityType FindValue(string value)
        {
            return FindValue<EntityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EntityType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FeatureType.
    /// </summary>
    public class FeatureType : ConstantClass
    {
        /// <summary>
        /// Constant OrganizationIamResources for FeatureType
        /// </summary>
        public static readonly FeatureType OrganizationIamResources = new FeatureType("OrganizationIamResources");

        /// <summary>
        /// Constant RootCredentialsManagement for FeatureType
        /// </summary>
        public static readonly FeatureType RootCredentialsManagement = new FeatureType("RootCredentialsManagement");

        /// <summary>
        /// Constant RootSessions for FeatureType
        /// </summary>
        public static readonly FeatureType RootSessions = new FeatureType("RootSessions");

        /// <summary>
        /// Constructs a custom FeatureType for a value not among the defined constants.
        /// </summary>
        public FeatureType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FeatureType FindValue(string value)
        {
            return FindValue<FeatureType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FeatureType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PermissionsBoundaryAttachmentType.
    /// </summary>
    public class PermissionsBoundaryAttachmentType : ConstantClass
    {
        /// <summary>
        /// Constant PermissionsBoundaryPolicy for PermissionsBoundaryAttachmentType
        /// </summary>
        public static readonly PermissionsBoundaryAttachmentType PermissionsBoundaryPolicy = new PermissionsBoundaryAttachmentType("PermissionsBoundaryPolicy");

        /// <summary>
        /// Constructs a custom PermissionsBoundaryAttachmentType for a value not among the defined constants.
        /// </summary>
        public PermissionsBoundaryAttachmentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PermissionsBoundaryAttachmentType FindValue(string value)
        {
            return FindValue<PermissionsBoundaryAttachmentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PermissionsBoundaryAttachmentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PolicyEvaluationDecisionType.
    /// </summary>
    public class PolicyEvaluationDecisionType : ConstantClass
    {
        /// <summary>
        /// Constant Allowed for PolicyEvaluationDecisionType
        /// </summary>
        public static readonly PolicyEvaluationDecisionType Allowed = new PolicyEvaluationDecisionType("allowed");

        /// <summary>
        /// Constant ExplicitDeny for PolicyEvaluationDecisionType
        /// </summary>
        public static readonly PolicyEvaluationDecisionType ExplicitDeny = new PolicyEvaluationDecisionType("explicitDeny");

        /// <summary>
        /// Constant ImplicitDeny for PolicyEvaluationDecisionType
        /// </summary>
        public static readonly PolicyEvaluationDecisionType ImplicitDeny = new PolicyEvaluationDecisionType("implicitDeny");

        /// <summary>
        /// Constructs a custom PolicyEvaluationDecisionType for a value not among the defined constants.
        /// </summary>
        public PolicyEvaluationDecisionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PolicyEvaluationDecisionType FindValue(string value)
        {
            return FindValue<PolicyEvaluationDecisionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PolicyEvaluationDecisionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PolicyIdentifierPolicyType.
    /// </summary>
    public class PolicyIdentifierPolicyType : ConstantClass
    {
        /// <summary>
        /// Constant AwsManaged for PolicyIdentifierPolicyType
        /// </summary>
        public static readonly PolicyIdentifierPolicyType AwsManaged = new PolicyIdentifierPolicyType("aws-managed");

        /// <summary>
        /// Constant Inline for PolicyIdentifierPolicyType
        /// </summary>
        public static readonly PolicyIdentifierPolicyType Inline = new PolicyIdentifierPolicyType("inline");

        /// <summary>
        /// Constant PermissionBoundary for PolicyIdentifierPolicyType
        /// </summary>
        public static readonly PolicyIdentifierPolicyType PermissionBoundary = new PolicyIdentifierPolicyType("permission-boundary");

        /// <summary>
        /// Constant Rcp for PolicyIdentifierPolicyType
        /// </summary>
        public static readonly PolicyIdentifierPolicyType Rcp = new PolicyIdentifierPolicyType("rcp");

        /// <summary>
        /// Constant Scp for PolicyIdentifierPolicyType
        /// </summary>
        public static readonly PolicyIdentifierPolicyType Scp = new PolicyIdentifierPolicyType("scp");

        /// <summary>
        /// Constant UserManaged for PolicyIdentifierPolicyType
        /// </summary>
        public static readonly PolicyIdentifierPolicyType UserManaged = new PolicyIdentifierPolicyType("user-managed");

        /// <summary>
        /// Constructs a custom PolicyIdentifierPolicyType for a value not among the defined constants.
        /// </summary>
        public PolicyIdentifierPolicyType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PolicyIdentifierPolicyType FindValue(string value)
        {
            return FindValue<PolicyIdentifierPolicyType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PolicyIdentifierPolicyType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PolicyParameterTypeEnum.
    /// </summary>
    public class PolicyParameterTypeEnum : ConstantClass
    {
        /// <summary>
        /// Constant String for PolicyParameterTypeEnum
        /// </summary>
        public static readonly PolicyParameterTypeEnum String = new PolicyParameterTypeEnum("string");

        /// <summary>
        /// Constant StringList for PolicyParameterTypeEnum
        /// </summary>
        public static readonly PolicyParameterTypeEnum StringList = new PolicyParameterTypeEnum("stringList");

        /// <summary>
        /// Constructs a custom PolicyParameterTypeEnum for a value not among the defined constants.
        /// </summary>
        public PolicyParameterTypeEnum(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PolicyParameterTypeEnum FindValue(string value)
        {
            return FindValue<PolicyParameterTypeEnum>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PolicyParameterTypeEnum(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PolicySourceType.
    /// </summary>
    public class PolicySourceType : ConstantClass
    {
        /// <summary>
        /// Constant AwsManaged for PolicySourceType
        /// </summary>
        public static readonly PolicySourceType AwsManaged = new PolicySourceType("aws-managed");

        /// <summary>
        /// Constant Group for PolicySourceType
        /// </summary>
        public static readonly PolicySourceType Group = new PolicySourceType("group");

        /// <summary>
        /// Constant None for PolicySourceType
        /// </summary>
        public static readonly PolicySourceType None = new PolicySourceType("none");

        /// <summary>
        /// Constant Resource for PolicySourceType
        /// </summary>
        public static readonly PolicySourceType Resource = new PolicySourceType("resource");

        /// <summary>
        /// Constant Role for PolicySourceType
        /// </summary>
        public static readonly PolicySourceType Role = new PolicySourceType("role");

        /// <summary>
        /// Constant User for PolicySourceType
        /// </summary>
        public static readonly PolicySourceType User = new PolicySourceType("user");

        /// <summary>
        /// Constant UserManaged for PolicySourceType
        /// </summary>
        public static readonly PolicySourceType UserManaged = new PolicySourceType("user-managed");

        /// <summary>
        /// Constructs a custom PolicySourceType for a value not among the defined constants.
        /// </summary>
        public PolicySourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PolicySourceType FindValue(string value)
        {
            return FindValue<PolicySourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PolicySourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PolicyUsageType.
    /// </summary>
    public class PolicyUsageType : ConstantClass
    {
        /// <summary>
        /// Constant PermissionsBoundary for PolicyUsageType
        /// </summary>
        public static readonly PolicyUsageType PermissionsBoundary = new PolicyUsageType("PermissionsBoundary");

        /// <summary>
        /// Constant PermissionsPolicy for PolicyUsageType
        /// </summary>
        public static readonly PolicyUsageType PermissionsPolicy = new PolicyUsageType("PermissionsPolicy");

        /// <summary>
        /// Constructs a custom PolicyUsageType for a value not among the defined constants.
        /// </summary>
        public PolicyUsageType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PolicyUsageType FindValue(string value)
        {
            return FindValue<PolicyUsageType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PolicyUsageType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReportFormatType.
    /// </summary>
    public class ReportFormatType : ConstantClass
    {
        /// <summary>
        /// Constant TextCsv for ReportFormatType
        /// </summary>
        public static readonly ReportFormatType TextCsv = new ReportFormatType("text/csv");

        /// <summary>
        /// Constructs a custom ReportFormatType for a value not among the defined constants.
        /// </summary>
        public ReportFormatType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReportFormatType FindValue(string value)
        {
            return FindValue<ReportFormatType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReportFormatType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReportStateType.
    /// </summary>
    public class ReportStateType : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETE for ReportStateType
        /// </summary>
        public static readonly ReportStateType COMPLETE = new ReportStateType("COMPLETE");

        /// <summary>
        /// Constant INPROGRESS for ReportStateType
        /// </summary>
        public static readonly ReportStateType INPROGRESS = new ReportStateType("INPROGRESS");

        /// <summary>
        /// Constant STARTED for ReportStateType
        /// </summary>
        public static readonly ReportStateType STARTED = new ReportStateType("STARTED");

        /// <summary>
        /// Constructs a custom ReportStateType for a value not among the defined constants.
        /// </summary>
        public ReportStateType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReportStateType FindValue(string value)
        {
            return FindValue<ReportStateType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReportStateType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WorkloadIdentityResourceScopeType.
    /// </summary>
    public class WorkloadIdentityResourceScopeType : ConstantClass
    {
        /// <summary>
        /// Constant ACCOUNT for WorkloadIdentityResourceScopeType
        /// </summary>
        public static readonly WorkloadIdentityResourceScopeType ACCOUNT = new WorkloadIdentityResourceScopeType("ACCOUNT");

        /// <summary>
        /// Constant ORGANIZATION for WorkloadIdentityResourceScopeType
        /// </summary>
        public static readonly WorkloadIdentityResourceScopeType ORGANIZATION = new WorkloadIdentityResourceScopeType("ORGANIZATION");

        /// <summary>
        /// Constructs a custom WorkloadIdentityResourceScopeType for a value not among the defined constants.
        /// </summary>
        public WorkloadIdentityResourceScopeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WorkloadIdentityResourceScopeType FindValue(string value)
        {
            return FindValue<WorkloadIdentityResourceScopeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WorkloadIdentityResourceScopeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WorkloadIdentityTemplateDeletionStatusType.
    /// </summary>
    public class WorkloadIdentityTemplateDeletionStatusType : ConstantClass
    {
        /// <summary>
        /// Constant SUCCEEDED for WorkloadIdentityTemplateDeletionStatusType
        /// </summary>
        public static readonly WorkloadIdentityTemplateDeletionStatusType SUCCEEDED = new WorkloadIdentityTemplateDeletionStatusType("SUCCEEDED");

        /// <summary>
        /// Constructs a custom WorkloadIdentityTemplateDeletionStatusType for a value not among the defined constants.
        /// </summary>
        public WorkloadIdentityTemplateDeletionStatusType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WorkloadIdentityTemplateDeletionStatusType FindValue(string value)
        {
            return FindValue<WorkloadIdentityTemplateDeletionStatusType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WorkloadIdentityTemplateDeletionStatusType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssertionEncryptionModeType.
    /// </summary>
    public class AssertionEncryptionModeType : ConstantClass
    {
        /// <summary>
        /// Constant Allowed for AssertionEncryptionModeType
        /// </summary>
        public static readonly AssertionEncryptionModeType Allowed = new AssertionEncryptionModeType("Allowed");

        /// <summary>
        /// Constant Required for AssertionEncryptionModeType
        /// </summary>
        public static readonly AssertionEncryptionModeType Required = new AssertionEncryptionModeType("Required");

        /// <summary>
        /// Constructs a custom AssertionEncryptionModeType for a value not among the defined constants.
        /// </summary>
        public AssertionEncryptionModeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssertionEncryptionModeType FindValue(string value)
        {
            return FindValue<AssertionEncryptionModeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssertionEncryptionModeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssignmentStatusType.
    /// </summary>
    public class AssignmentStatusType : ConstantClass
    {
        /// <summary>
        /// Constant Any for AssignmentStatusType
        /// </summary>
        public static readonly AssignmentStatusType Any = new AssignmentStatusType("Any");

        /// <summary>
        /// Constant Assigned for AssignmentStatusType
        /// </summary>
        public static readonly AssignmentStatusType Assigned = new AssignmentStatusType("Assigned");

        /// <summary>
        /// Constant Unassigned for AssignmentStatusType
        /// </summary>
        public static readonly AssignmentStatusType Unassigned = new AssignmentStatusType("Unassigned");

        /// <summary>
        /// Constructs a custom AssignmentStatusType for a value not among the defined constants.
        /// </summary>
        public AssignmentStatusType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssignmentStatusType FindValue(string value)
        {
            return FindValue<AssignmentStatusType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssignmentStatusType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EncodingType.
    /// </summary>
    public class EncodingType : ConstantClass
    {
        /// <summary>
        /// Constant PEM for EncodingType
        /// </summary>
        public static readonly EncodingType PEM = new EncodingType("PEM");

        /// <summary>
        /// Constant SSH for EncodingType
        /// </summary>
        public static readonly EncodingType SSH = new EncodingType("SSH");

        /// <summary>
        /// Constructs a custom EncodingType for a value not among the defined constants.
        /// </summary>
        public EncodingType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EncodingType FindValue(string value)
        {
            return FindValue<EncodingType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EncodingType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type GlobalEndpointTokenVersion.
    /// </summary>
    public class GlobalEndpointTokenVersion : ConstantClass
    {
        /// <summary>
        /// Constant V1Token for GlobalEndpointTokenVersion
        /// </summary>
        public static readonly GlobalEndpointTokenVersion V1Token = new GlobalEndpointTokenVersion("v1Token");

        /// <summary>
        /// Constant V2Token for GlobalEndpointTokenVersion
        /// </summary>
        public static readonly GlobalEndpointTokenVersion V2Token = new GlobalEndpointTokenVersion("v2Token");

        /// <summary>
        /// Constructs a custom GlobalEndpointTokenVersion for a value not among the defined constants.
        /// </summary>
        public GlobalEndpointTokenVersion(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static GlobalEndpointTokenVersion FindValue(string value)
        {
            return FindValue<GlobalEndpointTokenVersion>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator GlobalEndpointTokenVersion(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type JobStatusType.
    /// </summary>
    public class JobStatusType : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for JobStatusType
        /// </summary>
        public static readonly JobStatusType COMPLETED = new JobStatusType("COMPLETED");

        /// <summary>
        /// Constant FAILED for JobStatusType
        /// </summary>
        public static readonly JobStatusType FAILED = new JobStatusType("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for JobStatusType
        /// </summary>
        public static readonly JobStatusType IN_PROGRESS = new JobStatusType("IN_PROGRESS");

        /// <summary>
        /// Constructs a custom JobStatusType for a value not among the defined constants.
        /// </summary>
        public JobStatusType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static JobStatusType FindValue(string value)
        {
            return FindValue<JobStatusType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator JobStatusType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ManagedByTypeType.
    /// </summary>
    public class ManagedByTypeType : ConstantClass
    {
        /// <summary>
        /// Constant Service for ManagedByTypeType
        /// </summary>
        public static readonly ManagedByTypeType Service = new ManagedByTypeType("Service");

        /// <summary>
        /// Constructs a custom ManagedByTypeType for a value not among the defined constants.
        /// </summary>
        public ManagedByTypeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ManagedByTypeType FindValue(string value)
        {
            return FindValue<ManagedByTypeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ManagedByTypeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ParameterTypeType.
    /// </summary>
    public class ParameterTypeType : ConstantClass
    {
        /// <summary>
        /// Constant Arn for ParameterTypeType
        /// </summary>
        public static readonly ParameterTypeType Arn = new ParameterTypeType("Arn");

        /// <summary>
        /// Constant ArnList for ParameterTypeType
        /// </summary>
        public static readonly ParameterTypeType ArnList = new ParameterTypeType("ArnList");

        /// <summary>
        /// Constant Number for ParameterTypeType
        /// </summary>
        public static readonly ParameterTypeType Number = new ParameterTypeType("Number");

        /// <summary>
        /// Constant NumberList for ParameterTypeType
        /// </summary>
        public static readonly ParameterTypeType NumberList = new ParameterTypeType("NumberList");

        /// <summary>
        /// Constant String for ParameterTypeType
        /// </summary>
        public static readonly ParameterTypeType String = new ParameterTypeType("String");

        /// <summary>
        /// Constant StringList for ParameterTypeType
        /// </summary>
        public static readonly ParameterTypeType StringList = new ParameterTypeType("StringList");

        /// <summary>
        /// Constructs a custom ParameterTypeType for a value not among the defined constants.
        /// </summary>
        public ParameterTypeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ParameterTypeType FindValue(string value)
        {
            return FindValue<ParameterTypeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ParameterTypeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PermissionCheckResultType.
    /// </summary>
    public class PermissionCheckResultType : ConstantClass
    {
        /// <summary>
        /// Constant ALLOWED for PermissionCheckResultType
        /// </summary>
        public static readonly PermissionCheckResultType ALLOWED = new PermissionCheckResultType("ALLOWED");

        /// <summary>
        /// Constant DENIED for PermissionCheckResultType
        /// </summary>
        public static readonly PermissionCheckResultType DENIED = new PermissionCheckResultType("DENIED");

        /// <summary>
        /// Constant UNSURE for PermissionCheckResultType
        /// </summary>
        public static readonly PermissionCheckResultType UNSURE = new PermissionCheckResultType("UNSURE");

        /// <summary>
        /// Constructs a custom PermissionCheckResultType for a value not among the defined constants.
        /// </summary>
        public PermissionCheckResultType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PermissionCheckResultType FindValue(string value)
        {
            return FindValue<PermissionCheckResultType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PermissionCheckResultType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PermissionCheckStatusType.
    /// </summary>
    public class PermissionCheckStatusType : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETE for PermissionCheckStatusType
        /// </summary>
        public static readonly PermissionCheckStatusType COMPLETE = new PermissionCheckStatusType("COMPLETE");

        /// <summary>
        /// Constant FAILED for PermissionCheckStatusType
        /// </summary>
        public static readonly PermissionCheckStatusType FAILED = new PermissionCheckStatusType("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for PermissionCheckStatusType
        /// </summary>
        public static readonly PermissionCheckStatusType IN_PROGRESS = new PermissionCheckStatusType("IN_PROGRESS");

        /// <summary>
        /// Constructs a custom PermissionCheckStatusType for a value not among the defined constants.
        /// </summary>
        public PermissionCheckStatusType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PermissionCheckStatusType FindValue(string value)
        {
            return FindValue<PermissionCheckStatusType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PermissionCheckStatusType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PolicyOwnerEntityType.
    /// </summary>
    public class PolicyOwnerEntityType : ConstantClass
    {
        /// <summary>
        /// Constant GROUP for PolicyOwnerEntityType
        /// </summary>
        public static readonly PolicyOwnerEntityType GROUP = new PolicyOwnerEntityType("GROUP");

        /// <summary>
        /// Constant ROLE for PolicyOwnerEntityType
        /// </summary>
        public static readonly PolicyOwnerEntityType ROLE = new PolicyOwnerEntityType("ROLE");

        /// <summary>
        /// Constant USER for PolicyOwnerEntityType
        /// </summary>
        public static readonly PolicyOwnerEntityType USER = new PolicyOwnerEntityType("USER");

        /// <summary>
        /// Constructs a custom PolicyOwnerEntityType for a value not among the defined constants.
        /// </summary>
        public PolicyOwnerEntityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PolicyOwnerEntityType FindValue(string value)
        {
            return FindValue<PolicyOwnerEntityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PolicyOwnerEntityType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PolicyScopeType.
    /// </summary>
    public class PolicyScopeType : ConstantClass
    {
        /// <summary>
        /// Constant AWS for PolicyScopeType
        /// </summary>
        public static readonly PolicyScopeType AWS = new PolicyScopeType("AWS");

        /// <summary>
        /// Constant All for PolicyScopeType
        /// </summary>
        public static readonly PolicyScopeType All = new PolicyScopeType("All");

        /// <summary>
        /// Constant Local for PolicyScopeType
        /// </summary>
        public static readonly PolicyScopeType Local = new PolicyScopeType("Local");

        /// <summary>
        /// Constructs a custom PolicyScopeType for a value not among the defined constants.
        /// </summary>
        public PolicyScopeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PolicyScopeType FindValue(string value)
        {
            return FindValue<PolicyScopeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PolicyScopeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PolicyType.
    /// </summary>
    public class PolicyType : ConstantClass
    {
        /// <summary>
        /// Constant INLINE for PolicyType
        /// </summary>
        public static readonly PolicyType INLINE = new PolicyType("INLINE");

        /// <summary>
        /// Constant MANAGED for PolicyType
        /// </summary>
        public static readonly PolicyType MANAGED = new PolicyType("MANAGED");

        /// <summary>
        /// Constructs a custom PolicyType for a value not among the defined constants.
        /// </summary>
        public PolicyType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PolicyType FindValue(string value)
        {
            return FindValue<PolicyType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PolicyType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SortKeyType.
    /// </summary>
    public class SortKeyType : ConstantClass
    {
        /// <summary>
        /// Constant LAST_AUTHENTICATED_TIME_ASCENDING for SortKeyType
        /// </summary>
        public static readonly SortKeyType LAST_AUTHENTICATED_TIME_ASCENDING = new SortKeyType("LAST_AUTHENTICATED_TIME_ASCENDING");

        /// <summary>
        /// Constant LAST_AUTHENTICATED_TIME_DESCENDING for SortKeyType
        /// </summary>
        public static readonly SortKeyType LAST_AUTHENTICATED_TIME_DESCENDING = new SortKeyType("LAST_AUTHENTICATED_TIME_DESCENDING");

        /// <summary>
        /// Constant SERVICE_NAMESPACE_ASCENDING for SortKeyType
        /// </summary>
        public static readonly SortKeyType SERVICE_NAMESPACE_ASCENDING = new SortKeyType("SERVICE_NAMESPACE_ASCENDING");

        /// <summary>
        /// Constant SERVICE_NAMESPACE_DESCENDING for SortKeyType
        /// </summary>
        public static readonly SortKeyType SERVICE_NAMESPACE_DESCENDING = new SortKeyType("SERVICE_NAMESPACE_DESCENDING");

        /// <summary>
        /// Constructs a custom SortKeyType for a value not among the defined constants.
        /// </summary>
        public SortKeyType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SortKeyType FindValue(string value)
        {
            return FindValue<SortKeyType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SortKeyType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type StateType.
    /// </summary>
    public class StateType : ConstantClass
    {
        /// <summary>
        /// Constant ACCEPTED for StateType
        /// </summary>
        public static readonly StateType ACCEPTED = new StateType("ACCEPTED");

        /// <summary>
        /// Constant ASSIGNED for StateType
        /// </summary>
        public static readonly StateType ASSIGNED = new StateType("ASSIGNED");

        /// <summary>
        /// Constant EXPIRED for StateType
        /// </summary>
        public static readonly StateType EXPIRED = new StateType("EXPIRED");

        /// <summary>
        /// Constant FINALIZED for StateType
        /// </summary>
        public static readonly StateType FINALIZED = new StateType("FINALIZED");

        /// <summary>
        /// Constant PENDING_APPROVAL for StateType
        /// </summary>
        public static readonly StateType PENDING_APPROVAL = new StateType("PENDING_APPROVAL");

        /// <summary>
        /// Constant REJECTED for StateType
        /// </summary>
        public static readonly StateType REJECTED = new StateType("REJECTED");

        /// <summary>
        /// Constant UNASSIGNED for StateType
        /// </summary>
        public static readonly StateType UNASSIGNED = new StateType("UNASSIGNED");

        /// <summary>
        /// Constructs a custom StateType for a value not among the defined constants.
        /// </summary>
        public StateType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static StateType FindValue(string value)
        {
            return FindValue<StateType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator StateType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type StatusType.
    /// </summary>
    public class StatusType : ConstantClass
    {
        /// <summary>
        /// Constant Active for StatusType
        /// </summary>
        public static readonly StatusType Active = new StatusType("Active");

        /// <summary>
        /// Constant Expired for StatusType
        /// </summary>
        public static readonly StatusType Expired = new StatusType("Expired");

        /// <summary>
        /// Constant Inactive for StatusType
        /// </summary>
        public static readonly StatusType Inactive = new StatusType("Inactive");

        /// <summary>
        /// Constructs a custom StatusType for a value not among the defined constants.
        /// </summary>
        public StatusType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static StatusType FindValue(string value)
        {
            return FindValue<StatusType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator StatusType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SummaryKeyType.
    /// </summary>
    public class SummaryKeyType : ConstantClass
    {
        /// <summary>
        /// Constant AccessKeysPerUserQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType AccessKeysPerUserQuota = new SummaryKeyType("AccessKeysPerUserQuota");

        /// <summary>
        /// Constant AccountAccessKeysPresent for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType AccountAccessKeysPresent = new SummaryKeyType("AccountAccessKeysPresent");

        /// <summary>
        /// Constant AccountMFAEnabled for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType AccountMFAEnabled = new SummaryKeyType("AccountMFAEnabled");

        /// <summary>
        /// Constant AccountPasswordPresent for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType AccountPasswordPresent = new SummaryKeyType("AccountPasswordPresent");

        /// <summary>
        /// Constant AccountSigningCertificatesPresent for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType AccountSigningCertificatesPresent = new SummaryKeyType("AccountSigningCertificatesPresent");

        /// <summary>
        /// Constant AssumeRolePolicySizeQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType AssumeRolePolicySizeQuota = new SummaryKeyType("AssumeRolePolicySizeQuota");

        /// <summary>
        /// Constant AttachedPoliciesPerGroupQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType AttachedPoliciesPerGroupQuota = new SummaryKeyType("AttachedPoliciesPerGroupQuota");

        /// <summary>
        /// Constant AttachedPoliciesPerRoleQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType AttachedPoliciesPerRoleQuota = new SummaryKeyType("AttachedPoliciesPerRoleQuota");

        /// <summary>
        /// Constant AttachedPoliciesPerUserQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType AttachedPoliciesPerUserQuota = new SummaryKeyType("AttachedPoliciesPerUserQuota");

        /// <summary>
        /// Constant GlobalEndpointTokenVersion for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType GlobalEndpointTokenVersion = new SummaryKeyType("GlobalEndpointTokenVersion");

        /// <summary>
        /// Constant GroupPolicySizeQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType GroupPolicySizeQuota = new SummaryKeyType("GroupPolicySizeQuota");

        /// <summary>
        /// Constant Groups for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType Groups = new SummaryKeyType("Groups");

        /// <summary>
        /// Constant GroupsPerUserQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType GroupsPerUserQuota = new SummaryKeyType("GroupsPerUserQuota");

        /// <summary>
        /// Constant GroupsQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType GroupsQuota = new SummaryKeyType("GroupsQuota");

        /// <summary>
        /// Constant InstanceProfiles for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType InstanceProfiles = new SummaryKeyType("InstanceProfiles");

        /// <summary>
        /// Constant InstanceProfilesQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType InstanceProfilesQuota = new SummaryKeyType("InstanceProfilesQuota");

        /// <summary>
        /// Constant MFADevices for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType MFADevices = new SummaryKeyType("MFADevices");

        /// <summary>
        /// Constant MFADevicesInUse for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType MFADevicesInUse = new SummaryKeyType("MFADevicesInUse");

        /// <summary>
        /// Constant Policies for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType Policies = new SummaryKeyType("Policies");

        /// <summary>
        /// Constant PoliciesQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType PoliciesQuota = new SummaryKeyType("PoliciesQuota");

        /// <summary>
        /// Constant PolicySizeQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType PolicySizeQuota = new SummaryKeyType("PolicySizeQuota");

        /// <summary>
        /// Constant PolicyVersionsInUse for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType PolicyVersionsInUse = new SummaryKeyType("PolicyVersionsInUse");

        /// <summary>
        /// Constant PolicyVersionsInUseQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType PolicyVersionsInUseQuota = new SummaryKeyType("PolicyVersionsInUseQuota");

        /// <summary>
        /// Constant Providers for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType Providers = new SummaryKeyType("Providers");

        /// <summary>
        /// Constant RolePolicySizeQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType RolePolicySizeQuota = new SummaryKeyType("RolePolicySizeQuota");

        /// <summary>
        /// Constant Roles for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType Roles = new SummaryKeyType("Roles");

        /// <summary>
        /// Constant RolesQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType RolesQuota = new SummaryKeyType("RolesQuota");

        /// <summary>
        /// Constant ServerCertificates for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType ServerCertificates = new SummaryKeyType("ServerCertificates");

        /// <summary>
        /// Constant ServerCertificatesQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType ServerCertificatesQuota = new SummaryKeyType("ServerCertificatesQuota");

        /// <summary>
        /// Constant SigningCertificatesPerUserQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType SigningCertificatesPerUserQuota = new SummaryKeyType("SigningCertificatesPerUserQuota");

        /// <summary>
        /// Constant UserPolicySizeQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType UserPolicySizeQuota = new SummaryKeyType("UserPolicySizeQuota");

        /// <summary>
        /// Constant Users for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType Users = new SummaryKeyType("Users");

        /// <summary>
        /// Constant UsersQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType UsersQuota = new SummaryKeyType("UsersQuota");

        /// <summary>
        /// Constant VersionsPerPolicyQuota for SummaryKeyType
        /// </summary>
        public static readonly SummaryKeyType VersionsPerPolicyQuota = new SummaryKeyType("VersionsPerPolicyQuota");

        /// <summary>
        /// Constructs a custom SummaryKeyType for a value not among the defined constants.
        /// </summary>
        public SummaryKeyType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SummaryKeyType FindValue(string value)
        {
            return FindValue<SummaryKeyType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SummaryKeyType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SummaryStateType.
    /// </summary>
    public class SummaryStateType : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for SummaryStateType
        /// </summary>
        public static readonly SummaryStateType AVAILABLE = new SummaryStateType("AVAILABLE");

        /// <summary>
        /// Constant FAILED for SummaryStateType
        /// </summary>
        public static readonly SummaryStateType FAILED = new SummaryStateType("FAILED");

        /// <summary>
        /// Constant NOT_AVAILABLE for SummaryStateType
        /// </summary>
        public static readonly SummaryStateType NOT_AVAILABLE = new SummaryStateType("NOT_AVAILABLE");

        /// <summary>
        /// Constant NOT_SUPPORTED for SummaryStateType
        /// </summary>
        public static readonly SummaryStateType NOT_SUPPORTED = new SummaryStateType("NOT_SUPPORTED");

        /// <summary>
        /// Constructs a custom SummaryStateType for a value not among the defined constants.
        /// </summary>
        public SummaryStateType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SummaryStateType FindValue(string value)
        {
            return FindValue<SummaryStateType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SummaryStateType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WorkloadIdentityOutboundSignerDeletionStatusType.
    /// </summary>
    public class WorkloadIdentityOutboundSignerDeletionStatusType : ConstantClass
    {
        /// <summary>
        /// Constant SUCCEEDED for WorkloadIdentityOutboundSignerDeletionStatusType
        /// </summary>
        public static readonly WorkloadIdentityOutboundSignerDeletionStatusType SUCCEEDED = new WorkloadIdentityOutboundSignerDeletionStatusType("SUCCEEDED");

        /// <summary>
        /// Constructs a custom WorkloadIdentityOutboundSignerDeletionStatusType for a value not among the defined constants.
        /// </summary>
        public WorkloadIdentityOutboundSignerDeletionStatusType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WorkloadIdentityOutboundSignerDeletionStatusType FindValue(string value)
        {
            return FindValue<WorkloadIdentityOutboundSignerDeletionStatusType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WorkloadIdentityOutboundSignerDeletionStatusType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WorkloadIdentityOutboundSignerStatusType.
    /// </summary>
    public class WorkloadIdentityOutboundSignerStatusType : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for WorkloadIdentityOutboundSignerStatusType
        /// </summary>
        public static readonly WorkloadIdentityOutboundSignerStatusType ACTIVE = new WorkloadIdentityOutboundSignerStatusType("ACTIVE");

        /// <summary>
        /// Constant INACTIVE for WorkloadIdentityOutboundSignerStatusType
        /// </summary>
        public static readonly WorkloadIdentityOutboundSignerStatusType INACTIVE = new WorkloadIdentityOutboundSignerStatusType("INACTIVE");

        /// <summary>
        /// Constant IN_TRANSITION for WorkloadIdentityOutboundSignerStatusType
        /// </summary>
        public static readonly WorkloadIdentityOutboundSignerStatusType IN_TRANSITION = new WorkloadIdentityOutboundSignerStatusType("IN_TRANSITION");

        /// <summary>
        /// Constant VALIDATING for WorkloadIdentityOutboundSignerStatusType
        /// </summary>
        public static readonly WorkloadIdentityOutboundSignerStatusType VALIDATING = new WorkloadIdentityOutboundSignerStatusType("VALIDATING");

        /// <summary>
        /// Constructs a custom WorkloadIdentityOutboundSignerStatusType for a value not among the defined constants.
        /// </summary>
        public WorkloadIdentityOutboundSignerStatusType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WorkloadIdentityOutboundSignerStatusType FindValue(string value)
        {
            return FindValue<WorkloadIdentityOutboundSignerStatusType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WorkloadIdentityOutboundSignerStatusType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WorkloadIdentityOutboundSignerTypeType.
    /// </summary>
    public class WorkloadIdentityOutboundSignerTypeType : ConstantClass
    {
        /// <summary>
        /// Constant JWT for WorkloadIdentityOutboundSignerTypeType
        /// </summary>
        public static readonly WorkloadIdentityOutboundSignerTypeType JWT = new WorkloadIdentityOutboundSignerTypeType("JWT");

        /// <summary>
        /// Constant X509 for WorkloadIdentityOutboundSignerTypeType
        /// </summary>
        public static readonly WorkloadIdentityOutboundSignerTypeType X509 = new WorkloadIdentityOutboundSignerTypeType("X509");

        /// <summary>
        /// Constructs a custom WorkloadIdentityOutboundSignerTypeType for a value not among the defined constants.
        /// </summary>
        public WorkloadIdentityOutboundSignerTypeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WorkloadIdentityOutboundSignerTypeType FindValue(string value)
        {
            return FindValue<WorkloadIdentityOutboundSignerTypeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WorkloadIdentityOutboundSignerTypeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WorkloadIdentityProviderSchemeType.
    /// </summary>
    public class WorkloadIdentityProviderSchemeType : ConstantClass
    {
        /// <summary>
        /// Constant NONE for WorkloadIdentityProviderSchemeType
        /// </summary>
        public static readonly WorkloadIdentityProviderSchemeType NONE = new WorkloadIdentityProviderSchemeType("NONE");

        /// <summary>
        /// Constant SPIFFE for WorkloadIdentityProviderSchemeType
        /// </summary>
        public static readonly WorkloadIdentityProviderSchemeType SPIFFE = new WorkloadIdentityProviderSchemeType("SPIFFE");

        /// <summary>
        /// Constructs a custom WorkloadIdentityProviderSchemeType for a value not among the defined constants.
        /// </summary>
        public WorkloadIdentityProviderSchemeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WorkloadIdentityProviderSchemeType FindValue(string value)
        {
            return FindValue<WorkloadIdentityProviderSchemeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WorkloadIdentityProviderSchemeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WorkloadIdentityProviderScopeType.
    /// </summary>
    public class WorkloadIdentityProviderScopeType : ConstantClass
    {
        /// <summary>
        /// Constant ACCOUNT for WorkloadIdentityProviderScopeType
        /// </summary>
        public static readonly WorkloadIdentityProviderScopeType ACCOUNT = new WorkloadIdentityProviderScopeType("ACCOUNT");

        /// <summary>
        /// Constant ORGANIZATION for WorkloadIdentityProviderScopeType
        /// </summary>
        public static readonly WorkloadIdentityProviderScopeType ORGANIZATION = new WorkloadIdentityProviderScopeType("ORGANIZATION");

        /// <summary>
        /// Constructs a custom WorkloadIdentityProviderScopeType for a value not among the defined constants.
        /// </summary>
        public WorkloadIdentityProviderScopeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WorkloadIdentityProviderScopeType FindValue(string value)
        {
            return FindValue<WorkloadIdentityProviderScopeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WorkloadIdentityProviderScopeType(string value)
        {
            return FindValue(value);
        }
    }
}
