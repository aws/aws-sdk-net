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
    /// This is the response object from the ListObjectAnnotations operation.
    /// </summary>
    public partial class ListObjectAnnotationsResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AnnotationCount. 
        /// <para>
        /// The number of annotations returned.
        /// </para>
        /// </summary>
        public int? AnnotationCount { get; set; }

        /// <summary>
        /// Checks to see if the AnnotationCount property is set.
        /// </summary>
        internal bool IsSetAnnotationCount() => this.AnnotationCount.HasValue;

        /// <summary>
        /// Gets and sets the property AnnotationPrefix. 
        /// <para>
        /// The prefix used to filter the response.
        /// </para>
        /// </summary>
        public string AnnotationPrefix { get; set; }

        /// <summary>
        /// Checks to see if the AnnotationPrefix property is set.
        /// </summary>
        internal bool IsSetAnnotationPrefix() => this.AnnotationPrefix != null;

        /// <summary>
        /// Gets and sets the property Annotations. 
        /// <para>
        /// The list of annotations attached to the object.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<AnnotationEntry> Annotations { get; set; } = AWSConfigs.InitializeCollections ? new List<AnnotationEntry>() : null;

        /// <summary>
        /// Checks to see if the Annotations property is set.
        /// </summary>
        internal bool IsSetAnnotations() => this.Annotations != null && (this.Annotations.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property BucketName. 
        /// <para>
        /// The bucket name.
        /// </para>
        /// </summary>
        public string BucketName { get; set; }

        /// <summary>
        /// Checks to see if the BucketName property is set.
        /// </summary>
        internal bool IsSetBucketName() => this.BucketName != null;

        /// <summary>
        /// Gets and sets the property ContinuationToken. 
        /// <para>
        /// The continuation token used in this request.
        /// </para>
        /// </summary>
        public string ContinuationToken { get; set; }

        /// <summary>
        /// Checks to see if the ContinuationToken property is set.
        /// </summary>
        internal bool IsSetContinuationToken() => this.ContinuationToken != null;

        /// <summary>
        /// Gets and sets the property Key. 
        /// <para>
        /// The object key.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public string Key { get; set; }

        /// <summary>
        /// Checks to see if the Key property is set.
        /// </summary>
        internal bool IsSetKey() => this.Key != null;

        /// <summary>
        /// Gets and sets the property MaxAnnotationResults. 
        /// <para>
        /// The maximum number of annotations returned in the response.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1000)]
        public int? MaxAnnotationResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxAnnotationResults property is set.
        /// </summary>
        internal bool IsSetMaxAnnotationResults() => this.MaxAnnotationResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextContinuationToken. 
        /// <para>
        /// The continuation token to use to retrieve the next page of results.
        /// </para>
        /// </summary>
        public string NextContinuationToken { get; set; }

        /// <summary>
        /// Checks to see if the NextContinuationToken property is set.
        /// </summary>
        internal bool IsSetNextContinuationToken() => this.NextContinuationToken != null;

        /// <summary>
        /// Gets and sets the property ObjectVersionId. 
        /// <para>
        /// The version ID of the object.
        /// </para>
        /// </summary>
        public string ObjectVersionId { get; set; }

        /// <summary>
        /// Checks to see if the ObjectVersionId property is set.
        /// </summary>
        internal bool IsSetObjectVersionId() => this.ObjectVersionId != null;

        /// <summary>
        /// Gets and sets the property RequestCharged.
        /// </summary>
        public RequestCharged RequestCharged { get; set; }

        /// <summary>
        /// Checks to see if the RequestCharged property is set.
        /// </summary>
        internal bool IsSetRequestCharged() => this.RequestCharged != null;
    }
}
