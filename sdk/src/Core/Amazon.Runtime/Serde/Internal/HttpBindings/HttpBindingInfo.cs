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
using Amazon.Runtime.Serde.Internal;

namespace Amazon.Runtime.Serde.Internal.HttpBindings
{
    /// <summary>Where a member of an operation input goes in the HTTP request.</summary>
    internal enum HttpRoute : byte
    {
        /// <summary>The body, under the member's name.</summary>
        Body,
        Label,
        Query,
        Header,
        /// <summary>A map whose entries are headers named by the member's prefix and the entry's key.</summary>
        PrefixHeaders,
        /// <summary>A map whose entries are query string parameters.</summary>
        QueryParams,
        /// <summary>The whole body.</summary>
        Payload,
        /// <summary>The HTTP status code of a response.</summary>
        ResponseCode,
    }

    /// <summary>What the <c>httpPayload</c> member is, which sets the content type and how the body is written.</summary>
    internal enum PayloadKind : byte
    {
        None,
        /// <summary>A string or enum: its UTF-8 bytes, as text.</summary>
        Text,
        /// <summary>A blob, streaming or not: the stream.</summary>
        Blob,
        /// <summary>A structure or union: the codec's document.</summary>
        Structure,
        Document,
    }

    /// <summary>
    /// The routing of an operation input's members, worked out once per structure from the member traits. A member with
    /// more than one binding trait goes to the first that applies, in the order the checks below are made. On a request
    /// an <c>httpResponseCode</c> member is a body member, so it gets no route of its own.
    /// A response is routed the other way round: a label, query or query parameters member is a body member there, and
    /// only headers, prefix headers, the payload and the status code are bound. An error has no payload binding: its
    /// payload member is read from the body like any other member.
    /// </summary>
    internal sealed class HttpBindingInfo
    {
        private HttpBindingInfo(StructureSchema schema, bool response)
        {
            Schema = schema;
            var routes = new HttpRoute[schema.MemberCount];
            var labels = new List<MemberSchema>();
            var requiredQuery = new List<MemberSchema>();
            var names = new string[schema.MemberCount];

            for (var i = 0; i < routes.Length; i++)
            {
                var member = schema.Member(i);
                if (response)
                {
                    routes[i] = RouteResponseMember(member);
                }
                else
                {
                    routes[i] = RouteRequestMember(member);
                    names[i] = routes[i] == HttpRoute.Header ? member.Http.Header : routes[i] == HttpRoute.Query ? member.Http.Query : null;
                    if (routes[i] == HttpRoute.Label)
                        labels.Add(member);
                    // An idempotency token is filled in when unset, so it is never required from the caller.
                    else if (routes[i] == HttpRoute.Query && member.Required && !member.IdempotencyToken)
                        requiredQuery.Add(member);
                }
            }

            foreach (var route in routes)
            {
                if (route == HttpRoute.Header || route == HttpRoute.PrefixHeaders || route == HttpRoute.ResponseCode)
                {
                    HasHttpMessageMembers = true;
                    break;
                }
            }

            if (response && HasHttpMessageMembers)
            {
                Dictionary<string, int> headerMembers = null;
                var otherBound = new List<int>();
                for (var i = 0; i < routes.Length; i++)
                {
                    if (routes[i] == HttpRoute.Header)
                        (headerMembers ??= new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase))[schema.Member(i).Http.Header] = i;
                    else if (routes[i] == HttpRoute.PrefixHeaders || routes[i] == HttpRoute.ResponseCode)
                        otherBound.Add(i);
                }
                ResponseHeaderMembers = headerMembers;
                PrefixHeadersAndStatusMembers = otherBound.ToArray();
            }

            if (Payload != null)
            {
                if (HasBodyMembers && !response)
                    throw new AmazonClientException($"{schema.Name} has an httpPayload member '{Payload.Name}' next to members without an HTTP binding.");
                PayloadKind = KindOf(Payload);
            }

#if NET8_0_OR_GREATER
            if (!response)
            {
                var headersFrom = new int[routes.Length + 1];
                for (var i = routes.Length - 1; i >= 0; i--)
                    headersFrom[i] = headersFrom[i + 1] + (routes[i] == HttpRoute.Header ? 1 : 0);
                HeadersFrom = headersFrom;
            }
#endif

            Routes = routes;
            Names = names;
            Labels = labels.ToArray();
            RequiredQuery = requiredQuery.ToArray();
        }

