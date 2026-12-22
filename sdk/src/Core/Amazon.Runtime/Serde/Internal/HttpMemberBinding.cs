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

namespace Amazon.Runtime.Serde.Internal
{
    /// <summary>Where the HTTP protocols put a member. A member with none of these is a body member.</summary>
    public sealed class HttpMemberBinding
    {
        internal static readonly HttpMemberBinding None = new HttpMemberBinding();

        /// <summary>The <c>httpLabel</c> trait: the member fills <c>{Name}</c> in the URI.</summary>
        public bool Label { get; init; }

        // TODO: a legacy generator customization, not a Smithy trait. Remove it with the legacy marshallers; the member is public, so mark it [Obsolete] for a release first.
        /// <summary>
        /// The <c>skipUriPropertyValidation</c> customization: an unset label is sent as an empty segment instead of
        /// failing the request (Glacier's <c>accountId</c>, which a handler replaces with the caller's account).
        /// </summary>
        public bool SkipLabelValidation { get; init; }

        /// <summary>The <c>httpQuery</c> trait: the query string parameter name.</summary>
        public string Query { get; init; }

        /// <summary>The <c>httpQueryParams</c> trait: the map's entries are query string parameters.</summary>
        public bool QueryParams { get; init; }

        /// <summary>The <c>httpHeader</c> trait: the header name.</summary>
        public string Header { get; init; }

        /// <summary>The <c>httpPrefixHeaders</c> trait: the header name prefix, possibly empty.</summary>
        public string PrefixHeaders { get; init; }

        /// <summary>The <c>httpPayload</c> trait: the member is the whole body.</summary>
        public bool Payload { get; init; }

        /// <summary>The <c>httpResponseCode</c> trait: the member is the HTTP status code of a response.</summary>
        public bool ResponseCode { get; init; }

        /// <summary>Read from a response's headers or status code, not its body.</summary>
        internal bool BindsToResponseMessage => Header != null || PrefixHeaders != null || ResponseCode;

        /// <summary>The <c>hostLabel</c> trait: the member fills <c>{Name}</c> in the operation's host prefix, in addition to its own binding.</summary>
        public bool HostLabel { get; init; }
    }
}
