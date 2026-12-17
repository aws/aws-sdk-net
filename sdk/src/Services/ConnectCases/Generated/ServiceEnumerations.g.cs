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

namespace Amazon.ConnectCases
{
    /// <summary>
    /// Constants used for properties of type AuditEventType.
    /// </summary>
    public class AuditEventType : ConstantClass
    {
        /// <summary>
        /// Constant CaseCreated for AuditEventType
        /// </summary>
        public static readonly AuditEventType CaseCreated = new AuditEventType("Case.Created");

        /// <summary>
        /// Constant CaseMerged for AuditEventType
        /// </summary>
        public static readonly AuditEventType CaseMerged = new AuditEventType("Case.Merged");

        /// <summary>
        /// Constant CaseUpdated for AuditEventType
        /// </summary>
        public static readonly AuditEventType CaseUpdated = new AuditEventType("Case.Updated");

        /// <summary>
        /// Constant RelatedItemCreated for AuditEventType
        /// </summary>
        public static readonly AuditEventType RelatedItemCreated = new AuditEventType("RelatedItem.Created");

        /// <summary>
        /// Constant RelatedItemDeleted for AuditEventType
        /// </summary>
        public static readonly AuditEventType RelatedItemDeleted = new AuditEventType("RelatedItem.Deleted");

        /// <summary>
        /// Constant RelatedItemUpdated for AuditEventType
        /// </summary>
        public static readonly AuditEventType RelatedItemUpdated = new AuditEventType("RelatedItem.Updated");

