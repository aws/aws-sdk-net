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

namespace Amazon.SecurityToken.Model
{
    /// <summary>
    /// Amazon Web Services STS can't use the attestation document in the request. The <c>reason</c>
    /// member says why. Correct the attestation document and then retry the request.
    /// </summary>
#if !NETSTANDARD
    [Serializable]
#endif
    public partial class InvalidAttestationDocumentException : AmazonSecurityTokenServiceException
    {
        /// <summary>
        /// Default constructor for InvalidAttestationDocumentException
        /// message.
        /// </summary>
        public InvalidAttestationDocumentException() : base() { }

        /// <summary>
        /// Constructs a new InvalidAttestationDocumentException with the specified error
        /// message.
        /// </summary>
        /// <param name="message">
        /// Describes the error encountered.
        /// </param>
        public InvalidAttestationDocumentException(string message) : base(message) { }

        /// <summary>
        /// Construct instance of InvalidAttestationDocumentException
        /// </summary>
        public InvalidAttestationDocumentException(string message, Exception innerException) : base(message, innerException) { }

        /// <summary>
        /// Construct instance of InvalidAttestationDocumentException
        /// </summary>
        public InvalidAttestationDocumentException(Exception innerException) : base(innerException) { }

        /// <summary>
        /// Construct instance of InvalidAttestationDocumentException
        /// </summary>
        public InvalidAttestationDocumentException(string message, Exception innerException, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, innerException, errorType, errorCode, requestId, statusCode) { }

        /// <summary>
        /// Construct instance of InvalidAttestationDocumentException
        /// </summary>
        public InvalidAttestationDocumentException(string message, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, errorType, errorCode, requestId, statusCode) { }

        /// <summary>
        /// Gets and sets the property Reason. 
        /// <para>
        /// Why Amazon Web Services STS can't use the attestation document. The value is one of
        /// the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>providerNotFound</c> – Amazon Web Services STS has no attestation rules for the
        /// calling service, so the calling service can't attest workloads.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>cannotParse</c> – The document is empty or isn't a single JSON object.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>tooLarge</c> – The document is longer than 2,048 characters. This reason is also
        /// returned when the context assertion built from the document is too large to pass to
        /// <c>AssumeRole</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>invalidKey</c> – A key isn't in a valid format.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>unexpectedAttestation</c> – The document contains a key that the calling service
        /// can't attest.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>invalidValue</c> – The document has no keys, or a value is empty, isn't of the
        /// type that the key expects, or contains characters that aren't allowed.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>duplicateKey</c> – Two keys are the same when you ignore case. This reason is
        /// also returned when the document repeats a key that the workload identity template
        /// uses.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>unresolvedTemplateVariable</c> – The workload identity template uses an attested
        /// value that the document doesn't contain.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public InvalidAttestationDocumentReason Reason { get; set; }

        /// <summary>
        /// Checks to see if the Reason property is set.
        /// </summary>
        internal bool IsSetReason() => this.Reason != null;

#if !NETSTANDARD
        /// <summary>
        /// Constructs a new instance of the InvalidAttestationDocumentException class with serialized data.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        /// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is null. </exception>
        /// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0). </exception>
        protected InvalidAttestationDocumentException(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
            this.Reason = (InvalidAttestationDocumentReason)info.GetValue("Reason", typeof(InvalidAttestationDocumentReason));
        }

        /// <summary>
        /// Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with information about the exception.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        /// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is a null reference (Nothing in Visual Basic). </exception>
        [System.Security.SecurityCritical]
        public override void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue("Reason", this.Reason);
        }
#endif
    }
}
