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

namespace Amazon.SimpleEmailV2
{
    /// <summary>
    /// Constants used for properties of type AccountSharedPoolDeliveryMode.
    /// </summary>
    public class AccountSharedPoolDeliveryMode : ConstantClass
    {
        /// <summary>
        /// Constant GLOBAL for AccountSharedPoolDeliveryMode
        /// </summary>
        public static readonly AccountSharedPoolDeliveryMode GLOBAL = new AccountSharedPoolDeliveryMode("GLOBAL");

        /// <summary>
        /// Constant REGIONAL for AccountSharedPoolDeliveryMode
        /// </summary>
        public static readonly AccountSharedPoolDeliveryMode REGIONAL = new AccountSharedPoolDeliveryMode("REGIONAL");

        /// <summary>
        /// Constructs a custom AccountSharedPoolDeliveryMode for a value not among the defined constants.
        /// </summary>
        public AccountSharedPoolDeliveryMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AccountSharedPoolDeliveryMode FindValue(string value)
        {
            return FindValue<AccountSharedPoolDeliveryMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AccountSharedPoolDeliveryMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AttachmentContentDisposition.
    /// </summary>
    public class AttachmentContentDisposition : ConstantClass
    {
        /// <summary>
        /// Constant ATTACHMENT for AttachmentContentDisposition
        /// </summary>
        public static readonly AttachmentContentDisposition ATTACHMENT = new AttachmentContentDisposition("ATTACHMENT");

        /// <summary>
        /// Constant INLINE for AttachmentContentDisposition
        /// </summary>
        public static readonly AttachmentContentDisposition INLINE = new AttachmentContentDisposition("INLINE");

        /// <summary>
        /// Constructs a custom AttachmentContentDisposition for a value not among the defined constants.
        /// </summary>
        public AttachmentContentDisposition(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AttachmentContentDisposition FindValue(string value)
        {
            return FindValue<AttachmentContentDisposition>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AttachmentContentDisposition(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type AttachmentContentTransferEncoding.
    /// </summary>
    public class AttachmentContentTransferEncoding : ConstantClass
    {
        /// <summary>
        /// Constant BASE64 for AttachmentContentTransferEncoding
        /// </summary>
        public static readonly AttachmentContentTransferEncoding BASE64 = new AttachmentContentTransferEncoding("BASE64");

        /// <summary>
        /// Constant QUOTED_PRINTABLE for AttachmentContentTransferEncoding
        /// </summary>
        public static readonly AttachmentContentTransferEncoding QUOTED_PRINTABLE = new AttachmentContentTransferEncoding("QUOTED_PRINTABLE");

        /// <summary>
        /// Constant SEVEN_BIT for AttachmentContentTransferEncoding
        /// </summary>
        public static readonly AttachmentContentTransferEncoding SEVEN_BIT = new AttachmentContentTransferEncoding("SEVEN_BIT");

        /// <summary>
        /// Constructs a custom AttachmentContentTransferEncoding for a value not among the defined constants.
        /// </summary>
        public AttachmentContentTransferEncoding(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static AttachmentContentTransferEncoding FindValue(string value)
        {
            return FindValue<AttachmentContentTransferEncoding>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator AttachmentContentTransferEncoding(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BehaviorOnMxFailure.
    /// </summary>
    public class BehaviorOnMxFailure : ConstantClass
    {
        /// <summary>
        /// Constant REJECT_MESSAGE for BehaviorOnMxFailure
        /// </summary>
        public static readonly BehaviorOnMxFailure REJECT_MESSAGE = new BehaviorOnMxFailure("REJECT_MESSAGE");

        /// <summary>
        /// Constant USE_DEFAULT_VALUE for BehaviorOnMxFailure
        /// </summary>
        public static readonly BehaviorOnMxFailure USE_DEFAULT_VALUE = new BehaviorOnMxFailure("USE_DEFAULT_VALUE");

        /// <summary>
        /// Constructs a custom BehaviorOnMxFailure for a value not among the defined constants.
        /// </summary>
        public BehaviorOnMxFailure(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BehaviorOnMxFailure FindValue(string value)
        {
            return FindValue<BehaviorOnMxFailure>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BehaviorOnMxFailure(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BounceType.
    /// </summary>
    public class BounceType : ConstantClass
    {
        /// <summary>
        /// Constant PERMANENT for BounceType
        /// </summary>
        public static readonly BounceType PERMANENT = new BounceType("PERMANENT");

        /// <summary>
        /// Constant TRANSIENT for BounceType
        /// </summary>
        public static readonly BounceType TRANSIENT = new BounceType("TRANSIENT");

        /// <summary>
        /// Constant UNDETERMINED for BounceType
        /// </summary>
        public static readonly BounceType UNDETERMINED = new BounceType("UNDETERMINED");

        /// <summary>
        /// Constructs a custom BounceType for a value not among the defined constants.
        /// </summary>
        public BounceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BounceType FindValue(string value)
        {
            return FindValue<BounceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BounceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type BulkEmailStatus.
    /// </summary>
    public class BulkEmailStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACCOUNT_DAILY_QUOTA_EXCEEDED for BulkEmailStatus
        /// </summary>
        public static readonly BulkEmailStatus ACCOUNT_DAILY_QUOTA_EXCEEDED = new BulkEmailStatus("ACCOUNT_DAILY_QUOTA_EXCEEDED");

        /// <summary>
        /// Constant ACCOUNT_SENDING_PAUSED for BulkEmailStatus
        /// </summary>
        public static readonly BulkEmailStatus ACCOUNT_SENDING_PAUSED = new BulkEmailStatus("ACCOUNT_SENDING_PAUSED");

        /// <summary>
        /// Constant ACCOUNT_SUSPENDED for BulkEmailStatus
        /// </summary>
        public static readonly BulkEmailStatus ACCOUNT_SUSPENDED = new BulkEmailStatus("ACCOUNT_SUSPENDED");

        /// <summary>
        /// Constant ACCOUNT_THROTTLED for BulkEmailStatus
        /// </summary>
        public static readonly BulkEmailStatus ACCOUNT_THROTTLED = new BulkEmailStatus("ACCOUNT_THROTTLED");

        /// <summary>
        /// Constant CONFIGURATION_SET_NOT_FOUND for BulkEmailStatus
        /// </summary>
        public static readonly BulkEmailStatus CONFIGURATION_SET_NOT_FOUND = new BulkEmailStatus("CONFIGURATION_SET_NOT_FOUND");

        /// <summary>
        /// Constant CONFIGURATION_SET_SENDING_PAUSED for BulkEmailStatus
        /// </summary>
        public static readonly BulkEmailStatus CONFIGURATION_SET_SENDING_PAUSED = new BulkEmailStatus("CONFIGURATION_SET_SENDING_PAUSED");

        /// <summary>
        /// Constant FAILED for BulkEmailStatus
        /// </summary>
        public static readonly BulkEmailStatus FAILED = new BulkEmailStatus("FAILED");

        /// <summary>
        /// Constant INVALID_PARAMETER for BulkEmailStatus
        /// </summary>
        public static readonly BulkEmailStatus INVALID_PARAMETER = new BulkEmailStatus("INVALID_PARAMETER");

        /// <summary>
        /// Constant INVALID_SENDING_POOL_NAME for BulkEmailStatus
        /// </summary>
        public static readonly BulkEmailStatus INVALID_SENDING_POOL_NAME = new BulkEmailStatus("INVALID_SENDING_POOL_NAME");

        /// <summary>
        /// Constant MAIL_FROM_DOMAIN_NOT_VERIFIED for BulkEmailStatus
        /// </summary>
        public static readonly BulkEmailStatus MAIL_FROM_DOMAIN_NOT_VERIFIED = new BulkEmailStatus("MAIL_FROM_DOMAIN_NOT_VERIFIED");

        /// <summary>
        /// Constant MESSAGE_REJECTED for BulkEmailStatus
        /// </summary>
        public static readonly BulkEmailStatus MESSAGE_REJECTED = new BulkEmailStatus("MESSAGE_REJECTED");

        /// <summary>
        /// Constant SUCCESS for BulkEmailStatus
        /// </summary>
        public static readonly BulkEmailStatus SUCCESS = new BulkEmailStatus("SUCCESS");

        /// <summary>
        /// Constant TEMPLATE_NOT_FOUND for BulkEmailStatus
        /// </summary>
        public static readonly BulkEmailStatus TEMPLATE_NOT_FOUND = new BulkEmailStatus("TEMPLATE_NOT_FOUND");

        /// <summary>
        /// Constant TRANSIENT_FAILURE for BulkEmailStatus
        /// </summary>
        public static readonly BulkEmailStatus TRANSIENT_FAILURE = new BulkEmailStatus("TRANSIENT_FAILURE");

        /// <summary>
        /// Constructs a custom BulkEmailStatus for a value not among the defined constants.
        /// </summary>
        public BulkEmailStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static BulkEmailStatus FindValue(string value)
        {
            return FindValue<BulkEmailStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator BulkEmailStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ConfigurationSetFilterKey.
    /// </summary>
    public class ConfigurationSetFilterKey : ConstantClass
    {
        /// <summary>
        /// Constant CONFIGURATION_SET_NAME_CONTAINS for ConfigurationSetFilterKey
        /// </summary>
        public static readonly ConfigurationSetFilterKey CONFIGURATION_SET_NAME_CONTAINS = new ConfigurationSetFilterKey("CONFIGURATION_SET_NAME_CONTAINS");

        /// <summary>
        /// Constructs a custom ConfigurationSetFilterKey for a value not among the defined constants.
        /// </summary>
        public ConfigurationSetFilterKey(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ConfigurationSetFilterKey FindValue(string value)
        {
            return FindValue<ConfigurationSetFilterKey>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ConfigurationSetFilterKey(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContactAttributeBooleanOperator.
    /// </summary>
    public class ContactAttributeBooleanOperator : ConstantClass
    {
        /// <summary>
        /// Constant IS_FALSE for ContactAttributeBooleanOperator
        /// </summary>
        public static readonly ContactAttributeBooleanOperator IS_FALSE = new ContactAttributeBooleanOperator("IS_FALSE");

        /// <summary>
        /// Constant IS_TRUE for ContactAttributeBooleanOperator
        /// </summary>
        public static readonly ContactAttributeBooleanOperator IS_TRUE = new ContactAttributeBooleanOperator("IS_TRUE");

        /// <summary>
        /// Constructs a custom ContactAttributeBooleanOperator for a value not among the defined constants.
        /// </summary>
        public ContactAttributeBooleanOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContactAttributeBooleanOperator FindValue(string value)
        {
            return FindValue<ContactAttributeBooleanOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContactAttributeBooleanOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContactAttributeDateOperator.
    /// </summary>
    public class ContactAttributeDateOperator : ConstantClass
    {
        /// <summary>
        /// Constant AFTER for ContactAttributeDateOperator
        /// </summary>
        public static readonly ContactAttributeDateOperator AFTER = new ContactAttributeDateOperator("AFTER");

        /// <summary>
        /// Constant BEFORE for ContactAttributeDateOperator
        /// </summary>
        public static readonly ContactAttributeDateOperator BEFORE = new ContactAttributeDateOperator("BEFORE");

        /// <summary>
        /// Constructs a custom ContactAttributeDateOperator for a value not among the defined constants.
        /// </summary>
        public ContactAttributeDateOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContactAttributeDateOperator FindValue(string value)
        {
            return FindValue<ContactAttributeDateOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContactAttributeDateOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContactAttributeExistenceOperator.
    /// </summary>
    public class ContactAttributeExistenceOperator : ConstantClass
    {
        /// <summary>
        /// Constant EXISTS for ContactAttributeExistenceOperator
        /// </summary>
        public static readonly ContactAttributeExistenceOperator EXISTS = new ContactAttributeExistenceOperator("EXISTS");

        /// <summary>
        /// Constant NOT_EXISTS for ContactAttributeExistenceOperator
        /// </summary>
        public static readonly ContactAttributeExistenceOperator NOT_EXISTS = new ContactAttributeExistenceOperator("NOT_EXISTS");

        /// <summary>
        /// Constructs a custom ContactAttributeExistenceOperator for a value not among the defined constants.
        /// </summary>
        public ContactAttributeExistenceOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContactAttributeExistenceOperator FindValue(string value)
        {
            return FindValue<ContactAttributeExistenceOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContactAttributeExistenceOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContactAttributeLogicalOperator.
    /// </summary>
    public class ContactAttributeLogicalOperator : ConstantClass
    {
        /// <summary>
        /// Constant AND for ContactAttributeLogicalOperator
        /// </summary>
        public static readonly ContactAttributeLogicalOperator AND = new ContactAttributeLogicalOperator("AND");

        /// <summary>
        /// Constant OR for ContactAttributeLogicalOperator
        /// </summary>
        public static readonly ContactAttributeLogicalOperator OR = new ContactAttributeLogicalOperator("OR");

        /// <summary>
        /// Constructs a custom ContactAttributeLogicalOperator for a value not among the defined constants.
        /// </summary>
        public ContactAttributeLogicalOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContactAttributeLogicalOperator FindValue(string value)
        {
            return FindValue<ContactAttributeLogicalOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContactAttributeLogicalOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContactAttributeNumberOperator.
    /// </summary>
    public class ContactAttributeNumberOperator : ConstantClass
    {
        /// <summary>
        /// Constant EQUALS for ContactAttributeNumberOperator
        /// </summary>
        public static readonly ContactAttributeNumberOperator EQUALS = new ContactAttributeNumberOperator("EQUALS");

        /// <summary>
        /// Constant GREATER_THAN for ContactAttributeNumberOperator
        /// </summary>
        public static readonly ContactAttributeNumberOperator GREATER_THAN = new ContactAttributeNumberOperator("GREATER_THAN");

        /// <summary>
        /// Constant GREATER_THAN_OR_EQUAL for ContactAttributeNumberOperator
        /// </summary>
        public static readonly ContactAttributeNumberOperator GREATER_THAN_OR_EQUAL = new ContactAttributeNumberOperator("GREATER_THAN_OR_EQUAL");

        /// <summary>
        /// Constant LESS_THAN for ContactAttributeNumberOperator
        /// </summary>
        public static readonly ContactAttributeNumberOperator LESS_THAN = new ContactAttributeNumberOperator("LESS_THAN");

        /// <summary>
        /// Constant LESS_THAN_OR_EQUAL for ContactAttributeNumberOperator
        /// </summary>
        public static readonly ContactAttributeNumberOperator LESS_THAN_OR_EQUAL = new ContactAttributeNumberOperator("LESS_THAN_OR_EQUAL");

        /// <summary>
        /// Constant NOT_EQUALS for ContactAttributeNumberOperator
        /// </summary>
        public static readonly ContactAttributeNumberOperator NOT_EQUALS = new ContactAttributeNumberOperator("NOT_EQUALS");

        /// <summary>
        /// Constructs a custom ContactAttributeNumberOperator for a value not among the defined constants.
        /// </summary>
        public ContactAttributeNumberOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContactAttributeNumberOperator FindValue(string value)
        {
            return FindValue<ContactAttributeNumberOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContactAttributeNumberOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContactAttributeStringOperator.
    /// </summary>
    public class ContactAttributeStringOperator : ConstantClass
    {
        /// <summary>
        /// Constant CONTAINS for ContactAttributeStringOperator
        /// </summary>
        public static readonly ContactAttributeStringOperator CONTAINS = new ContactAttributeStringOperator("CONTAINS");

        /// <summary>
        /// Constant EQUALS for ContactAttributeStringOperator
        /// </summary>
        public static readonly ContactAttributeStringOperator EQUALS = new ContactAttributeStringOperator("EQUALS");

        /// <summary>
        /// Constant NOT_CONTAINS for ContactAttributeStringOperator
        /// </summary>
        public static readonly ContactAttributeStringOperator NOT_CONTAINS = new ContactAttributeStringOperator("NOT_CONTAINS");

        /// <summary>
        /// Constant NOT_EQUALS for ContactAttributeStringOperator
        /// </summary>
        public static readonly ContactAttributeStringOperator NOT_EQUALS = new ContactAttributeStringOperator("NOT_EQUALS");

        /// <summary>
        /// Constructs a custom ContactAttributeStringOperator for a value not among the defined constants.
        /// </summary>
        public ContactAttributeStringOperator(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContactAttributeStringOperator FindValue(string value)
        {
            return FindValue<ContactAttributeStringOperator>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContactAttributeStringOperator(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContactAttributeType.
    /// </summary>
    public class ContactAttributeType : ConstantClass
    {
        /// <summary>
        /// Constant BOOLEAN for ContactAttributeType
        /// </summary>
        public static readonly ContactAttributeType BOOLEAN = new ContactAttributeType("BOOLEAN");

        /// <summary>
        /// Constant DATE for ContactAttributeType
        /// </summary>
        public static readonly ContactAttributeType DATE = new ContactAttributeType("DATE");

        /// <summary>
        /// Constant NUMBER for ContactAttributeType
        /// </summary>
        public static readonly ContactAttributeType NUMBER = new ContactAttributeType("NUMBER");

        /// <summary>
        /// Constant STRING for ContactAttributeType
        /// </summary>
        public static readonly ContactAttributeType STRING = new ContactAttributeType("STRING");

        /// <summary>
        /// Constructs a custom ContactAttributeType for a value not among the defined constants.
        /// </summary>
        public ContactAttributeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContactAttributeType FindValue(string value)
        {
            return FindValue<ContactAttributeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContactAttributeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContactAttributesSchemaStatus.
    /// </summary>
    public class ContactAttributesSchemaStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ContactAttributesSchemaStatus
        /// </summary>
        public static readonly ContactAttributesSchemaStatus ACTIVE = new ContactAttributesSchemaStatus("ACTIVE");

        /// <summary>
        /// Constant PENDING for ContactAttributesSchemaStatus
        /// </summary>
        public static readonly ContactAttributesSchemaStatus PENDING = new ContactAttributesSchemaStatus("PENDING");

        /// <summary>
        /// Constructs a custom ContactAttributesSchemaStatus for a value not among the defined constants.
        /// </summary>
        public ContactAttributesSchemaStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContactAttributesSchemaStatus FindValue(string value)
        {
            return FindValue<ContactAttributesSchemaStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContactAttributesSchemaStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContactLanguage.
    /// </summary>
    public class ContactLanguage : ConstantClass
    {
        /// <summary>
        /// Constant EN for ContactLanguage
        /// </summary>
        public static readonly ContactLanguage EN = new ContactLanguage("EN");

        /// <summary>
        /// Constant JA for ContactLanguage
        /// </summary>
        public static readonly ContactLanguage JA = new ContactLanguage("JA");

        /// <summary>
        /// Constructs a custom ContactLanguage for a value not among the defined constants.
        /// </summary>
        public ContactLanguage(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContactLanguage FindValue(string value)
        {
            return FindValue<ContactLanguage>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContactLanguage(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ContactListImportAction.
    /// </summary>
    public class ContactListImportAction : ConstantClass
    {
        /// <summary>
        /// Constant DELETE for ContactListImportAction
        /// </summary>
        public static readonly ContactListImportAction DELETE = new ContactListImportAction("DELETE");

        /// <summary>
        /// Constant PUT for ContactListImportAction
        /// </summary>
        public static readonly ContactListImportAction PUT = new ContactListImportAction("PUT");

        /// <summary>
        /// Constructs a custom ContactListImportAction for a value not among the defined constants.
        /// </summary>
        public ContactListImportAction(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ContactListImportAction FindValue(string value)
        {
            return FindValue<ContactListImportAction>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ContactListImportAction(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DataFormat.
    /// </summary>
    public class DataFormat : ConstantClass
    {
        /// <summary>
        /// Constant CSV for DataFormat
        /// </summary>
        public static readonly DataFormat CSV = new DataFormat("CSV");

        /// <summary>
        /// Constant JSON for DataFormat
        /// </summary>
        public static readonly DataFormat JSON = new DataFormat("JSON");

        /// <summary>
        /// Constructs a custom DataFormat for a value not among the defined constants.
        /// </summary>
        public DataFormat(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DataFormat FindValue(string value)
        {
            return FindValue<DataFormat>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DataFormat(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DefaultContactSubscriptionStatus.
    /// </summary>
    public class DefaultContactSubscriptionStatus : ConstantClass
    {
        /// <summary>
        /// Constant INHERIT for DefaultContactSubscriptionStatus
        /// </summary>
        public static readonly DefaultContactSubscriptionStatus INHERIT = new DefaultContactSubscriptionStatus("INHERIT");

        /// <summary>
        /// Constant OPT_OUT for DefaultContactSubscriptionStatus
        /// </summary>
        public static readonly DefaultContactSubscriptionStatus OPT_OUT = new DefaultContactSubscriptionStatus("OPT_OUT");

        /// <summary>
        /// Constructs a custom DefaultContactSubscriptionStatus for a value not among the defined constants.
        /// </summary>
        public DefaultContactSubscriptionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DefaultContactSubscriptionStatus FindValue(string value)
        {
            return FindValue<DefaultContactSubscriptionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DefaultContactSubscriptionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeliverabilityDashboardAccountStatus.
    /// </summary>
    public class DeliverabilityDashboardAccountStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for DeliverabilityDashboardAccountStatus
        /// </summary>
        public static readonly DeliverabilityDashboardAccountStatus ACTIVE = new DeliverabilityDashboardAccountStatus("ACTIVE");

        /// <summary>
        /// Constant DISABLED for DeliverabilityDashboardAccountStatus
        /// </summary>
        public static readonly DeliverabilityDashboardAccountStatus DISABLED = new DeliverabilityDashboardAccountStatus("DISABLED");

        /// <summary>
        /// Constant PENDING_EXPIRATION for DeliverabilityDashboardAccountStatus
        /// </summary>
        public static readonly DeliverabilityDashboardAccountStatus PENDING_EXPIRATION = new DeliverabilityDashboardAccountStatus("PENDING_EXPIRATION");

        /// <summary>
        /// Constructs a custom DeliverabilityDashboardAccountStatus for a value not among the defined constants.
        /// </summary>
        public DeliverabilityDashboardAccountStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeliverabilityDashboardAccountStatus FindValue(string value)
        {
            return FindValue<DeliverabilityDashboardAccountStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeliverabilityDashboardAccountStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeliverabilityTestStatus.
    /// </summary>
    public class DeliverabilityTestStatus : ConstantClass
    {
        /// <summary>
        /// Constant COMPLETED for DeliverabilityTestStatus
        /// </summary>
        public static readonly DeliverabilityTestStatus COMPLETED = new DeliverabilityTestStatus("COMPLETED");

        /// <summary>
        /// Constant IN_PROGRESS for DeliverabilityTestStatus
        /// </summary>
        public static readonly DeliverabilityTestStatus IN_PROGRESS = new DeliverabilityTestStatus("IN_PROGRESS");

        /// <summary>
        /// Constructs a custom DeliverabilityTestStatus for a value not among the defined constants.
        /// </summary>
        public DeliverabilityTestStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeliverabilityTestStatus FindValue(string value)
        {
            return FindValue<DeliverabilityTestStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeliverabilityTestStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DeliveryEventType.
    /// </summary>
    public class DeliveryEventType : ConstantClass
    {
        /// <summary>
        /// Constant COMPLAINT for DeliveryEventType
        /// </summary>
        public static readonly DeliveryEventType COMPLAINT = new DeliveryEventType("COMPLAINT");

        /// <summary>
        /// Constant DELIVERY for DeliveryEventType
        /// </summary>
        public static readonly DeliveryEventType DELIVERY = new DeliveryEventType("DELIVERY");

        /// <summary>
        /// Constant PERMANENT_BOUNCE for DeliveryEventType
        /// </summary>
        public static readonly DeliveryEventType PERMANENT_BOUNCE = new DeliveryEventType("PERMANENT_BOUNCE");

        /// <summary>
        /// Constant SEND for DeliveryEventType
        /// </summary>
        public static readonly DeliveryEventType SEND = new DeliveryEventType("SEND");

        /// <summary>
        /// Constant TRANSIENT_BOUNCE for DeliveryEventType
        /// </summary>
        public static readonly DeliveryEventType TRANSIENT_BOUNCE = new DeliveryEventType("TRANSIENT_BOUNCE");

        /// <summary>
        /// Constant UNDETERMINED_BOUNCE for DeliveryEventType
        /// </summary>
        public static readonly DeliveryEventType UNDETERMINED_BOUNCE = new DeliveryEventType("UNDETERMINED_BOUNCE");

        /// <summary>
        /// Constructs a custom DeliveryEventType for a value not among the defined constants.
        /// </summary>
        public DeliveryEventType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DeliveryEventType FindValue(string value)
        {
            return FindValue<DeliveryEventType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DeliveryEventType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DimensionValueSource.
    /// </summary>
    public class DimensionValueSource : ConstantClass
    {
        /// <summary>
        /// Constant EMAIL_HEADER for DimensionValueSource
        /// </summary>
        public static readonly DimensionValueSource EMAIL_HEADER = new DimensionValueSource("EMAIL_HEADER");

        /// <summary>
        /// Constant LINK_TAG for DimensionValueSource
        /// </summary>
        public static readonly DimensionValueSource LINK_TAG = new DimensionValueSource("LINK_TAG");

        /// <summary>
        /// Constant MESSAGE_TAG for DimensionValueSource
        /// </summary>
        public static readonly DimensionValueSource MESSAGE_TAG = new DimensionValueSource("MESSAGE_TAG");

        /// <summary>
        /// Constructs a custom DimensionValueSource for a value not among the defined constants.
        /// </summary>
        public DimensionValueSource(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DimensionValueSource FindValue(string value)
        {
            return FindValue<DimensionValueSource>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DimensionValueSource(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DkimSigningAttributesOrigin.
    /// </summary>
    public class DkimSigningAttributesOrigin : ConstantClass
    {
        /// <summary>
        /// Constant AWS_SES for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES = new DkimSigningAttributesOrigin("AWS_SES");

        /// <summary>
        /// Constant AWS_SES_AF_SOUTH_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_AF_SOUTH_1 = new DkimSigningAttributesOrigin("AWS_SES_AF_SOUTH_1");

        /// <summary>
        /// Constant AWS_SES_AP_NORTHEAST_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_AP_NORTHEAST_1 = new DkimSigningAttributesOrigin("AWS_SES_AP_NORTHEAST_1");

        /// <summary>
        /// Constant AWS_SES_AP_NORTHEAST_2 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_AP_NORTHEAST_2 = new DkimSigningAttributesOrigin("AWS_SES_AP_NORTHEAST_2");

        /// <summary>
        /// Constant AWS_SES_AP_NORTHEAST_3 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_AP_NORTHEAST_3 = new DkimSigningAttributesOrigin("AWS_SES_AP_NORTHEAST_3");

        /// <summary>
        /// Constant AWS_SES_AP_SOUTHEAST_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_AP_SOUTHEAST_1 = new DkimSigningAttributesOrigin("AWS_SES_AP_SOUTHEAST_1");

        /// <summary>
        /// Constant AWS_SES_AP_SOUTHEAST_2 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_AP_SOUTHEAST_2 = new DkimSigningAttributesOrigin("AWS_SES_AP_SOUTHEAST_2");

        /// <summary>
        /// Constant AWS_SES_AP_SOUTHEAST_3 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_AP_SOUTHEAST_3 = new DkimSigningAttributesOrigin("AWS_SES_AP_SOUTHEAST_3");

        /// <summary>
        /// Constant AWS_SES_AP_SOUTHEAST_5 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_AP_SOUTHEAST_5 = new DkimSigningAttributesOrigin("AWS_SES_AP_SOUTHEAST_5");

        /// <summary>
        /// Constant AWS_SES_AP_SOUTH_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_AP_SOUTH_1 = new DkimSigningAttributesOrigin("AWS_SES_AP_SOUTH_1");

        /// <summary>
        /// Constant AWS_SES_AP_SOUTH_2 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_AP_SOUTH_2 = new DkimSigningAttributesOrigin("AWS_SES_AP_SOUTH_2");

        /// <summary>
        /// Constant AWS_SES_CA_CENTRAL_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_CA_CENTRAL_1 = new DkimSigningAttributesOrigin("AWS_SES_CA_CENTRAL_1");

        /// <summary>
        /// Constant AWS_SES_CA_WEST_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_CA_WEST_1 = new DkimSigningAttributesOrigin("AWS_SES_CA_WEST_1");

        /// <summary>
        /// Constant AWS_SES_EU_CENTRAL_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_EU_CENTRAL_1 = new DkimSigningAttributesOrigin("AWS_SES_EU_CENTRAL_1");

        /// <summary>
        /// Constant AWS_SES_EU_CENTRAL_2 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_EU_CENTRAL_2 = new DkimSigningAttributesOrigin("AWS_SES_EU_CENTRAL_2");

        /// <summary>
        /// Constant AWS_SES_EU_NORTH_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_EU_NORTH_1 = new DkimSigningAttributesOrigin("AWS_SES_EU_NORTH_1");

        /// <summary>
        /// Constant AWS_SES_EU_SOUTH_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_EU_SOUTH_1 = new DkimSigningAttributesOrigin("AWS_SES_EU_SOUTH_1");

        /// <summary>
        /// Constant AWS_SES_EU_WEST_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_EU_WEST_1 = new DkimSigningAttributesOrigin("AWS_SES_EU_WEST_1");

        /// <summary>
        /// Constant AWS_SES_EU_WEST_2 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_EU_WEST_2 = new DkimSigningAttributesOrigin("AWS_SES_EU_WEST_2");

        /// <summary>
        /// Constant AWS_SES_EU_WEST_3 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_EU_WEST_3 = new DkimSigningAttributesOrigin("AWS_SES_EU_WEST_3");

        /// <summary>
        /// Constant AWS_SES_IL_CENTRAL_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_IL_CENTRAL_1 = new DkimSigningAttributesOrigin("AWS_SES_IL_CENTRAL_1");

        /// <summary>
        /// Constant AWS_SES_ME_CENTRAL_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_ME_CENTRAL_1 = new DkimSigningAttributesOrigin("AWS_SES_ME_CENTRAL_1");

        /// <summary>
        /// Constant AWS_SES_ME_SOUTH_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_ME_SOUTH_1 = new DkimSigningAttributesOrigin("AWS_SES_ME_SOUTH_1");

        /// <summary>
        /// Constant AWS_SES_SA_EAST_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_SA_EAST_1 = new DkimSigningAttributesOrigin("AWS_SES_SA_EAST_1");

        /// <summary>
        /// Constant AWS_SES_US_EAST_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_US_EAST_1 = new DkimSigningAttributesOrigin("AWS_SES_US_EAST_1");

        /// <summary>
        /// Constant AWS_SES_US_EAST_2 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_US_EAST_2 = new DkimSigningAttributesOrigin("AWS_SES_US_EAST_2");

        /// <summary>
        /// Constant AWS_SES_US_GOV_EAST_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_US_GOV_EAST_1 = new DkimSigningAttributesOrigin("AWS_SES_US_GOV_EAST_1");

        /// <summary>
        /// Constant AWS_SES_US_GOV_WEST_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_US_GOV_WEST_1 = new DkimSigningAttributesOrigin("AWS_SES_US_GOV_WEST_1");

        /// <summary>
        /// Constant AWS_SES_US_WEST_1 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_US_WEST_1 = new DkimSigningAttributesOrigin("AWS_SES_US_WEST_1");

        /// <summary>
        /// Constant AWS_SES_US_WEST_2 for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin AWS_SES_US_WEST_2 = new DkimSigningAttributesOrigin("AWS_SES_US_WEST_2");

        /// <summary>
        /// Constant EXTERNAL for DkimSigningAttributesOrigin
        /// </summary>
        public static readonly DkimSigningAttributesOrigin EXTERNAL = new DkimSigningAttributesOrigin("EXTERNAL");

        /// <summary>
        /// Constructs a custom DkimSigningAttributesOrigin for a value not among the defined constants.
        /// </summary>
        public DkimSigningAttributesOrigin(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DkimSigningAttributesOrigin FindValue(string value)
        {
            return FindValue<DkimSigningAttributesOrigin>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DkimSigningAttributesOrigin(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DkimSigningKeyLength.
    /// </summary>
    public class DkimSigningKeyLength : ConstantClass
    {
        /// <summary>
        /// Constant RSA_1024_BIT for DkimSigningKeyLength
        /// </summary>
        public static readonly DkimSigningKeyLength RSA_1024_BIT = new DkimSigningKeyLength("RSA_1024_BIT");

        /// <summary>
        /// Constant RSA_2048_BIT for DkimSigningKeyLength
        /// </summary>
        public static readonly DkimSigningKeyLength RSA_2048_BIT = new DkimSigningKeyLength("RSA_2048_BIT");

        /// <summary>
        /// Constructs a custom DkimSigningKeyLength for a value not among the defined constants.
        /// </summary>
        public DkimSigningKeyLength(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DkimSigningKeyLength FindValue(string value)
        {
            return FindValue<DkimSigningKeyLength>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DkimSigningKeyLength(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DkimStatus.
    /// </summary>
    public class DkimStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for DkimStatus
        /// </summary>
        public static readonly DkimStatus FAILED = new DkimStatus("FAILED");

        /// <summary>
        /// Constant NOT_STARTED for DkimStatus
        /// </summary>
        public static readonly DkimStatus NOT_STARTED = new DkimStatus("NOT_STARTED");

        /// <summary>
        /// Constant PENDING for DkimStatus
        /// </summary>
        public static readonly DkimStatus PENDING = new DkimStatus("PENDING");

        /// <summary>
        /// Constant SUCCESS for DkimStatus
        /// </summary>
        public static readonly DkimStatus SUCCESS = new DkimStatus("SUCCESS");

        /// <summary>
        /// Constant TEMPORARY_FAILURE for DkimStatus
        /// </summary>
        public static readonly DkimStatus TEMPORARY_FAILURE = new DkimStatus("TEMPORARY_FAILURE");

        /// <summary>
        /// Constructs a custom DkimStatus for a value not among the defined constants.
        /// </summary>
        public DkimStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DkimStatus FindValue(string value)
        {
            return FindValue<DkimStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DkimStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DnsSetupRecordsOutcome.
    /// </summary>
    public class DnsSetupRecordsOutcome : ConstantClass
    {
        /// <summary>
        /// Constant INCLUDED for DnsSetupRecordsOutcome
        /// </summary>
        public static readonly DnsSetupRecordsOutcome INCLUDED = new DnsSetupRecordsOutcome("INCLUDED");

        /// <summary>
        /// Constant SKIPPED for DnsSetupRecordsOutcome
        /// </summary>
        public static readonly DnsSetupRecordsOutcome SKIPPED = new DnsSetupRecordsOutcome("SKIPPED");

        /// <summary>
        /// Constructs a custom DnsSetupRecordsOutcome for a value not among the defined constants.
        /// </summary>
        public DnsSetupRecordsOutcome(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DnsSetupRecordsOutcome FindValue(string value)
        {
            return FindValue<DnsSetupRecordsOutcome>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DnsSetupRecordsOutcome(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type DnsSetupSkipReason.
    /// </summary>
    public class DnsSetupSkipReason : ConstantClass
    {
        /// <summary>
        /// Constant CONFLICT for DnsSetupSkipReason
        /// </summary>
        public static readonly DnsSetupSkipReason CONFLICT = new DnsSetupSkipReason("CONFLICT");

        /// <summary>
        /// Constant EXISTING_RECORD for DnsSetupSkipReason
        /// </summary>
        public static readonly DnsSetupSkipReason EXISTING_RECORD = new DnsSetupSkipReason("EXISTING_RECORD");

        /// <summary>
        /// Constant EXTERNAL_KEY for DnsSetupSkipReason
        /// </summary>
        public static readonly DnsSetupSkipReason EXTERNAL_KEY = new DnsSetupSkipReason("EXTERNAL_KEY");

        /// <summary>
        /// Constant NOT_CONFIGURED for DnsSetupSkipReason
        /// </summary>
        public static readonly DnsSetupSkipReason NOT_CONFIGURED = new DnsSetupSkipReason("NOT_CONFIGURED");

        /// <summary>
        /// Constructs a custom DnsSetupSkipReason for a value not among the defined constants.
        /// </summary>
        public DnsSetupSkipReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static DnsSetupSkipReason FindValue(string value)
        {
            return FindValue<DnsSetupSkipReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator DnsSetupSkipReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EmailAddressInsightsConfidenceVerdict.
    /// </summary>
    public class EmailAddressInsightsConfidenceVerdict : ConstantClass
    {
        /// <summary>
        /// Constant HIGH for EmailAddressInsightsConfidenceVerdict
        /// </summary>
        public static readonly EmailAddressInsightsConfidenceVerdict HIGH = new EmailAddressInsightsConfidenceVerdict("HIGH");

        /// <summary>
        /// Constant LOW for EmailAddressInsightsConfidenceVerdict
        /// </summary>
        public static readonly EmailAddressInsightsConfidenceVerdict LOW = new EmailAddressInsightsConfidenceVerdict("LOW");

        /// <summary>
        /// Constant MEDIUM for EmailAddressInsightsConfidenceVerdict
        /// </summary>
        public static readonly EmailAddressInsightsConfidenceVerdict MEDIUM = new EmailAddressInsightsConfidenceVerdict("MEDIUM");

        /// <summary>
        /// Constructs a custom EmailAddressInsightsConfidenceVerdict for a value not among the defined constants.
        /// </summary>
        public EmailAddressInsightsConfidenceVerdict(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EmailAddressInsightsConfidenceVerdict FindValue(string value)
        {
            return FindValue<EmailAddressInsightsConfidenceVerdict>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EmailAddressInsightsConfidenceVerdict(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EmailAddressValidationConfidenceVerdictThreshold.
    /// </summary>
    public class EmailAddressValidationConfidenceVerdictThreshold : ConstantClass
    {
        /// <summary>
        /// Constant HIGH for EmailAddressValidationConfidenceVerdictThreshold
        /// </summary>
        public static readonly EmailAddressValidationConfidenceVerdictThreshold HIGH = new EmailAddressValidationConfidenceVerdictThreshold("HIGH");

        /// <summary>
        /// Constant MANAGED for EmailAddressValidationConfidenceVerdictThreshold
        /// </summary>
        public static readonly EmailAddressValidationConfidenceVerdictThreshold MANAGED = new EmailAddressValidationConfidenceVerdictThreshold("MANAGED");

        /// <summary>
        /// Constant MEDIUM for EmailAddressValidationConfidenceVerdictThreshold
        /// </summary>
        public static readonly EmailAddressValidationConfidenceVerdictThreshold MEDIUM = new EmailAddressValidationConfidenceVerdictThreshold("MEDIUM");

        /// <summary>
        /// Constructs a custom EmailAddressValidationConfidenceVerdictThreshold for a value not among the defined constants.
        /// </summary>
        public EmailAddressValidationConfidenceVerdictThreshold(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EmailAddressValidationConfidenceVerdictThreshold FindValue(string value)
        {
            return FindValue<EmailAddressValidationConfidenceVerdictThreshold>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EmailAddressValidationConfidenceVerdictThreshold(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EngagementEventType.
    /// </summary>
    public class EngagementEventType : ConstantClass
    {
        /// <summary>
        /// Constant CLICK for EngagementEventType
        /// </summary>
        public static readonly EngagementEventType CLICK = new EngagementEventType("CLICK");

        /// <summary>
        /// Constant OPEN for EngagementEventType
        /// </summary>
        public static readonly EngagementEventType OPEN = new EngagementEventType("OPEN");

        /// <summary>
        /// Constructs a custom EngagementEventType for a value not among the defined constants.
        /// </summary>
        public EngagementEventType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EngagementEventType FindValue(string value)
        {
            return FindValue<EngagementEventType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EngagementEventType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type EventType.
    /// </summary>
    public class EventType : ConstantClass
    {
        /// <summary>
        /// Constant BOUNCE for EventType
        /// </summary>
        public static readonly EventType BOUNCE = new EventType("BOUNCE");

        /// <summary>
        /// Constant CLICK for EventType
        /// </summary>
        public static readonly EventType CLICK = new EventType("CLICK");

        /// <summary>
        /// Constant COMPLAINT for EventType
        /// </summary>
        public static readonly EventType COMPLAINT = new EventType("COMPLAINT");

        /// <summary>
        /// Constant DELIVERY for EventType
        /// </summary>
        public static readonly EventType DELIVERY = new EventType("DELIVERY");

        /// <summary>
        /// Constant DELIVERY_DELAY for EventType
        /// </summary>
        public static readonly EventType DELIVERY_DELAY = new EventType("DELIVERY_DELAY");

        /// <summary>
        /// Constant OPEN for EventType
        /// </summary>
        public static readonly EventType OPEN = new EventType("OPEN");

        /// <summary>
        /// Constant REJECT for EventType
        /// </summary>
        public static readonly EventType REJECT = new EventType("REJECT");

        /// <summary>
        /// Constant RENDERING_FAILURE for EventType
        /// </summary>
        public static readonly EventType RENDERING_FAILURE = new EventType("RENDERING_FAILURE");

        /// <summary>
        /// Constant SEND for EventType
        /// </summary>
        public static readonly EventType SEND = new EventType("SEND");

        /// <summary>
        /// Constant SUBSCRIPTION for EventType
        /// </summary>
        public static readonly EventType SUBSCRIPTION = new EventType("SUBSCRIPTION");

        /// <summary>
        /// Constructs a custom EventType for a value not among the defined constants.
        /// </summary>
        public EventType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static EventType FindValue(string value)
        {
            return FindValue<EventType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator EventType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ExportSourceType.
    /// </summary>
    public class ExportSourceType : ConstantClass
    {
        /// <summary>
        /// Constant MESSAGE_INSIGHTS for ExportSourceType
        /// </summary>
        public static readonly ExportSourceType MESSAGE_INSIGHTS = new ExportSourceType("MESSAGE_INSIGHTS");

        /// <summary>
        /// Constant METRICS_DATA for ExportSourceType
        /// </summary>
        public static readonly ExportSourceType METRICS_DATA = new ExportSourceType("METRICS_DATA");

        /// <summary>
        /// Constructs a custom ExportSourceType for a value not among the defined constants.
        /// </summary>
        public ExportSourceType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ExportSourceType FindValue(string value)
        {
            return FindValue<ExportSourceType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ExportSourceType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type FeatureStatus.
    /// </summary>
    public class FeatureStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for FeatureStatus
        /// </summary>
        public static readonly FeatureStatus DISABLED = new FeatureStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for FeatureStatus
        /// </summary>
        public static readonly FeatureStatus ENABLED = new FeatureStatus("ENABLED");

        /// <summary>
        /// Constructs a custom FeatureStatus for a value not among the defined constants.
        /// </summary>
        public FeatureStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static FeatureStatus FindValue(string value)
        {
            return FindValue<FeatureStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator FeatureStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type HealthStatus.
    /// </summary>
    public class HealthStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for HealthStatus
        /// </summary>
        public static readonly HealthStatus DISABLED = new HealthStatus("DISABLED");

        /// <summary>
        /// Constant HEALTHY for HealthStatus
        /// </summary>
        public static readonly HealthStatus HEALTHY = new HealthStatus("HEALTHY");

        /// <summary>
        /// Constant INFO for HealthStatus
        /// </summary>
        public static readonly HealthStatus INFO = new HealthStatus("INFO");

        /// <summary>
        /// Constant INSUFFICIENT_DATA for HealthStatus
        /// </summary>
        public static readonly HealthStatus INSUFFICIENT_DATA = new HealthStatus("INSUFFICIENT_DATA");

        /// <summary>
        /// Constant WARNING for HealthStatus
        /// </summary>
        public static readonly HealthStatus WARNING = new HealthStatus("WARNING");

        /// <summary>
        /// Constructs a custom HealthStatus for a value not among the defined constants.
        /// </summary>
        public HealthStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static HealthStatus FindValue(string value)
        {
            return FindValue<HealthStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator HealthStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type HealthStatusReason.
    /// </summary>
    public class HealthStatusReason : ConstantClass
    {
        /// <summary>
        /// Constant NOT_APPLICABLE for HealthStatusReason
        /// </summary>
        public static readonly HealthStatusReason NOT_APPLICABLE = new HealthStatusReason("NOT_APPLICABLE");

        /// <summary>
        /// Constant PENDING for HealthStatusReason
        /// </summary>
        public static readonly HealthStatusReason PENDING = new HealthStatusReason("PENDING");

        /// <summary>
        /// Constant PROBATION for HealthStatusReason
        /// </summary>
        public static readonly HealthStatusReason PROBATION = new HealthStatusReason("PROBATION");

        /// <summary>
        /// Constant SHUTDOWN for HealthStatusReason
        /// </summary>
        public static readonly HealthStatusReason SHUTDOWN = new HealthStatusReason("SHUTDOWN");

        /// <summary>
        /// Constant STALE for HealthStatusReason
        /// </summary>
        public static readonly HealthStatusReason STALE = new HealthStatusReason("STALE");

        /// <summary>
        /// Constructs a custom HealthStatusReason for a value not among the defined constants.
        /// </summary>
        public HealthStatusReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static HealthStatusReason FindValue(string value)
        {
            return FindValue<HealthStatusReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator HealthStatusReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type HealthVitalName.
    /// </summary>
    public class HealthVitalName : ConstantClass
    {
        /// <summary>
        /// Constant DELIVERY for HealthVitalName
        /// </summary>
        public static readonly HealthVitalName DELIVERY = new HealthVitalName("DELIVERY");

        /// <summary>
        /// Constant ENGAGEMENT for HealthVitalName
        /// </summary>
        public static readonly HealthVitalName ENGAGEMENT = new HealthVitalName("ENGAGEMENT");

        /// <summary>
        /// Constant READINESS for HealthVitalName
        /// </summary>
        public static readonly HealthVitalName READINESS = new HealthVitalName("READINESS");

        /// <summary>
        /// Constructs a custom HealthVitalName for a value not among the defined constants.
        /// </summary>
        public HealthVitalName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static HealthVitalName FindValue(string value)
        {
            return FindValue<HealthVitalName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator HealthVitalName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type HttpsPolicy.
    /// </summary>
    public class HttpsPolicy : ConstantClass
    {
        /// <summary>
        /// Constant OPTIONAL for HttpsPolicy
        /// </summary>
        public static readonly HttpsPolicy OPTIONAL = new HttpsPolicy("OPTIONAL");

        /// <summary>
        /// Constant REQUIRE for HttpsPolicy
        /// </summary>
        public static readonly HttpsPolicy REQUIRE = new HttpsPolicy("REQUIRE");

        /// <summary>
        /// Constant REQUIRE_OPEN_ONLY for HttpsPolicy
        /// </summary>
        public static readonly HttpsPolicy REQUIRE_OPEN_ONLY = new HttpsPolicy("REQUIRE_OPEN_ONLY");

        /// <summary>
        /// Constructs a custom HttpsPolicy for a value not among the defined constants.
        /// </summary>
        public HttpsPolicy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static HttpsPolicy FindValue(string value)
        {
            return FindValue<HttpsPolicy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator HttpsPolicy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IdentityCertificateStatus.
    /// </summary>
    public class IdentityCertificateStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for IdentityCertificateStatus
        /// </summary>
        public static readonly IdentityCertificateStatus ACTIVE = new IdentityCertificateStatus("ACTIVE");

        /// <summary>
        /// Constant DEPROVISIONING for IdentityCertificateStatus
        /// </summary>
        public static readonly IdentityCertificateStatus DEPROVISIONING = new IdentityCertificateStatus("DEPROVISIONING");

        /// <summary>
        /// Constant FAILED for IdentityCertificateStatus
        /// </summary>
        public static readonly IdentityCertificateStatus FAILED = new IdentityCertificateStatus("FAILED");

        /// <summary>
        /// Constant INACTIVE for IdentityCertificateStatus
        /// </summary>
        public static readonly IdentityCertificateStatus INACTIVE = new IdentityCertificateStatus("INACTIVE");

        /// <summary>
        /// Constant PROVISIONING for IdentityCertificateStatus
        /// </summary>
        public static readonly IdentityCertificateStatus PROVISIONING = new IdentityCertificateStatus("PROVISIONING");

        /// <summary>
        /// Constructs a custom IdentityCertificateStatus for a value not among the defined constants.
        /// </summary>
        public IdentityCertificateStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IdentityCertificateStatus FindValue(string value)
        {
            return FindValue<IdentityCertificateStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IdentityCertificateStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IdentityFilterKey.
    /// </summary>
    public class IdentityFilterKey : ConstantClass
    {
        /// <summary>
        /// Constant IDENTITY_NAME_CONTAINS for IdentityFilterKey
        /// </summary>
        public static readonly IdentityFilterKey IDENTITY_NAME_CONTAINS = new IdentityFilterKey("IDENTITY_NAME_CONTAINS");

        /// <summary>
        /// Constant IDENTITY_TYPE for IdentityFilterKey
        /// </summary>
        public static readonly IdentityFilterKey IDENTITY_TYPE = new IdentityFilterKey("IDENTITY_TYPE");

        /// <summary>
        /// Constant VERIFICATION_STATUS for IdentityFilterKey
        /// </summary>
        public static readonly IdentityFilterKey VERIFICATION_STATUS = new IdentityFilterKey("VERIFICATION_STATUS");

        /// <summary>
        /// Constructs a custom IdentityFilterKey for a value not among the defined constants.
        /// </summary>
        public IdentityFilterKey(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IdentityFilterKey FindValue(string value)
        {
            return FindValue<IdentityFilterKey>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IdentityFilterKey(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type IdentityType.
    /// </summary>
    public class IdentityType : ConstantClass
    {
        /// <summary>
        /// Constant DOMAIN for IdentityType
        /// </summary>
        public static readonly IdentityType DOMAIN = new IdentityType("DOMAIN");

        /// <summary>
        /// Constant EMAIL_ADDRESS for IdentityType
        /// </summary>
        public static readonly IdentityType EMAIL_ADDRESS = new IdentityType("EMAIL_ADDRESS");

        /// <summary>
        /// Constant MANAGED_DOMAIN for IdentityType
        /// </summary>
        public static readonly IdentityType MANAGED_DOMAIN = new IdentityType("MANAGED_DOMAIN");

        /// <summary>
        /// Constructs a custom IdentityType for a value not among the defined constants.
        /// </summary>
        public IdentityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static IdentityType FindValue(string value)
        {
            return FindValue<IdentityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator IdentityType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ImportDestinationType.
    /// </summary>
    public class ImportDestinationType : ConstantClass
    {
        /// <summary>
        /// Constant CONTACT_LIST for ImportDestinationType
        /// </summary>
        public static readonly ImportDestinationType CONTACT_LIST = new ImportDestinationType("CONTACT_LIST");

        /// <summary>
        /// Constant SUPPRESSION_LIST for ImportDestinationType
        /// </summary>
        public static readonly ImportDestinationType SUPPRESSION_LIST = new ImportDestinationType("SUPPRESSION_LIST");

        /// <summary>
        /// Constructs a custom ImportDestinationType for a value not among the defined constants.
        /// </summary>
        public ImportDestinationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ImportDestinationType FindValue(string value)
        {
            return FindValue<ImportDestinationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ImportDestinationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type JobStatus.
    /// </summary>
    public class JobStatus : ConstantClass
    {
        /// <summary>
        /// Constant CANCELLED for JobStatus
        /// </summary>
        public static readonly JobStatus CANCELLED = new JobStatus("CANCELLED");

        /// <summary>
        /// Constant COMPLETED for JobStatus
        /// </summary>
        public static readonly JobStatus COMPLETED = new JobStatus("COMPLETED");

        /// <summary>
        /// Constant CREATED for JobStatus
        /// </summary>
        public static readonly JobStatus CREATED = new JobStatus("CREATED");

        /// <summary>
        /// Constant FAILED for JobStatus
        /// </summary>
        public static readonly JobStatus FAILED = new JobStatus("FAILED");

        /// <summary>
        /// Constant PROCESSING for JobStatus
        /// </summary>
        public static readonly JobStatus PROCESSING = new JobStatus("PROCESSING");

        /// <summary>
        /// Constructs a custom JobStatus for a value not among the defined constants.
        /// </summary>
        public JobStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static JobStatus FindValue(string value)
        {
            return FindValue<JobStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator JobStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ListRecommendationsFilterKey.
    /// </summary>
    public class ListRecommendationsFilterKey : ConstantClass
    {
        /// <summary>
        /// Constant IMPACT for ListRecommendationsFilterKey
        /// </summary>
        public static readonly ListRecommendationsFilterKey IMPACT = new ListRecommendationsFilterKey("IMPACT");

        /// <summary>
        /// Constant RESOURCE_ARN for ListRecommendationsFilterKey
        /// </summary>
        public static readonly ListRecommendationsFilterKey RESOURCE_ARN = new ListRecommendationsFilterKey("RESOURCE_ARN");

        /// <summary>
        /// Constant STATUS for ListRecommendationsFilterKey
        /// </summary>
        public static readonly ListRecommendationsFilterKey STATUS = new ListRecommendationsFilterKey("STATUS");

        /// <summary>
        /// Constant TYPE for ListRecommendationsFilterKey
        /// </summary>
        public static readonly ListRecommendationsFilterKey TYPE = new ListRecommendationsFilterKey("TYPE");

        /// <summary>
        /// Constant VITAL for ListRecommendationsFilterKey
        /// </summary>
        public static readonly ListRecommendationsFilterKey VITAL = new ListRecommendationsFilterKey("VITAL");

        /// <summary>
        /// Constructs a custom ListRecommendationsFilterKey for a value not among the defined constants.
        /// </summary>
        public ListRecommendationsFilterKey(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ListRecommendationsFilterKey FindValue(string value)
        {
            return FindValue<ListRecommendationsFilterKey>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ListRecommendationsFilterKey(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ListTenantResourcesFilterKey.
    /// </summary>
    public class ListTenantResourcesFilterKey : ConstantClass
    {
        /// <summary>
        /// Constant RESOURCE_TYPE for ListTenantResourcesFilterKey
        /// </summary>
        public static readonly ListTenantResourcesFilterKey RESOURCE_TYPE = new ListTenantResourcesFilterKey("RESOURCE_TYPE");

        /// <summary>
        /// Constructs a custom ListTenantResourcesFilterKey for a value not among the defined constants.
        /// </summary>
        public ListTenantResourcesFilterKey(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ListTenantResourcesFilterKey FindValue(string value)
        {
            return FindValue<ListTenantResourcesFilterKey>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ListTenantResourcesFilterKey(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ListTenantsFilterKey.
    /// </summary>
    public class ListTenantsFilterKey : ConstantClass
    {
        /// <summary>
        /// Constant SENDING_STATUS for ListTenantsFilterKey
        /// </summary>
        public static readonly ListTenantsFilterKey SENDING_STATUS = new ListTenantsFilterKey("SENDING_STATUS");

        /// <summary>
        /// Constant TENANT_NAME_CONTAINS for ListTenantsFilterKey
        /// </summary>
        public static readonly ListTenantsFilterKey TENANT_NAME_CONTAINS = new ListTenantsFilterKey("TENANT_NAME_CONTAINS");

        /// <summary>
        /// Constructs a custom ListTenantsFilterKey for a value not among the defined constants.
        /// </summary>
        public ListTenantsFilterKey(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ListTenantsFilterKey FindValue(string value)
        {
            return FindValue<ListTenantsFilterKey>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ListTenantsFilterKey(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MailFromDomainStatus.
    /// </summary>
    public class MailFromDomainStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for MailFromDomainStatus
        /// </summary>
        public static readonly MailFromDomainStatus FAILED = new MailFromDomainStatus("FAILED");

        /// <summary>
        /// Constant PENDING for MailFromDomainStatus
        /// </summary>
        public static readonly MailFromDomainStatus PENDING = new MailFromDomainStatus("PENDING");

        /// <summary>
        /// Constant SUCCESS for MailFromDomainStatus
        /// </summary>
        public static readonly MailFromDomainStatus SUCCESS = new MailFromDomainStatus("SUCCESS");

        /// <summary>
        /// Constant TEMPORARY_FAILURE for MailFromDomainStatus
        /// </summary>
        public static readonly MailFromDomainStatus TEMPORARY_FAILURE = new MailFromDomainStatus("TEMPORARY_FAILURE");

        /// <summary>
        /// Constructs a custom MailFromDomainStatus for a value not among the defined constants.
        /// </summary>
        public MailFromDomainStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MailFromDomainStatus FindValue(string value)
        {
            return FindValue<MailFromDomainStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MailFromDomainStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MailType.
    /// </summary>
    public class MailType : ConstantClass
    {
        /// <summary>
        /// Constant MARKETING for MailType
        /// </summary>
        public static readonly MailType MARKETING = new MailType("MARKETING");

        /// <summary>
        /// Constant TRANSACTIONAL for MailType
        /// </summary>
        public static readonly MailType TRANSACTIONAL = new MailType("TRANSACTIONAL");

        /// <summary>
        /// Constructs a custom MailType for a value not among the defined constants.
        /// </summary>
        public MailType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MailType FindValue(string value)
        {
            return FindValue<MailType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MailType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type Metric.
    /// </summary>
    public class Metric : ConstantClass
    {
        /// <summary>
        /// Constant CLICK for Metric
        /// </summary>
        public static readonly Metric CLICK = new Metric("CLICK");

        /// <summary>
        /// Constant COMPLAINT for Metric
        /// </summary>
        public static readonly Metric COMPLAINT = new Metric("COMPLAINT");

        /// <summary>
        /// Constant DELIVERY for Metric
        /// </summary>
        public static readonly Metric DELIVERY = new Metric("DELIVERY");

        /// <summary>
        /// Constant DELIVERY_CLICK for Metric
        /// </summary>
        public static readonly Metric DELIVERY_CLICK = new Metric("DELIVERY_CLICK");

        /// <summary>
        /// Constant DELIVERY_COMPLAINT for Metric
        /// </summary>
        public static readonly Metric DELIVERY_COMPLAINT = new Metric("DELIVERY_COMPLAINT");

        /// <summary>
        /// Constant DELIVERY_OPEN for Metric
        /// </summary>
        public static readonly Metric DELIVERY_OPEN = new Metric("DELIVERY_OPEN");

        /// <summary>
        /// Constant OPEN for Metric
        /// </summary>
        public static readonly Metric OPEN = new Metric("OPEN");

        /// <summary>
        /// Constant PERMANENT_BOUNCE for Metric
        /// </summary>
        public static readonly Metric PERMANENT_BOUNCE = new Metric("PERMANENT_BOUNCE");

        /// <summary>
        /// Constant SEND for Metric
        /// </summary>
        public static readonly Metric SEND = new Metric("SEND");

        /// <summary>
        /// Constant TRANSIENT_BOUNCE for Metric
        /// </summary>
        public static readonly Metric TRANSIENT_BOUNCE = new Metric("TRANSIENT_BOUNCE");

        /// <summary>
        /// Constructs a custom Metric for a value not among the defined constants.
        /// </summary>
        public Metric(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Metric FindValue(string value)
        {
            return FindValue<Metric>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Metric(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MetricAggregation.
    /// </summary>
    public class MetricAggregation : ConstantClass
    {
        /// <summary>
        /// Constant RATE for MetricAggregation
        /// </summary>
        public static readonly MetricAggregation RATE = new MetricAggregation("RATE");

        /// <summary>
        /// Constant VOLUME for MetricAggregation
        /// </summary>
        public static readonly MetricAggregation VOLUME = new MetricAggregation("VOLUME");

        /// <summary>
        /// Constructs a custom MetricAggregation for a value not among the defined constants.
        /// </summary>
        public MetricAggregation(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MetricAggregation FindValue(string value)
        {
            return FindValue<MetricAggregation>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MetricAggregation(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MetricDimensionName.
    /// </summary>
    public class MetricDimensionName : ConstantClass
    {
        /// <summary>
        /// Constant CONFIGURATION_SET for MetricDimensionName
        /// </summary>
        public static readonly MetricDimensionName CONFIGURATION_SET = new MetricDimensionName("CONFIGURATION_SET");

        /// <summary>
        /// Constant EMAIL_IDENTITY for MetricDimensionName
        /// </summary>
        public static readonly MetricDimensionName EMAIL_IDENTITY = new MetricDimensionName("EMAIL_IDENTITY");

        /// <summary>
        /// Constant ISP for MetricDimensionName
        /// </summary>
        public static readonly MetricDimensionName ISP = new MetricDimensionName("ISP");

        /// <summary>
        /// Constant TENANT_NAME for MetricDimensionName
        /// </summary>
        public static readonly MetricDimensionName TENANT_NAME = new MetricDimensionName("TENANT_NAME");

        /// <summary>
        /// Constructs a custom MetricDimensionName for a value not among the defined constants.
        /// </summary>
        public MetricDimensionName(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MetricDimensionName FindValue(string value)
        {
            return FindValue<MetricDimensionName>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MetricDimensionName(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type MetricNamespace.
    /// </summary>
    public class MetricNamespace : ConstantClass
    {
        /// <summary>
        /// Constant VDM for MetricNamespace
        /// </summary>
        public static readonly MetricNamespace VDM = new MetricNamespace("VDM");

        /// <summary>
        /// Constructs a custom MetricNamespace for a value not among the defined constants.
        /// </summary>
        public MetricNamespace(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static MetricNamespace FindValue(string value)
        {
            return FindValue<MetricNamespace>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator MetricNamespace(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PricingPlan.
    /// </summary>
    public class PricingPlan : ConstantClass
    {
        /// <summary>
        /// Constant ENTERPRISE for PricingPlan
        /// </summary>
        public static readonly PricingPlan ENTERPRISE = new PricingPlan("ENTERPRISE");

        /// <summary>
        /// Constant ESSENTIALS for PricingPlan
        /// </summary>
        public static readonly PricingPlan ESSENTIALS = new PricingPlan("ESSENTIALS");

        /// <summary>
        /// Constant NONE for PricingPlan
        /// </summary>
        public static readonly PricingPlan NONE = new PricingPlan("NONE");

        /// <summary>
        /// Constant PRO for PricingPlan
        /// </summary>
        public static readonly PricingPlan PRO = new PricingPlan("PRO");

        /// <summary>
        /// Constructs a custom PricingPlan for a value not among the defined constants.
        /// </summary>
        public PricingPlan(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PricingPlan FindValue(string value)
        {
            return FindValue<PricingPlan>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PricingPlan(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type QueryErrorCode.
    /// </summary>
    public class QueryErrorCode : ConstantClass
    {
        /// <summary>
        /// Constant ACCESS_DENIED for QueryErrorCode
        /// </summary>
        public static readonly QueryErrorCode ACCESS_DENIED = new QueryErrorCode("ACCESS_DENIED");

        /// <summary>
        /// Constant INTERNAL_FAILURE for QueryErrorCode
        /// </summary>
        public static readonly QueryErrorCode INTERNAL_FAILURE = new QueryErrorCode("INTERNAL_FAILURE");

        /// <summary>
        /// Constructs a custom QueryErrorCode for a value not among the defined constants.
        /// </summary>
        public QueryErrorCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static QueryErrorCode FindValue(string value)
        {
            return FindValue<QueryErrorCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator QueryErrorCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationActionMode.
    /// </summary>
    public class RecommendationActionMode : ConstantClass
    {
        /// <summary>
        /// Constant AUTO for RecommendationActionMode
        /// </summary>
        public static readonly RecommendationActionMode AUTO = new RecommendationActionMode("AUTO");

        /// <summary>
        /// Constant MANUAL for RecommendationActionMode
        /// </summary>
        public static readonly RecommendationActionMode MANUAL = new RecommendationActionMode("MANUAL");

        /// <summary>
        /// Constructs a custom RecommendationActionMode for a value not among the defined constants.
        /// </summary>
        public RecommendationActionMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationActionMode FindValue(string value)
        {
            return FindValue<RecommendationActionMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationActionMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationActionReversibility.
    /// </summary>
    public class RecommendationActionReversibility : ConstantClass
    {
        /// <summary>
        /// Constant NOT_REVERSIBLE for RecommendationActionReversibility
        /// </summary>
        public static readonly RecommendationActionReversibility NOT_REVERSIBLE = new RecommendationActionReversibility("NOT_REVERSIBLE");

        /// <summary>
        /// Constant REVERSIBLE for RecommendationActionReversibility
        /// </summary>
        public static readonly RecommendationActionReversibility REVERSIBLE = new RecommendationActionReversibility("REVERSIBLE");

        /// <summary>
        /// Constructs a custom RecommendationActionReversibility for a value not among the defined constants.
        /// </summary>
        public RecommendationActionReversibility(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationActionReversibility FindValue(string value)
        {
            return FindValue<RecommendationActionReversibility>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationActionReversibility(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationActionStatus.
    /// </summary>
    public class RecommendationActionStatus : ConstantClass
    {
        /// <summary>
        /// Constant FAILED for RecommendationActionStatus
        /// </summary>
        public static readonly RecommendationActionStatus FAILED = new RecommendationActionStatus("FAILED");

        /// <summary>
        /// Constant IN_PROGRESS for RecommendationActionStatus
        /// </summary>
        public static readonly RecommendationActionStatus IN_PROGRESS = new RecommendationActionStatus("IN_PROGRESS");

        /// <summary>
        /// Constant PENDING for RecommendationActionStatus
        /// </summary>
        public static readonly RecommendationActionStatus PENDING = new RecommendationActionStatus("PENDING");

        /// <summary>
        /// Constant SUCCESS for RecommendationActionStatus
        /// </summary>
        public static readonly RecommendationActionStatus SUCCESS = new RecommendationActionStatus("SUCCESS");

        /// <summary>
        /// Constructs a custom RecommendationActionStatus for a value not among the defined constants.
        /// </summary>
        public RecommendationActionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationActionStatus FindValue(string value)
        {
            return FindValue<RecommendationActionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationActionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationActionType.
    /// </summary>
    public class RecommendationActionType : ConstantClass
    {
        /// <summary>
        /// Constant CUSTOMER_MANAGED for RecommendationActionType
        /// </summary>
        public static readonly RecommendationActionType CUSTOMER_MANAGED = new RecommendationActionType("CUSTOMER_MANAGED");

        /// <summary>
        /// Constant SES_MANAGED for RecommendationActionType
        /// </summary>
        public static readonly RecommendationActionType SES_MANAGED = new RecommendationActionType("SES_MANAGED");

        /// <summary>
        /// Constructs a custom RecommendationActionType for a value not among the defined constants.
        /// </summary>
        public RecommendationActionType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationActionType FindValue(string value)
        {
            return FindValue<RecommendationActionType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationActionType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationDecision.
    /// </summary>
    public class RecommendationDecision : ConstantClass
    {
        /// <summary>
        /// Constant ACCEPTED for RecommendationDecision
        /// </summary>
        public static readonly RecommendationDecision ACCEPTED = new RecommendationDecision("ACCEPTED");

        /// <summary>
        /// Constant REJECTED for RecommendationDecision
        /// </summary>
        public static readonly RecommendationDecision REJECTED = new RecommendationDecision("REJECTED");

        /// <summary>
        /// Constant REVERTED for RecommendationDecision
        /// </summary>
        public static readonly RecommendationDecision REVERTED = new RecommendationDecision("REVERTED");

        /// <summary>
        /// Constructs a custom RecommendationDecision for a value not among the defined constants.
        /// </summary>
        public RecommendationDecision(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationDecision FindValue(string value)
        {
            return FindValue<RecommendationDecision>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationDecision(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationEventType.
    /// </summary>
    public class RecommendationEventType : ConstantClass
    {
        /// <summary>
        /// Constant ACTION for RecommendationEventType
        /// </summary>
        public static readonly RecommendationEventType ACTION = new RecommendationEventType("ACTION");

        /// <summary>
        /// Constant EVIDENCE for RecommendationEventType
        /// </summary>
        public static readonly RecommendationEventType EVIDENCE = new RecommendationEventType("EVIDENCE");

        /// <summary>
        /// Constant OUTCOME for RecommendationEventType
        /// </summary>
        public static readonly RecommendationEventType OUTCOME = new RecommendationEventType("OUTCOME");

        /// <summary>
        /// Constructs a custom RecommendationEventType for a value not among the defined constants.
        /// </summary>
        public RecommendationEventType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationEventType FindValue(string value)
        {
            return FindValue<RecommendationEventType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationEventType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationImpact.
    /// </summary>
    public class RecommendationImpact : ConstantClass
    {
        /// <summary>
        /// Constant CRITICAL for RecommendationImpact
        /// </summary>
        public static readonly RecommendationImpact CRITICAL = new RecommendationImpact("CRITICAL");

        /// <summary>
        /// Constant HIGH for RecommendationImpact
        /// </summary>
        public static readonly RecommendationImpact HIGH = new RecommendationImpact("HIGH");

        /// <summary>
        /// Constant LOW for RecommendationImpact
        /// </summary>
        public static readonly RecommendationImpact LOW = new RecommendationImpact("LOW");

        /// <summary>
        /// Constant MEDIUM for RecommendationImpact
        /// </summary>
        public static readonly RecommendationImpact MEDIUM = new RecommendationImpact("MEDIUM");

        /// <summary>
        /// Constant NONE for RecommendationImpact
        /// </summary>
        public static readonly RecommendationImpact NONE = new RecommendationImpact("NONE");

        /// <summary>
        /// Constructs a custom RecommendationImpact for a value not among the defined constants.
        /// </summary>
        public RecommendationImpact(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationImpact FindValue(string value)
        {
            return FindValue<RecommendationImpact>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationImpact(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationStatus.
    /// </summary>
    public class RecommendationStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACCEPTED for RecommendationStatus
        /// </summary>
        public static readonly RecommendationStatus ACCEPTED = new RecommendationStatus("ACCEPTED");

        /// <summary>
        /// Constant FIXED for RecommendationStatus
        /// </summary>
        public static readonly RecommendationStatus FIXED = new RecommendationStatus("FIXED");

        /// <summary>
        /// Constant MONITORING for RecommendationStatus
        /// </summary>
        public static readonly RecommendationStatus MONITORING = new RecommendationStatus("MONITORING");

        /// <summary>
        /// Constant OPEN for RecommendationStatus
        /// </summary>
        public static readonly RecommendationStatus OPEN = new RecommendationStatus("OPEN");

        /// <summary>
        /// Constant PENDING_REVIEW for RecommendationStatus
        /// </summary>
        public static readonly RecommendationStatus PENDING_REVIEW = new RecommendationStatus("PENDING_REVIEW");

        /// <summary>
        /// Constant REJECTED for RecommendationStatus
        /// </summary>
        public static readonly RecommendationStatus REJECTED = new RecommendationStatus("REJECTED");

        /// <summary>
        /// Constant REVERTED for RecommendationStatus
        /// </summary>
        public static readonly RecommendationStatus REVERTED = new RecommendationStatus("REVERTED");

        /// <summary>
        /// Constructs a custom RecommendationStatus for a value not among the defined constants.
        /// </summary>
        public RecommendationStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationStatus FindValue(string value)
        {
            return FindValue<RecommendationStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RecommendationType.
    /// </summary>
    public class RecommendationType : ConstantClass
    {
        /// <summary>
        /// Constant BIMI for RecommendationType
        /// </summary>
        public static readonly RecommendationType BIMI = new RecommendationType("BIMI");

        /// <summary>
        /// Constant BOUNCE for RecommendationType
        /// </summary>
        public static readonly RecommendationType BOUNCE = new RecommendationType("BOUNCE");

        /// <summary>
        /// Constant COMPLAINT for RecommendationType
        /// </summary>
        public static readonly RecommendationType COMPLAINT = new RecommendationType("COMPLAINT");

        /// <summary>
        /// Constant DKIM for RecommendationType
        /// </summary>
        public static readonly RecommendationType DKIM = new RecommendationType("DKIM");

        /// <summary>
        /// Constant DMARC for RecommendationType
        /// </summary>
        public static readonly RecommendationType DMARC = new RecommendationType("DMARC");

        /// <summary>
        /// Constant FEEDBACK_3P for RecommendationType
        /// </summary>
        public static readonly RecommendationType FEEDBACK_3P = new RecommendationType("FEEDBACK_3P");

        /// <summary>
        /// Constant IP_LISTING for RecommendationType
        /// </summary>
        public static readonly RecommendationType IP_LISTING = new RecommendationType("IP_LISTING");

        /// <summary>
        /// Constant SPF for RecommendationType
        /// </summary>
        public static readonly RecommendationType SPF = new RecommendationType("SPF");

        /// <summary>
        /// Constructs a custom RecommendationType for a value not among the defined constants.
        /// </summary>
        public RecommendationType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RecommendationType FindValue(string value)
        {
            return FindValue<RecommendationType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RecommendationType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReputationEntityFilterKey.
    /// </summary>
    public class ReputationEntityFilterKey : ConstantClass
    {
        /// <summary>
        /// Constant ENTITY_REFERENCE_PREFIX for ReputationEntityFilterKey
        /// </summary>
        public static readonly ReputationEntityFilterKey ENTITY_REFERENCE_PREFIX = new ReputationEntityFilterKey("ENTITY_REFERENCE_PREFIX");

        /// <summary>
        /// Constant ENTITY_TYPE for ReputationEntityFilterKey
        /// </summary>
        public static readonly ReputationEntityFilterKey ENTITY_TYPE = new ReputationEntityFilterKey("ENTITY_TYPE");

        /// <summary>
        /// Constant REPUTATION_IMPACT for ReputationEntityFilterKey
        /// </summary>
        public static readonly ReputationEntityFilterKey REPUTATION_IMPACT = new ReputationEntityFilterKey("REPUTATION_IMPACT");

        /// <summary>
        /// Constant SENDING_STATUS for ReputationEntityFilterKey
        /// </summary>
        public static readonly ReputationEntityFilterKey SENDING_STATUS = new ReputationEntityFilterKey("SENDING_STATUS");

        /// <summary>
        /// Constructs a custom ReputationEntityFilterKey for a value not among the defined constants.
        /// </summary>
        public ReputationEntityFilterKey(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReputationEntityFilterKey FindValue(string value)
        {
            return FindValue<ReputationEntityFilterKey>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReputationEntityFilterKey(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ReputationEntityType.
    /// </summary>
    public class ReputationEntityType : ConstantClass
    {
        /// <summary>
        /// Constant RESOURCE for ReputationEntityType
        /// </summary>
        public static readonly ReputationEntityType RESOURCE = new ReputationEntityType("RESOURCE");

        /// <summary>
        /// Constructs a custom ReputationEntityType for a value not among the defined constants.
        /// </summary>
        public ReputationEntityType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReputationEntityType FindValue(string value)
        {
            return FindValue<ReputationEntityType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReputationEntityType(string value)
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
        /// Constant CONFIGURATION_SET for ResourceType
        /// </summary>
        public static readonly ResourceType CONFIGURATION_SET = new ResourceType("CONFIGURATION_SET");

        /// <summary>
        /// Constant EMAIL_IDENTITY for ResourceType
        /// </summary>
        public static readonly ResourceType EMAIL_IDENTITY = new ResourceType("EMAIL_IDENTITY");

        /// <summary>
        /// Constant EMAIL_TEMPLATE for ResourceType
        /// </summary>
        public static readonly ResourceType EMAIL_TEMPLATE = new ResourceType("EMAIL_TEMPLATE");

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
    /// Constants used for properties of type ReviewStatus.
    /// </summary>
    public class ReviewStatus : ConstantClass
    {
        /// <summary>
        /// Constant DENIED for ReviewStatus
        /// </summary>
        public static readonly ReviewStatus DENIED = new ReviewStatus("DENIED");

        /// <summary>
        /// Constant FAILED for ReviewStatus
        /// </summary>
        public static readonly ReviewStatus FAILED = new ReviewStatus("FAILED");

        /// <summary>
        /// Constant GRANTED for ReviewStatus
        /// </summary>
        public static readonly ReviewStatus GRANTED = new ReviewStatus("GRANTED");

        /// <summary>
        /// Constant PENDING for ReviewStatus
        /// </summary>
        public static readonly ReviewStatus PENDING = new ReviewStatus("PENDING");

        /// <summary>
        /// Constructs a custom ReviewStatus for a value not among the defined constants.
        /// </summary>
        public ReviewStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ReviewStatus FindValue(string value)
        {
            return FindValue<ReviewStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ReviewStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ScalingMode.
    /// </summary>
    public class ScalingMode : ConstantClass
    {
        /// <summary>
        /// Constant MANAGED for ScalingMode
        /// </summary>
        public static readonly ScalingMode MANAGED = new ScalingMode("MANAGED");

        /// <summary>
        /// Constant STANDARD for ScalingMode
        /// </summary>
        public static readonly ScalingMode STANDARD = new ScalingMode("STANDARD");

        /// <summary>
        /// Constructs a custom ScalingMode for a value not among the defined constants.
        /// </summary>
        public ScalingMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ScalingMode FindValue(string value)
        {
            return FindValue<ScalingMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ScalingMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SendingStatus.
    /// </summary>
    public class SendingStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for SendingStatus
        /// </summary>
        public static readonly SendingStatus DISABLED = new SendingStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for SendingStatus
        /// </summary>
        public static readonly SendingStatus ENABLED = new SendingStatus("ENABLED");

        /// <summary>
        /// Constant REINSTATED for SendingStatus
        /// </summary>
        public static readonly SendingStatus REINSTATED = new SendingStatus("REINSTATED");

        /// <summary>
        /// Constructs a custom SendingStatus for a value not among the defined constants.
        /// </summary>
        public SendingStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SendingStatus FindValue(string value)
        {
            return FindValue<SendingStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SendingStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SharedPoolDeliveryMode.
    /// </summary>
    public class SharedPoolDeliveryMode : ConstantClass
    {
        /// <summary>
        /// Constant ACCOUNT for SharedPoolDeliveryMode
        /// </summary>
        public static readonly SharedPoolDeliveryMode ACCOUNT = new SharedPoolDeliveryMode("ACCOUNT");

        /// <summary>
        /// Constant GLOBAL for SharedPoolDeliveryMode
        /// </summary>
        public static readonly SharedPoolDeliveryMode GLOBAL = new SharedPoolDeliveryMode("GLOBAL");

        /// <summary>
        /// Constant REGIONAL for SharedPoolDeliveryMode
        /// </summary>
        public static readonly SharedPoolDeliveryMode REGIONAL = new SharedPoolDeliveryMode("REGIONAL");

        /// <summary>
        /// Constructs a custom SharedPoolDeliveryMode for a value not among the defined constants.
        /// </summary>
        public SharedPoolDeliveryMode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SharedPoolDeliveryMode FindValue(string value)
        {
            return FindValue<SharedPoolDeliveryMode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SharedPoolDeliveryMode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SignatureFormat.
    /// </summary>
    public class SignatureFormat : ConstantClass
    {
        /// <summary>
        /// Constant DETACHED for SignatureFormat
        /// </summary>
        public static readonly SignatureFormat DETACHED = new SignatureFormat("DETACHED");

        /// <summary>
        /// Constructs a custom SignatureFormat for a value not among the defined constants.
        /// </summary>
        public SignatureFormat(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SignatureFormat FindValue(string value)
        {
            return FindValue<SignatureFormat>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SignatureFormat(string value)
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
    /// Constants used for properties of type Status.
    /// </summary>
    public class Status : ConstantClass
    {
        /// <summary>
        /// Constant CREATING for Status
        /// </summary>
        public static readonly Status CREATING = new Status("CREATING");

        /// <summary>
        /// Constant DELETING for Status
        /// </summary>
        public static readonly Status DELETING = new Status("DELETING");

        /// <summary>
        /// Constant FAILED for Status
        /// </summary>
        public static readonly Status FAILED = new Status("FAILED");

        /// <summary>
        /// Constant READY for Status
        /// </summary>
        public static readonly Status READY = new Status("READY");

        /// <summary>
        /// Constructs a custom Status for a value not among the defined constants.
        /// </summary>
        public Status(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static Status FindValue(string value)
        {
            return FindValue<Status>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator Status(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SubscriptionStatus.
    /// </summary>
    public class SubscriptionStatus : ConstantClass
    {
        /// <summary>
        /// Constant OPT_IN for SubscriptionStatus
        /// </summary>
        public static readonly SubscriptionStatus OPT_IN = new SubscriptionStatus("OPT_IN");

        /// <summary>
        /// Constant OPT_OUT for SubscriptionStatus
        /// </summary>
        public static readonly SubscriptionStatus OPT_OUT = new SubscriptionStatus("OPT_OUT");

        /// <summary>
        /// Constructs a custom SubscriptionStatus for a value not among the defined constants.
        /// </summary>
        public SubscriptionStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SubscriptionStatus FindValue(string value)
        {
            return FindValue<SubscriptionStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SubscriptionStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SuppressionConfidenceVerdictThreshold.
    /// </summary>
    public class SuppressionConfidenceVerdictThreshold : ConstantClass
    {
        /// <summary>
        /// Constant HIGH for SuppressionConfidenceVerdictThreshold
        /// </summary>
        public static readonly SuppressionConfidenceVerdictThreshold HIGH = new SuppressionConfidenceVerdictThreshold("HIGH");

        /// <summary>
        /// Constant MANAGED for SuppressionConfidenceVerdictThreshold
        /// </summary>
        public static readonly SuppressionConfidenceVerdictThreshold MANAGED = new SuppressionConfidenceVerdictThreshold("MANAGED");

        /// <summary>
        /// Constant MEDIUM for SuppressionConfidenceVerdictThreshold
        /// </summary>
        public static readonly SuppressionConfidenceVerdictThreshold MEDIUM = new SuppressionConfidenceVerdictThreshold("MEDIUM");

        /// <summary>
        /// Constructs a custom SuppressionConfidenceVerdictThreshold for a value not among the defined constants.
        /// </summary>
        public SuppressionConfidenceVerdictThreshold(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SuppressionConfidenceVerdictThreshold FindValue(string value)
        {
            return FindValue<SuppressionConfidenceVerdictThreshold>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SuppressionConfidenceVerdictThreshold(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SuppressionListImportAction.
    /// </summary>
    public class SuppressionListImportAction : ConstantClass
    {
        /// <summary>
        /// Constant DELETE for SuppressionListImportAction
        /// </summary>
        public static readonly SuppressionListImportAction DELETE = new SuppressionListImportAction("DELETE");

        /// <summary>
        /// Constant PUT for SuppressionListImportAction
        /// </summary>
        public static readonly SuppressionListImportAction PUT = new SuppressionListImportAction("PUT");

        /// <summary>
        /// Constructs a custom SuppressionListImportAction for a value not among the defined constants.
        /// </summary>
        public SuppressionListImportAction(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SuppressionListImportAction FindValue(string value)
        {
            return FindValue<SuppressionListImportAction>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SuppressionListImportAction(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SuppressionListReason.
    /// </summary>
    public class SuppressionListReason : ConstantClass
    {
        /// <summary>
        /// Constant BOUNCE for SuppressionListReason
        /// </summary>
        public static readonly SuppressionListReason BOUNCE = new SuppressionListReason("BOUNCE");

        /// <summary>
        /// Constant COMPLAINT for SuppressionListReason
        /// </summary>
        public static readonly SuppressionListReason COMPLAINT = new SuppressionListReason("COMPLAINT");

        /// <summary>
        /// Constructs a custom SuppressionListReason for a value not among the defined constants.
        /// </summary>
        public SuppressionListReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SuppressionListReason FindValue(string value)
        {
            return FindValue<SuppressionListReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SuppressionListReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type SuppressionListScope.
    /// </summary>
    public class SuppressionListScope : ConstantClass
    {
        /// <summary>
        /// Constant ACCOUNT for SuppressionListScope
        /// </summary>
        public static readonly SuppressionListScope ACCOUNT = new SuppressionListScope("ACCOUNT");

        /// <summary>
        /// Constant TENANT for SuppressionListScope
        /// </summary>
        public static readonly SuppressionListScope TENANT = new SuppressionListScope("TENANT");

        /// <summary>
        /// Constructs a custom SuppressionListScope for a value not among the defined constants.
        /// </summary>
        public SuppressionListScope(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static SuppressionListScope FindValue(string value)
        {
            return FindValue<SuppressionListScope>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator SuppressionListScope(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type TlsPolicy.
    /// </summary>
    public class TlsPolicy : ConstantClass
    {
        /// <summary>
        /// Constant OPTIONAL for TlsPolicy
        /// </summary>
        public static readonly TlsPolicy OPTIONAL = new TlsPolicy("OPTIONAL");

        /// <summary>
        /// Constant REQUIRE for TlsPolicy
        /// </summary>
        public static readonly TlsPolicy REQUIRE = new TlsPolicy("REQUIRE");

        /// <summary>
        /// Constructs a custom TlsPolicy for a value not among the defined constants.
        /// </summary>
        public TlsPolicy(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static TlsPolicy FindValue(string value)
        {
            return FindValue<TlsPolicy>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator TlsPolicy(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type VerificationError.
    /// </summary>
    public class VerificationError : ConstantClass
    {
        /// <summary>
        /// Constant DNS_SERVER_ERROR for VerificationError
        /// </summary>
        public static readonly VerificationError DNS_SERVER_ERROR = new VerificationError("DNS_SERVER_ERROR");

        /// <summary>
        /// Constant HOST_NOT_FOUND for VerificationError
        /// </summary>
        public static readonly VerificationError HOST_NOT_FOUND = new VerificationError("HOST_NOT_FOUND");

        /// <summary>
        /// Constant INVALID_VALUE for VerificationError
        /// </summary>
        public static readonly VerificationError INVALID_VALUE = new VerificationError("INVALID_VALUE");

        /// <summary>
        /// Constant REPLICATION_ACCESS_DENIED for VerificationError
        /// </summary>
        public static readonly VerificationError REPLICATION_ACCESS_DENIED = new VerificationError("REPLICATION_ACCESS_DENIED");

        /// <summary>
        /// Constant REPLICATION_PRIMARY_BYO_DKIM_NOT_SUPPORTED for VerificationError
        /// </summary>
        public static readonly VerificationError REPLICATION_PRIMARY_BYO_DKIM_NOT_SUPPORTED = new VerificationError("REPLICATION_PRIMARY_BYO_DKIM_NOT_SUPPORTED");

        /// <summary>
        /// Constant REPLICATION_PRIMARY_INVALID_REGION for VerificationError
        /// </summary>
        public static readonly VerificationError REPLICATION_PRIMARY_INVALID_REGION = new VerificationError("REPLICATION_PRIMARY_INVALID_REGION");

        /// <summary>
        /// Constant REPLICATION_PRIMARY_NOT_FOUND for VerificationError
        /// </summary>
        public static readonly VerificationError REPLICATION_PRIMARY_NOT_FOUND = new VerificationError("REPLICATION_PRIMARY_NOT_FOUND");

        /// <summary>
        /// Constant REPLICATION_REPLICA_AS_PRIMARY_NOT_SUPPORTED for VerificationError
        /// </summary>
        public static readonly VerificationError REPLICATION_REPLICA_AS_PRIMARY_NOT_SUPPORTED = new VerificationError("REPLICATION_REPLICA_AS_PRIMARY_NOT_SUPPORTED");

        /// <summary>
        /// Constant SERVICE_ERROR for VerificationError
        /// </summary>
        public static readonly VerificationError SERVICE_ERROR = new VerificationError("SERVICE_ERROR");

        /// <summary>
        /// Constant TYPE_NOT_FOUND for VerificationError
        /// </summary>
        public static readonly VerificationError TYPE_NOT_FOUND = new VerificationError("TYPE_NOT_FOUND");

        /// <summary>
        /// Constructs a custom VerificationError for a value not among the defined constants.
        /// </summary>
        public VerificationError(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static VerificationError FindValue(string value)
        {
            return FindValue<VerificationError>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator VerificationError(string value)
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
        /// Constant NOT_STARTED for VerificationStatus
        /// </summary>
        public static readonly VerificationStatus NOT_STARTED = new VerificationStatus("NOT_STARTED");

        /// <summary>
        /// Constant PENDING for VerificationStatus
        /// </summary>
        public static readonly VerificationStatus PENDING = new VerificationStatus("PENDING");

        /// <summary>
        /// Constant SUCCESS for VerificationStatus
        /// </summary>
        public static readonly VerificationStatus SUCCESS = new VerificationStatus("SUCCESS");

        /// <summary>
        /// Constant TEMPORARY_FAILURE for VerificationStatus
        /// </summary>
        public static readonly VerificationStatus TEMPORARY_FAILURE = new VerificationStatus("TEMPORARY_FAILURE");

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
    /// Constants used for properties of type WarmupStatus.
    /// </summary>
    public class WarmupStatus : ConstantClass
    {
        /// <summary>
        /// Constant DONE for WarmupStatus
        /// </summary>
        public static readonly WarmupStatus DONE = new WarmupStatus("DONE");

        /// <summary>
        /// Constant IN_PROGRESS for WarmupStatus
        /// </summary>
        public static readonly WarmupStatus IN_PROGRESS = new WarmupStatus("IN_PROGRESS");

        /// <summary>
        /// Constant NOT_APPLICABLE for WarmupStatus
        /// </summary>
        public static readonly WarmupStatus NOT_APPLICABLE = new WarmupStatus("NOT_APPLICABLE");

        /// <summary>
        /// Constructs a custom WarmupStatus for a value not among the defined constants.
        /// </summary>
        public WarmupStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WarmupStatus FindValue(string value)
        {
            return FindValue<WarmupStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WarmupStatus(string value)
        {
            return FindValue(value);
        }
    }
}
