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
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using ThirdParty.RuntimeBackports;

namespace Amazon.DynamoDBv2.DataModel
{
    /// <summary>
    /// Finds the constructor a type is created with, trying each accepted parameter list in order, and keeps it.
    /// Searching again for every object is slow, and the runtime generates a new invoke stub for a
    /// ConstructorInfo that nothing holds on to.
    /// </summary>
    internal sealed class ConstructorCache
    {
        private readonly Type[][] _parameterLists;
        private readonly ConcurrentDictionary<Type, ConstructorInfo> _constructors = new();

        public ConstructorCache(params Type[][] parameterLists)
        {
            _parameterLists = parameterLists;
        }

        /// <summary>The constructor to create the type with, or null when it cannot be created.</summary>
        public ConstructorInfo Get([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] Type type)
        {
            if (!_constructors.TryGetValue(type, out var constructor))
            {
                constructor = Find(type);
                if (Utils.CanCache(type))
                {
                    _constructors[type] = constructor;
                }
            }
            return constructor;
        }

        private ConstructorInfo Find([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] Type type)
        {
            bool candidate = type.IsClass && !type.IsInterface && !type.IsAbstract && !type.IsGenericTypeDefinition && !type.ContainsGenericParameters;
            if (!candidate)
            {
                return null;
            }

            foreach (var parameterList in _parameterLists)
            {
                var constructor = type.GetConstructor(parameterList);
                if (constructor != null)
                {
                    return constructor;
                }
            }
            return null;
        }
    }
}
