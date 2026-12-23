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

using System.Collections.Generic;
using System.Threading;
using Amazon.Util.Internal;

namespace Amazon.Runtime.Internal.UserAgent
{
    /// <summary>
    /// The sanitized, client-scoped User-Agent components (the SDK/service text, <c>app/</c>,
    /// <c>md/ClientSync|ClientAsync</c> and <c>cfg/init-coll#</c>) rendered once and reused across calls.
    /// Each entry remembers the inputs it was built from so a changed client setting rebuilds it.
    /// </summary>
    internal sealed class ClientUserAgentComponents
    {
        private ClientUserAgentComponents(string userAgent, string clientAppId, bool isAsync, bool initializeCollections, string value)
        {
            UserAgent = userAgent;
            ClientAppId = clientAppId;
            IsAsync = isAsync;
            InitializeCollections = initializeCollections;
            Value = value;
        }

        internal string UserAgent { get; }
        internal string ClientAppId { get; }
        internal bool IsAsync { get; }
        internal bool InitializeCollections { get; }

        /// <summary>
        /// The space-separated components, or an empty string when there are none.
        /// </summary>
        internal string Value { get; }

        internal bool Matches(string userAgent, string clientAppId, bool isAsync, bool initializeCollections)
        {
            return IsAsync == isAsync &&
                InitializeCollections == initializeCollections &&
                string.Equals(UserAgent, userAgent) &&
                string.Equals(ClientAppId, clientAppId);
        }

        /// <summary>
        /// Returns the client-scoped components for <paramref name="config"/>, reusing the entry cached on
        /// <see cref="ClientConfig"/> while its inputs are unchanged.
        /// </summary>
        internal static string Get(IClientConfig config, bool isAsync)
        {
            var userAgent = config.UserAgent;
            var clientAppId = config.ClientAppId;
            var initializeCollections = AWSConfigs.InitializeCollections;

            var clientConfig = config as ClientConfig;
            if (clientConfig == null)
                return Build(userAgent, clientAppId, isAsync, initializeCollections);

            return isAsync
                ? GetOrBuild(ref clientConfig._asyncUserAgentComponents, userAgent, clientAppId, isAsync, initializeCollections)
                : GetOrBuild(ref clientConfig._syncUserAgentComponents, userAgent, clientAppId, isAsync, initializeCollections);
        }

        private static string GetOrBuild(ref ClientUserAgentComponents slot, string userAgent, string clientAppId, bool isAsync, bool initializeCollections)
        {
            var cached = Volatile.Read(ref slot);
            if (cached != null && cached.Matches(userAgent, clientAppId, isAsync, initializeCollections))
                return cached.Value;

            var created = new ClientUserAgentComponents(userAgent, clientAppId, isAsync, initializeCollections,
                Build(userAgent, clientAppId, isAsync, initializeCollections));
            Volatile.Write(ref slot, created);
            return created.Value;
        }

        /// <summary>
        /// Renders the same text that adding each component separately through
        /// <see cref="UserAgentDetails.AddUserAgentComponent"/> would produce.
        /// </summary>
        internal static string Build(string userAgent, string clientAppId, bool isAsync, bool initializeCollections)
        {
            var parts = new List<string>(4);
            AddPart(parts, userAgent == null ? null : InternalSDKUtils.ReplaceInvalidUserAgentCharacters(userAgent));
            if (!string.IsNullOrEmpty(clientAppId))
                AddPart(parts, "app/" + InternalSDKUtils.ReplaceInvalidUserAgentCharacters(clientAppId));
            AddPart(parts, isAsync ? "md/ClientAsync" : "md/ClientSync");
            AddPart(parts, initializeCollections ? "cfg/init-coll#1" : "cfg/init-coll#0");
            return string.Join(" ", parts);
        }

        private static void AddPart(List<string> parts, string part)
        {
            if (string.IsNullOrWhiteSpace(part))
                return;
            part = part.Trim();
            if (!parts.Contains(part))
                parts.Add(part);
        }
    }
}
