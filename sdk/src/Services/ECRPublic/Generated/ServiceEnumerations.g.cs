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

namespace Amazon.ECRPublic
{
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
        /// Constant UNDEFINED for FindingSeverity
        /// </summary>
        public static readonly FindingSeverity UNDEFINED = new FindingSeverity("UNDEFINED");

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
    /// Constants used for properties of type ImageFailureCode.
    /// </summary>
    public class ImageFailureCode : ConstantClass
    {
        /// <summary>
        /// Constant ImageNotEligibleForDeletion for ImageFailureCode
        /// </summary>
        public static readonly ImageFailureCode ImageNotEligibleForDeletion = new ImageFailureCode("ImageNotEligibleForDeletion");

        /// <summary>
        /// Constant ImageNotFound for ImageFailureCode
        /// </summary>
        public static readonly ImageFailureCode ImageNotFound = new ImageFailureCode("ImageNotFound");

        /// <summary>
        /// Constant ImageReferencedByManifestList for ImageFailureCode
        /// </summary>
        public static readonly ImageFailureCode ImageReferencedByManifestList = new ImageFailureCode("ImageReferencedByManifestList");

        /// <summary>
        /// Constant ImageTagDoesNotMatchDigest for ImageFailureCode
        /// </summary>
        public static readonly ImageFailureCode ImageTagDoesNotMatchDigest = new ImageFailureCode("ImageTagDoesNotMatchDigest");

        /// <summary>
        /// Constant InvalidImageDigest for ImageFailureCode
        /// </summary>
        public static readonly ImageFailureCode InvalidImageDigest = new ImageFailureCode("InvalidImageDigest");

        /// <summary>
        /// Constant InvalidImageTag for ImageFailureCode
        /// </summary>
        public static readonly ImageFailureCode InvalidImageTag = new ImageFailureCode("InvalidImageTag");

        /// <summary>
        /// Constant KmsError for ImageFailureCode
        /// </summary>
        public static readonly ImageFailureCode KmsError = new ImageFailureCode("KmsError");

        /// <summary>
        /// Constant MissingDigestAndTag for ImageFailureCode
        /// </summary>
        public static readonly ImageFailureCode MissingDigestAndTag = new ImageFailureCode("MissingDigestAndTag");

