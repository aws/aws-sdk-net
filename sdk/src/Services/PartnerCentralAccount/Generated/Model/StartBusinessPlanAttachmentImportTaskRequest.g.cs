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
    /// Container for the parameters to the StartBusinessPlanAttachmentImportTask operation.
    /// Starts a task that attaches a file to a business plan. In <c>FileUrl</c>, provide
    /// an HTTPS URL for the file. The plan must be in <c>DRAFT</c> or <c>ACTIVE</c> status.
    /// <para> The attachment's file name is the last segment of the URL path. If the plan
    /// already has an attachment with that name, the new file replaces it. To check whether
    /// the file was attached, call <c>GetBusinessPlanAttachmentImportTask</c>. The <i>Attachments
    /// per business plan</i> quota limits how many attachments a plan can contain, including
    /// imports in progress. For more information, see <a href="https://docs.aws.amazon.com/partner-central/latest/developer-guide/account-quotas.html">Quotas
    /// for the AWS Partner Central Account API</a>. </para>
    /// </summary>
    public partial class StartBusinessPlanAttachmentImportTaskRequest : AmazonPartnerCentralAccountRequest
    {
        /// <summary>
        /// Gets and sets the property Catalog. 
        /// <para>
        /// The catalog of the business plan. Use one of the following values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>AWS</c> - For production.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Sandbox</c> - For testing.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Catalog { get; set; }

        /// <summary>
        /// Checks to see if the Catalog property is set.
        /// </summary>
        internal bool IsSetCatalog() => this.Catalog != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If you retry a request with the same token and the
        /// same parameters, the operation doesn't make the change again and returns the result
        /// of the first request. If you use the same token with different parameters, the operation
        /// returns a <c>ConflictException</c>. If you use an AWS SDK and don't provide a token,
        /// the SDK generates one.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property FileUrl. 
        /// <para>
        /// The HTTPS URL of the file to attach. AWS Partner Central must be able to download
        /// the file from this URL without credentials, for example from a presigned Amazon S3
        /// URL. Responses don't include this value.
        /// </para>
        ///  
        /// <para>
        /// The file must be a PDF, Word (.docx), Excel (.xlsx), PowerPoint (.pptx), PNG, JPEG,
        /// or CSV file, and it can be up to 25 MB. The file's content, not its extension, determines
        /// its type. The file name of the attachment is the last segment of the URL path.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 2048)]
        public string FileUrl { get; set; }

        /// <summary>
        /// Checks to see if the FileUrl property is set.
        /// </summary>
        internal bool IsSetFileUrl() => this.FileUrl != null;

        /// <summary>
        /// Gets and sets the property PlanIdentifier. 
        /// <para>
        /// The business plan. Specify one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The plan ID, for example <c>bp-a1b2c3d4e5f6g</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The plan's Amazon Resource Name (ARN). Its catalog must match <c>Catalog</c>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 200)]
        public string PlanIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the PlanIdentifier property is set.
        /// </summary>
        internal bool IsSetPlanIdentifier() => this.PlanIdentifier != null;

        /// <summary>
        /// Gets and sets the property PlanItemId. 
        /// <para>
        /// The ID of the business plan item that the attachment relates to. If you don't provide
        /// it, the attachment relates to the whole plan.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string PlanItemId { get; set; }

        /// <summary>
        /// Checks to see if the PlanItemId property is set.
        /// </summary>
        internal bool IsSetPlanItemId() => this.PlanItemId != null;
    }
}
