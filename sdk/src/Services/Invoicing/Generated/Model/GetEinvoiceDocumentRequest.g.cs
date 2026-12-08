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

namespace Amazon.Invoicing.Model
{
    /// <summary>
    /// Container for the parameters to the GetEinvoiceDocument operation. <i> <b>This feature
    /// API is subject to changing at any time. For more information, see the <a href="https://aws.amazon.com/service-terms/">Amazon
    /// Web Services Service Terms</a> (Betas and Previews).</b> </i> <para> Returns one of
    /// your e-invoices as a document in a standard e-invoicing format. You can import the
    /// document into procurement or accounts payable systems that accept Universal Business
    /// Language (UBL) 2.1 or Commerce eXtensible Markup Language (cXML) 1.2. These systems
    /// can then process your Amazon Web Services invoices without manual data entry. </para>
    /// <para> You can get only the e-invoices that belong to the Amazon Web Services account
    /// that makes the request. If the e-invoice doesn't exist or belongs to another account,
    /// you receive a <c>ResourceNotFoundException</c>. E-invoices for billing periods that
    /// start before January 1, 2024 (UTC) aren't supported, and you receive a <c>ValidationException</c>.
    /// </para>
    /// </summary>
    public partial class GetEinvoiceDocumentRequest : AmazonInvoicingRequest
    {
        /// <summary>
        /// Gets and sets the property DocumentFormat. 
        /// <para>
        /// The standard format to return the e-invoice document in.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DocumentFormat DocumentFormat { get; set; }

        /// <summary>
        /// Checks to see if the DocumentFormat property is set.
        /// </summary>
        internal bool IsSetDocumentFormat() => this.DocumentFormat != null;

        /// <summary>
        /// Gets and sets the property EinvoiceId. 
        /// <para>
        /// The ID of the e-invoice to get the document for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string EinvoiceId { get; set; }

        /// <summary>
        /// Checks to see if the EinvoiceId property is set.
        /// </summary>
        internal bool IsSetEinvoiceId() => this.EinvoiceId != null;
    }
}