        /// <summary>
        /// Constructs a custom ImageFailureCode for a value not among the defined constants.
        /// </summary>
        public ImageFailureCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ImageFailureCode FindValue(string value)
        {
            return FindValue<ImageFailureCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ImageFailureCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type ImageStatus.
    /// </summary>
    public class ImageStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for ImageStatus
        /// </summary>
        public static readonly ImageStatus ACTIVE = new ImageStatus("ACTIVE");

        /// <summary>
        /// Constant DEPRECATED for ImageStatus
        /// </summary>
        public static readonly ImageStatus DEPRECATED = new ImageStatus("DEPRECATED");

        /// <summary>
        /// Constructs a custom ImageStatus for a value not among the defined constants.
        /// </summary>
        public ImageStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static ImageStatus FindValue(string value)
        {
            return FindValue<ImageStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator ImageStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LayerAvailability.
    /// </summary>
    public class LayerAvailability : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for LayerAvailability
        /// </summary>
        public static readonly LayerAvailability AVAILABLE = new LayerAvailability("AVAILABLE");

        /// <summary>
        /// Constant UNAVAILABLE for LayerAvailability
        /// </summary>
        public static readonly LayerAvailability UNAVAILABLE = new LayerAvailability("UNAVAILABLE");

        /// <summary>
        /// Constructs a custom LayerAvailability for a value not among the defined constants.
        /// </summary>
        public LayerAvailability(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LayerAvailability FindValue(string value)
        {
            return FindValue<LayerAvailability>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LayerAvailability(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type LayerFailureCode.
    /// </summary>
    public class LayerFailureCode : ConstantClass
    {
        /// <summary>
        /// Constant InvalidLayerDigest for LayerFailureCode
        /// </summary>
        public static readonly LayerFailureCode InvalidLayerDigest = new LayerFailureCode("InvalidLayerDigest");

        /// <summary>
        /// Constant MissingLayerDigest for LayerFailureCode
        /// </summary>
        public static readonly LayerFailureCode MissingLayerDigest = new LayerFailureCode("MissingLayerDigest");

        /// <summary>
        /// Constructs a custom LayerFailureCode for a value not among the defined constants.
        /// </summary>
        public LayerFailureCode(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static LayerFailureCode FindValue(string value)
        {
            return FindValue<LayerFailureCode>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator LayerFailureCode(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PublisherReportGranularity.
    /// </summary>
    public class PublisherReportGranularity : ConstantClass
    {
        /// <summary>
        /// Constant MONTHLY for PublisherReportGranularity
        /// </summary>
        public static readonly PublisherReportGranularity MONTHLY = new PublisherReportGranularity("MONTHLY");

        /// <summary>
        /// Constant WEEKLY for PublisherReportGranularity
        /// </summary>
        public static readonly PublisherReportGranularity WEEKLY = new PublisherReportGranularity("WEEKLY");

        /// <summary>
        /// Constructs a custom PublisherReportGranularity for a value not among the defined constants.
        /// </summary>
        public PublisherReportGranularity(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PublisherReportGranularity FindValue(string value)
        {
            return FindValue<PublisherReportGranularity>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PublisherReportGranularity(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type PublisherReportType.
    /// </summary>
    public class PublisherReportType : ConstantClass
    {
        /// <summary>
        /// Constant SUMMARY for PublisherReportType
        /// </summary>
        public static readonly PublisherReportType SUMMARY = new PublisherReportType("SUMMARY");

        /// <summary>
        /// Constant TRENDS for PublisherReportType
        /// </summary>
        public static readonly PublisherReportType TRENDS = new PublisherReportType("TRENDS");

        /// <summary>
        /// Constructs a custom PublisherReportType for a value not among the defined constants.
        /// </summary>
        public PublisherReportType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static PublisherReportType FindValue(string value)
        {
            return FindValue<PublisherReportType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator PublisherReportType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RegistryAliasStatus.
    /// </summary>
    public class RegistryAliasStatus : ConstantClass
    {
        /// <summary>
        /// Constant ACTIVE for RegistryAliasStatus
        /// </summary>
        public static readonly RegistryAliasStatus ACTIVE = new RegistryAliasStatus("ACTIVE");

        /// <summary>
        /// Constant PENDING for RegistryAliasStatus
        /// </summary>
        public static readonly RegistryAliasStatus PENDING = new RegistryAliasStatus("PENDING");

        /// <summary>
        /// Constant REJECTED for RegistryAliasStatus
        /// </summary>
        public static readonly RegistryAliasStatus REJECTED = new RegistryAliasStatus("REJECTED");

        /// <summary>
        /// Constructs a custom RegistryAliasStatus for a value not among the defined constants.
        /// </summary>
        public RegistryAliasStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RegistryAliasStatus FindValue(string value)
        {
            return FindValue<RegistryAliasStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RegistryAliasStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RegistryPremiumStatus.
    /// </summary>
    public class RegistryPremiumStatus : ConstantClass
    {
        /// <summary>
        /// Constant DISABLED for RegistryPremiumStatus
        /// </summary>
        public static readonly RegistryPremiumStatus DISABLED = new RegistryPremiumStatus("DISABLED");

        /// <summary>
        /// Constant ENABLED for RegistryPremiumStatus
        /// </summary>
        public static readonly RegistryPremiumStatus ENABLED = new RegistryPremiumStatus("ENABLED");

        /// <summary>
        /// Constructs a custom RegistryPremiumStatus for a value not among the defined constants.
        /// </summary>
        public RegistryPremiumStatus(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RegistryPremiumStatus FindValue(string value)
        {
            return FindValue<RegistryPremiumStatus>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RegistryPremiumStatus(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RepositoryArtifactType.
    /// </summary>
    public class RepositoryArtifactType : ConstantClass
    {
        /// <summary>
        /// Constant HELM for RepositoryArtifactType
        /// </summary>
        public static readonly RepositoryArtifactType HELM = new RepositoryArtifactType("HELM");

        /// <summary>
        /// Constant IMAGE for RepositoryArtifactType
        /// </summary>
        public static readonly RepositoryArtifactType IMAGE = new RepositoryArtifactType("IMAGE");

        /// <summary>
        /// Constructs a custom RepositoryArtifactType for a value not among the defined constants.
        /// </summary>
        public RepositoryArtifactType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RepositoryArtifactType FindValue(string value)
        {
            return FindValue<RepositoryArtifactType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RepositoryArtifactType(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RepositoryBadge.
    /// </summary>
    public class RepositoryBadge : ConstantClass
    {
        /// <summary>
        /// Constant CIS for RepositoryBadge
        /// </summary>
        public static readonly RepositoryBadge CIS = new RepositoryBadge("CIS");

        /// <summary>
        /// Constant FIPS for RepositoryBadge
        /// </summary>
        public static readonly RepositoryBadge FIPS = new RepositoryBadge("FIPS");

        /// <summary>
        /// Constant SBOM for RepositoryBadge
        /// </summary>
        public static readonly RepositoryBadge SBOM = new RepositoryBadge("SBOM");

        /// <summary>
        /// Constant SIGNED for RepositoryBadge
        /// </summary>
        public static readonly RepositoryBadge SIGNED = new RepositoryBadge("SIGNED");

        /// <summary>
        /// Constant STIG for RepositoryBadge
        /// </summary>
        public static readonly RepositoryBadge STIG = new RepositoryBadge("STIG");

        /// <summary>
        /// Constructs a custom RepositoryBadge for a value not among the defined constants.
        /// </summary>
        public RepositoryBadge(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RepositoryBadge FindValue(string value)
        {
            return FindValue<RepositoryBadge>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RepositoryBadge(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RepositoryCategory.
    /// </summary>
    public class RepositoryCategory : ConstantClass
    {
        /// <summary>
        /// Constant AI_ML for RepositoryCategory
        /// </summary>
        public static readonly RepositoryCategory AI_ML = new RepositoryCategory("AI_ML");

        /// <summary>
        /// Constant APPLICATION_RUNTIMES for RepositoryCategory
        /// </summary>
        public static readonly RepositoryCategory APPLICATION_RUNTIMES = new RepositoryCategory("APPLICATION_RUNTIMES");

        /// <summary>
        /// Constant BASE_IMAGES for RepositoryCategory
        /// </summary>
        public static readonly RepositoryCategory BASE_IMAGES = new RepositoryCategory("BASE_IMAGES");

        /// <summary>
        /// Constant CI_CD_TOOLS for RepositoryCategory
        /// </summary>
        public static readonly RepositoryCategory CI_CD_TOOLS = new RepositoryCategory("CI_CD_TOOLS");

        /// <summary>
        /// Constant DATABASES for RepositoryCategory
        /// </summary>
        public static readonly RepositoryCategory DATABASES = new RepositoryCategory("DATABASES");

        /// <summary>
        /// Constant KUBERNETES_EXTENSIONS for RepositoryCategory
        /// </summary>
        public static readonly RepositoryCategory KUBERNETES_EXTENSIONS = new RepositoryCategory("KUBERNETES_EXTENSIONS");

        /// <summary>
        /// Constant MONITORING for RepositoryCategory
        /// </summary>
        public static readonly RepositoryCategory MONITORING = new RepositoryCategory("MONITORING");

        /// <summary>
        /// Constant NETWORKING for RepositoryCategory
        /// </summary>
        public static readonly RepositoryCategory NETWORKING = new RepositoryCategory("NETWORKING");

        /// <summary>
        /// Constant SECURITY for RepositoryCategory
        /// </summary>
        public static readonly RepositoryCategory SECURITY = new RepositoryCategory("SECURITY");

        /// <summary>
        /// Constant STREAMING for RepositoryCategory
        /// </summary>
        public static readonly RepositoryCategory STREAMING = new RepositoryCategory("STREAMING");

        /// <summary>
        /// Constant WEB_SERVERS for RepositoryCategory
        /// </summary>
        public static readonly RepositoryCategory WEB_SERVERS = new RepositoryCategory("WEB_SERVERS");

        /// <summary>
        /// Constructs a custom RepositoryCategory for a value not among the defined constants.
        /// </summary>
        public RepositoryCategory(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RepositoryCategory FindValue(string value)
        {
            return FindValue<RepositoryCategory>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RepositoryCategory(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RepositoryState.
    /// </summary>
    public class RepositoryState : ConstantClass
    {
        /// <summary>
        /// Constant AVAILABLE for RepositoryState
        /// </summary>
        public static readonly RepositoryState AVAILABLE = new RepositoryState("AVAILABLE");

        /// <summary>
        /// Constant DRAFT for RepositoryState
        /// </summary>
        public static readonly RepositoryState DRAFT = new RepositoryState("DRAFT");

        /// <summary>
        /// Constant HIDDEN for RepositoryState
        /// </summary>
        public static readonly RepositoryState HIDDEN = new RepositoryState("HIDDEN");

        /// <summary>
        /// Constructs a custom RepositoryState for a value not among the defined constants.
        /// </summary>
        public RepositoryState(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RepositoryState FindValue(string value)
        {
            return FindValue<RepositoryState>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RepositoryState(string value)
        {
            return FindValue(value);
        }
    }

    /// <summary>
    /// Constants used for properties of type RepositoryType.
    /// </summary>
    public class RepositoryType : ConstantClass
    {
        /// <summary>
        /// Constant FREE for RepositoryType
        /// </summary>
        public static readonly RepositoryType FREE = new RepositoryType("FREE");

        /// <summary>
        /// Constant PREMIUM for RepositoryType
        /// </summary>
        public static readonly RepositoryType PREMIUM = new RepositoryType("PREMIUM");

        /// <summary>
        /// Constructs a custom RepositoryType for a value not among the defined constants.
        /// </summary>
        public RepositoryType(string value) : base(value) { }

        /// <summary>
        /// Finds the constant for the unique value.
        /// </summary>
        /// <param name="value">The unique value for the constant</param>
        /// <returns>The constant for the unique value</returns>
        public static RepositoryType FindValue(string value)
        {
            return FindValue<RepositoryType>(value);
        }

        /// <summary>
        /// Utility method to convert strings to the constant class.
        /// </summary>
        /// <param name="value">The string value to convert to the constant class.</param>
        /// <returns></returns>
        public static implicit operator RepositoryType(string value)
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
        /// Constant ACTIVE for ScanStatus
        /// </summary>
        public static readonly ScanStatus ACTIVE = new ScanStatus("ACTIVE");

        /// <summary>
        /// Constant COMPLETE for ScanStatus
        /// </summary>
        public static readonly ScanStatus COMPLETE = new ScanStatus("COMPLETE");

        /// <summary>
        /// Constant FAILED for ScanStatus
        /// </summary>
        public static readonly ScanStatus FAILED = new ScanStatus("FAILED");

        /// <summary>
        /// Constant FINDINGS_UNAVAILABLE for ScanStatus
        /// </summary>
        public static readonly ScanStatus FINDINGS_UNAVAILABLE = new ScanStatus("FINDINGS_UNAVAILABLE");

        /// <summary>
        /// Constant PENDING for ScanStatus
        /// </summary>
        public static readonly ScanStatus PENDING = new ScanStatus("PENDING");

        /// <summary>
        /// Constant SCAN_ELIGIBILITY_EXPIRED for ScanStatus
        /// </summary>
        public static readonly ScanStatus SCAN_ELIGIBILITY_EXPIRED = new ScanStatus("SCAN_ELIGIBILITY_EXPIRED");

        /// <summary>
        /// Constant UNSUPPORTED_IMAGE for ScanStatus
        /// </summary>
        public static readonly ScanStatus UNSUPPORTED_IMAGE = new ScanStatus("UNSUPPORTED_IMAGE");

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
}
