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

namespace Amazon.PartnerCentralAccount
{
    /// <summary>
    /// Constants used for properties of type AccessDeniedExceptionReason.
    /// </summary>
    public class AccessDeniedExceptionReason : ConstantClass
    {
        /// <summary>
        /// Constant ACCESS_DENIED for AccessDeniedExceptionReason
        /// </summary>
        public static readonly AccessDeniedExceptionReason ACCESS_DENIED = new AccessDeniedExceptionReason("ACCESS_DENIED");

        /// <summary>
        /// Constant INCOMPATIBLE_BENEFIT_AWS_PARTNER_STATE for AccessDeniedExceptionReason
        /// </summary>
        public static readonly AccessDeniedExceptionReason INCOMPATIBLE_BENEFIT_AWS_PARTNER_STATE = new AccessDeniedExceptionReason("INCOMPATIBLE_BENEFIT_AWS_PARTNER_STATE");

        /// <summary>
        /// Constant INCOMPATIBLE_PARTNER_STATE for AccessDeniedExceptionReason
        /// </summary>
        public static readonly AccessDeniedExceptionReason INCOMPATIBLE_PARTNER_STATE = new AccessDeniedExceptionReason("INCOMPATIBLE_PARTNER_STATE");

        /// <summary>
        /// Constructs a custom AccessDeniedExceptionReason for a value not among the defined constants.
        /// </summary>
        public AccessDeniedExceptionReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessDeniedExceptionReason FindValue(string value)
        {
            return FindValue<AccessDeniedExceptionReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessDeniedExceptionReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AccessType.
    /// </summary>
    public class AccessType : ConstantClass
    {
        /// <summary>
        /// Constant ALLOW_ALL for AccessType
        /// </summary>
        public static readonly AccessType ALLOW_ALL = new AccessType("ALLOW_ALL");

        /// <summary>
        /// Constant ALLOW_BY_DEFAULT_DENY_SOME for AccessType
        /// </summary>
        public static readonly AccessType ALLOW_BY_DEFAULT_DENY_SOME = new AccessType("ALLOW_BY_DEFAULT_DENY_SOME");

        /// <summary>
        /// Constant DENY_ALL for AccessType
        /// </summary>
        public static readonly AccessType DENY_ALL = new AccessType("DENY_ALL");

        /// <summary>
        /// Constructs a custom AccessType for a value not among the defined constants.
        /// </summary>
        public AccessType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccessType FindValue(string value)
        {
            return FindValue<AccessType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccessType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AttachmentSource.
    /// </summary>
    public class AttachmentSource : ConstantClass
    {
        /// <summary>
        /// Constant AWS for AttachmentSource
        /// </summary>
        public static readonly AttachmentSource AWS = new AttachmentSource("AWS");

        /// <summary>
        /// Constant PARTNER for AttachmentSource
        /// </summary>
        public static readonly AttachmentSource PARTNER = new AttachmentSource("PARTNER");

        /// <summary>
        /// Constructs a custom AttachmentSource for a value not among the defined constants.
        /// </summary>
        public AttachmentSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AttachmentSource FindValue(string value)
        {
            return FindValue<AttachmentSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AttachmentSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AwsEngagement.
    /// </summary>
    public class AwsEngagement : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for AwsEngagement
        /// </summary>
        public static readonly AwsEngagement DISABLED = new AwsEngagement("DISABLED");

        /// <summary>
        /// Constant ENABLED for AwsEngagement
        /// </summary>
        public static readonly AwsEngagement ENABLED = new AwsEngagement("ENABLED");

        /// <summary>
        /// Constructs a custom AwsEngagement for a value not among the defined constants.
        /// </summary>
        public AwsEngagement(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AwsEngagement FindValue(string value)
        {
            return FindValue<AwsEngagement>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AwsEngagement(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BusinessPlanAttachmentImportTaskStatus.
    /// </summary>
    public class BusinessPlanAttachmentImportTaskStatus : ConstantClass
    {
        /// <summary>
        /// Constant CANCELED for BusinessPlanAttachmentImportTaskStatus
        /// </summary>
        public static readonly BusinessPlanAttachmentImportTaskStatus CANCELED = new BusinessPlanAttachmentImportTaskStatus("CANCELED");

        /// <summary>
        /// Constant FAILED for BusinessPlanAttachmentImportTaskStatus
        /// </summary>
        public static readonly BusinessPlanAttachmentImportTaskStatus FAILED = new BusinessPlanAttachmentImportTaskStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for BusinessPlanAttachmentImportTaskStatus
        /// </summary>
        public static readonly BusinessPlanAttachmentImportTaskStatus IN_PROGRESS = new BusinessPlanAttachmentImportTaskStatus("IN_PROGRESS");

        /// <summary>
        /// Constant SUCCEEDED for BusinessPlanAttachmentImportTaskStatus
        /// </summary>
        public static readonly BusinessPlanAttachmentImportTaskStatus SUCCEEDED = new BusinessPlanAttachmentImportTaskStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom BusinessPlanAttachmentImportTaskStatus for a value not among the defined constants.
        /// </summary>
        public BusinessPlanAttachmentImportTaskStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BusinessPlanAttachmentImportTaskStatus FindValue(string value)
        {
            return FindValue<BusinessPlanAttachmentImportTaskStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BusinessPlanAttachmentImportTaskStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BusinessPlanHistoryAction.
    /// </summary>
    public class BusinessPlanHistoryAction : ConstantClass
    {
        /// <summary>
        /// Constant CREATE for BusinessPlanHistoryAction
        /// </summary>
        public static readonly BusinessPlanHistoryAction CREATE = new BusinessPlanHistoryAction("CREATE");

        /// <summary>
        /// Constant DELETE for BusinessPlanHistoryAction
        /// </summary>
        public static readonly BusinessPlanHistoryAction DELETE = new BusinessPlanHistoryAction("DELETE");

        /// <summary>
        /// Constant UPDATE for BusinessPlanHistoryAction
        /// </summary>
        public static readonly BusinessPlanHistoryAction UPDATE = new BusinessPlanHistoryAction("UPDATE");

        /// <summary>
        /// Constructs a custom BusinessPlanHistoryAction for a value not among the defined constants.
        /// </summary>
        public BusinessPlanHistoryAction(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BusinessPlanHistoryAction FindValue(string value)
        {
            return FindValue<BusinessPlanHistoryAction>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BusinessPlanHistoryAction(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BusinessPlanHistoryChangeActor.
    /// </summary>
    public class BusinessPlanHistoryChangeActor : ConstantClass
    {
        /// <summary>
        /// Constant AWS for BusinessPlanHistoryChangeActor
        /// </summary>
        public static readonly BusinessPlanHistoryChangeActor AWS = new BusinessPlanHistoryChangeActor("AWS");

        /// <summary>
        /// Constant PARTNER for BusinessPlanHistoryChangeActor
        /// </summary>
        public static readonly BusinessPlanHistoryChangeActor PARTNER = new BusinessPlanHistoryChangeActor("PARTNER");

        /// <summary>
        /// Constructs a custom BusinessPlanHistoryChangeActor for a value not among the defined constants.
        /// </summary>
        public BusinessPlanHistoryChangeActor(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BusinessPlanHistoryChangeActor FindValue(string value)
        {
            return FindValue<BusinessPlanHistoryChangeActor>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BusinessPlanHistoryChangeActor(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BusinessPlanHistoryScope.
    /// </summary>
    public class BusinessPlanHistoryScope : ConstantClass
    {
        /// <summary>
        /// Constant ITEM for BusinessPlanHistoryScope
        /// </summary>
        public static readonly BusinessPlanHistoryScope ITEM = new BusinessPlanHistoryScope("ITEM");

        /// <summary>
        /// Constant PLAN for BusinessPlanHistoryScope
        /// </summary>
        public static readonly BusinessPlanHistoryScope PLAN = new BusinessPlanHistoryScope("PLAN");

        /// <summary>
        /// Constructs a custom BusinessPlanHistoryScope for a value not among the defined constants.
        /// </summary>
        public BusinessPlanHistoryScope(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BusinessPlanHistoryScope FindValue(string value)
        {
            return FindValue<BusinessPlanHistoryScope>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BusinessPlanHistoryScope(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BusinessPlanItemStage.
    /// </summary>
    public class BusinessPlanItemStage : ConstantClass
    {
        /// <summary>
        /// Constant BUILD for BusinessPlanItemStage
        /// </summary>
        public static readonly BusinessPlanItemStage BUILD = new BusinessPlanItemStage("BUILD");

        /// <summary>
        /// Constant MARKET for BusinessPlanItemStage
        /// </summary>
        public static readonly BusinessPlanItemStage MARKET = new BusinessPlanItemStage("MARKET");

        /// <summary>
        /// Constant ONBOARD for BusinessPlanItemStage
        /// </summary>
        public static readonly BusinessPlanItemStage ONBOARD = new BusinessPlanItemStage("ONBOARD");

        /// <summary>
        /// Constant SELL for BusinessPlanItemStage
        /// </summary>
        public static readonly BusinessPlanItemStage SELL = new BusinessPlanItemStage("SELL");

        /// <summary>
        /// Constructs a custom BusinessPlanItemStage for a value not among the defined constants.
        /// </summary>
        public BusinessPlanItemStage(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BusinessPlanItemStage FindValue(string value)
        {
            return FindValue<BusinessPlanItemStage>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BusinessPlanItemStage(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BusinessPlanItemStatus.
    /// </summary>
    public class BusinessPlanItemStatus : ConstantClass
    {
        /// <summary>
        /// Constant AT_RISK for BusinessPlanItemStatus
        /// </summary>
        public static readonly BusinessPlanItemStatus AT_RISK = new BusinessPlanItemStatus("AT_RISK");

        /// <summary>
        /// Constant COMPLETED for BusinessPlanItemStatus
        /// </summary>
        public static readonly BusinessPlanItemStatus COMPLETED = new BusinessPlanItemStatus("COMPLETED");

        /// <summary>
        /// Constant DROPPED for BusinessPlanItemStatus
        /// </summary>
        public static readonly BusinessPlanItemStatus DROPPED = new BusinessPlanItemStatus("DROPPED");

        /// <summary>
        /// Constant MISSED for BusinessPlanItemStatus
        /// </summary>
        public static readonly BusinessPlanItemStatus MISSED = new BusinessPlanItemStatus("MISSED");

        /// <summary>
        /// Constant NOT_COMPLETE for BusinessPlanItemStatus
        /// </summary>
        public static readonly BusinessPlanItemStatus NOT_COMPLETE = new BusinessPlanItemStatus("NOT_COMPLETE");

        /// <summary>
        /// Constant NOT_STARTED for BusinessPlanItemStatus
        /// </summary>
        public static readonly BusinessPlanItemStatus NOT_STARTED = new BusinessPlanItemStatus("NOT_STARTED");

        /// <summary>
        /// Constant ON_TRACK for BusinessPlanItemStatus
        /// </summary>
        public static readonly BusinessPlanItemStatus ON_TRACK = new BusinessPlanItemStatus("ON_TRACK");

        /// <summary>
        /// Constructs a custom BusinessPlanItemStatus for a value not among the defined constants.
        /// </summary>
        public BusinessPlanItemStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BusinessPlanItemStatus FindValue(string value)
        {
            return FindValue<BusinessPlanItemStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BusinessPlanItemStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BusinessPlanItemType.
    /// </summary>
    public class BusinessPlanItemType : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVITY for BusinessPlanItemType
        /// </summary>
        public static readonly BusinessPlanItemType ACTIVITY = new BusinessPlanItemType("ACTIVITY");

        /// <summary>
        /// Constant GOAL for BusinessPlanItemType
        /// </summary>
        public static readonly BusinessPlanItemType GOAL = new BusinessPlanItemType("GOAL");

        /// <summary>
        /// Constant INITIATIVE for BusinessPlanItemType
        /// </summary>
        public static readonly BusinessPlanItemType INITIATIVE = new BusinessPlanItemType("INITIATIVE");

        /// <summary>
        /// Constant KPI for BusinessPlanItemType
        /// </summary>
        public static readonly BusinessPlanItemType KPI = new BusinessPlanItemType("KPI");

        /// <summary>
        /// Constant PARTNERSHIP_GOAL for BusinessPlanItemType
        /// </summary>
        public static readonly BusinessPlanItemType PARTNERSHIP_GOAL = new BusinessPlanItemType("PARTNERSHIP_GOAL");

        /// <summary>
        /// Constant STRATEGIC_GOAL for BusinessPlanItemType
        /// </summary>
        public static readonly BusinessPlanItemType STRATEGIC_GOAL = new BusinessPlanItemType("STRATEGIC_GOAL");

        /// <summary>
        /// Constructs a custom BusinessPlanItemType for a value not among the defined constants.
        /// </summary>
        public BusinessPlanItemType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BusinessPlanItemType FindValue(string value)
        {
            return FindValue<BusinessPlanItemType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BusinessPlanItemType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BusinessPlanLocation.
    /// </summary>
    public class BusinessPlanLocation : ConstantClass
    {
        /// <summary>
        /// Constant AD for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AD = new BusinessPlanLocation("AD");

        /// <summary>
        /// Constant AE for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AE = new BusinessPlanLocation("AE");

        /// <summary>
        /// Constant AF for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AF = new BusinessPlanLocation("AF");

        /// <summary>
        /// Constant AG for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AG = new BusinessPlanLocation("AG");

        /// <summary>
        /// Constant AI for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AI = new BusinessPlanLocation("AI");

        /// <summary>
        /// Constant AL for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AL = new BusinessPlanLocation("AL");

        /// <summary>
        /// Constant AM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AM = new BusinessPlanLocation("AM");

        /// <summary>
        /// Constant AO for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AO = new BusinessPlanLocation("AO");

        /// <summary>
        /// Constant AQ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AQ = new BusinessPlanLocation("AQ");

        /// <summary>
        /// Constant AR for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AR = new BusinessPlanLocation("AR");

        /// <summary>
        /// Constant AS for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AS = new BusinessPlanLocation("AS");

        /// <summary>
        /// Constant ASIA_PACIFIC_AND_JAPAN for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation ASIA_PACIFIC_AND_JAPAN = new BusinessPlanLocation("ASIA_PACIFIC_AND_JAPAN");

        /// <summary>
        /// Constant AT for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AT = new BusinessPlanLocation("AT");

        /// <summary>
        /// Constant AU for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AU = new BusinessPlanLocation("AU");

        /// <summary>
        /// Constant AUSTRALIA_AND_NEW_ZEALAND for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AUSTRALIA_AND_NEW_ZEALAND = new BusinessPlanLocation("AUSTRALIA_AND_NEW_ZEALAND");

        /// <summary>
        /// Constant AW for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AW = new BusinessPlanLocation("AW");

        /// <summary>
        /// Constant AX for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AX = new BusinessPlanLocation("AX");

        /// <summary>
        /// Constant AZ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation AZ = new BusinessPlanLocation("AZ");

        /// <summary>
        /// Constant BA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BA = new BusinessPlanLocation("BA");

        /// <summary>
        /// Constant BB for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BB = new BusinessPlanLocation("BB");

        /// <summary>
        /// Constant BD for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BD = new BusinessPlanLocation("BD");

        /// <summary>
        /// Constant BE for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BE = new BusinessPlanLocation("BE");

        /// <summary>
        /// Constant BF for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BF = new BusinessPlanLocation("BF");

        /// <summary>
        /// Constant BG for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BG = new BusinessPlanLocation("BG");

        /// <summary>
        /// Constant BH for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BH = new BusinessPlanLocation("BH");

        /// <summary>
        /// Constant BI for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BI = new BusinessPlanLocation("BI");

        /// <summary>
        /// Constant BJ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BJ = new BusinessPlanLocation("BJ");

        /// <summary>
        /// Constant BL for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BL = new BusinessPlanLocation("BL");

        /// <summary>
        /// Constant BM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BM = new BusinessPlanLocation("BM");

        /// <summary>
        /// Constant BN for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BN = new BusinessPlanLocation("BN");

        /// <summary>
        /// Constant BO for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BO = new BusinessPlanLocation("BO");

        /// <summary>
        /// Constant BQ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BQ = new BusinessPlanLocation("BQ");

        /// <summary>
        /// Constant BR for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BR = new BusinessPlanLocation("BR");

        /// <summary>
        /// Constant BRAZIL_SUB_REGION for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BRAZIL_SUB_REGION = new BusinessPlanLocation("BRAZIL_SUB_REGION");

        /// <summary>
        /// Constant BS for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BS = new BusinessPlanLocation("BS");

        /// <summary>
        /// Constant BT for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BT = new BusinessPlanLocation("BT");

        /// <summary>
        /// Constant BV for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BV = new BusinessPlanLocation("BV");

        /// <summary>
        /// Constant BW for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BW = new BusinessPlanLocation("BW");

        /// <summary>
        /// Constant BY for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BY = new BusinessPlanLocation("BY");

        /// <summary>
        /// Constant BZ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation BZ = new BusinessPlanLocation("BZ");

        /// <summary>
        /// Constant CA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CA = new BusinessPlanLocation("CA");

        /// <summary>
        /// Constant CANADA_SUB_REGION for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CANADA_SUB_REGION = new BusinessPlanLocation("CANADA_SUB_REGION");

        /// <summary>
        /// Constant CD for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CD = new BusinessPlanLocation("CD");

        /// <summary>
        /// Constant CF for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CF = new BusinessPlanLocation("CF");

        /// <summary>
        /// Constant CG for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CG = new BusinessPlanLocation("CG");

        /// <summary>
        /// Constant CH for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CH = new BusinessPlanLocation("CH");

        /// <summary>
        /// Constant CHINA_MAINLAND_AND_HONG_KONG for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CHINA_MAINLAND_AND_HONG_KONG = new BusinessPlanLocation("CHINA_MAINLAND_AND_HONG_KONG");

        /// <summary>
        /// Constant CI for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CI = new BusinessPlanLocation("CI");

        /// <summary>
        /// Constant CL for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CL = new BusinessPlanLocation("CL");

        /// <summary>
        /// Constant CM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CM = new BusinessPlanLocation("CM");

        /// <summary>
        /// Constant CN for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CN = new BusinessPlanLocation("CN");

        /// <summary>
        /// Constant CO for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CO = new BusinessPlanLocation("CO");

        /// <summary>
        /// Constant CR for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CR = new BusinessPlanLocation("CR");

        /// <summary>
        /// Constant CU for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CU = new BusinessPlanLocation("CU");

        /// <summary>
        /// Constant CV for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CV = new BusinessPlanLocation("CV");

        /// <summary>
        /// Constant CW for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CW = new BusinessPlanLocation("CW");

        /// <summary>
        /// Constant CY for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CY = new BusinessPlanLocation("CY");

        /// <summary>
        /// Constant CZ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation CZ = new BusinessPlanLocation("CZ");

        /// <summary>
        /// Constant DE for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation DE = new BusinessPlanLocation("DE");

        /// <summary>
        /// Constant DJ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation DJ = new BusinessPlanLocation("DJ");

        /// <summary>
        /// Constant DK for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation DK = new BusinessPlanLocation("DK");

        /// <summary>
        /// Constant DM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation DM = new BusinessPlanLocation("DM");

        /// <summary>
        /// Constant DO for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation DO = new BusinessPlanLocation("DO");

        /// <summary>
        /// Constant DZ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation DZ = new BusinessPlanLocation("DZ");

        /// <summary>
        /// Constant EC for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation EC = new BusinessPlanLocation("EC");

        /// <summary>
        /// Constant EE for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation EE = new BusinessPlanLocation("EE");

        /// <summary>
        /// Constant EG for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation EG = new BusinessPlanLocation("EG");

        /// <summary>
        /// Constant EH for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation EH = new BusinessPlanLocation("EH");

        /// <summary>
        /// Constant ER for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation ER = new BusinessPlanLocation("ER");

        /// <summary>
        /// Constant ES for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation ES = new BusinessPlanLocation("ES");

        /// <summary>
        /// Constant ET for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation ET = new BusinessPlanLocation("ET");

        /// <summary>
        /// Constant EUROPE_CENTRAL for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation EUROPE_CENTRAL = new BusinessPlanLocation("EUROPE_CENTRAL");

        /// <summary>
        /// Constant EUROPE_MIDDLE_EAST_AND_AFRICA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation EUROPE_MIDDLE_EAST_AND_AFRICA = new BusinessPlanLocation("EUROPE_MIDDLE_EAST_AND_AFRICA");

        /// <summary>
        /// Constant EUROPE_NORTH for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation EUROPE_NORTH = new BusinessPlanLocation("EUROPE_NORTH");

        /// <summary>
        /// Constant EUROPE_SOUTH for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation EUROPE_SOUTH = new BusinessPlanLocation("EUROPE_SOUTH");

        /// <summary>
        /// Constant FI for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation FI = new BusinessPlanLocation("FI");

        /// <summary>
        /// Constant FJ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation FJ = new BusinessPlanLocation("FJ");

        /// <summary>
        /// Constant FK for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation FK = new BusinessPlanLocation("FK");

        /// <summary>
        /// Constant FM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation FM = new BusinessPlanLocation("FM");

        /// <summary>
        /// Constant FO for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation FO = new BusinessPlanLocation("FO");

        /// <summary>
        /// Constant FR for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation FR = new BusinessPlanLocation("FR");

        /// <summary>
        /// Constant FRANCE_SUB_REGION for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation FRANCE_SUB_REGION = new BusinessPlanLocation("FRANCE_SUB_REGION");

        /// <summary>
        /// Constant GA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GA = new BusinessPlanLocation("GA");

        /// <summary>
        /// Constant GB for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GB = new BusinessPlanLocation("GB");

        /// <summary>
        /// Constant GD for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GD = new BusinessPlanLocation("GD");

        /// <summary>
        /// Constant GE for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GE = new BusinessPlanLocation("GE");

        /// <summary>
        /// Constant GERMANY_SUB_REGION for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GERMANY_SUB_REGION = new BusinessPlanLocation("GERMANY_SUB_REGION");

        /// <summary>
        /// Constant GF for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GF = new BusinessPlanLocation("GF");

        /// <summary>
        /// Constant GG for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GG = new BusinessPlanLocation("GG");

        /// <summary>
        /// Constant GH for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GH = new BusinessPlanLocation("GH");

        /// <summary>
        /// Constant GI for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GI = new BusinessPlanLocation("GI");

        /// <summary>
        /// Constant GL for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GL = new BusinessPlanLocation("GL");

        /// <summary>
        /// Constant GLOBAL for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GLOBAL = new BusinessPlanLocation("GLOBAL");

        /// <summary>
        /// Constant GM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GM = new BusinessPlanLocation("GM");

        /// <summary>
        /// Constant GN for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GN = new BusinessPlanLocation("GN");

        /// <summary>
        /// Constant GP for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GP = new BusinessPlanLocation("GP");

        /// <summary>
        /// Constant GQ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GQ = new BusinessPlanLocation("GQ");

        /// <summary>
        /// Constant GR for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GR = new BusinessPlanLocation("GR");

        /// <summary>
        /// Constant GREATER_CHINA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GREATER_CHINA = new BusinessPlanLocation("GREATER_CHINA");

        /// <summary>
        /// Constant GS for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GS = new BusinessPlanLocation("GS");

        /// <summary>
        /// Constant GT for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GT = new BusinessPlanLocation("GT");

        /// <summary>
        /// Constant GU for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GU = new BusinessPlanLocation("GU");

        /// <summary>
        /// Constant GW for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GW = new BusinessPlanLocation("GW");

        /// <summary>
        /// Constant GY for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation GY = new BusinessPlanLocation("GY");

        /// <summary>
        /// Constant HK for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation HK = new BusinessPlanLocation("HK");

        /// <summary>
        /// Constant HN for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation HN = new BusinessPlanLocation("HN");

        /// <summary>
        /// Constant HR for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation HR = new BusinessPlanLocation("HR");

        /// <summary>
        /// Constant HT for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation HT = new BusinessPlanLocation("HT");

        /// <summary>
        /// Constant HU for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation HU = new BusinessPlanLocation("HU");

        /// <summary>
        /// Constant ID for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation ID = new BusinessPlanLocation("ID");

        /// <summary>
        /// Constant IE for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation IE = new BusinessPlanLocation("IE");

        /// <summary>
        /// Constant IL for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation IL = new BusinessPlanLocation("IL");

        /// <summary>
        /// Constant IM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation IM = new BusinessPlanLocation("IM");

        /// <summary>
        /// Constant IN for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation IN = new BusinessPlanLocation("IN");

        /// <summary>
        /// Constant INDIA_SUB_REGION for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation INDIA_SUB_REGION = new BusinessPlanLocation("INDIA_SUB_REGION");

        /// <summary>
        /// Constant IO for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation IO = new BusinessPlanLocation("IO");

        /// <summary>
        /// Constant IQ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation IQ = new BusinessPlanLocation("IQ");

        /// <summary>
        /// Constant IR for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation IR = new BusinessPlanLocation("IR");

        /// <summary>
        /// Constant IS for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation IS = new BusinessPlanLocation("IS");

        /// <summary>
        /// Constant ISRAEL_SUB_REGION for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation ISRAEL_SUB_REGION = new BusinessPlanLocation("ISRAEL_SUB_REGION");

        /// <summary>
        /// Constant IT for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation IT = new BusinessPlanLocation("IT");

        /// <summary>
        /// Constant JAPAN_SUB_REGION for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation JAPAN_SUB_REGION = new BusinessPlanLocation("JAPAN_SUB_REGION");

        /// <summary>
        /// Constant JE for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation JE = new BusinessPlanLocation("JE");

        /// <summary>
        /// Constant JM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation JM = new BusinessPlanLocation("JM");

        /// <summary>
        /// Constant JO for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation JO = new BusinessPlanLocation("JO");

        /// <summary>
        /// Constant JP for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation JP = new BusinessPlanLocation("JP");

        /// <summary>
        /// Constant KE for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation KE = new BusinessPlanLocation("KE");

        /// <summary>
        /// Constant KG for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation KG = new BusinessPlanLocation("KG");

        /// <summary>
        /// Constant KH for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation KH = new BusinessPlanLocation("KH");

        /// <summary>
        /// Constant KI for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation KI = new BusinessPlanLocation("KI");

        /// <summary>
        /// Constant KM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation KM = new BusinessPlanLocation("KM");

        /// <summary>
        /// Constant KN for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation KN = new BusinessPlanLocation("KN");

        /// <summary>
        /// Constant KOREA_SUB_REGION for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation KOREA_SUB_REGION = new BusinessPlanLocation("KOREA_SUB_REGION");

        /// <summary>
        /// Constant KR for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation KR = new BusinessPlanLocation("KR");

        /// <summary>
        /// Constant KW for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation KW = new BusinessPlanLocation("KW");

        /// <summary>
        /// Constant KY for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation KY = new BusinessPlanLocation("KY");

        /// <summary>
        /// Constant KZ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation KZ = new BusinessPlanLocation("KZ");

        /// <summary>
        /// Constant LA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation LA = new BusinessPlanLocation("LA");

        /// <summary>
        /// Constant LATIN_AMERICA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation LATIN_AMERICA = new BusinessPlanLocation("LATIN_AMERICA");

        /// <summary>
        /// Constant LB for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation LB = new BusinessPlanLocation("LB");

        /// <summary>
        /// Constant LC for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation LC = new BusinessPlanLocation("LC");

        /// <summary>
        /// Constant LI for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation LI = new BusinessPlanLocation("LI");

        /// <summary>
        /// Constant LK for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation LK = new BusinessPlanLocation("LK");

        /// <summary>
        /// Constant LR for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation LR = new BusinessPlanLocation("LR");

        /// <summary>
        /// Constant LS for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation LS = new BusinessPlanLocation("LS");

        /// <summary>
        /// Constant LT for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation LT = new BusinessPlanLocation("LT");

        /// <summary>
        /// Constant LU for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation LU = new BusinessPlanLocation("LU");

        /// <summary>
        /// Constant LV for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation LV = new BusinessPlanLocation("LV");

        /// <summary>
        /// Constant LY for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation LY = new BusinessPlanLocation("LY");

        /// <summary>
        /// Constant MA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MA = new BusinessPlanLocation("MA");

        /// <summary>
        /// Constant MC for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MC = new BusinessPlanLocation("MC");

        /// <summary>
        /// Constant MD for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MD = new BusinessPlanLocation("MD");

        /// <summary>
        /// Constant ME for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation ME = new BusinessPlanLocation("ME");

        /// <summary>
        /// Constant MEXICO_SUB_REGION for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MEXICO_SUB_REGION = new BusinessPlanLocation("MEXICO_SUB_REGION");

        /// <summary>
        /// Constant MF for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MF = new BusinessPlanLocation("MF");

        /// <summary>
        /// Constant MG for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MG = new BusinessPlanLocation("MG");

        /// <summary>
        /// Constant MH for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MH = new BusinessPlanLocation("MH");

        /// <summary>
        /// Constant MIDDLE_EAST_NORTH_AFRICA_AND_TURKEY for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MIDDLE_EAST_NORTH_AFRICA_AND_TURKEY = new BusinessPlanLocation("MIDDLE_EAST_NORTH_AFRICA_AND_TURKEY");

        /// <summary>
        /// Constant MK for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MK = new BusinessPlanLocation("MK");

        /// <summary>
        /// Constant ML for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation ML = new BusinessPlanLocation("ML");

        /// <summary>
        /// Constant MM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MM = new BusinessPlanLocation("MM");

        /// <summary>
        /// Constant MN for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MN = new BusinessPlanLocation("MN");

        /// <summary>
        /// Constant MO for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MO = new BusinessPlanLocation("MO");

        /// <summary>
        /// Constant MP for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MP = new BusinessPlanLocation("MP");

        /// <summary>
        /// Constant MQ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MQ = new BusinessPlanLocation("MQ");

        /// <summary>
        /// Constant MR for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MR = new BusinessPlanLocation("MR");

        /// <summary>
        /// Constant MS for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MS = new BusinessPlanLocation("MS");

        /// <summary>
        /// Constant MT for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MT = new BusinessPlanLocation("MT");

        /// <summary>
        /// Constant MU for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MU = new BusinessPlanLocation("MU");

        /// <summary>
        /// Constant MV for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MV = new BusinessPlanLocation("MV");

        /// <summary>
        /// Constant MW for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MW = new BusinessPlanLocation("MW");

        /// <summary>
        /// Constant MX for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MX = new BusinessPlanLocation("MX");

        /// <summary>
        /// Constant MY for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MY = new BusinessPlanLocation("MY");

        /// <summary>
        /// Constant MZ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation MZ = new BusinessPlanLocation("MZ");

        /// <summary>
        /// Constant NA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation NA = new BusinessPlanLocation("NA");

        /// <summary>
        /// Constant NC for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation NC = new BusinessPlanLocation("NC");

        /// <summary>
        /// Constant NE for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation NE = new BusinessPlanLocation("NE");

        /// <summary>
        /// Constant NF for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation NF = new BusinessPlanLocation("NF");

        /// <summary>
        /// Constant NG for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation NG = new BusinessPlanLocation("NG");

        /// <summary>
        /// Constant NI for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation NI = new BusinessPlanLocation("NI");

        /// <summary>
        /// Constant NL for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation NL = new BusinessPlanLocation("NL");

        /// <summary>
        /// Constant NO for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation NO = new BusinessPlanLocation("NO");

        /// <summary>
        /// Constant NORTHERN_LATIN_AMERICA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation NORTHERN_LATIN_AMERICA = new BusinessPlanLocation("NORTHERN_LATIN_AMERICA");

        /// <summary>
        /// Constant NORTH_AMERICA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation NORTH_AMERICA = new BusinessPlanLocation("NORTH_AMERICA");

        /// <summary>
        /// Constant NP for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation NP = new BusinessPlanLocation("NP");

        /// <summary>
        /// Constant NR for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation NR = new BusinessPlanLocation("NR");

        /// <summary>
        /// Constant NU for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation NU = new BusinessPlanLocation("NU");

        /// <summary>
        /// Constant NZ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation NZ = new BusinessPlanLocation("NZ");

        /// <summary>
        /// Constant OM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation OM = new BusinessPlanLocation("OM");

        /// <summary>
        /// Constant PA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation PA = new BusinessPlanLocation("PA");

        /// <summary>
        /// Constant PE for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation PE = new BusinessPlanLocation("PE");

        /// <summary>
        /// Constant PF for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation PF = new BusinessPlanLocation("PF");

        /// <summary>
        /// Constant PG for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation PG = new BusinessPlanLocation("PG");

        /// <summary>
        /// Constant PH for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation PH = new BusinessPlanLocation("PH");

        /// <summary>
        /// Constant PK for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation PK = new BusinessPlanLocation("PK");

        /// <summary>
        /// Constant PL for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation PL = new BusinessPlanLocation("PL");

        /// <summary>
        /// Constant PM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation PM = new BusinessPlanLocation("PM");

        /// <summary>
        /// Constant PN for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation PN = new BusinessPlanLocation("PN");

        /// <summary>
        /// Constant PR for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation PR = new BusinessPlanLocation("PR");

        /// <summary>
        /// Constant PS for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation PS = new BusinessPlanLocation("PS");

        /// <summary>
        /// Constant PT for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation PT = new BusinessPlanLocation("PT");

        /// <summary>
        /// Constant PW for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation PW = new BusinessPlanLocation("PW");

        /// <summary>
        /// Constant PY for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation PY = new BusinessPlanLocation("PY");

        /// <summary>
        /// Constant QA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation QA = new BusinessPlanLocation("QA");

        /// <summary>
        /// Constant RE for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation RE = new BusinessPlanLocation("RE");

        /// <summary>
        /// Constant RO for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation RO = new BusinessPlanLocation("RO");

        /// <summary>
        /// Constant RS for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation RS = new BusinessPlanLocation("RS");

        /// <summary>
        /// Constant RU for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation RU = new BusinessPlanLocation("RU");

        /// <summary>
        /// Constant RW for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation RW = new BusinessPlanLocation("RW");

        /// <summary>
        /// Constant SA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SA = new BusinessPlanLocation("SA");

        /// <summary>
        /// Constant SB for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SB = new BusinessPlanLocation("SB");

        /// <summary>
        /// Constant SC for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SC = new BusinessPlanLocation("SC");

        /// <summary>
        /// Constant SD for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SD = new BusinessPlanLocation("SD");

        /// <summary>
        /// Constant SE for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SE = new BusinessPlanLocation("SE");

        /// <summary>
        /// Constant SG for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SG = new BusinessPlanLocation("SG");

        /// <summary>
        /// Constant SH for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SH = new BusinessPlanLocation("SH");

        /// <summary>
        /// Constant SI for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SI = new BusinessPlanLocation("SI");

        /// <summary>
        /// Constant SK for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SK = new BusinessPlanLocation("SK");

        /// <summary>
        /// Constant SL for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SL = new BusinessPlanLocation("SL");

        /// <summary>
        /// Constant SM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SM = new BusinessPlanLocation("SM");

        /// <summary>
        /// Constant SN for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SN = new BusinessPlanLocation("SN");

        /// <summary>
        /// Constant SO for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SO = new BusinessPlanLocation("SO");

        /// <summary>
        /// Constant SOUTHEAST_ASIA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SOUTHEAST_ASIA = new BusinessPlanLocation("SOUTHEAST_ASIA");

        /// <summary>
        /// Constant SOUTHERN_LATIN_AMERICA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SOUTHERN_LATIN_AMERICA = new BusinessPlanLocation("SOUTHERN_LATIN_AMERICA");

        /// <summary>
        /// Constant SR for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SR = new BusinessPlanLocation("SR");

        /// <summary>
        /// Constant SS for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SS = new BusinessPlanLocation("SS");

        /// <summary>
        /// Constant ST for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation ST = new BusinessPlanLocation("ST");

        /// <summary>
        /// Constant SUB_SAHARAN_AFRICA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SUB_SAHARAN_AFRICA = new BusinessPlanLocation("SUB_SAHARAN_AFRICA");

        /// <summary>
        /// Constant SV for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SV = new BusinessPlanLocation("SV");

        /// <summary>
        /// Constant SX for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SX = new BusinessPlanLocation("SX");

        /// <summary>
        /// Constant SY for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SY = new BusinessPlanLocation("SY");

        /// <summary>
        /// Constant SZ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation SZ = new BusinessPlanLocation("SZ");

        /// <summary>
        /// Constant TAIWAN_SUB_REGION for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TAIWAN_SUB_REGION = new BusinessPlanLocation("TAIWAN_SUB_REGION");

        /// <summary>
        /// Constant TC for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TC = new BusinessPlanLocation("TC");

        /// <summary>
        /// Constant TD for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TD = new BusinessPlanLocation("TD");

        /// <summary>
        /// Constant TF for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TF = new BusinessPlanLocation("TF");

        /// <summary>
        /// Constant TG for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TG = new BusinessPlanLocation("TG");

        /// <summary>
        /// Constant TH for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TH = new BusinessPlanLocation("TH");

        /// <summary>
        /// Constant TJ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TJ = new BusinessPlanLocation("TJ");

        /// <summary>
        /// Constant TK for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TK = new BusinessPlanLocation("TK");

        /// <summary>
        /// Constant TL for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TL = new BusinessPlanLocation("TL");

        /// <summary>
        /// Constant TM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TM = new BusinessPlanLocation("TM");

        /// <summary>
        /// Constant TN for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TN = new BusinessPlanLocation("TN");

        /// <summary>
        /// Constant TO for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TO = new BusinessPlanLocation("TO");

        /// <summary>
        /// Constant TR for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TR = new BusinessPlanLocation("TR");

        /// <summary>
        /// Constant TT for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TT = new BusinessPlanLocation("TT");

        /// <summary>
        /// Constant TV for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TV = new BusinessPlanLocation("TV");

        /// <summary>
        /// Constant TW for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TW = new BusinessPlanLocation("TW");

        /// <summary>
        /// Constant TZ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation TZ = new BusinessPlanLocation("TZ");

        /// <summary>
        /// Constant UA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation UA = new BusinessPlanLocation("UA");

        /// <summary>
        /// Constant UG for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation UG = new BusinessPlanLocation("UG");

        /// <summary>
        /// Constant UM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation UM = new BusinessPlanLocation("UM");

        /// <summary>
        /// Constant UNITED_KINGDOM_AND_IRELAND for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation UNITED_KINGDOM_AND_IRELAND = new BusinessPlanLocation("UNITED_KINGDOM_AND_IRELAND");

        /// <summary>
        /// Constant UNITED_STATES_SUB_REGION for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation UNITED_STATES_SUB_REGION = new BusinessPlanLocation("UNITED_STATES_SUB_REGION");

        /// <summary>
        /// Constant US for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation US = new BusinessPlanLocation("US");

        /// <summary>
        /// Constant UY for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation UY = new BusinessPlanLocation("UY");

        /// <summary>
        /// Constant UZ for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation UZ = new BusinessPlanLocation("UZ");

        /// <summary>
        /// Constant VA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation VA = new BusinessPlanLocation("VA");

        /// <summary>
        /// Constant VC for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation VC = new BusinessPlanLocation("VC");

        /// <summary>
        /// Constant VE for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation VE = new BusinessPlanLocation("VE");

        /// <summary>
        /// Constant VG for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation VG = new BusinessPlanLocation("VG");

        /// <summary>
        /// Constant VI for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation VI = new BusinessPlanLocation("VI");

        /// <summary>
        /// Constant VN for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation VN = new BusinessPlanLocation("VN");

        /// <summary>
        /// Constant VU for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation VU = new BusinessPlanLocation("VU");

        /// <summary>
        /// Constant WF for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation WF = new BusinessPlanLocation("WF");

        /// <summary>
        /// Constant XK for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation XK = new BusinessPlanLocation("XK");

        /// <summary>
        /// Constant YE for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation YE = new BusinessPlanLocation("YE");

        /// <summary>
        /// Constant YT for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation YT = new BusinessPlanLocation("YT");

        /// <summary>
        /// Constant ZA for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation ZA = new BusinessPlanLocation("ZA");

        /// <summary>
        /// Constant ZM for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation ZM = new BusinessPlanLocation("ZM");

        /// <summary>
        /// Constant ZW for BusinessPlanLocation
        /// </summary>
        public static readonly BusinessPlanLocation ZW = new BusinessPlanLocation("ZW");

        /// <summary>
        /// Constructs a custom BusinessPlanLocation for a value not among the defined constants.
        /// </summary>
        public BusinessPlanLocation(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BusinessPlanLocation FindValue(string value)
        {
            return FindValue<BusinessPlanLocation>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BusinessPlanLocation(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BusinessPlanStatus.
    /// </summary>
    public class BusinessPlanStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for BusinessPlanStatus
        /// </summary>
        public static readonly BusinessPlanStatus ACTIVE = new BusinessPlanStatus("ACTIVE");

        /// <summary>
        /// Constant CANCELED for BusinessPlanStatus
        /// </summary>
        public static readonly BusinessPlanStatus CANCELED = new BusinessPlanStatus("CANCELED");

        /// <summary>
        /// Constant COMPLETED for BusinessPlanStatus
        /// </summary>
        public static readonly BusinessPlanStatus COMPLETED = new BusinessPlanStatus("COMPLETED");

        /// <summary>
        /// Constant DRAFT for BusinessPlanStatus
        /// </summary>
        public static readonly BusinessPlanStatus DRAFT = new BusinessPlanStatus("DRAFT");

        /// <summary>
        /// Constant IN_REVIEW for BusinessPlanStatus
        /// </summary>
        public static readonly BusinessPlanStatus IN_REVIEW = new BusinessPlanStatus("IN_REVIEW");

        /// <summary>
        /// Constructs a custom BusinessPlanStatus for a value not among the defined constants.
        /// </summary>
        public BusinessPlanStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BusinessPlanStatus FindValue(string value)
        {
            return FindValue<BusinessPlanStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BusinessPlanStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BusinessPlanSubmissionTaskStatus.
    /// </summary>
    public class BusinessPlanSubmissionTaskStatus : ConstantClass
    {
        /// <summary>
        /// Constant CANCELED for BusinessPlanSubmissionTaskStatus
        /// </summary>
        public static readonly BusinessPlanSubmissionTaskStatus CANCELED = new BusinessPlanSubmissionTaskStatus("CANCELED");

        /// <summary>
        /// Constant FAILED for BusinessPlanSubmissionTaskStatus
        /// </summary>
        public static readonly BusinessPlanSubmissionTaskStatus FAILED = new BusinessPlanSubmissionTaskStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for BusinessPlanSubmissionTaskStatus
        /// </summary>
        public static readonly BusinessPlanSubmissionTaskStatus IN_PROGRESS = new BusinessPlanSubmissionTaskStatus("IN_PROGRESS");

        /// <summary>
        /// Constant SUCCEEDED for BusinessPlanSubmissionTaskStatus
        /// </summary>
        public static readonly BusinessPlanSubmissionTaskStatus SUCCEEDED = new BusinessPlanSubmissionTaskStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom BusinessPlanSubmissionTaskStatus for a value not among the defined constants.
        /// </summary>
        public BusinessPlanSubmissionTaskStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BusinessPlanSubmissionTaskStatus FindValue(string value)
        {
            return FindValue<BusinessPlanSubmissionTaskStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BusinessPlanSubmissionTaskStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BusinessValidationCode.
    /// </summary>
    public class BusinessValidationCode : ConstantClass
    {
        /// <summary>
        /// Constant INCOMPATIBLE_ANALYSIS_DOCUMENT for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_ANALYSIS_DOCUMENT = new BusinessValidationCode("INCOMPATIBLE_ANALYSIS_DOCUMENT");

        /// <summary>
        /// Constant INCOMPATIBLE_ASSOCIATION_RESOURCE for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_ASSOCIATION_RESOURCE = new BusinessValidationCode("INCOMPATIBLE_ASSOCIATION_RESOURCE");

        /// <summary>
        /// Constant INCOMPATIBLE_BUSINESS_PLAN_ASSOCIATION for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_BUSINESS_PLAN_ASSOCIATION = new BusinessValidationCode("INCOMPATIBLE_BUSINESS_PLAN_ASSOCIATION");

        /// <summary>
        /// Constant INCOMPATIBLE_BUSINESS_PLAN_DATE for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_BUSINESS_PLAN_DATE = new BusinessValidationCode("INCOMPATIBLE_BUSINESS_PLAN_DATE");

        /// <summary>
        /// Constant INCOMPATIBLE_BUSINESS_PLAN_ITEM for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_BUSINESS_PLAN_ITEM = new BusinessValidationCode("INCOMPATIBLE_BUSINESS_PLAN_ITEM");

        /// <summary>
        /// Constant INCOMPATIBLE_BUSINESS_PLAN_LINKED_ITEM for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_BUSINESS_PLAN_LINKED_ITEM = new BusinessValidationCode("INCOMPATIBLE_BUSINESS_PLAN_LINKED_ITEM");

        /// <summary>
        /// Constant INCOMPATIBLE_BUSINESS_PLAN_PARENT_ITEM for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_BUSINESS_PLAN_PARENT_ITEM = new BusinessValidationCode("INCOMPATIBLE_BUSINESS_PLAN_PARENT_ITEM");

        /// <summary>
        /// Constant INCOMPATIBLE_CATALOG for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_CATALOG = new BusinessValidationCode("INCOMPATIBLE_CATALOG");

        /// <summary>
        /// Constant INCOMPATIBLE_CONNECTION_INVITATION_REQUEST for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_CONNECTION_INVITATION_REQUEST = new BusinessValidationCode("INCOMPATIBLE_CONNECTION_INVITATION_REQUEST");

        /// <summary>
        /// Constant INCOMPATIBLE_DOMAIN for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_DOMAIN = new BusinessValidationCode("INCOMPATIBLE_DOMAIN");

        /// <summary>
        /// Constant INCOMPATIBLE_IDENTITY_VERIFICATION_STATUS for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_IDENTITY_VERIFICATION_STATUS = new BusinessValidationCode("INCOMPATIBLE_IDENTITY_VERIFICATION_STATUS");

        /// <summary>
        /// Constant INCOMPATIBLE_KNOW_YOUR_BUSINESS_STATUS for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_KNOW_YOUR_BUSINESS_STATUS = new BusinessValidationCode("INCOMPATIBLE_KNOW_YOUR_BUSINESS_STATUS");

        /// <summary>
        /// Constant INCOMPATIBLE_LEGAL_NAME for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_LEGAL_NAME = new BusinessValidationCode("INCOMPATIBLE_LEGAL_NAME");

        /// <summary>
        /// Constant INCOMPATIBLE_LOCATION for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_LOCATION = new BusinessValidationCode("INCOMPATIBLE_LOCATION");

        /// <summary>
        /// Constant INCOMPATIBLE_PRIMARY_PARTNER for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_PRIMARY_PARTNER = new BusinessValidationCode("INCOMPATIBLE_PRIMARY_PARTNER");

        /// <summary>
        /// Constant INCOMPATIBLE_SUBSIDIARY_AUTHORIZATION for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_SUBSIDIARY_AUTHORIZATION = new BusinessValidationCode("INCOMPATIBLE_SUBSIDIARY_AUTHORIZATION");

        /// <summary>
        /// Constant INCOMPATIBLE_SUBSIDIARY_CONNECTION for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INCOMPATIBLE_SUBSIDIARY_CONNECTION = new BusinessValidationCode("INCOMPATIBLE_SUBSIDIARY_CONNECTION");

        /// <summary>
        /// Constant INELIGIBLE_ACCOUNT_TIER for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INELIGIBLE_ACCOUNT_TIER = new BusinessValidationCode("INELIGIBLE_ACCOUNT_TIER");

        /// <summary>
        /// Constant INTERNAL_PROCESSING_ERROR for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INTERNAL_PROCESSING_ERROR = new BusinessValidationCode("INTERNAL_PROCESSING_ERROR");

        /// <summary>
        /// Constant INVALID_ACCOUNT_LINKING_STATUS for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INVALID_ACCOUNT_LINKING_STATUS = new BusinessValidationCode("INVALID_ACCOUNT_LINKING_STATUS");

        /// <summary>
        /// Constant INVALID_ACCOUNT_STATE for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INVALID_ACCOUNT_STATE = new BusinessValidationCode("INVALID_ACCOUNT_STATE");

        /// <summary>
        /// Constant INVALID_VALUE for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode INVALID_VALUE = new BusinessValidationCode("INVALID_VALUE");

        /// <summary>
        /// Constant MISSING_ACTIVE_SUBSIDIARY_CONNECTION for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode MISSING_ACTIVE_SUBSIDIARY_CONNECTION = new BusinessValidationCode("MISSING_ACTIVE_SUBSIDIARY_CONNECTION");

        /// <summary>
        /// Constant QUALIFICATIONS_ASSOCIATION_EXISTS for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode QUALIFICATIONS_ASSOCIATION_EXISTS = new BusinessValidationCode("QUALIFICATIONS_ASSOCIATION_EXISTS");

        /// <summary>
        /// Constant QUALIFICATIONS_ASSOCIATION_LIMIT_EXCEEDED for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode QUALIFICATIONS_ASSOCIATION_LIMIT_EXCEEDED = new BusinessValidationCode("QUALIFICATIONS_ASSOCIATION_LIMIT_EXCEEDED");

        /// <summary>
        /// Constant QUALIFICATIONS_ASSOCIATION_NOT_FOUND for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode QUALIFICATIONS_ASSOCIATION_NOT_FOUND = new BusinessValidationCode("QUALIFICATIONS_ASSOCIATION_NOT_FOUND");

        /// <summary>
        /// Constant REWORK_NEEDED for BusinessValidationCode
        /// </summary>
        public static readonly BusinessValidationCode REWORK_NEEDED = new BusinessValidationCode("REWORK_NEEDED");

        /// <summary>
        /// Constructs a custom BusinessValidationCode for a value not among the defined constants.
        /// </summary>
        public BusinessValidationCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BusinessValidationCode FindValue(string value)
        {
            return FindValue<BusinessValidationCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BusinessValidationCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CompletionStatus.
    /// </summary>
    public class CompletionStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for CompletionStatus
        /// </summary>
        public static readonly CompletionStatus COMPLETED = new CompletionStatus("COMPLETED");

        /// <summary>
        /// Constant DID_NOT_MEET for CompletionStatus
        /// </summary>
        public static readonly CompletionStatus DID_NOT_MEET = new CompletionStatus("DID_NOT_MEET");

        /// <summary>
        /// Constructs a custom CompletionStatus for a value not among the defined constants.
        /// </summary>
        public CompletionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CompletionStatus FindValue(string value)
        {
            return FindValue<CompletionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CompletionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConflictExceptionReason.
    /// </summary>
    public class ConflictExceptionReason : ConstantClass
    {
        /// <summary>
        /// Constant ACCOUNT_ALREADY_VERIFIED for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason ACCOUNT_ALREADY_VERIFIED = new ConflictExceptionReason("ACCOUNT_ALREADY_VERIFIED");

        /// <summary>
        /// Constant CONFLICT_CLIENT_TOKEN for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason CONFLICT_CLIENT_TOKEN = new ConflictExceptionReason("CONFLICT_CLIENT_TOKEN");

        /// <summary>
        /// Constant DUPLICATE_BUSINESS_PLAN_NAME for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason DUPLICATE_BUSINESS_PLAN_NAME = new ConflictExceptionReason("DUPLICATE_BUSINESS_PLAN_NAME");

        /// <summary>
        /// Constant DUPLICATE_CONNECTION for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason DUPLICATE_CONNECTION = new ConflictExceptionReason("DUPLICATE_CONNECTION");

        /// <summary>
        /// Constant DUPLICATE_CONNECTION_INVITATION for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason DUPLICATE_CONNECTION_INVITATION = new ConflictExceptionReason("DUPLICATE_CONNECTION_INVITATION");

        /// <summary>
        /// Constant DUPLICATE_METRIC_NAME for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason DUPLICATE_METRIC_NAME = new ConflictExceptionReason("DUPLICATE_METRIC_NAME");

        /// <summary>
        /// Constant DUPLICATE_PARTNER for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason DUPLICATE_PARTNER = new ConflictExceptionReason("DUPLICATE_PARTNER");

        /// <summary>
        /// Constant INCOMPATIBLE_BUSINESS_PLAN_LINKED_ITEM for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason INCOMPATIBLE_BUSINESS_PLAN_LINKED_ITEM = new ConflictExceptionReason("INCOMPATIBLE_BUSINESS_PLAN_LINKED_ITEM");

        /// <summary>
        /// Constant INCOMPATIBLE_BUSINESS_PLAN_STATE for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason INCOMPATIBLE_BUSINESS_PLAN_STATE = new ConflictExceptionReason("INCOMPATIBLE_BUSINESS_PLAN_STATE");

        /// <summary>
        /// Constant INCOMPATIBLE_CONNECTION_INVITATION_RECEIVER for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason INCOMPATIBLE_CONNECTION_INVITATION_RECEIVER = new ConflictExceptionReason("INCOMPATIBLE_CONNECTION_INVITATION_RECEIVER");

        /// <summary>
        /// Constant INCOMPATIBLE_CONNECTION_INVITATION_STATE for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason INCOMPATIBLE_CONNECTION_INVITATION_STATE = new ConflictExceptionReason("INCOMPATIBLE_CONNECTION_INVITATION_STATE");

        /// <summary>
        /// Constant INCOMPATIBLE_CONNECTION_PREFERENCES_REVISION for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason INCOMPATIBLE_CONNECTION_PREFERENCES_REVISION = new ConflictExceptionReason("INCOMPATIBLE_CONNECTION_PREFERENCES_REVISION");

        /// <summary>
        /// Constant INCOMPATIBLE_CONNECTION_STATE for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason INCOMPATIBLE_CONNECTION_STATE = new ConflictExceptionReason("INCOMPATIBLE_CONNECTION_STATE");

        /// <summary>
        /// Constant INCOMPATIBLE_PARTNER_PROFILE_TASK_STATE for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason INCOMPATIBLE_PARTNER_PROFILE_TASK_STATE = new ConflictExceptionReason("INCOMPATIBLE_PARTNER_PROFILE_TASK_STATE");

        /// <summary>
        /// Constant INCOMPATIBLE_PROFILE_STATE for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason INCOMPATIBLE_PROFILE_STATE = new ConflictExceptionReason("INCOMPATIBLE_PROFILE_STATE");

        /// <summary>
        /// Constant INCOMPATIBLE_QUALIFICATIONS_ASSOCIATION_TASK_STATE for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason INCOMPATIBLE_QUALIFICATIONS_ASSOCIATION_TASK_STATE = new ConflictExceptionReason("INCOMPATIBLE_QUALIFICATIONS_ASSOCIATION_TASK_STATE");

        /// <summary>
        /// Constant INCOMPATIBLE_TASK_STATE for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason INCOMPATIBLE_TASK_STATE = new ConflictExceptionReason("INCOMPATIBLE_TASK_STATE");

        /// <summary>
        /// Constant VERIFICATION_ALREADY_IN_PROGRESS for ConflictExceptionReason
        /// </summary>
        public static readonly ConflictExceptionReason VERIFICATION_ALREADY_IN_PROGRESS = new ConflictExceptionReason("VERIFICATION_ALREADY_IN_PROGRESS");

        /// <summary>
        /// Constructs a custom ConflictExceptionReason for a value not among the defined constants.
        /// </summary>
        public ConflictExceptionReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConflictExceptionReason FindValue(string value)
        {
            return FindValue<ConflictExceptionReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConflictExceptionReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectionType.
    /// </summary>
    public class ConnectionType : ConstantClass
    {
        /// <summary>
        /// Constant OPPORTUNITY_COLLABORATION for ConnectionType
        /// </summary>
        public static readonly ConnectionType OPPORTUNITY_COLLABORATION = new ConnectionType("OPPORTUNITY_COLLABORATION");

        /// <summary>
        /// Constant SUBSIDIARY for ConnectionType
        /// </summary>
        public static readonly ConnectionType SUBSIDIARY = new ConnectionType("SUBSIDIARY");

        /// <summary>
        /// Constructs a custom ConnectionType for a value not among the defined constants.
        /// </summary>
        public ConnectionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectionType FindValue(string value)
        {
            return FindValue<ConnectionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectionTypeStatus.
    /// </summary>
    public class ConnectionTypeStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ConnectionTypeStatus
        /// </summary>
        public static readonly ConnectionTypeStatus ACTIVE = new ConnectionTypeStatus("ACTIVE");

        /// <summary>
        /// Constant CANCELED for ConnectionTypeStatus
        /// </summary>
        public static readonly ConnectionTypeStatus CANCELED = new ConnectionTypeStatus("CANCELED");

        /// <summary>
        /// Constructs a custom ConnectionTypeStatus for a value not among the defined constants.
        /// </summary>
        public ConnectionTypeStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectionTypeStatus FindValue(string value)
        {
            return FindValue<ConnectionTypeStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectionTypeStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FieldValidationCode.
    /// </summary>
    public class FieldValidationCode : ConstantClass
    {
        /// <summary>
        /// Constant ACTION_NOT_PERMITTED for FieldValidationCode
        /// </summary>
        public static readonly FieldValidationCode ACTION_NOT_PERMITTED = new FieldValidationCode("ACTION_NOT_PERMITTED");

        /// <summary>
        /// Constant DUPLICATE_VALUE for FieldValidationCode
        /// </summary>
        public static readonly FieldValidationCode DUPLICATE_VALUE = new FieldValidationCode("DUPLICATE_VALUE");

        /// <summary>
        /// Constant INVALID_DATE_RANGE for FieldValidationCode
        /// </summary>
        public static readonly FieldValidationCode INVALID_DATE_RANGE = new FieldValidationCode("INVALID_DATE_RANGE");

        /// <summary>
        /// Constant INVALID_ENUM_VALUE for FieldValidationCode
        /// </summary>
        public static readonly FieldValidationCode INVALID_ENUM_VALUE = new FieldValidationCode("INVALID_ENUM_VALUE");

        /// <summary>
        /// Constant INVALID_STRING_FORMAT for FieldValidationCode
        /// </summary>
        public static readonly FieldValidationCode INVALID_STRING_FORMAT = new FieldValidationCode("INVALID_STRING_FORMAT");

        /// <summary>
        /// Constant INVALID_VALUE for FieldValidationCode
        /// </summary>
        public static readonly FieldValidationCode INVALID_VALUE = new FieldValidationCode("INVALID_VALUE");

        /// <summary>
        /// Constant REQUIRED_FIELD_MISSING for FieldValidationCode
        /// </summary>
        public static readonly FieldValidationCode REQUIRED_FIELD_MISSING = new FieldValidationCode("REQUIRED_FIELD_MISSING");

        /// <summary>
        /// Constant TOO_MANY_VALUES for FieldValidationCode
        /// </summary>
        public static readonly FieldValidationCode TOO_MANY_VALUES = new FieldValidationCode("TOO_MANY_VALUES");

        /// <summary>
        /// Constructs a custom FieldValidationCode for a value not among the defined constants.
        /// </summary>
        public FieldValidationCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FieldValidationCode FindValue(string value)
        {
            return FindValue<FieldValidationCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FieldValidationCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IndustrySegment.
    /// </summary>
    public class IndustrySegment : ConstantClass
    {
        /// <summary>
        /// Constant AGRICULTURE_MINING for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment AGRICULTURE_MINING = new IndustrySegment("AGRICULTURE_MINING");

        /// <summary>
        /// Constant BIOTECHNOLOGY for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment BIOTECHNOLOGY = new IndustrySegment("BIOTECHNOLOGY");

        /// <summary>
        /// Constant BUSINESS_CONSUMER_SERVICES for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment BUSINESS_CONSUMER_SERVICES = new IndustrySegment("BUSINESS_CONSUMER_SERVICES");

        /// <summary>
        /// Constant BUSINESS_SERV for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment BUSINESS_SERV = new IndustrySegment("BUSINESS_SERV");

        /// <summary>
        /// Constant COMMUNICATIONS for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment COMMUNICATIONS = new IndustrySegment("COMMUNICATIONS");

        /// <summary>
        /// Constant COMPUTERS_ELECTRONICS for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment COMPUTERS_ELECTRONICS = new IndustrySegment("COMPUTERS_ELECTRONICS");

        /// <summary>
        /// Constant COMPUTER_HARDWARE for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment COMPUTER_HARDWARE = new IndustrySegment("COMPUTER_HARDWARE");

        /// <summary>
        /// Constant COMPUTER_SOFTWARE for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment COMPUTER_SOFTWARE = new IndustrySegment("COMPUTER_SOFTWARE");

        /// <summary>
        /// Constant CONSUMER_GOODS for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment CONSUMER_GOODS = new IndustrySegment("CONSUMER_GOODS");

        /// <summary>
        /// Constant CONSUMER_RELATED for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment CONSUMER_RELATED = new IndustrySegment("CONSUMER_RELATED");

        /// <summary>
        /// Constant EDUCATION for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment EDUCATION = new IndustrySegment("EDUCATION");

        /// <summary>
        /// Constant ENERGY_UTILITIES for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment ENERGY_UTILITIES = new IndustrySegment("ENERGY_UTILITIES");

        /// <summary>
        /// Constant FINANCIAL_SERVICES for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment FINANCIAL_SERVICES = new IndustrySegment("FINANCIAL_SERVICES");

        /// <summary>
        /// Constant GAMING for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment GAMING = new IndustrySegment("GAMING");

        /// <summary>
        /// Constant GOVERNMENT for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment GOVERNMENT = new IndustrySegment("GOVERNMENT");

        /// <summary>
        /// Constant GOVERNMENT_EDUCATION_PUBLIC_SERVICES for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment GOVERNMENT_EDUCATION_PUBLIC_SERVICES = new IndustrySegment("GOVERNMENT_EDUCATION_PUBLIC_SERVICES");

        /// <summary>
        /// Constant HEALTHCARE for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment HEALTHCARE = new IndustrySegment("HEALTHCARE");

        /// <summary>
        /// Constant HEALTHCARE_PHARMACEUTICALS_BIOTECH for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment HEALTHCARE_PHARMACEUTICALS_BIOTECH = new IndustrySegment("HEALTHCARE_PHARMACEUTICALS_BIOTECH");

        /// <summary>
        /// Constant INDUSTRIAL_ENERGY for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment INDUSTRIAL_ENERGY = new IndustrySegment("INDUSTRIAL_ENERGY");

        /// <summary>
        /// Constant INTERNET_SPECIFIC for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment INTERNET_SPECIFIC = new IndustrySegment("INTERNET_SPECIFIC");

        /// <summary>
        /// Constant LIFE_SCIENCES for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment LIFE_SCIENCES = new IndustrySegment("LIFE_SCIENCES");

        /// <summary>
        /// Constant MANUFACTURING for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment MANUFACTURING = new IndustrySegment("MANUFACTURING");

        /// <summary>
        /// Constant MEDIA_ENTERTAINMENT for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment MEDIA_ENTERTAINMENT = new IndustrySegment("MEDIA_ENTERTAINMENT");

        /// <summary>
        /// Constant MEDIA_ENTERTAINMENT_LEISURE for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment MEDIA_ENTERTAINMENT_LEISURE = new IndustrySegment("MEDIA_ENTERTAINMENT_LEISURE");

        /// <summary>
        /// Constant MEDICAL_HEALTH for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment MEDICAL_HEALTH = new IndustrySegment("MEDICAL_HEALTH");

        /// <summary>
        /// Constant NON_PROFIT_ORGANIZATION for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment NON_PROFIT_ORGANIZATION = new IndustrySegment("NON_PROFIT_ORGANIZATION");

        /// <summary>
        /// Constant OTHER for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment OTHER = new IndustrySegment("OTHER");

        /// <summary>
        /// Constant PROFESSIONAL_SERVICES for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment PROFESSIONAL_SERVICES = new IndustrySegment("PROFESSIONAL_SERVICES");

        /// <summary>
        /// Constant REAL_ESTATE_CONSTRUCTION for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment REAL_ESTATE_CONSTRUCTION = new IndustrySegment("REAL_ESTATE_CONSTRUCTION");

        /// <summary>
        /// Constant RETAIL for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment RETAIL = new IndustrySegment("RETAIL");

        /// <summary>
        /// Constant RETAIL_WHOLESALE_DISTRIBUTION for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment RETAIL_WHOLESALE_DISTRIBUTION = new IndustrySegment("RETAIL_WHOLESALE_DISTRIBUTION");

        /// <summary>
        /// Constant SEMICONDUCTOR_ELECTR for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment SEMICONDUCTOR_ELECTR = new IndustrySegment("SEMICONDUCTOR_ELECTR");

        /// <summary>
        /// Constant SOFTWARE_INTERNET for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment SOFTWARE_INTERNET = new IndustrySegment("SOFTWARE_INTERNET");

        /// <summary>
        /// Constant TELECOMMUNICATIONS for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment TELECOMMUNICATIONS = new IndustrySegment("TELECOMMUNICATIONS");

        /// <summary>
        /// Constant TRANSPORTATION_LOGISTICS for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment TRANSPORTATION_LOGISTICS = new IndustrySegment("TRANSPORTATION_LOGISTICS");

        /// <summary>
        /// Constant TRAVEL_HOSPITALITY for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment TRAVEL_HOSPITALITY = new IndustrySegment("TRAVEL_HOSPITALITY");

        /// <summary>
        /// Constant WHOLESALE_DISTRIBUTION for IndustrySegment
        /// </summary>
        public static readonly IndustrySegment WHOLESALE_DISTRIBUTION = new IndustrySegment("WHOLESALE_DISTRIBUTION");

        /// <summary>
        /// Constructs a custom IndustrySegment for a value not among the defined constants.
        /// </summary>
        public IndustrySegment(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IndustrySegment FindValue(string value)
        {
            return FindValue<IndustrySegment>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IndustrySegment(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InvitationStatus.
    /// </summary>
    public class InvitationStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACCEPTED for InvitationStatus
        /// </summary>
        public static readonly InvitationStatus ACCEPTED = new InvitationStatus("ACCEPTED");

        /// <summary>
        /// Constant CANCELED for InvitationStatus
        /// </summary>
        public static readonly InvitationStatus CANCELED = new InvitationStatus("CANCELED");

        /// <summary>
        /// Constant EXPIRED for InvitationStatus
        /// </summary>
        public static readonly InvitationStatus EXPIRED = new InvitationStatus("EXPIRED");

        /// <summary>
        /// Constant PENDING for InvitationStatus
        /// </summary>
        public static readonly InvitationStatus PENDING = new InvitationStatus("PENDING");

        /// <summary>
        /// Constant REJECTED for InvitationStatus
        /// </summary>
        public static readonly InvitationStatus REJECTED = new InvitationStatus("REJECTED");

        /// <summary>
        /// Constructs a custom InvitationStatus for a value not among the defined constants.
        /// </summary>
        public InvitationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InvitationStatus FindValue(string value)
        {
            return FindValue<InvitationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InvitationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ParticipantType.
    /// </summary>
    public class ParticipantType : ConstantClass
    {
        /// <summary>
        /// Constant RECEIVER for ParticipantType
        /// </summary>
        public static readonly ParticipantType RECEIVER = new ParticipantType("RECEIVER");

        /// <summary>
        /// Constant SENDER for ParticipantType
        /// </summary>
        public static readonly ParticipantType SENDER = new ParticipantType("SENDER");

        /// <summary>
        /// Constructs a custom ParticipantType for a value not among the defined constants.
        /// </summary>
        public ParticipantType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ParticipantType FindValue(string value)
        {
            return FindValue<ParticipantType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ParticipantType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PrimarySolutionType.
    /// </summary>
    public class PrimarySolutionType : ConstantClass
    {
        /// <summary>
        /// Constant COMMUNICATION_SERVICES for PrimarySolutionType
        /// </summary>
        public static readonly PrimarySolutionType COMMUNICATION_SERVICES = new PrimarySolutionType("COMMUNICATION_SERVICES");

        /// <summary>
        /// Constant CONSULTING_SERVICES for PrimarySolutionType
        /// </summary>
        public static readonly PrimarySolutionType CONSULTING_SERVICES = new PrimarySolutionType("CONSULTING_SERVICES");

        /// <summary>
        /// Constant HARDWARE_PRODUCTS for PrimarySolutionType
        /// </summary>
        public static readonly PrimarySolutionType HARDWARE_PRODUCTS = new PrimarySolutionType("HARDWARE_PRODUCTS");

        /// <summary>
        /// Constant MANAGED_SERVICES for PrimarySolutionType
        /// </summary>
        public static readonly PrimarySolutionType MANAGED_SERVICES = new PrimarySolutionType("MANAGED_SERVICES");

        /// <summary>
        /// Constant PROFESSIONAL_SERVICES for PrimarySolutionType
        /// </summary>
        public static readonly PrimarySolutionType PROFESSIONAL_SERVICES = new PrimarySolutionType("PROFESSIONAL_SERVICES");

        /// <summary>
        /// Constant SOFTWARE_PRODUCTS for PrimarySolutionType
        /// </summary>
        public static readonly PrimarySolutionType SOFTWARE_PRODUCTS = new PrimarySolutionType("SOFTWARE_PRODUCTS");

        /// <summary>
        /// Constant TRAINING_SERVICES for PrimarySolutionType
        /// </summary>
        public static readonly PrimarySolutionType TRAINING_SERVICES = new PrimarySolutionType("TRAINING_SERVICES");

        /// <summary>
        /// Constant VALUE_ADDED_RESALE_AWS_SERVICES for PrimarySolutionType
        /// </summary>
        public static readonly PrimarySolutionType VALUE_ADDED_RESALE_AWS_SERVICES = new PrimarySolutionType("VALUE_ADDED_RESALE_AWS_SERVICES");

        /// <summary>
        /// Constructs a custom PrimarySolutionType for a value not among the defined constants.
        /// </summary>
        public PrimarySolutionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PrimarySolutionType FindValue(string value)
        {
            return FindValue<PrimarySolutionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PrimarySolutionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ProfileTaskStatus.
    /// </summary>
    public class ProfileTaskStatus : ConstantClass
    {
        /// <summary>
        /// Constant CANCELED for ProfileTaskStatus
        /// </summary>
        public static readonly ProfileTaskStatus CANCELED = new ProfileTaskStatus("CANCELED");

        /// <summary>
        /// Constant FAILED for ProfileTaskStatus
        /// </summary>
        public static readonly ProfileTaskStatus FAILED = new ProfileTaskStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for ProfileTaskStatus
        /// </summary>
        public static readonly ProfileTaskStatus IN_PROGRESS = new ProfileTaskStatus("IN_PROGRESS");

        /// <summary>
        /// Constant SUCCEEDED for ProfileTaskStatus
        /// </summary>
        public static readonly ProfileTaskStatus SUCCEEDED = new ProfileTaskStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom ProfileTaskStatus for a value not among the defined constants.
        /// </summary>
        public ProfileTaskStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ProfileTaskStatus FindValue(string value)
        {
            return FindValue<ProfileTaskStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ProfileTaskStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ProfileValidationErrorReason.
    /// </summary>
    public class ProfileValidationErrorReason : ConstantClass
    {
        /// <summary>
        /// Constant DUPLICATE_PROFILE for ProfileValidationErrorReason
        /// </summary>
        public static readonly ProfileValidationErrorReason DUPLICATE_PROFILE = new ProfileValidationErrorReason("DUPLICATE_PROFILE");

        /// <summary>
        /// Constant INVALID_CONTENT for ProfileValidationErrorReason
        /// </summary>
        public static readonly ProfileValidationErrorReason INVALID_CONTENT = new ProfileValidationErrorReason("INVALID_CONTENT");

        /// <summary>
        /// Constant INVALID_LOGO for ProfileValidationErrorReason
        /// </summary>
        public static readonly ProfileValidationErrorReason INVALID_LOGO = new ProfileValidationErrorReason("INVALID_LOGO");

        /// <summary>
        /// Constant INVALID_LOGO_FILE for ProfileValidationErrorReason
        /// </summary>
        public static readonly ProfileValidationErrorReason INVALID_LOGO_FILE = new ProfileValidationErrorReason("INVALID_LOGO_FILE");

        /// <summary>
        /// Constant INVALID_LOGO_SIZE for ProfileValidationErrorReason
        /// </summary>
        public static readonly ProfileValidationErrorReason INVALID_LOGO_SIZE = new ProfileValidationErrorReason("INVALID_LOGO_SIZE");

        /// <summary>
        /// Constant INVALID_LOGO_URL for ProfileValidationErrorReason
        /// </summary>
        public static readonly ProfileValidationErrorReason INVALID_LOGO_URL = new ProfileValidationErrorReason("INVALID_LOGO_URL");

        /// <summary>
        /// Constant INVALID_WEBSITE_URL for ProfileValidationErrorReason
        /// </summary>
        public static readonly ProfileValidationErrorReason INVALID_WEBSITE_URL = new ProfileValidationErrorReason("INVALID_WEBSITE_URL");

        /// <summary>
        /// Constructs a custom ProfileValidationErrorReason for a value not among the defined constants.
        /// </summary>
        public ProfileValidationErrorReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ProfileValidationErrorReason FindValue(string value)
        {
            return FindValue<ProfileValidationErrorReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ProfileValidationErrorReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ProfileVisibility.
    /// </summary>
    public class ProfileVisibility : ConstantClass
    {
        /// <summary>
        /// Constant PRIVATE for ProfileVisibility
        /// </summary>
        public static readonly ProfileVisibility PRIVATE = new ProfileVisibility("PRIVATE");

        /// <summary>
        /// Constant PUBLIC for ProfileVisibility
        /// </summary>
        public static readonly ProfileVisibility PUBLIC = new ProfileVisibility("PUBLIC");

        /// <summary>
        /// Constructs a custom ProfileVisibility for a value not among the defined constants.
        /// </summary>
        public ProfileVisibility(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ProfileVisibility FindValue(string value)
        {
            return FindValue<ProfileVisibility>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ProfileVisibility(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type QualificationsAssociationStatus.
    /// </summary>
    public class QualificationsAssociationStatus : ConstantClass
    {
        /// <summary>
        /// Constant ASSOCIATED for QualificationsAssociationStatus
        /// </summary>
        public static readonly QualificationsAssociationStatus ASSOCIATED = new QualificationsAssociationStatus("ASSOCIATED");

        /// <summary>
        /// Constant NOT_ASSOCIATED for QualificationsAssociationStatus
        /// </summary>
        public static readonly QualificationsAssociationStatus NOT_ASSOCIATED = new QualificationsAssociationStatus("NOT_ASSOCIATED");

        /// <summary>
        /// Constructs a custom QualificationsAssociationStatus for a value not among the defined constants.
        /// </summary>
        public QualificationsAssociationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static QualificationsAssociationStatus FindValue(string value)
        {
            return FindValue<QualificationsAssociationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator QualificationsAssociationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type QualificationsAssociationTaskStatus.
    /// </summary>
    public class QualificationsAssociationTaskStatus : ConstantClass
    {
        /// <summary>
        /// Constant IN_PROGRESS for QualificationsAssociationTaskStatus
        /// </summary>
        public static readonly QualificationsAssociationTaskStatus IN_PROGRESS = new QualificationsAssociationTaskStatus("IN_PROGRESS");

        /// <summary>
        /// Constant SUCCEEDED for QualificationsAssociationTaskStatus
        /// </summary>
        public static readonly QualificationsAssociationTaskStatus SUCCEEDED = new QualificationsAssociationTaskStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom QualificationsAssociationTaskStatus for a value not among the defined constants.
        /// </summary>
        public QualificationsAssociationTaskStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static QualificationsAssociationTaskStatus FindValue(string value)
        {
            return FindValue<QualificationsAssociationTaskStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator QualificationsAssociationTaskStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type QualificationsDisassociationTaskStatus.
    /// </summary>
    public class QualificationsDisassociationTaskStatus : ConstantClass
    {
        /// <summary>
        /// Constant IN_PROGRESS for QualificationsDisassociationTaskStatus
        /// </summary>
        public static readonly QualificationsDisassociationTaskStatus IN_PROGRESS = new QualificationsDisassociationTaskStatus("IN_PROGRESS");

        /// <summary>
        /// Constant SUCCEEDED for QualificationsDisassociationTaskStatus
        /// </summary>
        public static readonly QualificationsDisassociationTaskStatus SUCCEEDED = new QualificationsDisassociationTaskStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom QualificationsDisassociationTaskStatus for a value not among the defined constants.
        /// </summary>
        public QualificationsDisassociationTaskStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static QualificationsDisassociationTaskStatus FindValue(string value)
        {
            return FindValue<QualificationsDisassociationTaskStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator QualificationsDisassociationTaskStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceNotFoundExceptionReason.
    /// </summary>
    public class ResourceNotFoundExceptionReason : ConstantClass
    {
        /// <summary>
        /// Constant BUSINESS_PLAN_ATTACHMENT_IMPORT_TASK_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason BUSINESS_PLAN_ATTACHMENT_IMPORT_TASK_NOT_FOUND = new ResourceNotFoundExceptionReason("BUSINESS_PLAN_ATTACHMENT_IMPORT_TASK_NOT_FOUND");

        /// <summary>
        /// Constant BUSINESS_PLAN_ATTACHMENT_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason BUSINESS_PLAN_ATTACHMENT_NOT_FOUND = new ResourceNotFoundExceptionReason("BUSINESS_PLAN_ATTACHMENT_NOT_FOUND");

        /// <summary>
        /// Constant BUSINESS_PLAN_ITEM_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason BUSINESS_PLAN_ITEM_NOT_FOUND = new ResourceNotFoundExceptionReason("BUSINESS_PLAN_ITEM_NOT_FOUND");

        /// <summary>
        /// Constant BUSINESS_PLAN_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason BUSINESS_PLAN_NOT_FOUND = new ResourceNotFoundExceptionReason("BUSINESS_PLAN_NOT_FOUND");

        /// <summary>
        /// Constant BUSINESS_PLAN_SUBMISSION_TASK_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason BUSINESS_PLAN_SUBMISSION_TASK_NOT_FOUND = new ResourceNotFoundExceptionReason("BUSINESS_PLAN_SUBMISSION_TASK_NOT_FOUND");

        /// <summary>
        /// Constant CONNECTION_INVITATION_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason CONNECTION_INVITATION_NOT_FOUND = new ResourceNotFoundExceptionReason("CONNECTION_INVITATION_NOT_FOUND");

        /// <summary>
        /// Constant CONNECTION_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason CONNECTION_NOT_FOUND = new ResourceNotFoundExceptionReason("CONNECTION_NOT_FOUND");

        /// <summary>
        /// Constant PARTNER_DOMAIN_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason PARTNER_DOMAIN_NOT_FOUND = new ResourceNotFoundExceptionReason("PARTNER_DOMAIN_NOT_FOUND");

        /// <summary>
        /// Constant PARTNER_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason PARTNER_NOT_FOUND = new ResourceNotFoundExceptionReason("PARTNER_NOT_FOUND");

        /// <summary>
        /// Constant PARTNER_PROFILE_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason PARTNER_PROFILE_NOT_FOUND = new ResourceNotFoundExceptionReason("PARTNER_PROFILE_NOT_FOUND");

        /// <summary>
        /// Constant PARTNER_PROFILE_TASK_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason PARTNER_PROFILE_TASK_NOT_FOUND = new ResourceNotFoundExceptionReason("PARTNER_PROFILE_TASK_NOT_FOUND");

        /// <summary>
        /// Constant QUALIFICATIONS_ASSOCIATION_TASK_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason QUALIFICATIONS_ASSOCIATION_TASK_NOT_FOUND = new ResourceNotFoundExceptionReason("QUALIFICATIONS_ASSOCIATION_TASK_NOT_FOUND");

        /// <summary>
        /// Constant QUALIFICATIONS_DISASSOCIATION_TASK_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason QUALIFICATIONS_DISASSOCIATION_TASK_NOT_FOUND = new ResourceNotFoundExceptionReason("QUALIFICATIONS_DISASSOCIATION_TASK_NOT_FOUND");

        /// <summary>
        /// Constant RECEIVER_PROFILE_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason RECEIVER_PROFILE_NOT_FOUND = new ResourceNotFoundExceptionReason("RECEIVER_PROFILE_NOT_FOUND");

        /// <summary>
        /// Constant SENDER_PROFILE_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason SENDER_PROFILE_NOT_FOUND = new ResourceNotFoundExceptionReason("SENDER_PROFILE_NOT_FOUND");

        /// <summary>
        /// Constant VERIFICATION_NOT_FOUND for ResourceNotFoundExceptionReason
        /// </summary>
        public static readonly ResourceNotFoundExceptionReason VERIFICATION_NOT_FOUND = new ResourceNotFoundExceptionReason("VERIFICATION_NOT_FOUND");

        /// <summary>
        /// Constructs a custom ResourceNotFoundExceptionReason for a value not among the defined constants.
        /// </summary>
        public ResourceNotFoundExceptionReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceNotFoundExceptionReason FindValue(string value)
        {
            return FindValue<ResourceNotFoundExceptionReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceNotFoundExceptionReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ServiceQuotaExceededExceptionReason.
    /// </summary>
    public class ServiceQuotaExceededExceptionReason : ConstantClass
    {
        /// <summary>
        /// Constant LIMIT_EXCEEDED_NUMBER_OF_ACTIVE_CONNECTION for ServiceQuotaExceededExceptionReason
        /// </summary>
        public static readonly ServiceQuotaExceededExceptionReason LIMIT_EXCEEDED_NUMBER_OF_ACTIVE_CONNECTION = new ServiceQuotaExceededExceptionReason("LIMIT_EXCEEDED_NUMBER_OF_ACTIVE_CONNECTION");

        /// <summary>
        /// Constant LIMIT_EXCEEDED_NUMBER_OF_ATTACHMENT_PER_BUSINESS_PLAN for ServiceQuotaExceededExceptionReason
        /// </summary>
        public static readonly ServiceQuotaExceededExceptionReason LIMIT_EXCEEDED_NUMBER_OF_ATTACHMENT_PER_BUSINESS_PLAN = new ServiceQuotaExceededExceptionReason("LIMIT_EXCEEDED_NUMBER_OF_ATTACHMENT_PER_BUSINESS_PLAN");

        /// <summary>
        /// Constant LIMIT_EXCEEDED_NUMBER_OF_BUSINESS_PLAN_PER_YEAR for ServiceQuotaExceededExceptionReason
        /// </summary>
        public static readonly ServiceQuotaExceededExceptionReason LIMIT_EXCEEDED_NUMBER_OF_BUSINESS_PLAN_PER_YEAR = new ServiceQuotaExceededExceptionReason("LIMIT_EXCEEDED_NUMBER_OF_BUSINESS_PLAN_PER_YEAR");

        /// <summary>
        /// Constant LIMIT_EXCEEDED_NUMBER_OF_CONNECTION_INVITATION_PER_DAY for ServiceQuotaExceededExceptionReason
        /// </summary>
        public static readonly ServiceQuotaExceededExceptionReason LIMIT_EXCEEDED_NUMBER_OF_CONNECTION_INVITATION_PER_DAY = new ServiceQuotaExceededExceptionReason("LIMIT_EXCEEDED_NUMBER_OF_CONNECTION_INVITATION_PER_DAY");

        /// <summary>
        /// Constant LIMIT_EXCEEDED_NUMBER_OF_DOMAIN for ServiceQuotaExceededExceptionReason
        /// </summary>
        public static readonly ServiceQuotaExceededExceptionReason LIMIT_EXCEEDED_NUMBER_OF_DOMAIN = new ServiceQuotaExceededExceptionReason("LIMIT_EXCEEDED_NUMBER_OF_DOMAIN");

        /// <summary>
        /// Constant LIMIT_EXCEEDED_NUMBER_OF_EMAIL for ServiceQuotaExceededExceptionReason
        /// </summary>
        public static readonly ServiceQuotaExceededExceptionReason LIMIT_EXCEEDED_NUMBER_OF_EMAIL = new ServiceQuotaExceededExceptionReason("LIMIT_EXCEEDED_NUMBER_OF_EMAIL");

        /// <summary>
        /// Constant LIMIT_EXCEEDED_NUMBER_OF_ITEM_PER_BUSINESS_PLAN for ServiceQuotaExceededExceptionReason
        /// </summary>
        public static readonly ServiceQuotaExceededExceptionReason LIMIT_EXCEEDED_NUMBER_OF_ITEM_PER_BUSINESS_PLAN = new ServiceQuotaExceededExceptionReason("LIMIT_EXCEEDED_NUMBER_OF_ITEM_PER_BUSINESS_PLAN");

        /// <summary>
        /// Constant LIMIT_EXCEEDED_NUMBER_OF_OPEN_CONNECTION_INVITATION for ServiceQuotaExceededExceptionReason
        /// </summary>
        public static readonly ServiceQuotaExceededExceptionReason LIMIT_EXCEEDED_NUMBER_OF_OPEN_CONNECTION_INVITATION = new ServiceQuotaExceededExceptionReason("LIMIT_EXCEEDED_NUMBER_OF_OPEN_CONNECTION_INVITATION");

        /// <summary>
        /// Constant LIMIT_EXCEEDED_NUMBER_OF_PROFILE_UPDATE_PER_DAY for ServiceQuotaExceededExceptionReason
        /// </summary>
        public static readonly ServiceQuotaExceededExceptionReason LIMIT_EXCEEDED_NUMBER_OF_PROFILE_UPDATE_PER_DAY = new ServiceQuotaExceededExceptionReason("LIMIT_EXCEEDED_NUMBER_OF_PROFILE_UPDATE_PER_DAY");

        /// <summary>
        /// Constant LIMIT_EXCEEDED_NUMBER_OF_PROFILE_VISIBILITY_UPDATE_PER_DAY for ServiceQuotaExceededExceptionReason
        /// </summary>
        public static readonly ServiceQuotaExceededExceptionReason LIMIT_EXCEEDED_NUMBER_OF_PROFILE_VISIBILITY_UPDATE_PER_DAY = new ServiceQuotaExceededExceptionReason("LIMIT_EXCEEDED_NUMBER_OF_PROFILE_VISIBILITY_UPDATE_PER_DAY");

        /// <summary>
        /// Constructs a custom ServiceQuotaExceededExceptionReason for a value not among the defined constants.
        /// </summary>
        public ServiceQuotaExceededExceptionReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ServiceQuotaExceededExceptionReason FindValue(string value)
        {
            return FindValue<ServiceQuotaExceededExceptionReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ServiceQuotaExceededExceptionReason(string value)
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
        /// Constant BUSINESS_VALIDATION_FAILED for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason BUSINESS_VALIDATION_FAILED = new ValidationExceptionReason("BUSINESS_VALIDATION_FAILED");

        /// <summary>
        /// Constant REQUEST_VALIDATION_FAILED for ValidationExceptionReason
        /// </summary>
        public static readonly ValidationExceptionReason REQUEST_VALIDATION_FAILED = new ValidationExceptionReason("REQUEST_VALIDATION_FAILED");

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
    /// Constants used for properties of type VerificationStatus.
    /// </summary>
    public class VerificationStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for VerificationStatus
        /// </summary>
        public static readonly VerificationStatus FAILED = new VerificationStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for VerificationStatus
        /// </summary>
        public static readonly VerificationStatus IN_PROGRESS = new VerificationStatus("IN_PROGRESS");

        /// <summary>
        /// Constant PENDING_CUSTOMER_ACTION for VerificationStatus
        /// </summary>
        public static readonly VerificationStatus PENDING_CUSTOMER_ACTION = new VerificationStatus("PENDING_CUSTOMER_ACTION");

        /// <summary>
        /// Constant REJECTED for VerificationStatus
        /// </summary>
        public static readonly VerificationStatus REJECTED = new VerificationStatus("REJECTED");

        /// <summary>
        /// Constant SUCCEEDED for VerificationStatus
        /// </summary>
        public static readonly VerificationStatus SUCCEEDED = new VerificationStatus("SUCCEEDED");

        /// <summary>
        /// Constructs a custom VerificationStatus for a value not among the defined constants.
        /// </summary>
        public VerificationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VerificationStatus FindValue(string value)
        {
            return FindValue<VerificationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VerificationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type VerificationType.
    /// </summary>
    public class VerificationType : ConstantClass
    {
        /// <summary>
        /// Constant BUSINESS_VERIFICATION for VerificationType
        /// </summary>
        public static readonly VerificationType BUSINESS_VERIFICATION = new VerificationType("BUSINESS_VERIFICATION");

        /// <summary>
        /// Constant REGISTRANT_VERIFICATION for VerificationType
        /// </summary>
        public static readonly VerificationType REGISTRANT_VERIFICATION = new VerificationType("REGISTRANT_VERIFICATION");

        /// <summary>
        /// Constructs a custom VerificationType for a value not among the defined constants.
        /// </summary>
        public VerificationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VerificationType FindValue(string value)
        {
            return FindValue<VerificationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VerificationType(string value)
        {
            return FindValue(value);
        }
    }
}
