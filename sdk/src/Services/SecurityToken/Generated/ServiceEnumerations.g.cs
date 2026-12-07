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

namespace Amazon.SecurityToken
{
    /// <summary>
    /// Constants used for properties of type InvalidAttestationDocumentReason.
    /// </summary>
    public class InvalidAttestationDocumentReason : ConstantClass
    {
        /// <summary>
        /// Constant CannotParse for InvalidAttestationDocumentReason
        /// </summary>
        public static readonly InvalidAttestationDocumentReason CannotParse = new InvalidAttestationDocumentReason("cannotParse");

        /// <summary>
        /// Constant DuplicateKey for InvalidAttestationDocumentReason
        /// </summary>
        public static readonly InvalidAttestationDocumentReason DuplicateKey = new InvalidAttestationDocumentReason("duplicateKey");

        /// <summary>
        /// Constant InvalidKey for InvalidAttestationDocumentReason
        /// </summary>
        public static readonly InvalidAttestationDocumentReason InvalidKey = new InvalidAttestationDocumentReason("invalidKey");

        /// <summary>
        /// Constant InvalidValue for InvalidAttestationDocumentReason
        /// </summary>
        public static readonly InvalidAttestationDocumentReason InvalidValue = new InvalidAttestationDocumentReason("invalidValue");

        /// <summary>
        /// Constant ProviderNotFound for InvalidAttestationDocumentReason
        /// </summary>
        public static readonly InvalidAttestationDocumentReason ProviderNotFound = new InvalidAttestationDocumentReason("providerNotFound");

        /// <summary>
        /// Constant TooLarge for InvalidAttestationDocumentReason
        /// </summary>
        public static readonly InvalidAttestationDocumentReason TooLarge = new InvalidAttestationDocumentReason("tooLarge");

        /// <summary>
        /// Constant UnexpectedAttestation for InvalidAttestationDocumentReason
        /// </summary>
        public static readonly InvalidAttestationDocumentReason UnexpectedAttestation = new InvalidAttestationDocumentReason("unexpectedAttestation");

        /// <summary>
        /// Constant UnresolvedTemplateVariable for InvalidAttestationDocumentReason
        /// </summary>
        public static readonly InvalidAttestationDocumentReason UnresolvedTemplateVariable = new InvalidAttestationDocumentReason("unresolvedTemplateVariable");

        /// <summary>
        /// Constructs a custom InvalidAttestationDocumentReason for a value not among the defined constants.
        /// </summary>
        public InvalidAttestationDocumentReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InvalidAttestationDocumentReason FindValue(string value)
        {
            return FindValue<InvalidAttestationDocumentReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InvalidAttestationDocumentReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type InvalidWorkloadIdentityConfigurationReason.
    /// </summary>
    public class InvalidWorkloadIdentityConfigurationReason : ConstantClass
    {
        /// <summary>
        /// Constant CaseOnlyDuplicateTagKeys for InvalidWorkloadIdentityConfigurationReason
        /// </summary>
        public static readonly InvalidWorkloadIdentityConfigurationReason CaseOnlyDuplicateTagKeys = new InvalidWorkloadIdentityConfigurationReason("caseOnlyDuplicateTagKeys");

        /// <summary>
        /// Constant IdentifierTooLarge for InvalidWorkloadIdentityConfigurationReason
        /// </summary>
        public static readonly InvalidWorkloadIdentityConfigurationReason IdentifierTooLarge = new InvalidWorkloadIdentityConfigurationReason("identifierTooLarge");

        /// <summary>
        /// Constant UnrenderableTemplate for InvalidWorkloadIdentityConfigurationReason
        /// </summary>
        public static readonly InvalidWorkloadIdentityConfigurationReason UnrenderableTemplate = new InvalidWorkloadIdentityConfigurationReason("unrenderableTemplate");

        /// <summary>
        /// Constant UnsupportedTagKeyCharacters for InvalidWorkloadIdentityConfigurationReason
        /// </summary>
        public static readonly InvalidWorkloadIdentityConfigurationReason UnsupportedTagKeyCharacters = new InvalidWorkloadIdentityConfigurationReason("unsupportedTagKeyCharacters");

        /// <summary>
        /// Constructs a custom InvalidWorkloadIdentityConfigurationReason for a value not among the defined constants.
        /// </summary>
        public InvalidWorkloadIdentityConfigurationReason(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static InvalidWorkloadIdentityConfigurationReason FindValue(string value)
        {
            return FindValue<InvalidWorkloadIdentityConfigurationReason>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator InvalidWorkloadIdentityConfigurationReason(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WebIdentityTokenSubjectModeType.
    /// </summary>
    public class WebIdentityTokenSubjectModeType : ConstantClass
    {
        /// <summary>
        /// Constant AWSIdentity for WebIdentityTokenSubjectModeType
        /// </summary>
        public static readonly WebIdentityTokenSubjectModeType AWSIdentity = new WebIdentityTokenSubjectModeType("AWSIdentity");

        /// <summary>
        /// Constant OriginIdentity for WebIdentityTokenSubjectModeType
        /// </summary>
        public static readonly WebIdentityTokenSubjectModeType OriginIdentity = new WebIdentityTokenSubjectModeType("OriginIdentity");

        /// <summary>
        /// Constructs a custom WebIdentityTokenSubjectModeType for a value not among the defined constants.
        /// </summary>
        public WebIdentityTokenSubjectModeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WebIdentityTokenSubjectModeType FindValue(string value)
        {
            return FindValue<WebIdentityTokenSubjectModeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WebIdentityTokenSubjectModeType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type WebIdentityTokenTypeType.
    /// </summary>
    public class WebIdentityTokenTypeType : ConstantClass
    {
        /// <summary>
        /// Constant AWSIdentity for WebIdentityTokenTypeType
        /// </summary>
        public static readonly WebIdentityTokenTypeType AWSIdentity = new WebIdentityTokenTypeType("AWSIdentity");

        /// <summary>
        /// Constant JWT_SVID for WebIdentityTokenTypeType
        /// </summary>
        public static readonly WebIdentityTokenTypeType JWT_SVID = new WebIdentityTokenTypeType("JWT_SVID");

        /// <summary>
        /// Constructs a custom WebIdentityTokenTypeType for a value not among the defined constants.
        /// </summary>
        public WebIdentityTokenTypeType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static WebIdentityTokenTypeType FindValue(string value)
        {
            return FindValue<WebIdentityTokenTypeType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator WebIdentityTokenTypeType(string value)
        {
            return FindValue(value);
        }
    }
}
