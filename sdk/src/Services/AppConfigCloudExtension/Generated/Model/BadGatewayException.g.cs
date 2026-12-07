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

namespace Amazon.AppConfigCloudExtension.Model
{
    /// <summary>
    /// No usable answer came back: from the service AWS Cloud Extensions retrieves its profile
    /// from, from the Extension, or from a service the Extension calls. The reason says what
    /// to do, such as fixing the profile or role, checking the Extension's settings, or using
    /// an earlier version of the Extension.
    /// </summary>
#if !NETSTANDARD
    [Serializable]
#endif
    public partial class BadGatewayException : AmazonAppConfigCloudExtensionException
    {
        /// <summary>
        /// Default constructor for BadGatewayException
        /// message.
        /// </summary>
        public BadGatewayException() : base() { }

        /// <summary>
        /// Constructs a new BadGatewayException with the specified error
        /// message.
        /// </summary>
        /// <param name="message">
        /// Describes the error encountered.
        /// </param>
        public BadGatewayException(string message) : base(message) { }

        /// <summary>
        /// Construct instance of BadGatewayException
        /// </summary>
        public BadGatewayException(string message, Exception innerException) : base(message, innerException) { }

        /// <summary>
        /// Construct instance of BadGatewayException
        /// </summary>
        public BadGatewayException(Exception innerException) : base(innerException) { }

        /// <summary>
        /// Construct instance of BadGatewayException
        /// </summary>
        public BadGatewayException(string message, Exception innerException, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, innerException, errorType, errorCode, requestId, statusCode) { }

        /// <summary>
        /// Construct instance of BadGatewayException
        /// </summary>
        public BadGatewayException(string message, Amazon.Runtime.ErrorType errorType, string errorCode, string requestId, HttpStatusCode statusCode) : base(message, errorType, errorCode, requestId, statusCode) { }

        /// <summary>
        /// Gets and sets the property Extension. The Extension the request is for, when the reason
        /// concerns one.
        /// </summary>
        public string Extension { get; set; }

        /// <summary>
        /// Checks to see if the Extension property is set.
        /// </summary>
        internal bool IsSetExtension() => this.Extension != null;

        /// <summary>
        /// Gets and sets the property Reason. Why no usable answer came back, and so what to
        /// fix.
        /// </summary>
        [AWSProperty(Required = true)]
        public BadGatewayReason Reason { get; set; }

        /// <summary>
        /// Checks to see if the Reason property is set.
        /// </summary>
        internal bool IsSetReason() => this.Reason != null;

        /// <summary>
        /// Gets and sets the property Version. The Extension's version, when the reason concerns
        /// one.
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// Checks to see if the Version property is set.
        /// </summary>
        internal bool IsSetVersion() => this.Version != null;

#if !NETSTANDARD
        /// <summary>
        /// Constructs a new instance of the BadGatewayException class with serialized data.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
        /// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is null. </exception>
        /// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0). </exception>
        protected BadGatewayException(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
            this.Extension = (string)info.GetValue("Extension", typeof(string));
            this.Reason = (BadGatewayReason)info.GetValue("Reason", typeof(BadGatewayReason));
            this.Version = (string)info.GetValue("Version", typeof(string));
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
            info.AddValue("Extension", this.Extension);
            info.AddValue("Reason", this.Reason);
            info.AddValue("Version", this.Version);
        }
#endif
    }
}
