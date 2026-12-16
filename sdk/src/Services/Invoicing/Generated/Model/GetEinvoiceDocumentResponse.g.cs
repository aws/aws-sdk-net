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
    /// This is the response object from the GetEinvoiceDocument operation.
    /// </summary>
    public partial class GetEinvoiceDocumentResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Document. 
        /// <para>
        /// The e-invoice document, as an XML string in the requested format.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 10485760)]
        public string Document { get; set; }

        /// <summary>
        /// Checks to see if the Document property is set.
        /// </summary>
        internal bool IsSetDocument() => this.Document != null;

        /// <summary>
        /// Gets and sets the property DocumentFormat. 
        /// <para>
        /// The standard format that the document was generated in.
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
        /// The ID of the e-invoice that the document was generated for.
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
