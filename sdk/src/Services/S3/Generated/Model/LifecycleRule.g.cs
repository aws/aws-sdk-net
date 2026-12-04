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
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Text;
using System.IO;
using System.Net;
using Amazon.Runtime;
using Amazon.Runtime.Internal;

#pragma warning disable CS0612,CS0618,CS1570

namespace Amazon.S3.Model
{
    /// <summary>
    /// A lifecycle rule for individual objects in an Amazon S3 bucket.
    /// 
    ///  
    /// <para>
    /// For more information see, <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/object-lifecycle-mgmt.html">Managing
    /// your storage lifecycle</a> in the <i>Amazon S3 User Guide</i>.
    /// </para>
    /// </summary>
    public partial class LifecycleRule
    {
        /// <summary>
        /// Gets and sets the property AbortIncompleteMultipartUpload.
        /// </summary>
        public LifecycleRuleAbortIncompleteMultipartUpload AbortIncompleteMultipartUpload { get; set; }

        /// <summary>
        /// Checks to see if the AbortIncompleteMultipartUpload property is set.
        /// </summary>
        internal bool IsSetAbortIncompleteMultipartUpload() => this.AbortIncompleteMultipartUpload != null;

        /// <summary>
        /// Gets and sets the property Expiration. 
        /// <para>
        /// Specifies the expiration for the lifecycle of the object in the form of date, days
        /// and, whether the object has a delete marker.
        /// </para>
        /// </summary>
        public LifecycleRuleExpiration Expiration { get; set; }

        /// <summary>
        /// Checks to see if the Expiration property is set.
        /// </summary>
        internal bool IsSetExpiration() => this.Expiration != null;

        /// <summary>
        /// Gets and sets the property Filter. 
        /// <para>
        /// The <c>Filter</c> is used to identify objects that a Lifecycle Rule applies to. A
        /// <c>Filter</c> must have exactly one of <c>Prefix</c>, <c>Tag</c>, <c>ObjectSizeGreaterThan</c>,
        /// <c>ObjectSizeLessThan</c>, or <c>And</c> specified. <c>Filter</c> is required if the
        /// <c>LifecycleRule</c> does not contain a <c>Prefix</c> element.
        /// </para>
        ///  
        /// <para>
        /// For more information about <c>Tag</c> filters, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/intro-lifecycle-filters.html">Adding
        /// filters to Lifecycle rules</a> in the <i>Amazon S3 User Guide</i>.
        /// </para>
        ///  <note> 
        /// <para>
        ///  <c>Tag</c> filters are not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public LifecycleFilter Filter { get; set; }

        /// <summary>
        /// Checks to see if the Filter property is set.
        /// </summary>
        internal bool IsSetFilter() => this.Filter != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// Unique identifier for the rule. The value cannot be longer than 255 characters.
        /// </para>
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property NoncurrentVersionExpiration.
        /// </summary>
        public LifecycleRuleNoncurrentVersionExpiration NoncurrentVersionExpiration { get; set; }

        /// <summary>
        /// Checks to see if the NoncurrentVersionExpiration property is set.
        /// </summary>
        internal bool IsSetNoncurrentVersionExpiration() => this.NoncurrentVersionExpiration != null;

        /// <summary>
        /// Gets and sets the property NoncurrentVersionTransitions. 
        /// <para>
        /// Specifies the transition rule for the lifecycle rule that describes when noncurrent
        /// objects transition to a specific storage class. If your bucket is versioning-enabled
        /// (or versioning is suspended), you can set this action to request that Amazon S3 transition
        /// noncurrent object versions to a specific storage class at a set period in the object's
        /// lifetime.
        /// </para>
        ///  <note> 
        /// <para>
        /// This parameter applies to general purpose buckets only. It is not supported for directory
        /// bucket lifecycle configurations.
        /// </para>
        ///  </note>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<LifecycleRuleNoncurrentVersionTransition> NoncurrentVersionTransitions { get; set; } = AWSConfigs.InitializeCollections ? new List<LifecycleRuleNoncurrentVersionTransition>() : null;

        /// <summary>
        /// Checks to see if the NoncurrentVersionTransitions property is set.
        /// </summary>
        internal bool IsSetNoncurrentVersionTransitions() => this.NoncurrentVersionTransitions != null && (this.NoncurrentVersionTransitions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Prefix. 
        /// <para>
        ///  The general purpose bucket prefix that identifies one or more objects to which the
        /// rule applies. We recommend using <c>Filter</c> instead of <c>Prefix</c> for new PUTs.
        /// Previous configurations where a prefix is defined will continue to operate as before.
        /// </para>
        ///  <important> 
        /// <para>
        /// Replacement must be made for object keys containing special characters (such as carriage
        /// returns) when using XML requests. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/object-keys.html#object-key-xml-related-constraints">
        /// XML related object key constraints</a>.
        /// </para>
        ///  </important>
        /// </summary>
        [Obsolete("This property is deprecated. Use Filter instead.")]
        public string Prefix { get; set; }

        /// <summary>
        /// Checks to see if the Prefix property is set.
        /// </summary>
        internal bool IsSetPrefix() => this.Prefix != null;

        private LifecycleRuleStatus _status = LifecycleRuleStatus.Disabled;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// If 'Enabled', the rule is currently being applied. If 'Disabled', the rule is not
        /// currently being applied.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public LifecycleRuleStatus Status { get => this._status; set => this._status = value; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this._status != null;

        /// <summary>
        /// Gets and sets the property Transitions. 
        /// <para>
        /// Specifies when an Amazon S3 object transitions to a specified storage class.
        /// </para>
        ///  <note> 
        /// <para>
        /// This parameter applies to general purpose buckets only. It is not supported for directory
        /// bucket lifecycle configurations.
        /// </para>
        ///  </note>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<LifecycleTransition> Transitions { get; set; } = AWSConfigs.InitializeCollections ? new List<LifecycleTransition>() : null;

        /// <summary>
        /// Checks to see if the Transitions property is set.
        /// </summary>
        internal bool IsSetTransitions() => this.Transitions != null && (this.Transitions.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
