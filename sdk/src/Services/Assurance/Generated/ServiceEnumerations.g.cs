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

namespace Amazon.Assurance
{
    /// <summary>
    /// Constants used for properties of type ActivityAggregationLevel.
    /// </summary>
    public class ActivityAggregationLevel : ConstantClass
    {
        /// <summary>
        /// Constant ACTION for ActivityAggregationLevel
        /// </summary>
        public static readonly ActivityAggregationLevel ACTION = new ActivityAggregationLevel("ACTION");

        /// <summary>
        /// Constant RESOURCE for ActivityAggregationLevel
        /// </summary>
        public static readonly ActivityAggregationLevel RESOURCE = new ActivityAggregationLevel("RESOURCE");

        /// <summary>
        /// Constant SESSION for ActivityAggregationLevel
        /// </summary>
        public static readonly ActivityAggregationLevel SESSION = new ActivityAggregationLevel("SESSION");

        /// <summary>
        /// Constructs a custom ActivityAggregationLevel for a value not among the defined constants.
        /// </summary>
        public ActivityAggregationLevel(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ActivityAggregationLevel FindValue(string value)
        {
            return FindValue<ActivityAggregationLevel>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ActivityAggregationLevel(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AggregationLevel.
    /// </summary>
    public class AggregationLevel : ConstantClass
    {
        /// <summary>
        /// Constant CONTROL for AggregationLevel
        /// </summary>
        public static readonly AggregationLevel CONTROL = new AggregationLevel("CONTROL");

        /// <summary>
        /// Constant FRAMEWORK for AggregationLevel
        /// </summary>
        public static readonly AggregationLevel FRAMEWORK = new AggregationLevel("FRAMEWORK");

        /// <summary>
        /// Constructs a custom AggregationLevel for a value not among the defined constants.
        /// </summary>
        public AggregationLevel(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AggregationLevel FindValue(string value)
        {
            return FindValue<AggregationLevel>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AggregationLevel(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssessmentFilterName.
    /// </summary>
    public class AssessmentFilterName : ConstantClass
    {
        /// <summary>
        /// Constant AssessmentId for AssessmentFilterName
        /// </summary>
        public static readonly AssessmentFilterName AssessmentId = new AssessmentFilterName("assessment-id");

        /// <summary>
        /// Constant ControlId for AssessmentFilterName
        /// </summary>
        public static readonly AssessmentFilterName ControlId = new AssessmentFilterName("control-id");

        /// <summary>
        /// Constant Framework for AssessmentFilterName
        /// </summary>
        public static readonly AssessmentFilterName Framework = new AssessmentFilterName("framework");

        /// <summary>
        /// Constant FrameworkVersion for AssessmentFilterName
        /// </summary>
        public static readonly AssessmentFilterName FrameworkVersion = new AssessmentFilterName("framework-version");

        /// <summary>
        /// Constant Status for AssessmentFilterName
        /// </summary>
        public static readonly AssessmentFilterName Status = new AssessmentFilterName("status");

        /// <summary>
        /// Constructs a custom AssessmentFilterName for a value not among the defined constants.
        /// </summary>
        public AssessmentFilterName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssessmentFilterName FindValue(string value)
        {
            return FindValue<AssessmentFilterName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssessmentFilterName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssessmentMode.
    /// </summary>
    public class AssessmentMode : ConstantClass
    {
        /// <summary>
        /// Constant CONTINUOUS for AssessmentMode
        /// </summary>
        public static readonly AssessmentMode CONTINUOUS = new AssessmentMode("CONTINUOUS");

        /// <summary>
        /// Constant SCHEDULED for AssessmentMode
        /// </summary>
        public static readonly AssessmentMode SCHEDULED = new AssessmentMode("SCHEDULED");

        /// <summary>
        /// Constructs a custom AssessmentMode for a value not among the defined constants.
        /// </summary>
        public AssessmentMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssessmentMode FindValue(string value)
        {
            return FindValue<AssessmentMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssessmentMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssessmentOutcomePeriod.
    /// </summary>
    public class AssessmentOutcomePeriod : ConstantClass
    {
        /// <summary>
        /// Constant ONE_DAY for AssessmentOutcomePeriod
        /// </summary>
        public static readonly AssessmentOutcomePeriod ONE_DAY = new AssessmentOutcomePeriod("ONE_DAY");

        /// <summary>
        /// Constant ONE_HOUR for AssessmentOutcomePeriod
        /// </summary>
        public static readonly AssessmentOutcomePeriod ONE_HOUR = new AssessmentOutcomePeriod("ONE_HOUR");

        /// <summary>
        /// Constructs a custom AssessmentOutcomePeriod for a value not among the defined constants.
        /// </summary>
        public AssessmentOutcomePeriod(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssessmentOutcomePeriod FindValue(string value)
        {
            return FindValue<AssessmentOutcomePeriod>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssessmentOutcomePeriod(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssessmentOutcomeStat.
    /// </summary>
    public class AssessmentOutcomeStat : ConstantClass
    {
        /// <summary>
        /// Constant AVG for AssessmentOutcomeStat
        /// </summary>
        public static readonly AssessmentOutcomeStat AVG = new AssessmentOutcomeStat("AVG");

        /// <summary>
        /// Constant LAST for AssessmentOutcomeStat
        /// </summary>
        public static readonly AssessmentOutcomeStat LAST = new AssessmentOutcomeStat("LAST");

        /// <summary>
        /// Constant MAX for AssessmentOutcomeStat
        /// </summary>
        public static readonly AssessmentOutcomeStat MAX = new AssessmentOutcomeStat("MAX");

        /// <summary>
        /// Constant MIN for AssessmentOutcomeStat
        /// </summary>
        public static readonly AssessmentOutcomeStat MIN = new AssessmentOutcomeStat("MIN");

        /// <summary>
        /// Constructs a custom AssessmentOutcomeStat for a value not among the defined constants.
        /// </summary>
        public AssessmentOutcomeStat(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssessmentOutcomeStat FindValue(string value)
        {
            return FindValue<AssessmentOutcomeStat>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssessmentOutcomeStat(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssessmentPhase.
    /// </summary>
    public class AssessmentPhase : ConstantClass
    {
        /// <summary>
        /// Constant Auditor for AssessmentPhase
        /// </summary>
        public static readonly AssessmentPhase Auditor = new AssessmentPhase("auditor");

        /// <summary>
        /// Constant Evaluating for AssessmentPhase
        /// </summary>
        public static readonly AssessmentPhase Evaluating = new AssessmentPhase("evaluating");

        /// <summary>
        /// Constant Failed for AssessmentPhase
        /// </summary>
        public static readonly AssessmentPhase Failed = new AssessmentPhase("failed");

        /// <summary>
        /// Constant Finalising for AssessmentPhase
        /// </summary>
        public static readonly AssessmentPhase Finalising = new AssessmentPhase("finalising");

        /// <summary>
        /// Constant Gathering_context for AssessmentPhase
        /// </summary>
        public static readonly AssessmentPhase Gathering_context = new AssessmentPhase("gathering_context");

        /// <summary>
        /// Constant Needs_input for AssessmentPhase
        /// </summary>
        public static readonly AssessmentPhase Needs_input = new AssessmentPhase("needs_input");

        /// <summary>
        /// Constructs a custom AssessmentPhase for a value not among the defined constants.
        /// </summary>
        public AssessmentPhase(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssessmentPhase FindValue(string value)
        {
            return FindValue<AssessmentPhase>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssessmentPhase(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssessmentReportContentType.
    /// </summary>
    public class AssessmentReportContentType : ConstantClass
    {
        /// <summary>
        /// Constant ApplicationPdf for AssessmentReportContentType
        /// </summary>
        public static readonly AssessmentReportContentType ApplicationPdf = new AssessmentReportContentType("application/pdf");

        /// <summary>
        /// Constructs a custom AssessmentReportContentType for a value not among the defined constants.
        /// </summary>
        public AssessmentReportContentType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssessmentReportContentType FindValue(string value)
        {
            return FindValue<AssessmentReportContentType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssessmentReportContentType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssessmentStatus.
    /// </summary>
    public class AssessmentStatus : ConstantClass
    {
        /// <summary>
        /// Constant ERROR for AssessmentStatus
        /// </summary>
        public static readonly AssessmentStatus ERROR = new AssessmentStatus("ERROR");

        /// <summary>
        /// Constant FINISHED for AssessmentStatus
        /// </summary>
        public static readonly AssessmentStatus FINISHED = new AssessmentStatus("FINISHED");

        /// <summary>
        /// Constant IN_PROGRESS for AssessmentStatus
        /// </summary>
        public static readonly AssessmentStatus IN_PROGRESS = new AssessmentStatus("IN_PROGRESS");

        /// <summary>
        /// Constant NEEDS_ATTENTION for AssessmentStatus
        /// </summary>
        public static readonly AssessmentStatus NEEDS_ATTENTION = new AssessmentStatus("NEEDS_ATTENTION");

        /// <summary>
        /// Constant NOT_APPLICABLE for AssessmentStatus
        /// </summary>
        public static readonly AssessmentStatus NOT_APPLICABLE = new AssessmentStatus("NOT_APPLICABLE");

        /// <summary>
        /// Constant SCHEDULED for AssessmentStatus
        /// </summary>
        public static readonly AssessmentStatus SCHEDULED = new AssessmentStatus("SCHEDULED");

        /// <summary>
        /// Constant USER_ERROR for AssessmentStatus
        /// </summary>
        public static readonly AssessmentStatus USER_ERROR = new AssessmentStatus("USER_ERROR");

        /// <summary>
        /// Constructs a custom AssessmentStatus for a value not among the defined constants.
        /// </summary>
        public AssessmentStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssessmentStatus FindValue(string value)
        {
            return FindValue<AssessmentStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssessmentStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AssessmentTrigger.
    /// </summary>
    public class AssessmentTrigger : ConstantClass
    {
        /// <summary>
        /// Constant DETECTED_CHANGE for AssessmentTrigger
        /// </summary>
        public static readonly AssessmentTrigger DETECTED_CHANGE = new AssessmentTrigger("DETECTED_CHANGE");

        /// <summary>
        /// Constant SCHEDULE for AssessmentTrigger
        /// </summary>
        public static readonly AssessmentTrigger SCHEDULE = new AssessmentTrigger("SCHEDULE");

        /// <summary>
        /// Constant USER_ACTION for AssessmentTrigger
        /// </summary>
        public static readonly AssessmentTrigger USER_ACTION = new AssessmentTrigger("USER_ACTION");

        /// <summary>
        /// Constructs a custom AssessmentTrigger for a value not among the defined constants.
        /// </summary>
        public AssessmentTrigger(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AssessmentTrigger FindValue(string value)
        {
            return FindValue<AssessmentTrigger>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AssessmentTrigger(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ChatAuthor.
    /// </summary>
    public class ChatAuthor : ConstantClass
    {
        /// <summary>
        /// Constant Agent for ChatAuthor
        /// </summary>
        public static readonly ChatAuthor Agent = new ChatAuthor("agent");

        /// <summary>
        /// Constant User for ChatAuthor
        /// </summary>
        public static readonly ChatAuthor User = new ChatAuthor("user");

        /// <summary>
        /// Constructs a custom ChatAuthor for a value not among the defined constants.
        /// </summary>
        public ChatAuthor(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ChatAuthor FindValue(string value)
        {
            return FindValue<ChatAuthor>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ChatAuthor(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CommentFilterName.
    /// </summary>
    public class CommentFilterName : ConstantClass
    {
        /// <summary>
        /// Constant TaskId for CommentFilterName
        /// </summary>
        public static readonly CommentFilterName TaskId = new CommentFilterName("task-id");

        /// <summary>
        /// Constructs a custom CommentFilterName for a value not among the defined constants.
        /// </summary>
        public CommentFilterName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CommentFilterName FindValue(string value)
        {
            return FindValue<CommentFilterName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CommentFilterName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ComplianceStatus.
    /// </summary>
    public class ComplianceStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLIANT for ComplianceStatus
        /// </summary>
        public static readonly ComplianceStatus COMPLIANT = new ComplianceStatus("COMPLIANT");

        /// <summary>
        /// Constant NEEDS_ATTENTION for ComplianceStatus
        /// </summary>
        public static readonly ComplianceStatus NEEDS_ATTENTION = new ComplianceStatus("NEEDS_ATTENTION");

        /// <summary>
        /// Constant NOT_APPLICABLE for ComplianceStatus
        /// </summary>
        public static readonly ComplianceStatus NOT_APPLICABLE = new ComplianceStatus("NOT_APPLICABLE");

        /// <summary>
        /// Constant NOT_ASSESSED for ComplianceStatus
        /// </summary>
        public static readonly ComplianceStatus NOT_ASSESSED = new ComplianceStatus("NOT_ASSESSED");

        /// <summary>
        /// Constructs a custom ComplianceStatus for a value not among the defined constants.
        /// </summary>
        public ComplianceStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ComplianceStatus FindValue(string value)
        {
            return FindValue<ComplianceStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ComplianceStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectionFilterName.
    /// </summary>
    public class ConnectionFilterName : ConstantClass
    {
        /// <summary>
        /// Constant ConnectionType for ConnectionFilterName
        /// </summary>
        public static readonly ConnectionFilterName ConnectionType = new ConnectionFilterName("connection-type");

        /// <summary>
        /// Constructs a custom ConnectionFilterName for a value not among the defined constants.
        /// </summary>
        public ConnectionFilterName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectionFilterName FindValue(string value)
        {
            return FindValue<ConnectionFilterName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectionFilterName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectionItemKind.
    /// </summary>
    public class ConnectionItemKind : ConstantClass
    {
        /// <summary>
        /// Constant FILE for ConnectionItemKind
        /// </summary>
        public static readonly ConnectionItemKind FILE = new ConnectionItemKind("FILE");

        /// <summary>
        /// Constant FOLDER for ConnectionItemKind
        /// </summary>
        public static readonly ConnectionItemKind FOLDER = new ConnectionItemKind("FOLDER");

        /// <summary>
        /// Constant LIBRARY for ConnectionItemKind
        /// </summary>
        public static readonly ConnectionItemKind LIBRARY = new ConnectionItemKind("LIBRARY");

        /// <summary>
        /// Constant REPOSITORY for ConnectionItemKind
        /// </summary>
        public static readonly ConnectionItemKind REPOSITORY = new ConnectionItemKind("REPOSITORY");

        /// <summary>
        /// Constant SITE for ConnectionItemKind
        /// </summary>
        public static readonly ConnectionItemKind SITE = new ConnectionItemKind("SITE");

        /// <summary>
        /// Constructs a custom ConnectionItemKind for a value not among the defined constants.
        /// </summary>
        public ConnectionItemKind(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectionItemKind FindValue(string value)
        {
            return FindValue<ConnectionItemKind>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectionItemKind(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConnectionStatus.
    /// </summary>
    public class ConnectionStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ConnectionStatus
        /// </summary>
        public static readonly ConnectionStatus ACTIVE = new ConnectionStatus("ACTIVE");

        /// <summary>
        /// Constant PENDING for ConnectionStatus
        /// </summary>
        public static readonly ConnectionStatus PENDING = new ConnectionStatus("PENDING");

        /// <summary>
        /// Constructs a custom ConnectionStatus for a value not among the defined constants.
        /// </summary>
        public ConnectionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConnectionStatus FindValue(string value)
        {
            return FindValue<ConnectionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConnectionStatus(string value)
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
        /// Constant Github for ConnectionType
        /// </summary>
        public static readonly ConnectionType Github = new ConnectionType("github");

        /// <summary>
        /// Constant S3 for ConnectionType
        /// </summary>
        public static readonly ConnectionType S3 = new ConnectionType("s3");

        /// <summary>
        /// Constant Sharepoint for ConnectionType
        /// </summary>
        public static readonly ConnectionType Sharepoint = new ConnectionType("sharepoint");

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
    /// Constants used for properties of type ControlType.
    /// </summary>
    public class ControlType : ConstantClass
    {
        /// <summary>
        /// Constant CUSTOM for ControlType
        /// </summary>
        public static readonly ControlType CUSTOM = new ControlType("CUSTOM");

        /// <summary>
        /// Constant MANAGED for ControlType
        /// </summary>
        public static readonly ControlType MANAGED = new ControlType("MANAGED");

        /// <summary>
        /// Constructs a custom ControlType for a value not among the defined constants.
        /// </summary>
        public ControlType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ControlType FindValue(string value)
        {
            return FindValue<ControlType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ControlType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CoverageStatus.
    /// </summary>
    public class CoverageStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETE for CoverageStatus
        /// </summary>
        public static readonly CoverageStatus COMPLETE = new CoverageStatus("COMPLETE");

        /// <summary>
        /// Constant PARTIAL for CoverageStatus
        /// </summary>
        public static readonly CoverageStatus PARTIAL = new CoverageStatus("PARTIAL");

        /// <summary>
        /// Constructs a custom CoverageStatus for a value not among the defined constants.
        /// </summary>
        public CoverageStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CoverageStatus FindValue(string value)
        {
            return FindValue<CoverageStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CoverageStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EnabledFrameworkFilterName.
    /// </summary>
    public class EnabledFrameworkFilterName : ConstantClass
    {
        /// <summary>
        /// Constant Framework for EnabledFrameworkFilterName
        /// </summary>
        public static readonly EnabledFrameworkFilterName Framework = new EnabledFrameworkFilterName("framework");

        /// <summary>
        /// Constant FrameworkVersion for EnabledFrameworkFilterName
        /// </summary>
        public static readonly EnabledFrameworkFilterName FrameworkVersion = new EnabledFrameworkFilterName("framework-version");

        /// <summary>
        /// Constant Project for EnabledFrameworkFilterName
        /// </summary>
        public static readonly EnabledFrameworkFilterName Project = new EnabledFrameworkFilterName("project");

        /// <summary>
        /// Constant Type for EnabledFrameworkFilterName
        /// </summary>
        public static readonly EnabledFrameworkFilterName Type = new EnabledFrameworkFilterName("type");

        /// <summary>
        /// Constructs a custom EnabledFrameworkFilterName for a value not among the defined constants.
        /// </summary>
        public EnabledFrameworkFilterName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EnabledFrameworkFilterName FindValue(string value)
        {
            return FindValue<EnabledFrameworkFilterName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EnabledFrameworkFilterName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EnvironmentScope.
    /// </summary>
    public class EnvironmentScope : ConstantClass
    {
        /// <summary>
        /// Constant ORGANIZATION for EnvironmentScope
        /// </summary>
        public static readonly EnvironmentScope ORGANIZATION = new EnvironmentScope("ORGANIZATION");

        /// <summary>
        /// Constant SINGLE_ACCOUNT for EnvironmentScope
        /// </summary>
        public static readonly EnvironmentScope SINGLE_ACCOUNT = new EnvironmentScope("SINGLE_ACCOUNT");

        /// <summary>
        /// Constructs a custom EnvironmentScope for a value not among the defined constants.
        /// </summary>
        public EnvironmentScope(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EnvironmentScope FindValue(string value)
        {
            return FindValue<EnvironmentScope>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EnvironmentScope(string value)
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
        /// Constant CREATED for EnvironmentStatus
        /// </summary>
        public static readonly EnvironmentStatus CREATED = new EnvironmentStatus("CREATED");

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
    /// Constants used for properties of type EvidenceFilterName.
    /// </summary>
    public class EvidenceFilterName : ConstantClass
    {
        /// <summary>
        /// Constant ConnectionType for EvidenceFilterName
        /// </summary>
        public static readonly EvidenceFilterName ConnectionType = new EvidenceFilterName("connection-type");

        /// <summary>
        /// Constant ControlId for EvidenceFilterName
        /// </summary>
        public static readonly EvidenceFilterName ControlId = new EvidenceFilterName("control-id");

        /// <summary>
        /// Constant EvidenceId for EvidenceFilterName
        /// </summary>
        public static readonly EvidenceFilterName EvidenceId = new EvidenceFilterName("evidence-id");

        /// <summary>
        /// Constant Framework for EvidenceFilterName
        /// </summary>
        public static readonly EvidenceFilterName Framework = new EvidenceFilterName("framework");

        /// <summary>
        /// Constant FrameworkVersion for EvidenceFilterName
        /// </summary>
        public static readonly EvidenceFilterName FrameworkVersion = new EvidenceFilterName("framework-version");

        /// <summary>
        /// Constant Purpose for EvidenceFilterName
        /// </summary>
        public static readonly EvidenceFilterName Purpose = new EvidenceFilterName("purpose");

        /// <summary>
        /// Constant Status for EvidenceFilterName
        /// </summary>
        public static readonly EvidenceFilterName Status = new EvidenceFilterName("status");

        /// <summary>
        /// Constructs a custom EvidenceFilterName for a value not among the defined constants.
        /// </summary>
        public EvidenceFilterName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EvidenceFilterName FindValue(string value)
        {
            return FindValue<EvidenceFilterName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EvidenceFilterName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EvidencePurpose.
    /// </summary>
    public class EvidencePurpose : ConstantClass
    {
        /// <summary>
        /// Constant CONTROL_EVIDENCE for EvidencePurpose
        /// </summary>
        public static readonly EvidencePurpose CONTROL_EVIDENCE = new EvidencePurpose("CONTROL_EVIDENCE");

        /// <summary>
        /// Constant FRAMEWORK_SOURCE for EvidencePurpose
        /// </summary>
        public static readonly EvidencePurpose FRAMEWORK_SOURCE = new EvidencePurpose("FRAMEWORK_SOURCE");

        /// <summary>
        /// Constant SCAN_EVIDENCE for EvidencePurpose
        /// </summary>
        public static readonly EvidencePurpose SCAN_EVIDENCE = new EvidencePurpose("SCAN_EVIDENCE");

        /// <summary>
        /// Constructs a custom EvidencePurpose for a value not among the defined constants.
        /// </summary>
        public EvidencePurpose(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EvidencePurpose FindValue(string value)
        {
            return FindValue<EvidencePurpose>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EvidencePurpose(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EvidenceStatus.
    /// </summary>
    public class EvidenceStatus : ConstantClass
    {
        /// <summary>
        /// Constant NOT_AUTO_ANALYZED for EvidenceStatus
        /// </summary>
        public static readonly EvidenceStatus NOT_AUTO_ANALYZED = new EvidenceStatus("NOT_AUTO_ANALYZED");

        /// <summary>
        /// Constant QUARANTINED for EvidenceStatus
        /// </summary>
        public static readonly EvidenceStatus QUARANTINED = new EvidenceStatus("QUARANTINED");

        /// <summary>
        /// Constant SCANNING for EvidenceStatus
        /// </summary>
        public static readonly EvidenceStatus SCANNING = new EvidenceStatus("SCANNING");

        /// <summary>
        /// Constant SCAN_FAILED for EvidenceStatus
        /// </summary>
        public static readonly EvidenceStatus SCAN_FAILED = new EvidenceStatus("SCAN_FAILED");

        /// <summary>
        /// Constant VALID for EvidenceStatus
        /// </summary>
        public static readonly EvidenceStatus VALID = new EvidenceStatus("VALID");

        /// <summary>
        /// Constant VALID_AUTO_ANALYZED for EvidenceStatus
        /// </summary>
        public static readonly EvidenceStatus VALID_AUTO_ANALYZED = new EvidenceStatus("VALID_AUTO_ANALYZED");

        /// <summary>
        /// Constructs a custom EvidenceStatus for a value not among the defined constants.
        /// </summary>
        public EvidenceStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EvidenceStatus FindValue(string value)
        {
            return FindValue<EvidenceStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EvidenceStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExportFailureReason.
    /// </summary>
    public class ExportFailureReason : ConstantClass
    {
        /// <summary>
        /// Constant ENCRYPTED_CONTENT_UNREADABLE for ExportFailureReason
        /// </summary>
        public static readonly ExportFailureReason ENCRYPTED_CONTENT_UNREADABLE = new ExportFailureReason("ENCRYPTED_CONTENT_UNREADABLE");

        /// <summary>
        /// Constant SYSTEM_ERROR for ExportFailureReason
        /// </summary>
        public static readonly ExportFailureReason SYSTEM_ERROR = new ExportFailureReason("SYSTEM_ERROR");

        /// <summary>
        /// Constructs a custom ExportFailureReason for a value not among the defined constants.
        /// </summary>
        public ExportFailureReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExportFailureReason FindValue(string value)
        {
            return FindValue<ExportFailureReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExportFailureReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExportStatus.
    /// </summary>
    public class ExportStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for ExportStatus
        /// </summary>
        public static readonly ExportStatus COMPLETED = new ExportStatus("COMPLETED");

        /// <summary>
        /// Constant FAILED for ExportStatus
        /// </summary>
        public static readonly ExportStatus FAILED = new ExportStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for ExportStatus
        /// </summary>
        public static readonly ExportStatus IN_PROGRESS = new ExportStatus("IN_PROGRESS");

        /// <summary>
        /// Constant QUEUED for ExportStatus
        /// </summary>
        public static readonly ExportStatus QUEUED = new ExportStatus("QUEUED");

        /// <summary>
        /// Constructs a custom ExportStatus for a value not among the defined constants.
        /// </summary>
        public ExportStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExportStatus FindValue(string value)
        {
            return FindValue<ExportStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExportStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FrameworkType.
    /// </summary>
    public class FrameworkType : ConstantClass
    {
        /// <summary>
        /// Constant CUSTOM for FrameworkType
        /// </summary>
        public static readonly FrameworkType CUSTOM = new FrameworkType("CUSTOM");

        /// <summary>
        /// Constant MANAGED for FrameworkType
        /// </summary>
        public static readonly FrameworkType MANAGED = new FrameworkType("MANAGED");

        /// <summary>
        /// Constructs a custom FrameworkType for a value not among the defined constants.
        /// </summary>
        public FrameworkType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FrameworkType FindValue(string value)
        {
            return FindValue<FrameworkType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FrameworkType(string value)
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
        /// Constant ACTIVE for InvitationStatus
        /// </summary>
        public static readonly InvitationStatus ACTIVE = new InvitationStatus("ACTIVE");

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
        /// Constant REVOKED for InvitationStatus
        /// </summary>
        public static readonly InvitationStatus REVOKED = new InvitationStatus("REVOKED");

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
    /// Constants used for properties of type JournalRecordType.
    /// </summary>
    public class JournalRecordType : ConstantClass
    {
        /// <summary>
        /// Constant Error for JournalRecordType
        /// </summary>
        public static readonly JournalRecordType Error = new JournalRecordType("error");

        /// <summary>
        /// Constant Executed_scan_plan for JournalRecordType
        /// </summary>
        public static readonly JournalRecordType Executed_scan_plan = new JournalRecordType("executed_scan_plan");

        /// <summary>
        /// Constant Narrative for JournalRecordType
        /// </summary>
        public static readonly JournalRecordType Narrative = new JournalRecordType("narrative");

        /// <summary>
        /// Constant Phase_start for JournalRecordType
        /// </summary>
        public static readonly JournalRecordType Phase_start = new JournalRecordType("phase_start");

        /// <summary>
        /// Constant Thinking for JournalRecordType
        /// </summary>
        public static readonly JournalRecordType Thinking = new JournalRecordType("thinking");

        /// <summary>
        /// Constant Tool_result for JournalRecordType
        /// </summary>
        public static readonly JournalRecordType Tool_result = new JournalRecordType("tool_result");

        /// <summary>
        /// Constant Tool_start for JournalRecordType
        /// </summary>
        public static readonly JournalRecordType Tool_start = new JournalRecordType("tool_start");

        /// <summary>
        /// Constructs a custom JournalRecordType for a value not among the defined constants.
        /// </summary>
        public JournalRecordType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static JournalRecordType FindValue(string value)
        {
            return FindValue<JournalRecordType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator JournalRecordType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LinkMode.
    /// </summary>
    public class LinkMode : ConstantClass
    {
        /// <summary>
        /// Constant AUTO for LinkMode
        /// </summary>
        public static readonly LinkMode AUTO = new LinkMode("AUTO");

        /// <summary>
        /// Constant DISABLED for LinkMode
        /// </summary>
        public static readonly LinkMode DISABLED = new LinkMode("DISABLED");

        /// <summary>
        /// Constant MANUAL for LinkMode
        /// </summary>
        public static readonly LinkMode MANUAL = new LinkMode("MANUAL");

        /// <summary>
        /// Constructs a custom LinkMode for a value not among the defined constants.
        /// </summary>
        public LinkMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LinkMode FindValue(string value)
        {
            return FindValue<LinkMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LinkMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LinkSource.
    /// </summary>
    public class LinkSource : ConstantClass
    {
        /// <summary>
        /// Constant AUTO for LinkSource
        /// </summary>
        public static readonly LinkSource AUTO = new LinkSource("AUTO");

        /// <summary>
        /// Constant MANUAL for LinkSource
        /// </summary>
        public static readonly LinkSource MANUAL = new LinkSource("MANUAL");

        /// <summary>
        /// Constructs a custom LinkSource for a value not among the defined constants.
        /// </summary>
        public LinkSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LinkSource FindValue(string value)
        {
            return FindValue<LinkSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LinkSource(string value)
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
    /// Constants used for properties of type ReleaseStatus.
    /// </summary>
    public class ReleaseStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ReleaseStatus
        /// </summary>
        public static readonly ReleaseStatus ACTIVE = new ReleaseStatus("ACTIVE");

        /// <summary>
        /// Constant PENDING for ReleaseStatus
        /// </summary>
        public static readonly ReleaseStatus PENDING = new ReleaseStatus("PENDING");

        /// <summary>
        /// Constant PRE_PROD for ReleaseStatus
        /// </summary>
        public static readonly ReleaseStatus PRE_PROD = new ReleaseStatus("PRE_PROD");

        /// <summary>
        /// Constructs a custom ReleaseStatus for a value not among the defined constants.
        /// </summary>
        public ReleaseStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReleaseStatus FindValue(string value)
        {
            return FindValue<ReleaseStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReleaseStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RequirementComplianceStatus.
    /// </summary>
    public class RequirementComplianceStatus : ConstantClass
    {
        /// <summary>
        /// Constant Met for RequirementComplianceStatus
        /// </summary>
        public static readonly RequirementComplianceStatus Met = new RequirementComplianceStatus("met");

        /// <summary>
        /// Constant Not_applicable for RequirementComplianceStatus
        /// </summary>
        public static readonly RequirementComplianceStatus Not_applicable = new RequirementComplianceStatus("not_applicable");

        /// <summary>
        /// Constant Not_met for RequirementComplianceStatus
        /// </summary>
        public static readonly RequirementComplianceStatus Not_met = new RequirementComplianceStatus("not_met");

        /// <summary>
        /// Constant Partial for RequirementComplianceStatus
        /// </summary>
        public static readonly RequirementComplianceStatus Partial = new RequirementComplianceStatus("partial");

        /// <summary>
        /// Constant Unable_to_assess for RequirementComplianceStatus
        /// </summary>
        public static readonly RequirementComplianceStatus Unable_to_assess = new RequirementComplianceStatus("unable_to_assess");

        /// <summary>
        /// Constructs a custom RequirementComplianceStatus for a value not among the defined constants.
        /// </summary>
        public RequirementComplianceStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RequirementComplianceStatus FindValue(string value)
        {
            return FindValue<RequirementComplianceStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RequirementComplianceStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceAccessType.
    /// </summary>
    public class ResourceAccessType : ConstantClass
    {
        /// <summary>
        /// Constant READ for ResourceAccessType
        /// </summary>
        public static readonly ResourceAccessType READ = new ResourceAccessType("READ");

        /// <summary>
        /// Constant WRITE for ResourceAccessType
        /// </summary>
        public static readonly ResourceAccessType WRITE = new ResourceAccessType("WRITE");

        /// <summary>
        /// Constructs a custom ResourceAccessType for a value not among the defined constants.
        /// </summary>
        public ResourceAccessType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceAccessType FindValue(string value)
        {
            return FindValue<ResourceAccessType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceAccessType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceActivitiesFilterName.
    /// </summary>
    public class ResourceActivitiesFilterName : ConstantClass
    {
        /// <summary>
        /// Constant SessionId for ResourceActivitiesFilterName
        /// </summary>
        public static readonly ResourceActivitiesFilterName SessionId = new ResourceActivitiesFilterName("sessionId");

        /// <summary>
        /// Constructs a custom ResourceActivitiesFilterName for a value not among the defined constants.
        /// </summary>
        public ResourceActivitiesFilterName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceActivitiesFilterName FindValue(string value)
        {
            return FindValue<ResourceActivitiesFilterName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceActivitiesFilterName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ResourceActivitiesQueryStatus.
    /// </summary>
    public class ResourceActivitiesQueryStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETE for ResourceActivitiesQueryStatus
        /// </summary>
        public static readonly ResourceActivitiesQueryStatus COMPLETE = new ResourceActivitiesQueryStatus("COMPLETE");

        /// <summary>
        /// Constant EXPIRED for ResourceActivitiesQueryStatus
        /// </summary>
        public static readonly ResourceActivitiesQueryStatus EXPIRED = new ResourceActivitiesQueryStatus("EXPIRED");

        /// <summary>
        /// Constant FAILED for ResourceActivitiesQueryStatus
        /// </summary>
        public static readonly ResourceActivitiesQueryStatus FAILED = new ResourceActivitiesQueryStatus("FAILED");

        /// <summary>
        /// Constant RUNNING for ResourceActivitiesQueryStatus
        /// </summary>
        public static readonly ResourceActivitiesQueryStatus RUNNING = new ResourceActivitiesQueryStatus("RUNNING");

        /// <summary>
        /// Constructs a custom ResourceActivitiesQueryStatus for a value not among the defined constants.
        /// </summary>
        public ResourceActivitiesQueryStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ResourceActivitiesQueryStatus FindValue(string value)
        {
            return FindValue<ResourceActivitiesQueryStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ResourceActivitiesQueryStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScopeType.
    /// </summary>
    public class ScopeType : ConstantClass
    {
        /// <summary>
        /// Constant ENVIRONMENT for ScopeType
        /// </summary>
        public static readonly ScopeType ENVIRONMENT = new ScopeType("ENVIRONMENT");

        /// <summary>
        /// Constant PROJECT for ScopeType
        /// </summary>
        public static readonly ScopeType PROJECT = new ScopeType("PROJECT");

        /// <summary>
        /// Constructs a custom ScopeType for a value not among the defined constants.
        /// </summary>
        public ScopeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScopeType FindValue(string value)
        {
            return FindValue<ScopeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScopeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type StatusOverrideType.
    /// </summary>
    public class StatusOverrideType : ConstantClass
    {
        /// <summary>
        /// Constant NONE for StatusOverrideType
        /// </summary>
        public static readonly StatusOverrideType NONE = new StatusOverrideType("NONE");

        /// <summary>
        /// Constant NOT_APPLICABLE for StatusOverrideType
        /// </summary>
        public static readonly StatusOverrideType NOT_APPLICABLE = new StatusOverrideType("NOT_APPLICABLE");

        /// <summary>
        /// Constructs a custom StatusOverrideType for a value not among the defined constants.
        /// </summary>
        public StatusOverrideType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static StatusOverrideType FindValue(string value)
        {
            return FindValue<StatusOverrideType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator StatusOverrideType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TaskFilterName.
    /// </summary>
    public class TaskFilterName : ConstantClass
    {
        /// <summary>
        /// Constant AssessmentId for TaskFilterName
        /// </summary>
        public static readonly TaskFilterName AssessmentId = new TaskFilterName("assessment-id");

        /// <summary>
        /// Constant ControlId for TaskFilterName
        /// </summary>
        public static readonly TaskFilterName ControlId = new TaskFilterName("control-id");

        /// <summary>
        /// Constant Framework for TaskFilterName
        /// </summary>
        public static readonly TaskFilterName Framework = new TaskFilterName("framework");

        /// <summary>
        /// Constant FrameworkVersion for TaskFilterName
        /// </summary>
        public static readonly TaskFilterName FrameworkVersion = new TaskFilterName("framework-version");

        /// <summary>
        /// Constant Priority for TaskFilterName
        /// </summary>
        public static readonly TaskFilterName Priority = new TaskFilterName("priority");

        /// <summary>
        /// Constant Status for TaskFilterName
        /// </summary>
        public static readonly TaskFilterName Status = new TaskFilterName("status");

        /// <summary>
        /// Constant TaskId for TaskFilterName
        /// </summary>
        public static readonly TaskFilterName TaskId = new TaskFilterName("task-id");

        /// <summary>
        /// Constructs a custom TaskFilterName for a value not among the defined constants.
        /// </summary>
        public TaskFilterName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TaskFilterName FindValue(string value)
        {
            return FindValue<TaskFilterName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TaskFilterName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TaskPriority.
    /// </summary>
    public class TaskPriority : ConstantClass
    {
        /// <summary>
        /// Constant HIGH for TaskPriority
        /// </summary>
        public static readonly TaskPriority HIGH = new TaskPriority("HIGH");

        /// <summary>
        /// Constant LOW for TaskPriority
        /// </summary>
        public static readonly TaskPriority LOW = new TaskPriority("LOW");

        /// <summary>
        /// Constant MEDIUM for TaskPriority
        /// </summary>
        public static readonly TaskPriority MEDIUM = new TaskPriority("MEDIUM");

        /// <summary>
        /// Constructs a custom TaskPriority for a value not among the defined constants.
        /// </summary>
        public TaskPriority(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TaskPriority FindValue(string value)
        {
            return FindValue<TaskPriority>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TaskPriority(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TaskStatus.
    /// </summary>
    public class TaskStatus : ConstantClass
    {
        /// <summary>
        /// Constant CANCELLED for TaskStatus
        /// </summary>
        public static readonly TaskStatus CANCELLED = new TaskStatus("CANCELLED");

        /// <summary>
        /// Constant COMPLETED for TaskStatus
        /// </summary>
        public static readonly TaskStatus COMPLETED = new TaskStatus("COMPLETED");

        /// <summary>
        /// Constant OPEN for TaskStatus
        /// </summary>
        public static readonly TaskStatus OPEN = new TaskStatus("OPEN");

        /// <summary>
        /// Constant PENDING for TaskStatus
        /// </summary>
        public static readonly TaskStatus PENDING = new TaskStatus("PENDING");

        /// <summary>
        /// Constructs a custom TaskStatus for a value not among the defined constants.
        /// </summary>
        public TaskStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TaskStatus FindValue(string value)
        {
            return FindValue<TaskStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TaskStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WorkflowType.
    /// </summary>
    public class WorkflowType : ConstantClass
    {
        /// <summary>
        /// Constant AutomatedScan for WorkflowType
        /// </summary>
        public static readonly WorkflowType AutomatedScan = new WorkflowType("automated-scan");

        /// <summary>
        /// Constant Document for WorkflowType
        /// </summary>
        public static readonly WorkflowType Document = new WorkflowType("document");

        /// <summary>
        /// Constant Hybrid for WorkflowType
        /// </summary>
        public static readonly WorkflowType Hybrid = new WorkflowType("hybrid");

        /// <summary>
        /// Constructs a custom WorkflowType for a value not among the defined constants.
        /// </summary>
        public WorkflowType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WorkflowType FindValue(string value)
        {
            return FindValue<WorkflowType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WorkflowType(string value)
        {
            return FindValue(value);
        }
    }
}
