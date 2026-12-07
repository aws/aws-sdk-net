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

namespace Amazon.Athena.Model
{
    /// <summary>
    /// This is the response object from the GetQueryResultStream operation.
    /// </summary>
    public partial class GetQueryResultStreamResponse : AmazonWebServiceResponse, IDisposable
    {
        /// <summary>
        /// Gets and sets the property AcceptRanges. 
        /// <para>
        /// Indicates the server accepts byte-range requests. Value: <c>bytes</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string AcceptRanges { get; set; }

        /// <summary>
        /// Checks to see if the AcceptRanges property is set.
        /// </summary>
        internal bool IsSetAcceptRanges() => this.AcceptRanges != null;

        /// <summary>
        /// Gets and sets the property Body. 
        /// <para>
        /// The raw binary stream of query result data.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public Stream Body { get; set; }

        /// <summary>
        /// Checks to see if the Body property is set.
        /// </summary>
        internal bool IsSetBody() => this.Body != null;

        /// <summary>
        /// Gets and sets the property ContentRange. 
        /// <para>
        /// The content range for partial responses (HTTP 206).
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string ContentRange { get; set; }

        /// <summary>
        /// Checks to see if the ContentRange property is set.
        /// </summary>
        internal bool IsSetContentRange() => this.ContentRange != null;

        /// <summary>
        /// Gets and sets the property ContentType. 
        /// <para>
        /// The MIME type of the result data.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string ContentType { get; set; }

        /// <summary>
        /// Checks to see if the ContentType property is set.
        /// </summary>
        internal bool IsSetContentType() => this.ContentType != null;

        #region Dispose Pattern

        private bool _disposed;

        /// <summary>
        /// Disposes of all managed and unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Disposes of all managed and unmanaged resources.
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                this.Body?.Dispose();
                this.Body = null;
            }

            this._disposed = true;
        }

        #endregion
    }
}
