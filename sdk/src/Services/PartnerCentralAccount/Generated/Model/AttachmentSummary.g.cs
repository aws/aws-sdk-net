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

namespace Amazon.PartnerCentralAccount.Model
{
    /// <summary>
    /// Contains summary information about an attachment in a business plan. When you list
    /// attachments, each summary includes the ID, ARN, and catalog of the business plan.
    /// When you delete an attachment, the summary omits them.
    /// </summary>
    public partial class AttachmentSummary
    {
        /// <summary>
        /// Gets and sets the property Catalog. 
        /// <para>
        /// The catalog of the business plan: <c>AWS</c> for production or <c>Sandbox</c> for
        /// testing.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string Catalog { get; set; }

        /// <summary>
        /// Checks to see if the Catalog property is set.
        /// </summary>
        internal bool IsSetCatalog() => this.Catalog != null;

        /// <summary>
        /// Gets and sets the property ContentType. 
        /// <para>
        /// The media type of the file, detected when the file was scanned.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string ContentType { get; set; }

        /// <summary>
        /// Checks to see if the ContentType property is set.
        /// </summary>
        internal bool IsSetContentType() => this.ContentType != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time when the attachment was added or last replaced, in ISO 8601 format
        /// (UTC).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property FileName. 
        /// <para>
        /// The file name of the attachment, which identifies it in the plan.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string FileName { get; set; }

        /// <summary>
        /// Checks to see if the FileName property is set.
        /// </summary>
        internal bool IsSetFileName() => this.FileName != null;

        /// <summary>
        /// Gets and sets the property PlanArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the business plan that contains the attachment.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 200)]
        public string PlanArn { get; set; }

        /// <summary>
        /// Checks to see if the PlanArn property is set.
        /// </summary>
        internal bool IsSetPlanArn() => this.PlanArn != null;

        /// <summary>
        /// Gets and sets the property PlanId. 
        /// <para>
        /// The ID of the business plan that contains the attachment.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string PlanId { get; set; }

        /// <summary>
        /// Checks to see if the PlanId property is set.
        /// </summary>
        internal bool IsSetPlanId() => this.PlanId != null;

        /// <summary>
        /// Gets and sets the property PlanItemId. 
        /// <para>
        /// The ID of the business plan item that the attachment relates to. The response doesn't
        /// include this field if the attachment relates to the whole plan.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string PlanItemId { get; set; }

        /// <summary>
        /// Checks to see if the PlanItemId property is set.
        /// </summary>
        internal bool IsSetPlanItemId() => this.PlanItemId != null;

        /// <summary>
        /// Gets and sets the property SizeBytes. 
        /// <para>
        /// The size of the file, in bytes.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 26214400)]
        public long? SizeBytes { get; set; }

        /// <summary>
        /// Checks to see if the SizeBytes property is set.
        /// </summary>
        internal bool IsSetSizeBytes() => this.SizeBytes.HasValue;

        /// <summary>
        /// Gets and sets the property Source. 
        /// <para>
        /// Indicates who added the attachment: you (<c>PARTNER</c>) or AWS (<c>AWS</c>).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AttachmentSource Source { get; set; }

        /// <summary>
        /// Checks to see if the Source property is set.
        /// </summary>
        internal bool IsSetSource() => this.Source != null;
    }
}
