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
using System.Text;
using Amazon.Util.Internal;

namespace Amazon.Runtime.Internal.UserAgent
{
    /// <summary>
    /// Represents the User Agent details, including tracked features under User Agent 2.1 (UA2.1).
    /// This class ensures that feature metrics are collected efficiently and the final
    /// User-Agent string is generated only when needed.
    /// </summary>
    public class UserAgentDetails
    {
        private const int MaxFeatureListBytes = 1024; // 1 KB limit on the comma-separated feature IDs, excluding "m/"
        private CompactStringSet _trackedFeatureIds;
        private CompactStringSet _userAgentCustomComponents;

        /// <summary>
        /// Gets the list of tracked feature IDs.
        /// </summary>
        public IEnumerable<string> TrackedFeatureIds => _trackedFeatureIds.ToEnumerable();

        /// <summary>
        /// Adds a component to the user-agent string. 
        /// </summary>
        /// <param name="component">The user-agent component to append.</param>
        public void AddUserAgentComponent(string component)
        {
            if (!string.IsNullOrWhiteSpace(component))
            {
                _userAgentCustomComponents.Add(component.Trim());
            }
        }

        /// <summary>
        /// Adds a feature metric to be included in the User-Agent string.
        /// Duplicate entries are ignored.
        /// </summary>
        /// <param name="featureId">The feature metric ID to track.</param>
        public void AddFeature(UserAgentFeatureId featureId)
        {
            if (featureId == null) return;
            _trackedFeatureIds.Add(featureId.Value);
        }

        /// <summary>
        /// Returns the user agent components that were explicitly added via AddUserAgentComponent,
        /// </summary>
        public string GetCustomUserAgentComponents()
        {
            return _userAgentCustomComponents.Join(" ");
        }

        /// <summary>
        /// Appends the metrics user-agent to the existing user-agent and returns the full string.
        /// </summary>
        /// <returns>The final user-agent string including metrics data.</returns>
        public string GenerateUserAgentWithMetrics()
        {
            var customComponents = _userAgentCustomComponents.Join(" ");
            var metrics = GenerateMetricsUserAgent();
            return metrics.Length == 0 ? customComponents : string.Concat(customComponents, " ", metrics);
        }

        /// <summary>
        /// Creates an entry holding <see cref="GenerateUserAgentWithMetrics"/> and the components and features
        /// (in order) it was generated from.
        /// </summary>
        internal GeneratedUserAgent CreateGeneratedUserAgent()
        {
            return new GeneratedUserAgent(
                _userAgentCustomComponents.ToArray(),
                _trackedFeatureIds.ToArray(),
                GenerateUserAgentWithMetrics());
        }

        /// <summary>
        /// Returns true if <paramref name="cached"/> was generated from the same components and features
        /// (same values in the same order) as this instance.
        /// </summary>
        internal bool Matches(GeneratedUserAgent cached)
        {
            return cached != null &&
                _userAgentCustomComponents.SequenceEqual(cached.Components) &&
                _trackedFeatureIds.SequenceEqual(cached.FeatureIds);
        }

        /// <summary>
        /// Copies the custom components and tracked features of <paramref name="source"/> into this instance,
        /// skipping those it already has.
        /// </summary>
        internal void MergeFrom(UserAgentDetails source)
        {
            if (source == null)
                return;

            int componentCount = source._userAgentCustomComponents.Count;
            for (int i = 0; i < componentCount; i++)
            {
                _userAgentCustomComponents.Add(source._userAgentCustomComponents[i]);
            }

            int featureCount = source._trackedFeatureIds.Count;
            for (int i = 0; i < featureCount; i++)
            {
                _trackedFeatureIds.Add(source._trackedFeatureIds[i]);
            }
        }

        /// <summary>
        /// Generates the User-Agent metrics section: "m/" followed by the comma-separated feature IDs.
        /// The list, excluding the "m/" prefix, is cut after the last whole ID that fits in <see cref="MaxFeatureListBytes"/>.
        /// </summary>
        /// <returns>The metrics section, or an empty string if there are no feature IDs or the first one doesn't fit.</returns>
        private string GenerateMetricsUserAgent()
        {
            var metrics = new StringBuilder("m/");
            int listBytes = 0;
            int featureCount = _trackedFeatureIds.Count;
            for (int i = 0; i < featureCount; i++)
            {
                var featureId = _trackedFeatureIds[i];
                var separatorBytes = i == 0 ? 0 : 1;
                listBytes += separatorBytes + Encoding.UTF8.GetByteCount(featureId);
                if (listBytes > MaxFeatureListBytes)
                {
                    if (i == 0)
                        return string.Empty;
                    break;
                }

                if (i > 0)
                    metrics.Append(',');
                metrics.Append(featureId);
            }

            return featureCount == 0 ? string.Empty : metrics.ToString();
        }

