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
    /// Container for restore job parameters.
    /// </summary>
    public partial class RestoreRequest
    {
        /// <summary>
        /// Gets and sets the property Days. 
        /// <para>
        /// Lifetime of the active copy in days. Do not use with restores that specify <c>OutputLocation</c>.
        /// </para>
        ///  
        /// <para>
        /// The Days element is required for regular restores, and must not be provided for select
        /// requests.
        /// </para>
        /// </summary>
        public int? Days { get; set; }

        /// <summary>
        /// Checks to see if the Days property is set.
        /// </summary>
        internal bool IsSetDays() => this.Days.HasValue;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The optional description for the job.
        /// </para>
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property GlacierJobParameters. 
        /// <para>
        /// S3 Glacier related parameters pertaining to this job. Do not use with restores that
        /// specify <c>OutputLocation</c>.
        /// </para>
        /// </summary>
        public GlacierJobTier GlacierJobParameters { get; set; }

        /// <summary>
        /// Checks to see if the GlacierJobParameters property is set.
        /// </summary>
        internal bool IsSetGlacierJobParameters() => this.GlacierJobParameters != null;

        /// <summary>
        /// Gets and sets the property OutputLocation. 
        /// <para>
        /// Describes the location where the restore job's output is stored.
        /// </para>
        /// </summary>
        public OutputLocation OutputLocation { get; set; }

        /// <summary>
        /// Checks to see if the OutputLocation property is set.
        /// </summary>
        internal bool IsSetOutputLocation() => this.OutputLocation != null;

        /// <summary>
        /// Gets and sets the property RestoreRequestType. <important> 
        /// <para>
        /// Amazon S3 Select is no longer available to new customers. Existing customers of Amazon
        /// S3 Select can continue to use the feature as usual. <a href="http://aws.amazon.com/blogs/storage/how-to-optimize-querying-your-data-in-amazon-s3/">Learn
        /// more</a> 
        /// </para>
        ///  </important> 
        /// <para>
        /// Type of restore request.
        /// </para>
        /// </summary>
        public RestoreRequestType RestoreRequestType { get; set; }

        /// <summary>
        /// Checks to see if the RestoreRequestType property is set.
        /// </summary>
        internal bool IsSetRestoreRequestType() => this.RestoreRequestType != null;

        /// <summary>
        /// Gets and sets the property RetrievalTier. 
        /// <para>
        /// Retrieval tier at which the restore will be processed.
        /// </para>
        /// </summary>
        public GlacierJobTier RetrievalTier { get; set; }

        /// <summary>
        /// Checks to see if the RetrievalTier property is set.
        /// </summary>
        internal bool IsSetRetrievalTier() => this.RetrievalTier != null;

        /// <summary>
        /// Gets and sets the property SelectParameters. <important> 
        /// <para>
        /// Amazon S3 Select is no longer available to new customers. Existing customers of Amazon
        /// S3 Select can continue to use the feature as usual. <a href="http://aws.amazon.com/blogs/storage/how-to-optimize-querying-your-data-in-amazon-s3/">Learn
        /// more</a> 
        /// </para>
        ///  </important> 
        /// <para>
        /// Describes the parameters for Select job types.
        /// </para>
        /// </summary>
        public SelectParameters SelectParameters { get; set; }

        /// <summary>
        /// Checks to see if the SelectParameters property is set.
        /// </summary>
        internal bool IsSetSelectParameters() => this.SelectParameters != null;
    }
}
