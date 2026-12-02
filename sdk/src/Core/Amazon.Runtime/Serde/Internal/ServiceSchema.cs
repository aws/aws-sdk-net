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

using System;
using Amazon.Runtime.Internal;

namespace Amazon.Runtime.Serde.Internal
{
    /// <summary>
    /// What the protocols take from the service shape. Generated once per service; operations point at it, so a
    /// protocol holds no per-service state.
    /// </summary>
    public sealed class ServiceSchema
    {
        public ServiceSchema(string name, string ns)
        {
            ShapeName = name ?? throw new ArgumentNullException(nameof(name));
            Namespace = ns ?? throw new ArgumentNullException(nameof(ns));
        }

        /// <summary>The service shape's name, the awsJson <c>X-Amz-Target</c> prefix: <c>DynamoDB_20120810</c>.</summary>
        public string ShapeName { get; }

        /// <summary>The model namespace, joined to a shape name when a protocol needs a full shape id.</summary>
        public string Namespace { get; }

        /// <summary>The model version, sent as <c>X-Amz-Api-Version</c>.</summary>
        public string Version { get; init; }

        /// <summary>The SDK service name a request is created with, for example <c>Amazon.DynamoDBv2</c>.</summary>
        public string ServiceName { get; init; }

        /// <summary>
        /// Creates the service's base exception (<c>AmazonDynamoDBException</c>): for an error code no error schema
        /// matches, and for request validation failures.
        /// </summary>
        public Func<ErrorResponse, AmazonServiceException> CreateServiceException { get; init; }

        // TODO: a legacy generator customization, not a Smithy trait. Remove it with the legacy marshallers; the member is public, so mark it [Obsolete] for a release first.
        /// <summary>
        /// The <c>overrideContentType</c> customization: the Content-Type of every request that has one, in place of
        /// the protocol's (Lex V2 sends <c>application/x-amz-json-1.1</c>). Null for most services.
        /// </summary>
        public string OverrideContentType { get; init; }

        /// <summary>
        /// The <c>aws.protocols#awsQueryCompatible</c> trait: the service stays compatible with awsQuery clients, so requests
        /// announce query mode and errors take their code from the <c>x-amzn-query-error</c> header.
        /// </summary>
        public bool AwsQueryCompatible { get; init; }

        /// <summary>
        /// The service shape's <c>xmlNamespace</c> trait, the namespace of an XML request body's root element when the
        /// input or payload shape has none of its own (S3 and Route 53 send one). Null for most services.
        /// </summary>
        public XmlNamespaceTrait XmlNamespace { get; init; }

        // TODO: a legacy generator customization, not a Smithy trait. Remove it with the legacy marshallers; the member is public, so mark it [Obsolete] for a release first.
        /// <summary>
        /// The service signs with signature version 2 (SimpleDB). Its signer adds to the query parameters after the request is
        /// marshalled, so an awsQuery request doesn't cache its body.
        /// </summary>
        public bool SignatureVersion2 { get; init; }
    }
}
