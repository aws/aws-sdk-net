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
using System.Collections.Generic;

namespace Amazon.Runtime.Serde.Internal
{
    /// <summary>
    /// An operation: its input and output schemas and its service. A static field on the request type, so the first
    /// call to an operation builds its own shapes and nothing else.
    /// </summary>
    public sealed class OperationSchema
    {
        private string _target;
        private string _rpcV2Path;
        private string _queryResultName;
        private HttpUriLabel[] _requestLabels;

        public OperationSchema(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }

        public string Name { get; }
        public ServiceSchema Service { get; init; }
        public StructureSchema Input { get; init; }
        public StructureSchema Output { get; init; }

        /// <summary>The errors the operation can return, the service's own errors included.</summary>
        public IReadOnlyList<ErrorSchema> Errors { get; init; } = Array.Empty<ErrorSchema>();

        // TODO: a legacy generator customization, not a Smithy trait. Remove it with the legacy marshallers; the member is public, so mark it [Obsolete] for a release first.
        /// <summary>
        /// Error codes of listed errors whose exception class is another error's (CloudWatch models
        /// <c>LimitExceededFault</c> next to <c>LimitExceededException</c>, one class for both), mapped to that class's
        /// schema. Matched after <see cref="Errors"/>.
        /// </summary>
        public IReadOnlyDictionary<string, ErrorSchema> ErrorAliases { get; init; } = EmptyAliases;

        private static readonly IReadOnlyDictionary<string, ErrorSchema> EmptyAliases = new Dictionary<string, ErrorSchema>();

        /// <summary>The error schema for <paramref name="code"/>, by shape name or alias, or null.</summary>
        public ErrorSchema FindError(string code)
        {
            if (code == null)
            {
                return null;
            }
            // An indexed loop: foreach over the interface would allocate an enumerator.
            for (var i = 0; i < Errors.Count; i++)
            {
                if (string.Equals(Errors[i].Name, code, StringComparison.Ordinal))
                {
                    return Errors[i];
                }
            }
            return ErrorAliases.TryGetValue(code, out var alias) ? alias : null;
        }

        /// <summary>The <c>http</c> trait, or null for an operation without one (RPC protocols ignore it).</summary>
        public HttpTrait Http { get; init; }

        /// <summary>The URI label each input member bound to one fills, by member index; built on first use.</summary>
        internal HttpUriLabel[] RequestLabels => _requestLabels ??= ResolveRequestLabels();

        private HttpUriLabel[] ResolveRequestLabels()
        {
            var labels = new HttpUriLabel[Input.MemberCount];
            foreach (var member in Input.HttpRequestBindings.Labels)
            {
                labels[member.Index] = Http.FindLabel(member.Name)
                    ?? throw new AmazonClientException($"{Name} binds '{member.Name}' to a label, but '{Http.UriPattern}' has no {{{member.Name}}}.");
            }
            return labels;
        }

        /// <summary>
        /// The <c>endpoint</c> trait's host prefix, such as <c>{AccountId}.</c>, or null. The generator leaves it out when the
        /// endpoint rules already place the host label.
        /// </summary>
        public HostPrefixTrait HostPrefix { get; init; }

        /// <summary>The <c>httpChecksumRequired</c> trait: the request carries an MD5 checksum.</summary>
        public bool HttpChecksumRequired { get; init; }

        /// <summary>The <c>aws.protocols#httpChecksum</c> trait, or null.</summary>
        public HttpChecksumTrait HttpChecksum { get; init; }

        // TODO: a legacy generator customization, not a Smithy trait. Remove it with the legacy marshallers; the member is public, so mark it [Obsolete] for a release first.
        /// <summary>
        /// The operation is sent over HTTP/2: the protocol trait's <c>http</c> and <c>eventStreamHttp</c> lists allow it
        /// only for the operation's streams.
        /// </summary>
        public bool RequiresHttp2 { get; init; }

        /// <summary>The <c>aws.auth#unsignedPayload</c> trait: the body is not signed.</summary>
        public bool UnsignedPayload { get; init; }

        /// <summary>
        /// The encoding the <c>requestCompression</c> trait resolves to: the first of its encodings the SDK supports,
        /// or <see cref="CompressionEncodingAlgorithm.NONE"/> for an operation without the trait.
        /// </summary>
        public CompressionEncodingAlgorithm RequestCompression { get; init; }

        /// <summary>
        /// The operation's input is Smithy's <c>Unit</c>, not a structure without members. rpcv2Cbor sends no body and no
        /// Content-Type for it, and an empty structure still sends an empty map.
        /// </summary>
        public bool UnitInput { get; init; }

        /// <summary>The awsJson <c>X-Amz-Target</c> value, <c>DynamoDB_20120810.GetItem</c>, built once.</summary>
        public string AwsJsonTarget => _target ??= Service.ShapeName + "." + Name;

        // TODO: a legacy generator customization, not a Smithy trait. Remove it with the legacy marshallers; the member is public, so mark it [Obsolete] for a release first.
        /// <summary>
        /// The <c>useWrappingResult</c> customization (ec2Query): the output has one member, and it is read from the whole
        /// response element, not from an element of its own name.
        /// </summary>
        public bool WrapsOutput { get; init; }

        /// <summary>The awsQuery element that holds the output, <c>GetThingResult</c>, built once.</summary>
        public string QueryResultName => _queryResultName ??= Name + "Result";

        /// <summary>The rpcv2Cbor request path, <c>service/RpcV2Protocol/operation/EmptyInputOutput</c>, built once.</summary>
        public string RpcV2Path => _rpcV2Path ??= "service/" + Service.ShapeName + "/operation/" + Name;
    }
}