        /// <summary>
        /// Insertion-ordered string set storing up to 4 items inline without heap allocations,
        /// spilling to a list for larger sets. Typical AWS requests track 2-4 components and 2-4 feature IDs.
        /// </summary>
        private struct CompactStringSet
        {
            private string _item0;
            private string _item1;
            private string _item2;
            private string _item3;
            private List<string> _overflow;
            private int _count;

            public int Count => _count;

            public string this[int index] => index switch
            {
                0 => _item0,
                1 => _item1,
                2 => _item2,
                3 => _item3,
                _ => _overflow[index - 4]
            };

            public void Add(string value)
            {
                for (int i = 0; i < _count; i++)
                {
                    if (string.Equals(this[i], value, StringComparison.Ordinal))
                        return;
                }

                switch (_count)
                {
                    case 0: _item0 = value; break;
                    case 1: _item1 = value; break;
                    case 2: _item2 = value; break;
                    case 3: _item3 = value; break;
                    default:
                        _overflow ??= new List<string>(4);
                        _overflow.Add(value);
                        break;
                }
                _count++;
            }

            public bool SequenceEqual(string[] values)
            {
                if (_count != values.Length)
                    return false;

                for (int i = 0; i < _count; i++)
                {
                    if (!string.Equals(this[i], values[i], StringComparison.Ordinal))
                        return false;
                }
                return true;
            }

            public string[] ToArray()
            {
                if (_count == 0)
                    return Array.Empty<string>();

                var result = new string[_count];
                for (int i = 0; i < _count; i++)
                {
                    result[i] = this[i];
                }
                return result;
            }

            public IEnumerable<string> ToEnumerable()
            {
                if (_count == 0)
                    return Array.Empty<string>();

                return ToArray();
            }

            public string Join(string separator)
            {
                switch (_count)
                {
                    case 0: return string.Empty;
                    case 1: return _item0;
                    case 2: return string.Concat(_item0, separator, _item1);
                    case 3: return string.Concat(_item0, separator, _item1, separator, _item2);
                    default:
                        var sb = new StringBuilder();
                        sb.Append(_item0);
                        for (int i = 1; i < _count; i++)
                        {
                            sb.Append(separator);
                            sb.Append(this[i]);
                        }
                        return sb.ToString();
                }
            }
        }
    }

    /// <summary>
    /// A generated User-Agent string together with the ordered components and feature ids it was generated from.
    /// </summary>
    internal sealed class GeneratedUserAgent
    {
        internal GeneratedUserAgent(string[] components, string[] featureIds, string value)
        {
            Components = components;
            FeatureIds = featureIds;
            Value = value;
        }

        internal string[] Components { get; }
        internal string[] FeatureIds { get; }
        internal string Value { get; }
    }

    /// <summary>
    /// The User-Agent components that depend only on client settings, together with the settings they were built from.
    /// </summary>
    internal sealed class ClientUserAgent
    {
        private readonly string _userAgent;
        private readonly string _clientAppId;
        private readonly bool _initializeCollections;

        internal ClientUserAgent(IClientConfig config, bool isAsync)
        {
            _userAgent = config.UserAgent;
            _clientAppId = config.ClientAppId;
            _initializeCollections = AWSConfigs.InitializeCollections;

            var details = new UserAgentDetails();
            details.AddUserAgentComponent(InternalSDKUtils.ReplaceInvalidUserAgentCharacters(_userAgent));
            if (!string.IsNullOrEmpty(_clientAppId))
                details.AddUserAgentComponent($"app/{InternalSDKUtils.ReplaceInvalidUserAgentCharacters(_clientAppId)}");
            details.AddUserAgentComponent(isAsync ? "md/ClientAsync" : "md/ClientSync");
            details.AddUserAgentComponent(_initializeCollections ? "cfg/init-coll#1" : "cfg/init-coll#0");
            Components = details.GetCustomUserAgentComponents();
        }

        /// <summary>
        /// The space-separated components.
        /// </summary>
        internal string Components { get; }

        /// <summary>
        /// Returns true if <paramref name="config"/> still has the settings the components were built from.
        /// </summary>
        internal bool IsCurrent(IClientConfig config)
        {
            return string.Equals(_userAgent, config.UserAgent, StringComparison.Ordinal) &&
                string.Equals(_clientAppId, config.ClientAppId, StringComparison.Ordinal) &&
                _initializeCollections == AWSConfigs.InitializeCollections;
        }
    }
}