        private HttpRoute RouteRequestMember(MemberSchema member)
        {
            switch (member.RequestRoute)
            {
                case HttpRoute.Query:
                case HttpRoute.QueryParams:
                    HasQuery = true;
                    break;
                case HttpRoute.Payload:
                    return BindPayload(member);
                case HttpRoute.Body:
                    return BindBodyMember();
            }
            return member.RequestRoute;
        }

        internal static HttpRoute GetRequestRoute(HttpMemberBinding binding)
        {
            if (binding.Query != null)
                return HttpRoute.Query;
            if (binding.Header != null)
                return HttpRoute.Header;
            if (binding.PrefixHeaders != null)
                return HttpRoute.PrefixHeaders;
            if (binding.Label)
                return HttpRoute.Label;
            if (binding.Payload)
                return HttpRoute.Payload;
            if (binding.QueryParams)
                return HttpRoute.QueryParams;
            return HttpRoute.Body;
        }

        // On a response a label, query or query parameters member is a body member, and an error has no payload binding.
        private HttpRoute RouteResponseMember(MemberSchema member)
        {
            if (member.Http.Header != null)
                return HttpRoute.Header;
            if (member.Http.PrefixHeaders != null)
                return HttpRoute.PrefixHeaders;
            if (member.Http.ResponseCode)
                return HttpRoute.ResponseCode;
            if (member.Http.Payload && !(Schema is ErrorSchema))
                return BindPayload(member);
            return BindBodyMember();
        }

        private HttpRoute BindPayload(MemberSchema member)
        {
            if (Payload != null)
                throw new AmazonClientException($"{Schema.Name} has more than one httpPayload member ('{Payload.Name}' and '{member.Name}').");
            Payload = member;
            return HttpRoute.Payload;
        }

        private HttpRoute BindBodyMember()
        {
            HasBodyMembers = true;
            return HttpRoute.Body;
        }

        public static HttpBindingInfo Create(StructureSchema schema) => new HttpBindingInfo(schema, response: false);

        public static HttpBindingInfo CreateForResponse(StructureSchema schema) => new HttpBindingInfo(schema, response: true);

        private static PayloadKind KindOf(MemberSchema payload)
        {
            switch (payload.Target.Type)
            {
                case ShapeType.String:
                    return PayloadKind.Text;
                case ShapeType.Blob:
                    return PayloadKind.Blob;
                case ShapeType.Document:
                    return PayloadKind.Document;
                case ShapeType.Structure:
                    return PayloadKind.Structure;
                case ShapeType.Union:
                    return PayloadKind.Structure;
                default:
                    throw new AmazonClientException($"The httpPayload member '{payload.Name}' targets a {payload.Target.Type}; only a string, blob, structure, union or document can be a payload.");
            }
        }

        public StructureSchema Schema { get; }

        /// <summary>The route of each member, by member index.</summary>
        public HttpRoute[] Routes { get; }

        /// <summary>The header or query string parameter name of each request member bound to one, by member index.</summary>
        public string[] Names { get; }

#if NET8_0_OR_GREATER
        /// <summary>How many request members bound to a header are at or after each member index.</summary>
        public int[] HeadersFrom { get; }
#endif

        /// <summary>The label members in schema order; each must be set.</summary>
        public MemberSchema[] Labels { get; }

        /// <summary>The query members that must be set, in schema order.</summary>
        public MemberSchema[] RequiredQuery { get; }

        /// <summary>The <c>httpPayload</c> member, or null.</summary>
        public MemberSchema Payload { get; private set; }

        public PayloadKind PayloadKind { get; }

        /// <summary>Some member has no HTTP binding, so the body is an object holding those members.</summary>
        public bool HasBodyMembers { get; private set; }

        /// <summary>There is a payload or body members. Decided by the schema, not the values: an operation whose body members are all unset still sends <c>{}</c>.</summary>
        public bool HasBody => Payload != null || HasBodyMembers;

        /// <summary>For a response, the index of each member bound to a header, by the header's name (case-insensitive), or null.</summary>
        public Dictionary<string, int> ResponseHeaderMembers { get; }

        /// <summary>For a response with members bound to the HTTP message, the indexes of those bound to the prefix headers or the status code.</summary>
        public int[] PrefixHeadersAndStatusMembers { get; }

        /// <summary>Some member is bound to a header, the prefix headers or the status code.</summary>
        public bool HasHttpMessageMembers { get; private set; }

        /// <summary>Some member is a query member or the query parameters map; the request then reads its parameters as the query string.</summary>
        public bool HasQuery { get; private set; }
    }
}