        /// <summary>
        /// Constructs a custom AuditEventType for a value not among the defined constants.
        /// </summary>
        public AuditEventType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AuditEventType FindValue(string value)
        {
            return FindValue<AuditEventType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AuditEventType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AutoIncludeFields.
    /// </summary>
    public class AutoIncludeFields : ConstantClass
    {
        /// <summary>
        /// Constant All for AutoIncludeFields
        /// </summary>
        public static readonly AutoIncludeFields All = new AutoIncludeFields("All");

        /// <summary>
        /// Constant Custom for AutoIncludeFields
        /// </summary>
        public static readonly AutoIncludeFields Custom = new AutoIncludeFields("Custom");

        /// <summary>
        /// Constant System for AutoIncludeFields
        /// </summary>
        public static readonly AutoIncludeFields System = new AutoIncludeFields("System");

        /// <summary>
        /// Constructs a custom AutoIncludeFields for a value not among the defined constants.
        /// </summary>
        public AutoIncludeFields(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AutoIncludeFields FindValue(string value)
        {
            return FindValue<AutoIncludeFields>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AutoIncludeFields(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type CommentBodyTextType.
    /// </summary>
    public class CommentBodyTextType : ConstantClass
    {
        /// <summary>
        /// Constant TextPlain for CommentBodyTextType
        /// </summary>
        public static readonly CommentBodyTextType TextPlain = new CommentBodyTextType("Text/Plain");

        /// <summary>
        /// Constructs a custom CommentBodyTextType for a value not among the defined constants.
        /// </summary>
        public CommentBodyTextType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static CommentBodyTextType FindValue(string value)
        {
            return FindValue<CommentBodyTextType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator CommentBodyTextType(string value)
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
        /// Constant Active for DomainStatus
        /// </summary>
        public static readonly DomainStatus Active = new DomainStatus("Active");

        /// <summary>
        /// Constant CreationFailed for DomainStatus
        /// </summary>
        public static readonly DomainStatus CreationFailed = new DomainStatus("CreationFailed");

        /// <summary>
        /// Constant CreationInProgress for DomainStatus
        /// </summary>
        public static readonly DomainStatus CreationInProgress = new DomainStatus("CreationInProgress");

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
    /// Constants used for properties of type FieldNamespace.
    /// </summary>
    public class FieldNamespace : ConstantClass
    {
        /// <summary>
        /// Constant Custom for FieldNamespace
        /// </summary>
        public static readonly FieldNamespace Custom = new FieldNamespace("Custom");

        /// <summary>
        /// Constant System for FieldNamespace
        /// </summary>
        public static readonly FieldNamespace System = new FieldNamespace("System");

        /// <summary>
        /// Constructs a custom FieldNamespace for a value not among the defined constants.
        /// </summary>
        public FieldNamespace(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FieldNamespace FindValue(string value)
        {
            return FindValue<FieldNamespace>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FieldNamespace(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FieldType.
    /// </summary>
    public class FieldType : ConstantClass
    {
        /// <summary>
        /// Constant Boolean for FieldType
        /// </summary>
        public static readonly FieldType Boolean = new FieldType("Boolean");

        /// <summary>
        /// Constant DateTime for FieldType
        /// </summary>
        public static readonly FieldType DateTime = new FieldType("DateTime");

        /// <summary>
        /// Constant Number for FieldType
        /// </summary>
        public static readonly FieldType Number = new FieldType("Number");

        /// <summary>
        /// Constant SingleSelect for FieldType
        /// </summary>
        public static readonly FieldType SingleSelect = new FieldType("SingleSelect");

        /// <summary>
        /// Constant Text for FieldType
        /// </summary>
        public static readonly FieldType Text = new FieldType("Text");

        /// <summary>
        /// Constant Url for FieldType
        /// </summary>
        public static readonly FieldType Url = new FieldType("Url");

        /// <summary>
        /// Constant User for FieldType
        /// </summary>
        public static readonly FieldType User = new FieldType("User");

        /// <summary>
        /// Constructs a custom FieldType for a value not among the defined constants.
        /// </summary>
        public FieldType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FieldType FindValue(string value)
        {
            return FindValue<FieldType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FieldType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IdentifierType.
    /// </summary>
    public class IdentifierType : ConstantClass
    {
        /// <summary>
        /// Constant ID for IdentifierType
        /// </summary>
        public static readonly IdentifierType ID = new IdentifierType("ID");

        /// <summary>
        /// Constant NAME for IdentifierType
        /// </summary>
        public static readonly IdentifierType NAME = new IdentifierType("NAME");

        /// <summary>
        /// Constructs a custom IdentifierType for a value not among the defined constants.
        /// </summary>
        public IdentifierType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IdentifierType FindValue(string value)
        {
            return FindValue<IdentifierType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IdentifierType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MergeStatus.
    /// </summary>
    public class MergeStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for MergeStatus
        /// </summary>
        public static readonly MergeStatus COMPLETED = new MergeStatus("COMPLETED");

        /// <summary>
        /// Constant IN_PROGRESS for MergeStatus
        /// </summary>
        public static readonly MergeStatus IN_PROGRESS = new MergeStatus("IN_PROGRESS");

        /// <summary>
        /// Constructs a custom MergeStatus for a value not among the defined constants.
        /// </summary>
        public MergeStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MergeStatus FindValue(string value)
        {
            return FindValue<MergeStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MergeStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Order.
    /// </summary>
    public class Order : ConstantClass
    {
        /// <summary>
        /// Constant Asc for Order
        /// </summary>
        public static readonly Order Asc = new Order("Asc");

        /// <summary>
        /// Constant Desc for Order
        /// </summary>
        public static readonly Order Desc = new Order("Desc");

        /// <summary>
        /// Constructs a custom Order for a value not among the defined constants.
        /// </summary>
        public Order(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Order FindValue(string value)
        {
            return FindValue<Order>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Order(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RelatedItemType.
    /// </summary>
    public class RelatedItemType : ConstantClass
    {
        /// <summary>
        /// Constant Comment for RelatedItemType
        /// </summary>
        public static readonly RelatedItemType Comment = new RelatedItemType("Comment");

        /// <summary>
        /// Constant ConnectCase for RelatedItemType
        /// </summary>
        public static readonly RelatedItemType ConnectCase = new RelatedItemType("ConnectCase");

        /// <summary>
        /// Constant Contact for RelatedItemType
        /// </summary>
        public static readonly RelatedItemType Contact = new RelatedItemType("Contact");

        /// <summary>
        /// Constant Custom for RelatedItemType
        /// </summary>
        public static readonly RelatedItemType Custom = new RelatedItemType("Custom");

        /// <summary>
        /// Constant File for RelatedItemType
        /// </summary>
        public static readonly RelatedItemType File = new RelatedItemType("File");

        /// <summary>
        /// Constant Sla for RelatedItemType
        /// </summary>
        public static readonly RelatedItemType Sla = new RelatedItemType("Sla");

        /// <summary>
        /// Constructs a custom RelatedItemType for a value not among the defined constants.
        /// </summary>
        public RelatedItemType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RelatedItemType FindValue(string value)
        {
            return FindValue<RelatedItemType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RelatedItemType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RuleType.
    /// </summary>
    public class RuleType : ConstantClass
    {
        /// <summary>
        /// Constant FieldOptions for RuleType
        /// </summary>
        public static readonly RuleType FieldOptions = new RuleType("FieldOptions");

        /// <summary>
        /// Constant Hidden for RuleType
        /// </summary>
        public static readonly RuleType Hidden = new RuleType("Hidden");

        /// <summary>
        /// Constant Required for RuleType
        /// </summary>
        public static readonly RuleType Required = new RuleType("Required");

        /// <summary>
        /// Constructs a custom RuleType for a value not among the defined constants.
        /// </summary>
        public RuleType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RuleType FindValue(string value)
        {
            return FindValue<RuleType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RuleType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SearchAllRelatedItemsSortProperty.
    /// </summary>
    public class SearchAllRelatedItemsSortProperty : ConstantClass
    {
        /// <summary>
        /// Constant AssociationTime for SearchAllRelatedItemsSortProperty
        /// </summary>
        public static readonly SearchAllRelatedItemsSortProperty AssociationTime = new SearchAllRelatedItemsSortProperty("AssociationTime");

        /// <summary>
        /// Constant CaseId for SearchAllRelatedItemsSortProperty
        /// </summary>
        public static readonly SearchAllRelatedItemsSortProperty CaseId = new SearchAllRelatedItemsSortProperty("CaseId");

        /// <summary>
        /// Constructs a custom SearchAllRelatedItemsSortProperty for a value not among the defined constants.
        /// </summary>
        public SearchAllRelatedItemsSortProperty(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SearchAllRelatedItemsSortProperty FindValue(string value)
        {
            return FindValue<SearchAllRelatedItemsSortProperty>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SearchAllRelatedItemsSortProperty(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SlaStatus.
    /// </summary>
    public class SlaStatus : ConstantClass
    {
        /// <summary>
        /// Constant Active for SlaStatus
        /// </summary>
        public static readonly SlaStatus Active = new SlaStatus("Active");

        /// <summary>
        /// Constant Met for SlaStatus
        /// </summary>
        public static readonly SlaStatus Met = new SlaStatus("Met");

        /// <summary>
        /// Constant NotMet for SlaStatus
        /// </summary>
        public static readonly SlaStatus NotMet = new SlaStatus("NotMet");

        /// <summary>
        /// Constant Overdue for SlaStatus
        /// </summary>
        public static readonly SlaStatus Overdue = new SlaStatus("Overdue");

        /// <summary>
        /// Constructs a custom SlaStatus for a value not among the defined constants.
        /// </summary>
        public SlaStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SlaStatus FindValue(string value)
        {
            return FindValue<SlaStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SlaStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SlaType.
    /// </summary>
    public class SlaType : ConstantClass
    {
        /// <summary>
        /// Constant CaseField for SlaType
        /// </summary>
        public static readonly SlaType CaseField = new SlaType("CaseField");

        /// <summary>
        /// Constructs a custom SlaType for a value not among the defined constants.
        /// </summary>
        public SlaType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SlaType FindValue(string value)
        {
            return FindValue<SlaType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SlaType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TagPropagationResourceType.
    /// </summary>
    public class TagPropagationResourceType : ConstantClass
    {
        /// <summary>
        /// Constant Cases for TagPropagationResourceType
        /// </summary>
        public static readonly TagPropagationResourceType Cases = new TagPropagationResourceType("Cases");

        /// <summary>
        /// Constructs a custom TagPropagationResourceType for a value not among the defined constants.
        /// </summary>
        public TagPropagationResourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TagPropagationResourceType FindValue(string value)
        {
            return FindValue<TagPropagationResourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TagPropagationResourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TemplateStatus.
    /// </summary>
    public class TemplateStatus : ConstantClass
    {
        /// <summary>
        /// Constant Active for TemplateStatus
        /// </summary>
        public static readonly TemplateStatus Active = new TemplateStatus("Active");

        /// <summary>
        /// Constant Inactive for TemplateStatus
        /// </summary>
        public static readonly TemplateStatus Inactive = new TemplateStatus("Inactive");

        /// <summary>
        /// Constructs a custom TemplateStatus for a value not among the defined constants.
        /// </summary>
        public TemplateStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TemplateStatus FindValue(string value)
        {
            return FindValue<TemplateStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TemplateStatus(string value)
        {
            return FindValue(value);
        }
    }
}
