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

using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using Amazon.Util;
using Amazon.Util.Internal;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using ThirdParty.RuntimeBackports;
using Expression = System.Linq.Expressions.Expression;

namespace Amazon.DynamoDBv2.DataModel
{
    public partial class DynamoDBContext
    {
        #region Versioning

        internal static void SetNewVersion(ItemStorage storage)
        {
            if (!storage.Config.HasVersion) return;

            string versionAttributeName = storage.Config.VersionPropertyStorage.AttributeName;

            if (storage.Document.TryGetValue(versionAttributeName, out DynamoDBEntry versionEntry) && versionEntry is Primitive version && version.Value != null)
            {
                if (version.Type != DynamoDBEntryType.Numeric) throw new InvalidOperationException("Version property must be numeric");
                IncrementVersion(storage.Config.VersionPropertyStorage.MemberType, ref version);
                storage.Document[versionAttributeName] = version;
            }
            else
            {
                storage.Document[versionAttributeName] = new Primitive("0", true);
            }
        }

        private static void IncrementVersion(Type memberType, ref Primitive version)
        {
            if (memberType.IsAssignableFrom(typeof(Byte))) version = version.AsByte() + 1;
            else if (memberType.IsAssignableFrom(typeof(SByte))) version = version.AsSByte() + 1;
            else if (memberType.IsAssignableFrom(typeof(int))) version = version.AsInt() + 1;
            else if (memberType.IsAssignableFrom(typeof(uint))) version = version.AsUInt() + 1;
            else if (memberType.IsAssignableFrom(typeof(long))) version = version.AsLong() + 1;
            else if (memberType.IsAssignableFrom(typeof(ulong))) version = version.AsULong() + 1;
            else if (memberType.IsAssignableFrom(typeof(short))) version = version.AsShort() + 1;
            else if (memberType.IsAssignableFrom(typeof(ushort))) version = version.AsUShort() + 1;
        }

        private static Document CreateExpectedDocumentForVersion(ItemStorage storage)
        {
            Document document = new Document();
            if (storage.Config.HasVersion)
            {
                string versionAttributeName = storage.Config.VersionPropertyStorage.AttributeName;
                if (storage.CurrentVersion == null)
                {
                    document[versionAttributeName] = null;
                }
                else
                {
                    document[versionAttributeName] = storage.CurrentVersion;
                }
            }
            return document;
        }

        internal static DocumentModel.Expression CreateConditionExpressionForVersion(ItemStorage storage, DynamoDBEntry.AttributeConversionConfig conversionConfig)
        {
            if (!storage.Config.HasVersion) return new DocumentModel.Expression();

            bool shouldExist = storage.CurrentVersion?.ConvertToExpectedAttributeValue(conversionConfig).Exists ?? false;
            string variableName = Common.GetVariableName("version");
            string attributeReference = Common.GetAttributeReference(variableName);
            string versionAttributeName = storage.Config.VersionPropertyStorage.AttributeName;

            if (!shouldExist)
            {
                return new DocumentModel.Expression
                {
                    ExpressionStatement = $"attribute_not_exists({attributeReference})",
                    ExpressionAttributeNames = { [attributeReference] = versionAttributeName }
                };
            }

            string attributeValueReference = Common.GetAttributeValueReference(variableName);
            return new DocumentModel.Expression
            {
                ExpressionStatement = $"{attributeReference} = {attributeValueReference}",
                ExpressionAttributeNames = { [attributeReference] = versionAttributeName },
                ExpressionAttributeValues = { [attributeValueReference] = storage.CurrentVersion }
            };
        }

        #endregion

        #region Atomic counters

        internal static DocumentModel.UpdateExpression BuildCounterUpdateExpression(ItemStorage storage)
        {
            var atomicCounters = GetCounterProperties(storage);
            DocumentModel.UpdateExpression counterExpression = null;

            if (atomicCounters.Length != 0)
            {
                counterExpression = CreateUpdateExpressionForCounterProperties(atomicCounters);
            }

            return counterExpression;
        }

        private static PropertyStorage[] GetCounterProperties(ItemStorage storage)
        {
            // Ignored properties are excluded at every level: [DynamoDBIgnore] means the attribute is not persisted,
            // so it must not appear in an update expression either, where it would change server-side state.
            var counterProperties = storage.Config.BaseTypeStorageConfig.Properties.
                Where(propertyStorage => propertyStorage.IsCounter && !propertyStorage.IsIgnored).ToArray();
            var flatten = storage.Config.BaseTypeStorageConfig.Properties.
                Where(propertyStorage => !propertyStorage.IsIgnored && propertyStorage.FlattenProperties.Any()).ToArray();
            while (flatten.Any())
            {
                var flattenCounters = flatten.SelectMany(p => p.FlattenProperties.Where(fp => fp.IsCounter && !fp.IsIgnored)).ToArray();
                counterProperties = counterProperties.Concat(flattenCounters).ToArray();
                flatten = flatten.SelectMany(p => p.FlattenProperties.Where(fp => !fp.IsIgnored && fp.FlattenProperties.Any())).ToArray();
            }

            return counterProperties;
        }

        private static UpdateExpression CreateUpdateExpressionForCounterProperties(PropertyStorage[] counterPropertyStorages)
        {
            if (counterPropertyStorages.Length == 0) return null;

            var updateExpression = new UpdateExpression();

            foreach (var propertyStorage in counterPropertyStorages)
            {
                string startValueName = Common.GetAttributeValueReference($"{propertyStorage.AttributeName}Start");
                string deltaValueName = Common.GetAttributeValueReference($"{propertyStorage.AttributeName}Delta");
                string counterAttributeName = Common.GetAttributeReference(propertyStorage.AttributeName);

                updateExpression.AddStatement(
                    UpdateExpression.OperationSet,
                    $"{counterAttributeName} = if_not_exists({counterAttributeName},{startValueName}) + {deltaValueName}");

                updateExpression.ExpressionAttributeNames[counterAttributeName] = propertyStorage.AttributeName;
                updateExpression.ExpressionAttributeValues[deltaValueName] = propertyStorage.CounterDelta;

                // CounterDelta is being subtracted from CounterStartValue to compensate it being added back to the starting value
                updateExpression.ExpressionAttributeValues[startValueName] =
                    propertyStorage.CounterStartValue - propertyStorage.CounterDelta;
            }

            return updateExpression;
        }

        #endregion

        internal static HashSet<string> GetUpdateIfNotExistsAttributeNames(ItemStorage storage)
        {
            // Ignored properties are excluded at every level, for the same reason as in GetCounterProperties.
            var baseProperties = storage.Config.BaseTypeStorageConfig.Properties.Where(p => !p.IsIgnored).ToList();
            var ifNotExistsProperties = new List<PropertyStorage>();
            var stack = new Stack<PropertyStorage>(baseProperties.Where(p => p.FlattenProperties.Any()));

            ifNotExistsProperties.AddRange(baseProperties.Where(p => p.UpdateBehaviorMode == UpdateBehavior.IfNotExists));

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                foreach (var fp in current.FlattenProperties)
                {
                    if (fp.IsIgnored) continue;

                    if (fp.UpdateBehaviorMode == UpdateBehavior.IfNotExists)
                        ifNotExistsProperties.Add(fp);
                    if (fp.FlattenProperties.Any())
                        stack.Push(fp);
                }
            }

            return new HashSet<string>(ifNotExistsProperties.Select(p => p.AttributeName));
        }


        #region Table methods

        // Retrieves the target table for the specified type
        private Table GetTargetTableInternal<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(DynamoDBFlatConfig flatConfig)
        {
            Type type = typeof(T);
            ItemStorageConfig storageConfig = StorageConfigCache.GetConfig(type, flatConfig);
            Table table = GetTargetTable(storageConfig, flatConfig, Table.DynamoDBConsumer.DocumentModel);
            return table;
        }

        // Retrieves a new instance of a table configured for the given storage and flat configs.
        internal Table GetTargetTable(ItemStorageConfig storageConfig, DynamoDBFlatConfig flatConfig,
            Table.DynamoDBConsumer consumer = Table.DynamoDBConsumer.DataModel)
        {
            if (flatConfig == null)
                throw new ArgumentNullException("flatConfig");

            string tableName = GetTableName(storageConfig.TableName, flatConfig);
            var unconfiguredTable = GetUnconfiguredTable(tableName, flatConfig.DisableFetchingTableMetadata);
            ValidateConfigAgainstTable(storageConfig, unconfiguredTable);

            var tableConfig = new TableConfig(tableName, flatConfig.Conversion, consumer,
                storageConfig.AttributesToStoreAsEpoch, storageConfig.AttributesToStoreAsEpochLong, flatConfig.IsEmptyStringValueEnabled,
                flatConfig.MetadataCachingMode);
            var table = unconfiguredTable.Copy(tableConfig);
            return table;
        }

        // This is the call we want to avoid with disableFetchingTableMetadata = true, but as long as we still support false, we still need to call the discouraged sync-over-async 'Table.LoadTable(Client, emptyConfig)'
#pragma warning disable CS0618

        // Retrieves Config-less Table from cache or constructs it on cache-miss
        // This Table should not be used for data operations.
        // To use for data operations, Copy with a TableConfig first.
        internal Table GetUnconfiguredTable(string tableName, bool disableFetchingTableMetadata = false)
        {
            Table table;

            try
            {
                _readerWriterLockSlim.EnterReadLock();

                if (tablesMap.TryGetValue(tableName, out table))
                {
                    return table;
                }
            }
            finally
            {
                if (_readerWriterLockSlim.IsReadLockHeld)
                {
                    _readerWriterLockSlim.ExitReadLock();
                }
            }

            try
            {
                _readerWriterLockSlim.EnterWriteLock();

                // Check to see if another thread got the write lock before this thread and filled the cache.
                if (tablesMap.TryGetValue(tableName, out table))
                {
                    return table;
                }


                if (disableFetchingTableMetadata)
                {
                    return null;
                }

                var emptyConfig = new TableConfig(tableName, conversion: null, consumer: Table.DynamoDBConsumer.DataModel,
                    storeAsEpoch: null, storeAsEpochLong: null, isEmptyStringValueEnabled: false, metadataCachingMode: Config.MetadataCachingMode);
                table = Table.LoadTable(Client, emptyConfig) as Table;
                tablesMap[tableName] = table;

                return table;
            }
            finally
            {
                if (_readerWriterLockSlim.IsWriteLockHeld)
                {
                    _readerWriterLockSlim.ExitWriteLock();
                }
            }
        }

#pragma warning restore CS0618

        /// <summary>
        /// Stores a table in the cache if there is not an existing entry for the given key
        /// </summary>
        /// <param name="tableName">Name of the table used as the cache key</param>
        /// <param name="tableToStore">Table to store if not already present in the cache</param>
        /// <returns>Table that was either found in the cache or newly stored</returns>
        internal void StoreUnconfiguredTable(string tableName, Table tableToStore)
        {
            try
            {
                _readerWriterLockSlim.EnterReadLock();

                // Check to see if the cache was filled since this was invoked
                if (tablesMap.TryGetValue(tableName, out Table table))
                {
                    return;
                }
            }
            finally
            {
                if (_readerWriterLockSlim.IsReadLockHeld)
                {
                    _readerWriterLockSlim.ExitReadLock();
                }
            }

            try
            {
                _readerWriterLockSlim.EnterWriteLock();

                // Check to see if the cache was filled since this was invoked
                if (tablesMap.TryGetValue(tableName, out Table table))
                {
                    return;
                }

                tablesMap.Add(tableName, tableToStore);

                return;
            }
            finally
            {
                if (_readerWriterLockSlim.IsWriteLockHeld)
                {
                    _readerWriterLockSlim.ExitWriteLock();
                }
            }
        }

        internal static string GetTableName(string baseTableName, DynamoDBFlatConfig flatConfig)
        {
            if (flatConfig == null)
                throw new ArgumentNullException("flatConfig");

            string tableName = baseTableName;

            if (!string.IsNullOrEmpty(flatConfig.OverrideTableName))
                tableName = flatConfig.OverrideTableName;
            if (!string.IsNullOrEmpty(flatConfig.TableNamePrefix))
                tableName = flatConfig.TableNamePrefix + tableName;

            return tableName;
        }

        private static void ValidateConfigAgainstTable(ItemStorageConfig config, Table table)
        {
            CompareKeys(config, table, table.HashKeys, config.HashKeyPropertyNames, "hash");
            CompareKeys(config, table, table.RangeKeys, config.RangeKeyPropertyNames, "range");
        }
        private static void CompareKeys(ItemStorageConfig config, Table table, List<string> attributes, List<string> properties, string keyType)
        {
            if (attributes.Count != properties.Count)
                throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture,
                    "Number of {0} keys on table {1} does not match number of hash keys on type {2}",
                    keyType, table.TableName, config.BaseTypeStorageConfig.TargetType.FullName));
            foreach (string hashProperty in properties)
            {
                PropertyStorage property = config.BaseTypeStorageConfig.GetPropertyStorage(hashProperty);
                if (!attributes.Contains(property.AttributeName))
                    throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture,
                        "Key property {0} on type {1} does not correspond to a {2} key on table {3}",
                        hashProperty, config.BaseTypeStorageConfig.TargetType.FullName, keyType, table.TableName));
            }
        }

        #endregion

        #region Marshalling/unmarshalling

        // Check if DynamoDBEntry is supported
        private static bool ShouldSave(DynamoDBEntry entry, bool ignoreNullValues)
        {
            if (entry == null)
            {
                if (ignoreNullValues)
                    return false;
                else
                    return true;
            }

            var primitive = entry as Primitive;
            if (primitive != null)
                return (primitive.Value != null);

            var primitiveList = entry as PrimitiveList;
            if (primitiveList != null)
                return (primitiveList.Entries != null && primitiveList.Entries.Count > 0);

            var dynamoDBBool = entry as DynamoDBBool;
            if (dynamoDBBool != null)
                return true;

            var dynamoDBNull = entry as DynamoDBNull;
            if (dynamoDBNull != null)
                return true;

            var dynamoDBList = entry as DynamoDBList;
            if (dynamoDBList != null)
                return (dynamoDBList.Entries != null);

            var document = entry as Document;
            if (document != null)
                return true;

            throw new InvalidOperationException("Unrecognized DynamoDBEntry object");
        }

        /// <summary>
        /// Deserializes a DynamoDB document to an object
        /// </summary>
        private T DocumentToObject<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(ItemStorage storage, DynamoDBFlatConfig flatConfig)
        {
            Type type = typeof(T);
            var instance = DocumentToObject(type, storage, flatConfig);

            // There is no document when the item does not exist. A reference type yields null, as it always has;
            // a value type cannot hold null, so it yields default(T) rather than failing the cast.
            return instance == null ? default : (T)instance;
        }

        private object DocumentToObject([DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] Type objectType, ItemStorage storage, DynamoDBFlatConfig flatConfig)
        {
            if (storage == null) throw new ArgumentNullException("storage");

            if (storage.Document == null) return null;

            StorageConfig storageTypeConfig = null;

            // Check if polymorphic types should be used and if the derived type exists in the document
            if (storage.Config.StorePolymorphicTypes &&
                storage.Document.TryGetValue(flatConfig.DerivedTypeAttributeName, out var typeValue))
            {
                var derivedType = typeValue.AsString();
                storage.Config.PolymorphicTypesStorageConfig.TryGetValue(derivedType, out storageTypeConfig);
            }

            // If a valid derived type config was found, use it; otherwise, use the default object type
            var targetType = storageTypeConfig?.TargetType ?? objectType;

            object instance;
#if NET8_0_OR_GREATER
            var resolvedConfig = storageTypeConfig ?? storage.Config.BaseTypeStorageConfig;
            if (resolvedConfig.BindingConstructor != null)
            {
                instance = InstantiateWithConstructor(resolvedConfig, storage, flatConfig);
            }
            else if (targetType.IsValueType)
            {
                // Value types (e.g. a non-positional record struct) have no binding constructor and cannot use
                // the reference-type-only InstantiateConverter path. Start from a zero-initialized value and let
                // PopulateInstance assign its init/settable members (reflection SetValue mutates the boxed value).
                instance = GetTypeDefaultValue(targetType);
            }
            else
#endif
            {
                instance = Utils.InstantiateConverter(targetType, this);
            }

            PopulateInstance(storage, instance, flatConfig, storageTypeConfig);

            return instance;
        }

#if NET8_0_OR_GREATER
        /// <summary>
        /// Constructs an instance by binding stored attribute values to the parameters of the type's
        /// binding constructor (used for immutable types such as records). Members not bound to a
        /// constructor parameter are subsequently set by <see cref="PopulateInstance"/>.
        /// </summary>
        private object InstantiateWithConstructor(StorageConfig storageConfig, ItemStorage storage, DynamoDBFlatConfig flatConfig)
        {
            var arguments = storageConfig.ConstructorArguments;
            var values = new object[arguments.Length];
            var document = storage.Document;

            // Constructor arguments are deserialized here, before PopulateInstance runs, so nested casing
            // must be seeded now too: FromDynamoDBEntry recurses into nested objects, and an undecorated
            // nested member of a CamelCase root must resolve its camelCased attribute names (e.g. "city"),
            // not PascalCase. Because a constructor-bound member is set here and never revisited by
            // PopulateInstance, missing this would be unrepairable. Seed from the root type's casing and
            // restore afterward (flatConfig is shared), mirroring PopulateInstance / PopulateItemStorage.
            var previousInheritedCasing = flatConfig.InheritedAttributeCasing;
            flatConfig.InheritedAttributeCasing = Utils.GetInheritableCasing(storage.Config.AttributeCasing);

            try
            {
            // Track the document for the same reason PopulateInstance does: FromDynamoDBEntry recurses into
            // nested documents, so constructor arguments must participate in circular-reference detection too.
            using (flatConfig.State.Track(document))
            {
                for (int i = 0; i < arguments.Length; i++)
                {
                    var argument = arguments[i];
                    var propertyStorage = argument.Storage;

                    if (propertyStorage == null)
                    {
                        // The parameter is only matched by an ignored member, so it never has a stored value.
                        values[i] = GetConstructorArgumentDefault(argument);
                    }
                    else if (propertyStorage.ShouldFlattenChildProperties)
                    {
                        // A flattened member's children are stored under their own top-level attributes rather than
                        // under this member's attribute name. Only materialize it when at least one child attribute is
                        // present; otherwise (e.g. loading an older item saved before this flattened field existed)
                        // honor the constructor parameter default so an optional flattened parameter stays null/default
                        // instead of becoming a newly constructed child (which would also fail for an immutable child).
                        if (AnyFlattenedChildPresent(document, propertyStorage))
                        {
                            values[i] = CreateFlattenedMember(storage, flatConfig, document, propertyStorage);
                        }
                        else
                        {
                            values[i] = GetConstructorArgumentDefault(argument);
                        }
                    }
                    else if (document.TryGetValue(propertyStorage.AttributeName, out var entry) && ShouldSave(entry, true))
                    {
                        // Version, atomic counter, auto-generated timestamp and UpdateBehavior.IfNotExists members
                        // are rejected as constructor arguments by StorageConfig.ResolveConstructorArguments, so no
                        // server-managed state (such as storage.CurrentVersion) needs to be captured here.
                        var value = FromDynamoDBEntry(propertyStorage, entry, flatConfig);

                        // A stored DynamoDB NULL deserializes to null, which a non-nullable value-type parameter
                        // cannot represent. Treat it the same as a missing attribute so the parameter's declared
                        // default is honored, rather than letting the reflection binder silently substitute
                        // default(T) and discard that default.
                        values[i] = value == null && IsNonNullableValueType(argument.Parameter.ParameterType)
                            ? GetConstructorArgumentDefault(argument)
                            : value;
                    }
                    else
                    {
                        values[i] = GetConstructorArgumentDefault(argument);
                    }
                }
            }
            }
            finally
            {
                flatConfig.InheritedAttributeCasing = previousInheritedCasing;
            }

            return storageConfig.BindingConstructor.Invoke(values);
        }

        /// <summary>
        /// Whether <paramref name="type"/> is a value type that cannot hold null, that is a value type which is
        /// not <see cref="Nullable{T}"/>.
        /// </summary>
        private static bool IsNonNullableValueType(Type type)
        {
            return type.IsValueType && Nullable.GetUnderlyingType(type) == null;
        }

        /// <summary>
        /// Returns the value to bind when the stored item has no value for a constructor parameter: the
        /// parameter's own default when it declares one, otherwise <c>null</c>. This is what makes adding a member
        /// to an existing type safe, since items saved before the member existed still load.
        /// </summary>
        /// <remarks>
        /// <c>null</c> is correct even for a non-nullable value-type parameter. The reflection binder substitutes
        /// <c>default(T)</c> for a null argument, which is also what <see cref="ParameterInfo.DefaultValue"/>
        /// itself returns for a parameter declared <c>= default</c>.
        /// </remarks>
        private static object GetConstructorArgumentDefault(StorageConfig.ConstructorArgument argument)
        {
            return argument.Parameter.HasDefaultValue
                ? argument.Parameter.DefaultValue
                : null;
        }

        /// <summary>
        /// Determines whether the document contains at least one attribute belonging to a flattened member,
        /// descending through nested flattened members. Used to decide whether a flattened constructor argument
        /// should be materialized or left at its constructor-parameter default.
        /// </summary>
        private static bool AnyFlattenedChildPresent(Document document, PropertyStorage propertyStorage)
        {
            foreach (var child in propertyStorage.FlattenProperties)
            {
                // Denormalize omits ignored descendants, so an ignored attribute left behind in an older item is
                // not evidence that the flattened member exists.
                if (child.IsIgnored) continue;

                if (child.ShouldFlattenChildProperties)
                {
                    if (AnyFlattenedChildPresent(document, child))
                        return true;
                }
                else if (document.ContainsKey(child.AttributeName))
                {
                    return true;
                }
            }

            return false;
        }
#endif

        /// <summary>
        /// Materializes a member marked <see cref="PropertyStorage.ShouldFlattenChildProperties"/> by creating
        /// an instance of the member's type and populating it from the child properties that are stored at the
        /// same (top) level as the parent.
        /// </summary>
        private object CreateFlattenedMember(ItemStorage storage, DynamoDBFlatConfig flatConfig, Document document, PropertyStorage propertyStorage)
        {
            var targetType = propertyStorage.MemberType;
            object flattenedPropertyInstance;
#if NET8_0_OR_GREATER
            if (targetType.IsValueType)
            {
                // Value types (e.g. a mutable/non-positional record struct) cannot use the reference-type-only
                // InstantiateConverter path, so start from a zero-initialized value; the members below are then
                // assigned via reflection SetValue, which mutates the boxed value. (Immutable value types that
                // require a binding constructor are rejected during configuration in MemberInfoToPropertyStorage.)
                flattenedPropertyInstance = GetTypeDefaultValue(targetType);
            }
            else
#endif
            {
                flattenedPropertyInstance = Utils.InstantiateConverter(targetType, this);
            }

            // On save the flattened child's members (including any non-flattened complex leaf) were
            // serialized with the child's effective casing. Seed that here so a nested Map leaf resolves its
            // config with the same casing on load; otherwise it would search the parent's casing and miss
            // the stored keys. Save/restore because flatConfig is shared.
            var previousInheritedCasing = flatConfig.InheritedAttributeCasing;
            flatConfig.InheritedAttributeCasing = Utils.GetInheritableCasing(propertyStorage.FlattenedEffectiveCasing);
            try
            {
            foreach (var flattenPropertyStorage in propertyStorage.FlattenProperties)
            {
                // [DynamoDBIgnore] excludes a member when loading as well as when saving. Denormalize keeps ignored
                // members out of AllPropertyStorage, so the top-level path already skips them; FlattenProperties is
                // the raw list and has to be filtered here for flattened members to behave the same way.
                if (flattenPropertyStorage.IsIgnored) continue;

                if (flattenPropertyStorage.ShouldFlattenChildProperties)
                {
                    // A nested flattened member's own children are also stored under their leaf attribute names,
                    // so materialize it recursively rather than looking it up by its (never-present) attribute name.
                    object nestedInstance = CreateFlattenedMember(storage, flatConfig, document, flattenPropertyStorage);
                    if (!TrySetValue(flattenedPropertyInstance, flattenPropertyStorage.Member, nestedInstance))
                    {
                        throw UnableToSetMemberException(flattenPropertyStorage.Member, flattenPropertyStorage.AttributeName);
                    }
                }
                else
                {
                    PopulateProperty(storage, flatConfig, document, flattenPropertyStorage.AttributeName, flattenPropertyStorage, flattenedPropertyInstance);
                }
            }
            }
            finally
            {
                flatConfig.InheritedAttributeCasing = previousInheritedCasing;
            }

            return flattenedPropertyInstance;
        }
#if NET8_0_OR_GREATER

        /// <summary>
        /// Returns the default value for <paramref name="type"/>, boxed: <c>null</c> for a reference type or a
        /// <see cref="Nullable{T}"/>, and a zero-initialized instance for any other value type.
        /// </summary>
        /// <remarks>
        /// Uses <c>RuntimeHelpers.GetUninitializedObject</c> rather than creating a one-element array, because
        /// <see cref="Array.CreateInstance(Type, int)"/> carries <c>RequiresDynamicCodeAttribute</c>: under Native
        /// AOT the code for an array of an arbitrary type may not have been generated, which the AOT analyzer
        /// reports as IL3050. A zero-initialized value type has no constructor to run, so there is nothing for
        /// GetUninitializedObject to skip and the result is exactly <c>default(T)</c> boxed.
        /// </remarks>
        [UnconditionalSuppressMessage("ReflectionAnalysis", "IL2067",
            Justification = "GetUninitializedObject is only reached for a non-nullable value type. A value type is " +
                "zero-initialized and has no constructor to run, so the constructor metadata the annotation asks for " +
                "is not required; only the type structure itself is, and that is preserved because the type is " +
                "reached from a modeled type annotated with InternalConstants.DataModelModeledType.")]
        private static object GetTypeDefaultValue(
            [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] Type type)
        {
            // A Nullable<T> with no value boxes as null, which is what default(T?) is.
            if (!type.IsValueType || Nullable.GetUnderlyingType(type) != null)
                return null;

            return System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(type);
        }
#endif

        internal class ObjectWithItemStorage
        {
            public object OriginalObject { get; set; }

            public ItemStorage ItemStorage { get; set; }

            public void PopulateObject(DynamoDBContext context, DynamoDBFlatConfig flatConfig)
            {
                context.PopulateInstance(ItemStorage, OriginalObject, flatConfig);
            }
        }

        private void PopulateInstance(ItemStorage storage, object instance, DynamoDBFlatConfig flatConfig,
            StorageConfig storageConfig = null)
        {
            ItemStorageConfig config = storage.Config;
            Document document = storage.Document;

            storageConfig ??= config.BaseTypeStorageConfig;

            // Mirror the serialization side: propagate the inheritable casing (see Utils.GetInheritableCasing)
            // to nested undecorated types so their attribute names are looked up with the right casing on
            // read. Save/restore since flatConfig is shared.
            var previousInheritedCasing = flatConfig.InheritedAttributeCasing;
            flatConfig.InheritedAttributeCasing = Utils.GetInheritableCasing(config.AttributeCasing);
            try
            {

            using (flatConfig.State.Track(document))
            {
                foreach (PropertyStorage propertyStorage in storageConfig.AllPropertyStorage)
                {
                    if (propertyStorage.IsFlattened) continue;
#if NET8_0_OR_GREATER
                    // Members whose values were supplied through the binding constructor are already set;
                    // do not attempt to overwrite them (they may be init-only or get-only).
                    if (propertyStorage.IsConstructorArgument) continue;
#endif
                    string attributeName = propertyStorage.AttributeName;
                    if (propertyStorage.ShouldFlattenChildProperties)
                    {
                        object flattenedPropertyInstance = CreateFlattenedMember(storage, flatConfig, document, propertyStorage);
                        if (!TrySetValue(instance, propertyStorage.Member, flattenedPropertyInstance))
                        {
                            throw UnableToSetMemberException(propertyStorage.Member, attributeName);
                        }
                    }
                    else
                    {
                        PopulateProperty(storage, flatConfig, document, attributeName, propertyStorage, instance);
                    }
                }
            }
            }
            finally
            {
                flatConfig.InheritedAttributeCasing = previousInheritedCasing;
            }
        }

        private void PopulateProperty(ItemStorage storage, DynamoDBFlatConfig flatConfig, Document document,
            string attributeName, PropertyStorage propertyStorage, object instance)
        {
            DynamoDBEntry entry;
            if (!document.TryGetValue(attributeName, out entry)) return;

            if (ShouldSave(entry, true))
            {
                object value = FromDynamoDBEntry(propertyStorage, entry, flatConfig);

                if (!TrySetValue(instance, propertyStorage.Member, value))
                {
                    throw UnableToSetMemberException(propertyStorage.Member, attributeName);
                }
            }

            if (propertyStorage.IsVersion)
                storage.CurrentVersion = entry as Primitive;
        }

        /// <summary>
        /// Serializes an object into a DynamoDB document
        /// </summary>
        private ItemStorage ObjectToItemStorage<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(T toStore, bool keysOnly, DynamoDBFlatConfig flatConfig)
        {
            if (toStore == null) return null;

            Type objectType = typeof(T);
            return ObjectToItemStorage(toStore, objectType, keysOnly, flatConfig);
        }

        private ItemStorage ObjectToItemStorage(object toStore, [DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] Type objectType, bool keysOnly, DynamoDBFlatConfig flatConfig)
        {
            ItemStorageConfig config = StorageConfigCache.GetConfig(objectType, flatConfig);
            ItemStorage storage = ObjectToItemStorageHelper(toStore, config, flatConfig, keysOnly, flatConfig.IgnoreNullValues != null && flatConfig.IgnoreNullValues.Value);
            return storage;
        }
        internal ItemStorage ObjectToItemStorageHelper(object toStore, ItemStorageConfig config, DynamoDBFlatConfig flatConfig, bool keysOnly, bool ignoreNullValues)
        {
            ItemStorage storage = new ItemStorage(config);
            PopulateItemStorage(toStore, storage, flatConfig, keysOnly, ignoreNullValues);
            return storage;
        }

        private void PopulateItemStorage(object toStore, ItemStorage storage, DynamoDBFlatConfig flatConfig,
            bool keysOnly, bool ignoreNullValues)
        {
            ItemStorageConfig config = storage.Config;
            Document document = storage.Document;

            // Carry this type's casing down to nested objects that don't declare their own. The set of
            // casings that propagate is defined once in Utils.GetInheritableCasing (CamelCase propagates;
            // Unset/PascalCase are no-ops; the obsolete LegacyCamelCase intentionally does not cascade).
            // Save/restore because flatConfig is shared across the recursive walk.
            var previousInheritedCasing = flatConfig.InheritedAttributeCasing;
            flatConfig.InheritedAttributeCasing = Utils.GetInheritableCasing(config.AttributeCasing);
            try
            {

            using (flatConfig.State.Track(toStore))
            {
                Type toStoreType = toStore.GetType();
                StorageConfig storageConfig;

                if (config.PolymorphicConfig.TryGetValue(toStoreType, out var derivedTypeKey))
                {
                    // If the object is a derived type, populate document using the derived type StorageConfig
                    // and store the derived type key in the document
                    document[flatConfig.DerivedTypeAttributeName] = new Primitive(derivedTypeKey);
                    storageConfig = config.PolymorphicTypesStorageConfig[derivedTypeKey];
                }
                else
                {
                    storageConfig = config.BaseTypeStorageConfig;
                }

                var now = AWSSDKUtils.CorrectedUtcNow;

                foreach (PropertyStorage propertyStorage in storageConfig.AllPropertyStorage)
                {
                    // if only keys are being serialized, skip non-key properties
                    // still include version, however, to populate the storage.CurrentVersion field
                    // and include counter, to populate the storage.CurrentCount field
                    if (keysOnly && !propertyStorage.IsHashKey && !propertyStorage.IsRangeKey &&
                        !propertyStorage.IsVersion && !propertyStorage.IsCounter) continue;

                    if (propertyStorage.IsFlattened) continue;

                    string propertyName = propertyStorage.PropertyName;
                    string attributeName = propertyStorage.AttributeName;

                    object value;
                    if (TryGetValue(toStore, propertyStorage.Member, out value))
                    {
                        DynamoDBEntry dbe = ToDynamoDBEntry(propertyStorage, value, flatConfig);

                        if (ShouldSave(dbe, ignoreNullValues))
                        {
                            if (propertyStorage.ShouldFlattenChildProperties)
                            {
                                if (dbe == null) continue;

                                if (dbe is not Document innerDocument) continue;

                                foreach (var pair in innerDocument)
                                {
                                    document[pair.Key] = pair.Value;
                                }

                                // The version may be any depth down a nested [DynamoDBFlatten] chain. Every level
                                // hoists its leaves to the top of its own serialized document, so once the property
                                // is found the attribute is always at the top of innerDocument.
                                var innerVersionProperty = FindFlattenedVersionProperty(propertyStorage);
                                if (innerVersionProperty != null &&
                                    innerDocument.TryGetValue(innerVersionProperty.AttributeName, out var innerVersionEntry))
                                {
                                    storage.CurrentVersion = innerVersionEntry as Primitive;
                                }
                            }
                            else
                            {
                                Primitive dbePrimitive = dbe as Primitive;
                                if (propertyStorage.IsHashKey || propertyStorage.IsRangeKey ||
                                    propertyStorage.IsVersion || propertyStorage.IsLSIRangeKey)
                                {
                                    if (dbe != null && dbePrimitive == null)
                                        throw new InvalidOperationException("Property " + propertyName +
                                                                            " is a hash key, range key or version property and must be Primitive");
                                }

                                document[attributeName] = dbe;

                                if (propertyStorage.IsVersion)
                                    storage.CurrentVersion = dbePrimitive;
                            }
                        }

                        if (dbe == null && propertyStorage.IsAutoGeneratedTimestamp)
                        {
                            document[attributeName] = new Primitive(now.ToString("o"));
                        }
                    }
                    else
                        throw new InvalidOperationException(
                            "Unable to retrieve value from property " + propertyName);
                }
            }
            }
            finally
            {
                flatConfig.InheritedAttributeCasing = previousInheritedCasing;
            }
        }

        // DynamoDBEntry <--> Object
        // Query and Scan read objects, lists and maps in ItemToObject and TryFromListOrMap instead of going
        // through here and PopulateInstance. A change to how those are read belongs in both places.
        private object FromDynamoDBEntry(SimplePropertyStorage propertyStorage, DynamoDBEntry entry, DynamoDBFlatConfig flatConfig)
        {
            var converter = propertyStorage.Converter;
            if (converter != null)
                return converter.FromEntry(entry);

            var conversion = flatConfig.Conversion;
            var targetType = propertyStorage.MemberType;

            if (conversion.HasConverter(targetType))
            {
                var output = conversion.ConvertFromEntry(targetType, entry);
                if (!flatConfig.RetrieveDateTimeInUtc)
                {
                    if (targetType == typeof(DateTime))
                    {
                        //This is a valid use of .ToLocalTime because by default the dates are in UTC. If the user specifies to not retrieve in UTC we must convert to LocalTime.
                        return ((DateTime)output).ToLocalTime();
                    }
                    else if (targetType == typeof(DateTime?))
                    {
                        //This is a valid use of .ToLocalTime because by default the dates are in UTC. If the user specifies to not retrieve in UTC we must convert to LocalTime.
                        return ((DateTime?)output)?.ToLocalTime();
                    }
                }
                return output;
            }
            else
            {
                if (entry is DynamoDBNull)
                    return null;

                object output;
                Document document = entry as Document;
                if (document != null)
                {
                    if (TryFromMap(targetType, document, flatConfig, propertyStorage, out output))
                        return output;

                    var typeAttributeName = flatConfig.DerivedTypeAttributeName;//"$type"; 
                    var derivedType = document.ContainsKey(typeAttributeName) ? document[typeAttributeName].AsString() : null;

                    if (derivedType != null && propertyStorage.TryGetDerivedType(derivedType, out var value))
                    {
                        targetType = value;
                    }

                    return DeserializeFromDocument(document, targetType, flatConfig);
                }

                DynamoDBList list = entry as DynamoDBList;
                if (list != null &&
                    TryFromList(targetType, list, flatConfig, propertyStorage, out output))
                {
                    return output;
                }

                bool isAotRuntime = InternalSDKUtils.IsRunningNativeAot();
                string errorMessage;

                if (isAotRuntime)
                {
                    errorMessage = $"Unable to convert DynamoDB entry [{entry}] of type {entry.GetType().FullName} to property {propertyStorage.PropertyName} of type {targetType.FullName}. " +
                                   "Since the application is running in Native AOT mode the type could possibly be trimmed. " +
                                   "This can happen if the type being created is a nested type of a type being used for saving and loading DynamoDB items. " +
                                   $"This can be worked around by adding the \"[DynamicDependency(DynamicallyAccessedMemberTypes.All, typeof({targetType.FullName}))]\" attribute to the constructor of the parent type." +
                                   " If the parent type can not be modified the attribute can also be used on the method invoking the DynamoDB sdk or some other method that you are sure is not being trimmed.";
                }
                else
                {
                    errorMessage = string.Format(CultureInfo.InvariantCulture,
                        "Unable to convert DynamoDB entry [{0}] of type {1} to property {2} of type {3}",
                        entry, entry.GetType().FullName, propertyStorage.PropertyName, propertyStorage.MemberType.FullName);
                }

                throw new InvalidOperationException(errorMessage);
            }
        }
        private bool TryFromList([DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] Type targetType, DynamoDBList list, DynamoDBFlatConfig flatConfig,
            SimplePropertyStorage parentPropertyStorage, out object output)
        {
            return targetType.IsArray ?
                 TryFromListToArray(targetType, list, flatConfig, parentPropertyStorage, out output) : //targetType is Array
                 TryFromListToIList(targetType, list, flatConfig, parentPropertyStorage, out output) ; //targetType is IList or has Add method.
        }

        [UnconditionalSuppressMessage("ReflectionAnalysis", "IL2062",
            Justification = "The user's type has been annotated with InternalConstants.DataModelModeledType with the public API into the library. At this point the type will not be trimmed.")]
        private bool TryFromListToIList([DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] Type targetType, DynamoDBList list, DynamoDBFlatConfig flatConfig, SimplePropertyStorage parentPropertyStorage, out object output)
        {
            var propertyStorage = parentPropertyStorage.ListElementStorage;
            if (propertyStorage == null)
            {
                output = null;
                return false;
            }

            var collection = Utils.Instantiate(targetType);
            MethodInfo collectionAdd = collection is IList ? null : targetType.GetMethod("Add");
            foreach (DynamoDBEntry entry in list.Entries)
            {
                var item = FromDynamoDBEntry(propertyStorage, entry, flatConfig);
                AddToCollection(collection, collectionAdd, item);
            }

            output = collection;
            return true;
        }

        // The collection is filled through IList when it implements it, and through its Add method otherwise.
        private static void AddToCollection(object collection, MethodInfo collectionAdd, object item)
        {
            if (collection is IList list)
            {
                list.Add(item);
            }
            else
            {
                collectionAdd.Invoke(collection, new object[] { item });
            }
        }

        private bool TryFromListToArray([DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] Type targetType, DynamoDBList list, DynamoDBFlatConfig flatConfig, SimplePropertyStorage parentPropertyStorage, out object output)
        {
            if (!Utils.CanInstantiateArray(targetType))
            {
                output = null;
                return false;
            }

            var elementType = Utils.GetElementType(targetType);
            var array = (Array)Utils.InstantiateArray(targetType, list.Entries.Count);
            var propertyStorage = new SimplePropertyStorage(elementType, parentPropertyStorage);

            for (int i = 0; i < list.Entries.Count; i++)
            {
                var entry = list.Entries[i];
                var item = FromDynamoDBEntry(propertyStorage, entry, flatConfig);
                array.SetValue(item, i);
            }

            output = array;
            return true;
        }

        [UnconditionalSuppressMessage("ReflectionAnalysis", "IL2067", Justification = "The user's type has been annotated with InternalConstants.DataModelModeledType with the public API into the library. At this point the type will not be trimmed.")]
        private bool TryFromMap([DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] Type targetType, Document map, DynamoDBFlatConfig flatConfig, SimplePropertyStorage parentPropertyStorage, out object output)
        {
            output = null;

            var propertyStorage = parentPropertyStorage.DictionaryValueStorage;
            if (propertyStorage == null)
                return false;

            var dictionary = Utils.Instantiate(targetType);
            var idictionary = dictionary as IDictionary;

            foreach (var kvp in map)
            {
                var key = kvp.Key;
                var entry = kvp.Value;

                var item = FromDynamoDBEntry(propertyStorage, entry, flatConfig);
                idictionary.Add(key, item);
            }

            output = dictionary;
            return true;
        }

        #region Reading from the items of a response

        // Query and Scan build their objects from the response items here. Going through a Document for each
        // item, as the other reads do, gives the same objects but about doubles the time the context adds.

        internal List<T> FromItems<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(List<Dictionary<string, AttributeValue>> items, Table table, DynamoDBFlatConfig flatConfig)
        {
            ItemStorageConfig config = StorageConfigCache.GetConfig<T>(flatConfig);

            var objects = new List<T>(items.Count);
            foreach (var item in items)
            {
                objects.Add(FromItem<T>(item, table, config, flatConfig));
            }
            return objects;
        }

        private T FromItem<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(Dictionary<string, AttributeValue> item, Table table, ItemStorageConfig config, DynamoDBFlatConfig flatConfig)
        {
            if (config.CanReadFromItem && item != null && HasOrdinalKeys(item))
            {
                return (T)ItemToObject(typeof(T), item, config, flatConfig);
            }

            // The type or the item needs something only the Document route does.
            return FromDocumentHelper<T>(table.FromAttributeMap(item), config, flatConfig);
        }

        private object ItemToObject([DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] Type objectType,
            Dictionary<string, AttributeValue> item, ItemStorageConfig config, DynamoDBFlatConfig flatConfig)
        {
            object instance = Utils.InstantiateConverter(objectType, this);

            // Nested objects whose type declares no casing use this type's. PopulateInstance does the same.
            var previousInheritedCasing = flatConfig.InheritedAttributeCasing;
            flatConfig.InheritedAttributeCasing = Utils.GetInheritableCasing(config.AttributeCasing);
            try
            {
                foreach (PropertyStorage propertyStorage in config.BaseTypeStorageConfig.AllPropertyStorage)
                {
                    if (!item.TryGetValue(propertyStorage.AttributeName, out var attribute))
                    {
                        continue;
                    }

                    if (!TryFromListOrMap(propertyStorage, attribute, flatConfig, out object value))
                    {
                        // PopulateProperty skips the same entries.
                        DynamoDBEntry entry = Document.AttributeValueToDynamoDBEntry(attribute);
                        if (!ShouldSave(entry, true))
                        {
                            continue;
                        }
                        value = FromDynamoDBEntry(propertyStorage, entry, flatConfig);
                    }

                    if (!TrySetValue(instance, propertyStorage.Member, value))
                    {
                        throw UnableToSetMemberException(propertyStorage.Member, propertyStorage.AttributeName);
                    }
                }
            }
            finally
            {
                flatConfig.InheritedAttributeCasing = previousInheritedCasing;
            }
            return instance;
        }

        // Reads a list into a collection, or a map into an object, from the attribute value itself. Returns false
        // for any other value, and for a list or a map that FromDynamoDBEntry has to see as a DynamoDBEntry.
        [UnconditionalSuppressMessage("ReflectionAnalysis", "IL2072", Justification = "The user's type has been annotated with InternalConstants.DataModelModeledType with the public API into the library. At this point the type will not be trimmed.")]
        private bool TryFromListOrMap(SimplePropertyStorage propertyStorage, AttributeValue attribute, DynamoDBFlatConfig flatConfig, out object value)
        {
            value = null;

            bool isList = Document.IsList(attribute);
            if (!isList && !Document.IsMap(attribute))
            {
                return false;
            }

            // A converter takes the DynamoDBEntry.
            var targetType = propertyStorage.MemberType;
            if (propertyStorage.Converter != null || flatConfig.Conversion.HasConverter(targetType))
            {
                return false;
            }

            if (isList)
            {
                // An array is filled from the DynamoDBList, by TryFromListToArray.
                if (targetType.IsArray)
                {
                    return false;
                }
                return TryFromAttributeList(targetType, attribute.L, flatConfig, propertyStorage, out value);
            }

            // A dictionary is filled from the Document, by TryFromMap. So is a map that names its type, which
            // FromDynamoDBEntry reads from the Document whether or not the member has derived types, and a map
            // built by hand.
            if (propertyStorage.DictionaryValueStorage != null ||
                attribute.M.ContainsKey(flatConfig.DerivedTypeAttributeName) ||
                !HasOrdinalKeys(attribute.M))
            {
                return false;
            }

            // A Nullable<T> member is read as T. DeserializeFromDocument does the same.
            targetType = Nullable.GetUnderlyingType(targetType) ?? targetType;
            ItemStorageConfig config = StorageConfigCache.GetConfig(targetType, flatConfig, conversionOnly: true);
            if (!config.CanReadFromItem)
            {
                return false;
            }

            value = ItemToObject(targetType, attribute.M, config, flatConfig);
            return true;
        }

        [UnconditionalSuppressMessage("ReflectionAnalysis", "IL2062", Justification = "The user's type has been annotated with InternalConstants.DataModelModeledType with the public API into the library. At this point the type will not be trimmed.")]
        private bool TryFromAttributeList([DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] Type targetType, List<AttributeValue> list, DynamoDBFlatConfig flatConfig, SimplePropertyStorage parentPropertyStorage, out object output)
        {
            var propertyStorage = parentPropertyStorage.ListElementStorage;
            if (propertyStorage == null)
            {
                output = null;
                return false;
            }

            var collection = Utils.Instantiate(targetType);
            MethodInfo collectionAdd = collection is IList ? null : targetType.GetMethod("Add");
            foreach (AttributeValue attribute in list)
            {
                if (!TryFromListOrMap(propertyStorage, attribute, flatConfig, out object item))
                {
                    // A value with no type set has no entry, and a DynamoDBList leaves it out.
                    DynamoDBEntry entry = Document.AttributeValueToDynamoDBEntry(attribute);
                    if (entry == null)
                    {
                        continue;
                    }
                    item = FromDynamoDBEntry(propertyStorage, entry, flatConfig);
                }
                AddToCollection(collection, collectionAdd, item);
            }

            output = collection;
            return true;
        }

        // A Document compares attribute names by ordinal, and so do the maps of a response. A map built by hand,
        // as for a mocked client, can compare them another way, and then the Document route has to read it.
        private static bool HasOrdinalKeys(Dictionary<string, AttributeValue> map)
        {
            return ReferenceEquals(map.Comparer, EqualityComparer<string>.Default) || ReferenceEquals(map.Comparer, StringComparer.Ordinal);
        }

        #endregion

        internal DynamoDBEntry ToDynamoDBEntry(SimplePropertyStorage propertyStorage, object value, DynamoDBFlatConfig flatConfig)
        {
            return ToDynamoDBEntry(propertyStorage, value, flatConfig, canReturnScalarInsteadOfList: false);
        }

        [UnconditionalSuppressMessage("ReflectionAnalysis", "IL2072",
            Justification = "The user's type has been annotated with InternalConstants.DataModelModeledType with the public API into the library. At this point the type will not be trimmed.")]
        private DynamoDBEntry ToDynamoDBEntry(SimplePropertyStorage propertyStorage, object value,
            DynamoDBFlatConfig flatConfig, bool canReturnScalarInsteadOfList)
        {
            if (value == null)
                return null;

            var conversion = flatConfig.Conversion;
            var converter = propertyStorage.Converter;
            if (converter != null)
            {
                var entry = converter.ToEntry(value);
                if (entry != null)
                    entry = entry.ToConvertedEntry(conversion);
                return entry;
            }

            Type type;
            string typeDiscriminator = null;
            if (propertyStorage.TryGetDerivedTypeDiscriminator(value.GetType(), out var td))
            {
                typeDiscriminator = td;
                type = value.GetType();
            }
            else
            {
                type = propertyStorage.MemberType;
            }

            if (canReturnScalarInsteadOfList)
            {
                DynamoDBEntry entry = null;
                if (TryToScalar(value, type, flatConfig, ref entry))
                    return entry;
            }

            if (conversion.HasConverter(type))
                return conversion.ConvertToEntry(type, value);
            else
            {
                Document map;
                if (TryToMap(value, type, flatConfig, propertyStorage, out map))
                    return map;

                DynamoDBList list;
                if (TryToList(value, type, flatConfig, propertyStorage, out list))
                    return list;

                return SerializeToDocument(value, type, flatConfig, typeDiscriminator);
            }
        }

        [UnconditionalSuppressMessage("ReflectionAnalysis", "IL2067",
            Justification = "The user's type has been annotated with InternalConstants.DataModelModeledType with the public API into the library. At this point the type will not be trimmed.")]
        private bool TryToMap(object value, [DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] Type type, DynamoDBFlatConfig flatConfig,
            SimplePropertyStorage parentPropertyStorage, out Document output)
        {
            output = null;

            Type keyType, valueType;
            if (!IsSupportedDictionaryType(type, out keyType, out valueType))
                return false;

            var idictionary = value as IDictionary;
            if (idictionary == null)
                return false;

            output = new Document();
            SimplePropertyStorage propertyStorage = new SimplePropertyStorage(valueType, parentPropertyStorage);

            foreach (object keyValue in idictionary.Keys)
            {
                object item = idictionary[keyValue];
                string key = keyValue as string;
                if (key == null)
                    continue;

                DynamoDBEntry entry;
                if (item == null)
                    entry = DynamoDBNull.Null;
                else
                    entry = ToDynamoDBEntry(propertyStorage, item, flatConfig, false);

                output[key] = entry;
            }
            return true;
        }

        private bool TryToList(object value, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.Interfaces)] Type type, DynamoDBFlatConfig flatConfig,
            SimplePropertyStorage parentPropertyStoragey, out DynamoDBList output)
        {
            if (!Utils.ImplementsInterface(type, typeof(ICollection<>)))
            {
                output = null;
                return false;
            }

            IEnumerable enumerable = value as IEnumerable;

            // Strings are collections of chars, don't treat them as collections
            if (enumerable == null || value is string)
            {
                output = null;
                return false;
            }

            Type elementType = Utils.GetElementType(type);

            SimplePropertyStorage propertyStorage = new SimplePropertyStorage(elementType, parentPropertyStoragey);
            output = new DynamoDBList();
            foreach (var item in enumerable)
            {
                DynamoDBEntry entry;
                if (item == null)
                    entry = DynamoDBNull.Null;
                else
                {
                    entry = ToDynamoDBEntry(propertyStorage, item, flatConfig, false);
                }

                output.Add(entry);
            }
            return true;
        }

        private bool TryToScalar(object value, Type type, DynamoDBFlatConfig flatConfig, ref DynamoDBEntry entry)
        {
            var elementType = Utils.GetElementType(type);
            if (elementType != null)
            {
                IEnumerable enumerable = value as IEnumerable;

                // Strings are collections of chars, don't treat them as collections
                if (enumerable == null || value is string)
                {
                    // Only convert if value matches collection element type
                    if (value.GetType().IsAssignableFrom(elementType))
                    {
                        DynamoDBEntryConversion conversion = flatConfig.Conversion;
                        if (conversion.HasConverter(elementType))
                        {
                            if (conversion.TryConvertToEntry(elementType, value, out entry))
                                return true;
                        }
                        else
                        {
                            try
                            {
                                entry = SerializeToDocument(value, elementType, flatConfig, typeDiscriminator: null);
                                return true;
                            }
                            catch { }
                        }
                    }
                }
            }

            return false;
        }

        internal static bool IsSupportedDictionaryType([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.Interfaces)] Type type, out Type valueType)
        {
            Type keyType;
            return IsSupportedDictionaryType(type, out keyType, out valueType);
        }

        private static bool IsSupportedDictionaryType([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.Interfaces)] Type type, out Type keyType, out Type valueType)
        {
            keyType = valueType = null;

            // Type must implement both IDictionary<TKey,TValue> and IDictionary
            if (!(Utils.ImplementsInterface(type, typeof(IDictionary<,>)) &&
                 Utils.ImplementsInterface(type, typeof(IDictionary))))
                return false;

            var genericArguments = type.GetGenericArguments();
            if (genericArguments.Length != 2)
                return false;
            keyType = genericArguments[0];
            valueType = genericArguments[1];
            if (keyType != typeof(string) || valueType == typeof(object))
                return false;

            return true;
        }

        /// <summary>
        /// Deserializes a given Document to instance of targetType
        /// Use only for property conversions, not for full item conversion
        /// </summary>
        private object DeserializeFromDocument(Document document, [DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] Type targetType, DynamoDBFlatConfig flatConfig)
        {
            // Symmetric to SerializeToDocument: read a Nullable<T> member as T. The DynamoDBNull case is
            // already handled by the caller, so a document here always maps to a non-null T that assigns
            // back to the T? member.
            targetType = Nullable.GetUnderlyingType(targetType) ?? targetType;
            ItemStorageConfig storageConfig = StorageConfigCache.GetConfig(targetType, flatConfig, conversionOnly: true);
            ItemStorage storage = new ItemStorage(storageConfig);
            storage.Document = document;
            object value = DocumentToObject(targetType, storage, flatConfig);
            return value;
        }

        /// <summary>
        /// Serializes a given value to Document
        /// Use only for property conversions, not for full item conversion
        /// </summary>
        private Document SerializeToDocument(object value, [DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] Type type, DynamoDBFlatConfig flatConfig, string typeDiscriminator)
        {
            // A Nullable<T> member stores with T's shape: a non-null Nullable<T> boxes as T. Model against
            // T so a nullable member serializes identically to a non-nullable T member (and older builds),
            // instead of Nullable<T>'s own get-only Value wrapper.
            type = Nullable.GetUnderlyingType(type) ?? type;
            ItemStorageConfig config = StorageConfigCache.GetConfig(type, flatConfig, conversionOnly: true);
            var itemStorage = ObjectToItemStorageHelper(value, config, flatConfig, keysOnly: false, ignoreNullValues: flatConfig.IgnoreNullValues.Value);
            var doc = itemStorage.Document;
            if (typeDiscriminator != null)
            {
                var typeAttributeName = flatConfig.DerivedTypeAttributeName;
                doc[typeAttributeName] = new Primitive(typeDiscriminator);
            }
            return doc;
        }

        /// <summary>
        /// Get/Set object properties
        /// </summary>
        private static bool TrySetValue(object instance, MemberInfo member, object value)
        {
            FieldInfo fieldInfo = member as FieldInfo;
            PropertyInfo propertyInfo = member as PropertyInfo;

            if (fieldInfo != null)
            {
                fieldInfo.SetValue(instance, value);
                return true;
            }
            else if (propertyInfo != null)
            {
                // Report a read-only property as a failure rather than letting reflection throw a bare
                // "Property set method not found" ArgumentException, so the caller can name the member.
                if (!propertyInfo.CanWrite)
                    return false;

                propertyInfo.SetValue(instance, value, null);
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Builds the exception thrown when a loaded value cannot be assigned to the member it belongs to.
        /// </summary>
        private static InvalidOperationException UnableToSetMemberException(MemberInfo member, string attributeName)
        {
            return new InvalidOperationException(
                $"Unable to set member {member.DeclaringType?.FullName}.{member.Name} from attribute '{attributeName}'. " +
                "The member must be a settable property or a public field.");
        }

        /// <summary>
        /// Finds the version property among a flattened member's descendants, at any depth and skipping ignored
        /// ones. Returns <c>null</c> when the flattened member contains no version property that is persisted.
        /// </summary>
        private static PropertyStorage FindFlattenedVersionProperty(PropertyStorage propertyStorage)
        {
            if (propertyStorage.FlattenProperties == null)
                return null;

            foreach (var child in propertyStorage.FlattenProperties)
            {
                // An ignored descendant is excluded by Denormalize and never written, so it is not the version
                // the optimistic-locking condition should be built from.
                if (child.IsIgnored) continue;

                if (child.IsVersion)
                    return child;

                if (child.FlattenProperties != null && child.FlattenProperties.Any())
                {
                    var nested = FindFlattenedVersionProperty(child);
                    if (nested != null)
                        return nested;
                }
            }

            return null;
        }

        private static bool TryGetValue(object instance, MemberInfo member, out object value)
        {
            FieldInfo fieldInfo = member as FieldInfo;
            PropertyInfo propertyInfo = member as PropertyInfo;

            if (fieldInfo != null)
            {
                value = fieldInfo.GetValue(instance);
                return true;
            }
            else if (propertyInfo != null)
            {
                value = propertyInfo.GetValue(instance, null);
                return true;
            }
            else
            {
                value = null;
                return false;
            }
        }

        /// <summary>
        /// Query/Scan building
        /// </summary>
        private ScanFilter ComposeScanFilter(IEnumerable<ScanCondition> conditions, ItemStorageConfig storageConfig, DynamoDBFlatConfig flatConfig)
        {
            ScanFilter filter = new ScanFilter();

            var conditionsToUse = new List<ScanCondition>();
            if (conditions != null)
            {
                conditionsToUse.AddRange(conditions);
            }
            if (flatConfig.QueryFilter != null)
            {
                conditionsToUse.AddRange(flatConfig.QueryFilter);
            }

            foreach (var condition in conditionsToUse)
            {
                PropertyStorage propertyStorage =
                    storageConfig.BaseTypeStorageConfig.GetPropertyStorage(condition.PropertyName);
                List<AttributeValue> attributeValues = new List<AttributeValue>();
                // A scan condition targets a top-level property of the root (or a flattened complex leaf);
                // a complex/nested condition value must be cased with the resolved property's effective
                // casing (root casing normally, or the flattened child's casing for a flattened leaf) so the
                // value's Map keys match what was stored. Seed and restore InheritedAttributeCasing;
                // primitives are unaffected.
                var previousInheritedCasing = flatConfig.InheritedAttributeCasing;
                flatConfig.InheritedAttributeCasing = ConditionValueCasing(propertyStorage, storageConfig);
                try
                {
                    foreach (var value in condition.Values)
                    {
                        var entry = ToDynamoDBEntry(propertyStorage, value, flatConfig, canReturnScalarInsteadOfList: true);
                        if (entry == null)
                            throw new InvalidOperationException(
                                string.Format(CultureInfo.InvariantCulture,
                                    "Unable to convert value corresponding to property [{0}] to DynamoDB representation",
                                    condition.PropertyName));

                        var attributeConversionConfig =
                            new DynamoDBEntry.AttributeConversionConfig(flatConfig.Conversion,
                                flatConfig.IsEmptyStringValueEnabled);
                        AttributeValue nativeValue = entry.ConvertToAttributeValue(attributeConversionConfig);
                        if (nativeValue != null)
                        {
                            attributeValues.Add(nativeValue);
                        }
                    }
                }
                finally
                {
                    flatConfig.InheritedAttributeCasing = previousInheritedCasing;
                }

                filter.AddCondition(propertyStorage.AttributeName, condition.Operator, attributeValues);
            }

            return filter;
        }

        private QueryFilter ComposeQueryFilter(DynamoDBFlatConfig currentConfig, Dictionary<string, object> hashKeys, IEnumerable<QueryCondition> conditions, ItemStorageConfig storageConfig, out List<string> indexNames)
        {
            ValidateHashKey(hashKeys, storageConfig);
            var hashKeyEntry = HashKeyValueToDynamoDBEntry(currentConfig, hashKeys, storageConfig);

            Document hashKey = new Document();
            foreach (var entry in hashKeyEntry) { 
                hashKey[entry.AttributeName] = entry.Value;
            }

            return ComposeQueryFilterHelper(currentConfig, hashKey, conditions, storageConfig, out indexNames);
        }

        private IEnumerable<HashKeyEntry> HashKeyValueToDynamoDBEntry(DynamoDBFlatConfig currentConfig, Dictionary<string, object> hashKeys,
            ItemStorageConfig storageConfig)
        {
            // Set hash key property name
            // In case of index queries, if GSI, different keys could be used
            List<string> hashKeyProperties = storageConfig.HashKeyPropertyNames;
            hashKeyProperties = storageConfig.GetCorrectHashKeyProperty(currentConfig, storageConfig.HashKeyPropertyNames);

            if (hashKeyProperties != null && hashKeyProperties.Count != hashKeys.Count)
            {
                throw new InvalidOperationException(
                    $"The number of hash key properties provided ({hashKeys.Count}) does not match the number of hash key properties defined ({hashKeyProperties.Count}). " +
                    $"{(currentConfig.IsIndexOperation ? "Index" : "Table")} {(currentConfig.IsIndexOperation ? currentConfig.IndexName : storageConfig.TableName)} has multiple hash keys. For multiple hash keys, use QueryConditional.KeyEqual() with a dictionary of key-value pairs.");
            }

            foreach (var hashKeyProperty in hashKeyProperties)
            {
                PropertyStorage propertyStorage = storageConfig.BaseTypeStorageConfig.GetPropertyStorage(hashKeyProperty);
                string hashAttributeName = propertyStorage.AttributeName;
                var found = hashKeys.TryGetValue(hashAttributeName, out var hashKeyValue);
                if(!found)
                {
                    // Try with DEFAULT_HASH_KEY_NAME for backward compatibility
                    found = hashKeys.TryGetValue(DEFAULT_HASH_KEY_NAME, out hashKeyValue);
                }
                if(!found)
                {
                    throw new InvalidOperationException($"The hash key property '{hashKeyProperty}' was not found in the provided hash keys.");
                }
                DynamoDBEntry hashKeyEntry = ValueToDynamoDBEntry(propertyStorage, hashKeyValue, currentConfig);
                if (hashKeyEntry == null) throw new InvalidOperationException("Unable to convert hash key value for property " + hashKeyProperty);

                yield return new HashKeyEntry(hashAttributeName, hashKeyEntry);
            }
        }

        private static void ValidateHashKey(Dictionary<string, object> hashKeys, ItemStorageConfig storageConfig)
        {
            if (hashKeys == null)
                throw new ArgumentNullException(nameof(hashKeys));

            if (hashKeys.Count == 0)
                throw new ArgumentException("hashKeys must contain at least one entry.", nameof(hashKeys));

            foreach (var kvp in hashKeys)
            {
                if (string.IsNullOrEmpty(kvp.Key))
                    throw new ArgumentException("All hash key names must be non-null and non-empty.", nameof(hashKeys));
            }

            if (storageConfig.HashKeyPropertyNames == null || storageConfig.HashKeyPropertyNames.Count == 0)
            {
                throw new InvalidOperationException($"Attempted to make a query without a defined hash key attribute. " +
                                                    $"If using {nameof(DynamoDBContextConfig.DisableFetchingTableMetadata)}, ensure that the table's hash key " +
                                                    $"is annotated with {nameof(DynamoDBHashKeyAttribute)}.");
            }
        }

        private static string NO_INDEX = DynamoDBFlatConfig.DefaultIndexName;

        /// <summary>
        /// Default hash key name used for backward compatibility in legacy query operations.
        /// </summary>
        private const string DEFAULT_HASH_KEY_NAME = "#SDKHashKey";

        /// <summary>
        /// Default range key name used for backward compatibility in legacy query operations.
        /// </summary>
        private const string DEFAULT_RANGE_KEY_NAME = "#SDKRangeKey";

        private const string RANGE_KEY_EXPRESSION_ATTRIBUTE_NAME = "#rangeKey";
        private const string RANGE_KEY_EXPRESSION_ATTRIBUTE_VALUE = ":rangeKey";

        private const int MAX_COMPOSITE_KEYS = 4;

        internal class HashKeyEntry
        {
            public string AttributeName { get; set; }
            public DynamoDBEntry Value { get; set; }

            public HashKeyEntry(string attributeName, DynamoDBEntry value)
            {
                AttributeName = attributeName;
                Value = value;
            }
        }

        private void ValidateQueryKeyConfiguration(ItemStorageConfig storageConfig, DynamoDBFlatConfig currentConfig)
        {
            if (storageConfig.HashKeyPropertyNames.Count != 1)
            {
                var tableName = GetTableName(storageConfig.TableName, currentConfig);
                throw new InvalidOperationException("Must have one hash key defined for the table " + tableName);
            }

            if (storageConfig.RangeKeyPropertyNames.Count != 1 && storageConfig.IndexNameToGSIMapping.Count == 0)
            {
                var tableName = GetTableName(storageConfig.TableName, currentConfig);
                throw new InvalidOperationException("Must have one range key or a GSI index defined for the table " + tableName);
            }
        }

        // This method composes the query filter and determines the possible indexes that the filter
        // may be used against. In the case where the condition property is also a RANGE key on the
        // table and not just on LSI/GSI, the potential index will be "" (absent).
        private QueryFilter ComposeQueryFilterHelper(
            DynamoDBFlatConfig currentConfig,
            Document hashKey,
            IEnumerable<QueryCondition> conditions,
            ItemStorageConfig storageConfig,
            out List<string> indexNames)
        {
            if (hashKey == null)
                throw new ArgumentNullException("hashKey");

            ValidateQueryKeyConfiguration(storageConfig, currentConfig);

            QueryFilter filter = new QueryFilter();

            // Configure hash-key equality condition
            List<string> hashKeyProperties = storageConfig.HashKeyPropertyNames;
            hashKeyProperties = storageConfig.GetCorrectHashKeyProperty(currentConfig, hashKeyProperties);
            foreach (var hashKeyProperty in hashKeyProperties)
            {
                PropertyStorage propertyStorage = storageConfig.BaseTypeStorageConfig.GetPropertyStorage(hashKeyProperty);
                string attributeName = propertyStorage.AttributeName;
                DynamoDBEntry hashValue = hashKey[attributeName];
                if (hashValue == null)
                    throw new InvalidOperationException("Hash key value missing for property " + hashKeyProperty);
                filter.AddCondition(attributeName, QueryOperator.Equal, hashValue);
            }

            indexNames = new List<string>();
            if (conditions != null)
            {
                foreach (QueryCondition condition in conditions)
                {
                    if (string.IsNullOrEmpty(condition.PropertyName))
                    {
                        throw new InvalidOperationException($"Attempted to make a query with a range key condition without a defined range attribute. " +
                            $"If using {nameof(DynamoDBContextConfig.DisableFetchingTableMetadata)}, ensure that the table's range key(s) " +
                            $"are annotated with {nameof(DynamoDBRangeKeyAttribute)}, {nameof(DynamoDBLocalSecondaryIndexRangeKeyAttribute)}, " +
                            $"or {nameof(DynamoDBGlobalSecondaryIndexRangeKeyAttribute)}.");
                    }
                    object[] conditionValues = condition.Values;
                    PropertyStorage conditionProperty = storageConfig.BaseTypeStorageConfig.GetPropertyStorage(condition.PropertyName);
                    if (conditionProperty.IsLSIRangeKey || conditionProperty.IsGSIKey)
                        indexNames.AddRange(conditionProperty.IndexNames);
                    if (conditionProperty.IsRangeKey)
                        indexNames.Add(NO_INDEX);
                    List<AttributeValue> attributeValues = ConvertConditionValues(conditionValues, conditionProperty, currentConfig, valueInheritedCasing: ConditionValueCasing(conditionProperty, storageConfig));
                    filter.AddCondition(conditionProperty.AttributeName, condition.Operator, attributeValues);
                }
            }
            if (currentConfig.QueryFilter != null)
            {
                foreach (ScanCondition condition in currentConfig.QueryFilter)
                {
                    object[] conditionValues = condition.Values;
                    PropertyStorage conditionProperty = storageConfig.BaseTypeStorageConfig.GetPropertyStorage(condition.PropertyName);
                    List<AttributeValue> attributeValues = ConvertConditionValues(conditionValues, conditionProperty, currentConfig, canReturnScalarInsteadOfList: true, valueInheritedCasing: ConditionValueCasing(conditionProperty, storageConfig));
                    filter.AddCondition(conditionProperty.AttributeName, condition.Operator, attributeValues);
                }
            }
            return filter;
        }

        private List<AttributeValue> ConvertConditionValues(object[] conditionValues, PropertyStorage conditionProperty, DynamoDBFlatConfig flatConfig, bool canReturnScalarInsteadOfList = false, CaseMode? valueInheritedCasing = null)
        {
            List<AttributeValue> attributeValues = new List<AttributeValue>();
            // A condition property is a top-level member of the root type, so a complex/nested condition
            // value inherits the root's casing (e.g. a CamelCase root writes the value's Map keys as
            // street/city). Seed and restore InheritedAttributeCasing around the conversion; primitive
            // key values are unaffected.
            var previousInheritedCasing = flatConfig.InheritedAttributeCasing;
            flatConfig.InheritedAttributeCasing = valueInheritedCasing;
            try
            {
                foreach (var conditionValue in conditionValues)
                {
                    DynamoDBEntry entry = ToDynamoDBEntry(conditionProperty, conditionValue, flatConfig, canReturnScalarInsteadOfList);
                    var attributeConversionConfig = new DynamoDBEntry.AttributeConversionConfig(flatConfig.Conversion, flatConfig.IsEmptyStringValueEnabled);
                    AttributeValue attributeValue = entry.ConvertToAttributeValue(attributeConversionConfig);
                    attributeValues.Add(attributeValue);
                }
            }
            finally
            {
                flatConfig.InheritedAttributeCasing = previousInheritedCasing;
            }
            return attributeValues;
        }

        /// <summary>
        /// Computes the <see cref="CaseMode"/> to seed for serializing a condition/comparison value's Map
        /// keys for a <see cref="ScanCondition"/>/<see cref="QueryCondition"/> (or expression equality)
        /// targeting <paramref name="conditionProperty"/>. This is only the *enclosing* inherited casing:
        /// the flattened child's effective casing when the property is a flattened complex leaf, otherwise
        /// the root's inheritable casing. The value is then serialized via <c>ToDynamoDBEntry</c> →
        /// <c>SerializeToDocument</c> → <c>GetConfig</c>, which resolves the value's member type against
        /// this seed and correctly honors an explicitly-declared child casing (an explicit child ignores
        /// the seed via <c>DeclaresOwnCasing</c>) — so seeding the enclosing casing is sufficient and we do
        /// not need to pre-resolve the member type here.
        /// </summary>
        private CaseMode? ConditionValueCasing(PropertyStorage conditionProperty, ItemStorageConfig storageConfig)
        {
            // A flattened leaf carries its owning flattened child's effective casing; prefer it so a
            // condition value on that leaf is cased consistently with how the leaf was stored.
            if (conditionProperty != null && conditionProperty.IsFlattened)
                return Utils.GetInheritableCasing(conditionProperty.FlattenedEffectiveCasing);

            return Utils.GetInheritableCasing(storageConfig.AttributeCasing);
        }

        private static string GetQueryIndexName(DynamoDBFlatConfig flatConfig, List<string> indexNames)
        {
            string specifiedIndexName = flatConfig.IndexName;

            // remove possible duplicate indexes
            indexNames = indexNames.Distinct(StringComparer.Ordinal).ToList();

            string inferredIndexName = null;
            if (string.IsNullOrEmpty(specifiedIndexName) && indexNames.Count == 1)
            {
                inferredIndexName = indexNames[0];
            }
            else if (indexNames.Contains(specifiedIndexName, StringComparer.Ordinal))
            {
                inferredIndexName = specifiedIndexName;
            }
            else if (string.IsNullOrEmpty(inferredIndexName) && indexNames.Count > 0)
                throw new InvalidOperationException("Local Secondary Index range key conditions are used but no index could be inferred from model. Specified index name = " + specifiedIndexName);

            // index is both specified and inferred
            if (!string.IsNullOrEmpty(specifiedIndexName) && !string.IsNullOrEmpty(inferredIndexName))
            {
                // check that the indexes are equal
                if (string.Equals(inferredIndexName, specifiedIndexName, StringComparison.Ordinal))
                    return inferredIndexName;
                else
                    throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture,
                        "Specified index name {0} does not match with inferred index name {1}", specifiedIndexName, inferredIndexName));
            }

            if (!string.IsNullOrEmpty(inferredIndexName))
                return inferredIndexName;

            if (!string.IsNullOrEmpty(specifiedIndexName))
                return specifiedIndexName;

            return null;
        }

        private static List<QueryCondition>  CreateQueryConditions(DynamoDBFlatConfig flatConfig, Dictionary<string,RangeKeyCondition> values, ItemStorageConfig storageConfig)
        {
            List<string> rangeKeyPropertyNames;

            string indexName = flatConfig.IndexName;
            if (string.IsNullOrEmpty(indexName))
                rangeKeyPropertyNames = storageConfig.RangeKeyPropertyNames; 
            else
                rangeKeyPropertyNames = storageConfig.GetRangeKeyByIndex(indexName);
            List<QueryCondition> conditions = new List<QueryCondition>();

            if (values.Count > rangeKeyPropertyNames.Count)
            {
                throw new InvalidOperationException("The number of range key properties provided (" + values.Count + ") exceeds the number of range key properties defined (" + rangeKeyPropertyNames.Count + "). " );
            }

            if(values.Count(x => x.Value.Operator != QueryOperator.Equal) > 1)
            {
                throw new InvalidOperationException("Only one range key condition can use a non-equality operator. Multiple non-equality operators are not supported in composite key queries.");
            }

            for (int i = 0; i < rangeKeyPropertyNames.Count; i++)
            {
                var rangeKeyProperty = rangeKeyPropertyNames[i];
                var rangeKeyPropertyStorage = storageConfig.BaseTypeStorageConfig.GetPropertyStorage(rangeKeyProperty);
                var rangeKeyAttributeName = rangeKeyPropertyStorage.AttributeName;

                RangeKeyCondition rangeKeyCondition = null;

                // Try to get the range key condition by attribute name 
                // of if it's the first range key, try the default name for backward compatibility
                if (values.TryGetValue(rangeKeyAttributeName, out rangeKeyCondition) ||
                    (i == 0 && values.TryGetValue(DEFAULT_RANGE_KEY_NAME, out rangeKeyCondition)))
                {
                    var rangeKeyValues = rangeKeyCondition.Values as object[] ?? rangeKeyCondition.Values.ToArray();
                    if (rangeKeyValues.Any())
                    {
                        conditions.Add(new QueryCondition(rangeKeyProperty, rangeKeyCondition.Operator, rangeKeyValues));
                    }
                }
            }

            return conditions;
        }

        // Key creation
        private DynamoDBEntry ValueToDynamoDBEntry(PropertyStorage propertyStorage, object value, DynamoDBFlatConfig flatConfig)
        {
            var entry = ToDynamoDBEntry(propertyStorage, value, flatConfig, false);
            return entry;
        }
        private static void ValidateKey(Key key, ItemStorageConfig storageConfig)
        {
            if (key == null) throw new ArgumentNullException("key");
            if (storageConfig == null) throw new ArgumentNullException("storageConfig");
            if (key.Count == 0) throw new InvalidOperationException("Key is empty");

            foreach (string hashKey in storageConfig.HashKeyPropertyNames)
            {
                string attributeName = storageConfig.BaseTypeStorageConfig.GetPropertyStorage(hashKey).AttributeName;
                if (!key.ContainsKey(attributeName))
                    throw new InvalidOperationException("Key missing hash key " + hashKey);
            }
            foreach (string rangeKey in storageConfig.RangeKeyPropertyNames)
            {
                string attributeName = storageConfig.BaseTypeStorageConfig.GetPropertyStorage(rangeKey).AttributeName;
                if (!key.ContainsKey(attributeName))
                    throw new InvalidOperationException("Key missing range key " + rangeKey);
            }
        }

        internal Key MakeKey(object hashKey, object rangeKey, ItemStorageConfig storageConfig, DynamoDBFlatConfig flatConfig)
        {
            if (storageConfig.HashKeyPropertyNames.Count != 1)
            {
                var tableName = GetTableName(storageConfig.TableName, flatConfig);
                throw new InvalidOperationException("Must have one hash key defined for the table " + tableName);
            }

            Key key = new Key();

            string hashKeyPropertyName = storageConfig.HashKeyPropertyNames[0];
            PropertyStorage hashKeyProperty = storageConfig.BaseTypeStorageConfig.GetPropertyStorage(hashKeyPropertyName);

            DynamoDBEntry hashKeyEntry = ValueToDynamoDBEntry(hashKeyProperty, hashKey, flatConfig);
            if (hashKeyEntry == null) throw new InvalidOperationException("Unable to convert hash key value for property " + hashKeyPropertyName);
            if (storageConfig.AttributesToStoreAsEpoch.Contains(hashKeyProperty.AttributeName))
                hashKeyEntry = Document.DateTimeToEpochSeconds(hashKeyEntry, hashKeyProperty.AttributeName);
            if (storageConfig.AttributesToStoreAsEpochLong.Contains(hashKeyProperty.AttributeName))
                hashKeyEntry = Document.DateTimeToEpochSecondsLong(hashKeyEntry, hashKeyProperty.AttributeName);
            var hashKeyEntryAttributeConversionConfig = new DynamoDBEntry.AttributeConversionConfig(flatConfig.Conversion, flatConfig.IsEmptyStringValueEnabled);
            key[hashKeyProperty.AttributeName] = hashKeyEntry.ConvertToAttributeValue(hashKeyEntryAttributeConversionConfig);

            if (storageConfig.RangeKeyPropertyNames.Count > 0)
            {
                if (storageConfig.RangeKeyPropertyNames.Count != 1)
                {
                    var tableName = GetTableName(storageConfig.TableName, flatConfig);
                    throw new InvalidOperationException("Must have one range key defined for the table " + tableName);
                }

                string rangeKeyPropertyName = storageConfig.RangeKeyPropertyNames[0];
                PropertyStorage rangeKeyProperty = storageConfig.BaseTypeStorageConfig.GetPropertyStorage(rangeKeyPropertyName);

                DynamoDBEntry rangeKeyEntry = ValueToDynamoDBEntry(rangeKeyProperty, rangeKey, flatConfig);
                if (rangeKeyEntry == null) throw new InvalidOperationException("Unable to convert range key value for property " + rangeKeyPropertyName);
                if (storageConfig.AttributesToStoreAsEpoch.Contains(rangeKeyProperty.AttributeName))
                    rangeKeyEntry = Document.DateTimeToEpochSeconds(rangeKeyEntry, rangeKeyProperty.AttributeName);
                if (storageConfig.AttributesToStoreAsEpochLong.Contains(rangeKeyProperty.AttributeName))
                    rangeKeyEntry = Document.DateTimeToEpochSecondsLong(rangeKeyEntry, rangeKeyProperty.AttributeName);

                var rangeKeyEntryAttributeConversionConfig = new DynamoDBEntry.AttributeConversionConfig(flatConfig.Conversion, flatConfig.IsEmptyStringValueEnabled);
                key[rangeKeyProperty.AttributeName] = rangeKeyEntry.ConvertToAttributeValue(rangeKeyEntryAttributeConversionConfig);
            }

            ValidateKey(key, storageConfig);
            return key;
        }
        internal Key MakeKey<T>(T keyObject, ItemStorageConfig storageConfig, DynamoDBFlatConfig flatConfig)
        {
            ItemStorage keyAsStorage = ObjectToItemStorageHelper(keyObject, storageConfig, flatConfig, keysOnly: true, ignoreNullValues: true);
            if (storageConfig.HasVersion) // if version field is defined, it would have been returned, so remove before making the key
                keyAsStorage.Document[storageConfig.VersionPropertyStorage.AttributeName] = null;
            Key key = new Key(keyAsStorage.Document.ToAttributeMap(flatConfig.Conversion, storageConfig.AttributesToStoreAsEpoch, storageConfig.AttributesToStoreAsEpochLong, flatConfig.IsEmptyStringValueEnabled));
            ValidateKey(key, storageConfig);
            return key;
        }

        // Searching
        internal class ContextSearch
        {
            public DynamoDBFlatConfig FlatConfig { get; set; }
            public Search Search { get; set; }
    
            public ContextSearch(Search search, DynamoDBFlatConfig flatConfig)
            {
                Search = search;
                FlatConfig = flatConfig;
            }
        }

        private IEnumerable<T> FromSearch<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(ContextSearch cs)
        {
            if (cs == null) throw new ArgumentNullException("cs");

            // Configure search to not collect results
            cs.Search.CollectResults = false;

            ItemStorageConfig storageConfig = StorageConfigCache.GetConfig<T>(cs.FlatConfig);
            while (!cs.Search.IsDone)
            {
                foreach (var item in cs.Search.GetNextItemsHelper())
                {
                    yield return FromItem<T>(item, cs.Search.SourceTable, storageConfig, cs.FlatConfig);
                }
            }

            // Reset search to allow retrieving items more than once
            cs.Search.Reset();
        }

        //Search Vectors
        internal class ContextSearchVectors
        {
            public DynamoDBFlatConfig FlatConfig { get; set; }
            public SearchVectors SearchVectors { get; set; }

            public ContextSearchVectors(SearchVectors searchVectors, DynamoDBFlatConfig flatConfig)
            {
                SearchVectors = searchVectors;
                FlatConfig = flatConfig;
            }
        }

        private IEnumerable<SearchVectorsItem<T>> FromSearchVectors<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(ContextSearchVectors csv)
        {
            if (csv == null) throw new ArgumentNullException(nameof(csv));

            ItemStorageConfig storageConfig = StorageConfigCache.GetConfig<T>(csv.FlatConfig);

            foreach (var element in csv.SearchVectors.GetHelper())
            {
                T instance = FromDocumentHelper<T>(element.Document, storageConfig, csv.FlatConfig);
                yield return new SearchVectorsItem<T>(instance, element.Score);
            }
        }

#endregion

        #region Scan/Query

        internal ContextSearch ConvertScan<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(ContextExpression filterExpression, DynamoDBOperationConfig operationConfig)
        {
            DynamoDBFlatConfig flatConfig = new DynamoDBFlatConfig(operationConfig, this.Config);
            ItemStorageConfig storageConfig = StorageConfigCache.GetConfig<T>(flatConfig);

            DocumentModel.Expression expression = null;
            if (filterExpression is not { Filter: null })
            {
                if (flatConfig.QueryFilter != null && flatConfig.QueryFilter.Count != 0)
                {
                    throw new InvalidOperationException("QueryFilter is not supported with filter expression. Use either QueryFilter or filter expression, but not both.");
                }
                expression = ComposeExpression(filterExpression.Filter, storageConfig, flatConfig);
            }

            Table table = GetTargetTable(storageConfig, flatConfig);
            var scanConfig = new ScanOperationConfig
            {
                AttributesToGet = storageConfig.AttributesToGet,
                Select = SelectValues.SpecificAttributes,
                FilterExpression = expression,
                IndexName = flatConfig.IndexName,
                ConsistentRead = flatConfig.ConsistentRead.GetValueOrDefault(false)
            };

            // table.Scan() returns the ISearch interface but we explicitly cast it to a Search object since we rely on its internal behavior
            Search scan = table.Scan(scanConfig) as Search;
            return new ContextSearch(scan, flatConfig);
        }

        internal ContextSearch ConvertFromQuery<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(QueryOperationConfig queryConfig, DynamoDBOperationConfig operationConfig)
        {
            var (table, flatConfig) = GetTableAndFlatConfig<T>(operationConfig);

            // table.Query() returns the ISearch interface but we explicitly cast it to a Search object since we rely on its internal behavior
            Search search = table.Query(queryConfig) as Search;
            return new ContextSearch(search, flatConfig);
        }

        internal ContextSearch ConvertFromQuery<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(QueryDocumentOperationRequest queryConfig, DynamoDBOperationConfig operationConfig)
        {
            var (table, flatConfig) = GetTableAndFlatConfig<T>(operationConfig);

            // table.Query() returns the ISearch interface but we explicitly cast it to a Search object since we rely on its internal behavior
            Search search = table.Query(queryConfig) as Search;
            return new ContextSearch(search, flatConfig);
        }

        internal ContextSearch ConvertQueryByValue<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(object hashKeyValue,
            QueryOperator op, IEnumerable<object> values, DynamoDBOperationConfig operationConfig)
        {
            if (operationConfig != null)
            {
                operationConfig.ValidateFilter();
            }

            DynamoDBFlatConfig flatConfig = new DynamoDBFlatConfig(operationConfig, Config);
            ItemStorageConfig storageConfig = StorageConfigCache.GetConfig<T>(flatConfig);

            // Create hash key dictionary for backward compatibility
            var hashKeys = new Dictionary<string, object> { { DEFAULT_HASH_KEY_NAME, hashKeyValue } };

            if (values == null)
            {
                throw new InvalidOperationException("The 'values' parameter cannot be null." +
                                                    " To perform a hash-only query use the overload that does not accept range values.");
            }

            Dictionary<string, RangeKeyCondition> rangeKeys = null;
            var rangeKeyValues = values as object[] ?? values.ToArray();
            if (rangeKeyValues.Any())
            {
                // Create range key dictionary for backward compatibility using default range key name
                rangeKeys = new Dictionary<string, RangeKeyCondition> { { DEFAULT_RANGE_KEY_NAME, new RangeKeyCondition(op, rangeKeyValues) } };
            }

            ContextSearch query;
            if (operationConfig is { Expression: { Filter: not null } })
            {
                query = ConvertQueryByValueWithExpression<T>(hashKeys, rangeKeys, operationConfig.Expression.Filter,
                    flatConfig, storageConfig);
            }
            else
            {
                List<QueryCondition> conditions = CreateQueryConditions(flatConfig, rangeKeys, storageConfig);
                query = HandleConditionsQuery<T>(flatConfig, hashKeys, conditions, storageConfig);
            }
            return query;
        }

        /// <summary>
        /// todo
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="queryConditional"></param>
        /// <param name="operationConfig"></param>
        /// <returns></returns>
        internal ContextSearch ConvertQueryConditional<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(QueryConditional queryConditional,
            DynamoDBOperationConfig operationConfig)
        {
            if (operationConfig != null)
            {
                operationConfig.ValidateFilter();
            }

            var hashKeys = TryGetHashKeys(queryConditional);
            var rangeKeys = TryGetRangeKeys(queryConditional);

            DynamoDBFlatConfig flatConfig = new DynamoDBFlatConfig(operationConfig, Config);
            ItemStorageConfig storageConfig = StorageConfigCache.GetConfig<T>(flatConfig);

            ContextSearch query;
            if (operationConfig is { QueryFilter: not null } && operationConfig.QueryFilter.Count != 0)
            {
                List<QueryCondition> conditions = CreateQueryConditions(flatConfig, rangeKeys, storageConfig);
                query = HandleConditionsQuery<T>(flatConfig, hashKeys, conditions, storageConfig);
            }
            else
            {
                query = ConvertQueryByValueWithExpression<T>(hashKeys, rangeKeys, operationConfig?.Expression?.Filter,
                    flatConfig, storageConfig);
            }

            return query;
        }

        internal ContextSearch ConvertQueryByValue<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(
                object hashKeyValue, DynamoDBOperationConfig operationConfig,
                ItemStorageConfig storageConfig = null)
        {
            // Create hash key dictionary for backward compatibility
            var hashKeys = new Dictionary<string, object> { { DEFAULT_HASH_KEY_NAME, hashKeyValue } };

            if (operationConfig != null)
            {
                operationConfig.ValidateFilter();
            }

            DynamoDBFlatConfig flatConfig = new DynamoDBFlatConfig(operationConfig, Config);

            storageConfig ??= StorageConfigCache.GetConfig<T>(flatConfig);

            var query = operationConfig is { Expression: { Filter: not null } } ? 
                ConvertQueryByValueWithExpression<T>(hashKeys, null, operationConfig.Expression.Filter, flatConfig, storageConfig) 
                : HandleConditionsQuery<T>(flatConfig, hashKeys, null, storageConfig);

            return query;
        }

        // Helper to create flat config and resolve target table for query-based operations
        private (Table Table, DynamoDBFlatConfig FlatConfig) GetTableAndFlatConfig<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(DynamoDBOperationConfig operationConfig)
        {
            DynamoDBFlatConfig flatConfig = new DynamoDBFlatConfig(operationConfig, Config);
            ItemStorageConfig storageConfig = StorageConfigCache.GetConfig<T>(flatConfig);
            Table table = GetTargetTable(storageConfig, flatConfig);
            return (table, flatConfig);
        }

        private ContextSearch ConvertScan<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(IEnumerable<ScanCondition> conditions, DynamoDBOperationConfig operationConfig)
        {
            DynamoDBFlatConfig flatConfig = new DynamoDBFlatConfig(operationConfig, this.Config);
            ItemStorageConfig storageConfig = StorageConfigCache.GetConfig<T>(flatConfig);
            ScanFilter filter = ComposeScanFilter(conditions, storageConfig, flatConfig);

            Table table = GetTargetTable(storageConfig, flatConfig);
            var scanConfig = new ScanOperationConfig
            {
                AttributesToGet = storageConfig.AttributesToGet,
                Select = SelectValues.SpecificAttributes,
                Filter = filter,
                ConditionalOperator = flatConfig.ConditionalOperator,
                IndexName = flatConfig.IndexName,
                ConsistentRead = flatConfig.ConsistentRead.GetValueOrDefault(false)
            };

            // table.Scan() returns the ISearch interface but we explicitly cast it to a Search object since we rely on its internal behavior
            Search scan = table.Scan(scanConfig) as Search;
            return new ContextSearch(scan, flatConfig);
        }

        private ContextSearch ConvertFromScan<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(ScanOperationConfig scanConfig, DynamoDBOperationConfig operationConfig)
        {
            var (table, flatConfig) = GetTableAndFlatConfig<T>(operationConfig);

            // table.Scan() returns the ISearch interface but we explicitly cast it to a Search object since we rely on its internal behavior
            Search search = table.Scan(scanConfig) as Search;
            return new ContextSearch(search, flatConfig);
        }

        private Dictionary<string, object> TryGetHashKeys(QueryConditional queryConditional)
        {
            if (queryConditional == null)
                throw new ArgumentNullException(nameof(queryConditional));
            var hashKeys = queryConditional.HashKeys ?? new Dictionary<string, object>();
            return hashKeys.Count == 0 ? throw new InvalidOperationException("At least one hash key must be specified for the query.") : hashKeys;
        }

        private Dictionary<string, RangeKeyCondition> TryGetRangeKeys(QueryConditional queryConditional)
        {
            return queryConditional?.RangeValues ?? new Dictionary<string, RangeKeyCondition>();
        }


        private ContextSearch ConvertQueryByValueWithExpression<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(Dictionary<string, object> hashKeys,
            Dictionary<string, RangeKeyCondition> rangeKeyConditions, Expression filterExpression, DynamoDBFlatConfig flatConfig, ItemStorageConfig storageConfig)
        {
            if (storageConfig == null)
                storageConfig = StorageConfigCache.GetConfig<T>(flatConfig);
            if (flatConfig.QueryFilter != null && flatConfig.QueryFilter.Count != 0)
            {
                throw new InvalidOperationException("QueryFilter is not supported with filter expression. Use either QueryFilter or filter expression, but not both.");
            }
            return ConvertQueryHelper<T>(hashKeys, rangeKeyConditions, flatConfig, storageConfig, filterExpression);

        }

        private ContextSearch HandleConditionsQuery<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(
            DynamoDBFlatConfig flatConfig, Dictionary<string, object> hashKeys,
            IEnumerable<QueryCondition> conditions, ItemStorageConfig storageConfig)
        {
            List<string> indexNames;
            QueryFilter filter = ComposeQueryFilter(flatConfig, hashKeys, conditions, storageConfig, out indexNames);
            return ConvertQueryHelper<T>(flatConfig, storageConfig, filter, indexNames);
        }

        /// <summary>
        /// Converts query parameters into a ContextSearch object for DynamoDB operations.
        /// Validates hash keys, range key conditions, and builds the appropriate key expressions.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="hashKeys">Dictionary of hash key values for the query</param>
        /// <param name="rangeKeyConditions">Dictionary of range key conditions for the query</param>
        /// <param name="flatConfig">Flattened DynamoDB operation configuration</param>
        /// <param name="storageConfig">Item storage configuration for the type</param>
        /// <param name="filterExpression">Optional filter expression to apply to the query</param>
        /// <returns>A ContextSearch object configured for the DynamoDB query operation</returns>
        /// <exception cref="InvalidOperationException"></exception>
        private ContextSearch ConvertQueryHelper<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(
                Dictionary<string, object> hashKeys, Dictionary<string, RangeKeyCondition> rangeKeyConditions,
                DynamoDBFlatConfig flatConfig,
                ItemStorageConfig storageConfig,
                Expression filterExpression)
        {
            ValidateHashKey(hashKeys, storageConfig);
            ValidateQueryKeyConfiguration(storageConfig, flatConfig);

            var hashKeyEntries = HashKeyValueToDynamoDBEntry(flatConfig, hashKeys, storageConfig);

            var hashKeyEntryList = hashKeyEntries as HashKeyEntry[] ?? hashKeyEntries.ToArray();
            if (hashKeyEntries == null || !hashKeyEntryList.Any())
            {
                throw new InvalidOperationException(
                    "Unable to convert hash key value to DynamoDB entry. Ensure the hash key value is valid and properly configured.");
            }

            if (hashKeyEntryList.Length > MAX_COMPOSITE_KEYS)
            {
                throw new InvalidOperationException($"DynamoDB only supports up to {MAX_COMPOSITE_KEYS} hash key attributes.");
            }

            var keyExpression = MapHashKeyExpression();

            string indexName = flatConfig.IndexName;

            var rangeKeyPropertyNames = string.IsNullOrEmpty(indexName)
                ? storageConfig.RangeKeyPropertyNames
                : storageConfig.GetRangeKeyByIndex(indexName);

            if (!(rangeKeyConditions == null || !rangeKeyConditions.Any()))
            {
                if (rangeKeyConditions.Count > MAX_COMPOSITE_KEYS)
                {
                    throw new InvalidOperationException(
                        $"DynamoDB only supports up to {MAX_COMPOSITE_KEYS} range key attributes.");
                }

                if (rangeKeyPropertyNames != null && rangeKeyPropertyNames.Any())
                {
                    var rangeKeyPropsCount = rangeKeyPropertyNames.Count();
                    if (rangeKeyConditions.Count > rangeKeyPropsCount)
                    {
                        throw new InvalidOperationException(
                            $"The number of range key properties provided ({rangeKeyConditions.Count}) exceeds the number of range key properties defined ({rangeKeyPropsCount}).");
                    }
                    
                    var rangeKeyConditionsAdded = 0;

                    for (var i = 0; i < rangeKeyPropsCount; i++)
                    {
                        var rangeKeyPropertyName = rangeKeyPropertyNames.ElementAt(i);

                        var rangeKeyProperty =
                            storageConfig.BaseTypeStorageConfig.GetPropertyStorage(rangeKeyPropertyName);
                        var rangeKeyAttributeName = rangeKeyProperty.AttributeName;

                        // Range keys are optional. For composite range there should be no skipping of preceding Sort Keys
                        // e.g. for configured range keys [a,b,c] allowed: none | a | a and b | a and b and c.
                        // Disallowed: a and c (skips b). Only the right-most provided condition may be non-equality.
                        if (!rangeKeyConditions.TryGetValue(rangeKeyAttributeName, out var rangeKeyCondition) &&
                            (i != 0 || !rangeKeyConditions.TryGetValue(DEFAULT_RANGE_KEY_NAME, out rangeKeyCondition)))
                        {
                            if (rangeKeyConditionsAdded == rangeKeyConditions.Count)
                            {
                                break;
                            }
                            else
                            {
                                throw new InvalidOperationException(
                                    $"Range key conditions must be provided as a contiguous, left-to-right prefix of the configured range keys (no skipping). " +
                                    $"Configured range keys: [{string.Join(", ", rangeKeyPropertyNames)}]. " +
                                    $"Missing condition for attribute '{rangeKeyAttributeName}' at position {i}. " +
                                    "Examples (for range keys [a,b,c]): allowed = none; a; a and b; a and b and c. " +
                                    "Only the right-most provided range key condition may use a non-equality operator.");
                            }
                        }

                        rangeKeyConditionsAdded++;

                        if (rangeKeyCondition.Operator != QueryOperator.Equal && rangeKeyConditionsAdded != rangeKeyConditions.Count)
                        {
                            throw new InvalidOperationException(
                                "Only the right-most range key condition may use a non-equality operator. " +
                                $"Operator '{rangeKeyCondition.Operator}' found on range key attribute '{rangeKeyAttributeName}' at position {i}.");
                        }
                        MapRangeKeyConditionExpression(rangeKeyCondition, i, rangeKeyProperty);

                    }

                    if (rangeKeyConditionsAdded != rangeKeyConditions.Count)
                    {
                        throw new InvalidOperationException(
                            $"Number of range key conditions applied ({rangeKeyConditionsAdded}) does not match number provided ({rangeKeyConditions.Count}).");
                    }
                }
            }

            Table table = GetTargetTable(storageConfig, flatConfig);
            var queryConfig = new QueryOperationConfig
            {
                ConsistentRead = flatConfig.ConsistentRead != null && flatConfig.ConsistentRead.Value,
                BackwardSearch = flatConfig.BackwardQuery != null && flatConfig.BackwardQuery.Value,
                KeyExpression = keyExpression,
            };

            var expression = ComposeExpression(filterExpression, storageConfig, flatConfig);

            queryConfig.FilterExpression = expression;

            if (string.IsNullOrEmpty(indexName))
            {
                queryConfig.Select = SelectValues.SpecificAttributes;
                List<string> attributesToGet = storageConfig.AttributesToGet;
                queryConfig.AttributesToGet = attributesToGet;
            }
            else
            {
                queryConfig.IndexName = indexName;
                queryConfig.Select = SelectValues.AllProjectedAttributes;
            }
            Search query = table.Query(queryConfig) as Search;

            return new ContextSearch(query, flatConfig);

            
            DocumentModel.Expression MapHashKeyExpression()
            {
                var keyExpression1 = new DocumentModel.Expression
                {
                    ExpressionStatement = "#hashKey0 = :hashKey0",
                    ExpressionAttributeValues = new Dictionary<string, DynamoDBEntry>
                    {
                        { ":hashKey0", hashKeyEntryList[0].Value }
                    },
                    ExpressionAttributeNames = new Dictionary<string, string>
                    {
                        { "#hashKey0", hashKeyEntryList[0].AttributeName }
                    }
                };
                var hashkeyCount = hashKeyEntryList.Count();
                for (var i = 1; i < hashkeyCount; i++)
                {
                    keyExpression1.ExpressionStatement += $" AND #hashKey{i} = :hashKey{i}";
                    keyExpression1.ExpressionAttributeValues.Add($":hashKey{i}", hashKeyEntryList[i].Value);
                    keyExpression1.ExpressionAttributeNames.Add($"#hashKey{i}", hashKeyEntryList[i].AttributeName);
                }

                return keyExpression1;
            }

            void MapRangeKeyConditionExpression(RangeKeyCondition rangeKeyCondition, int index,PropertyStorage rangeKeyProperty)
            {
                keyExpression.ExpressionStatement +=
                    ContextExpressionsUtils.GetRangeKeyConditionExpression(RANGE_KEY_EXPRESSION_ATTRIBUTE_NAME,
                        rangeKeyCondition.Operator, index);
                keyExpression.ExpressionAttributeNames.Add($"{RANGE_KEY_EXPRESSION_ATTRIBUTE_NAME}{index}",
                    rangeKeyProperty.AttributeName);
                var valuesList = rangeKeyCondition.Values?.ToList();

                if (rangeKeyCondition.Operator == QueryOperator.Between)
                {
                    if (valuesList is { Count: 2 })
                    {
                        keyExpression.ExpressionAttributeValues.Add($"{RANGE_KEY_EXPRESSION_ATTRIBUTE_VALUE}L{index}",
                            ToDynamoDBEntry(
                                rangeKeyProperty,
                                valuesList.ElementAt(0),
                                flatConfig,
                                true));
                        keyExpression.ExpressionAttributeValues.Add($"{RANGE_KEY_EXPRESSION_ATTRIBUTE_VALUE}H{index}",
                            ToDynamoDBEntry(
                                rangeKeyProperty,
                                valuesList.ElementAt(1),
                                flatConfig,
                                true));
                    }
                    else
                    {
                        throw new InvalidOperationException("Between operator requires exactly 2 values.");
                    }
                }
                else
                {
                    if (valuesList != null)
                        keyExpression.ExpressionAttributeValues.Add($"{RANGE_KEY_EXPRESSION_ATTRIBUTE_VALUE}{index}",
                            ToDynamoDBEntry(
                                rangeKeyProperty,
                                valuesList.FirstOrDefault(),
                                flatConfig,
                                true
                            ));
                    else
                    {
                        throw new InvalidOperationException("Condition requires at least 1 value.");
                    }
                }
            }
        }

        private ContextSearch ConvertQueryHelper<T>(DynamoDBFlatConfig currentConfig, ItemStorageConfig storageConfig, QueryFilter filter, List<string> indexNames)
        {
            Table table = GetTargetTable(storageConfig, currentConfig);
            string indexName = GetQueryIndexName(currentConfig, indexNames);
            var queryConfig = new QueryOperationConfig
            {
                Filter = filter,
                ConsistentRead = currentConfig.ConsistentRead != null && currentConfig.ConsistentRead.Value,
                BackwardSearch = currentConfig.BackwardQuery != null && currentConfig.BackwardQuery.Value,
                IndexName = indexName,
                ConditionalOperator = currentConfig.ConditionalOperator
            };
            if (string.IsNullOrEmpty(indexName))
            {
                queryConfig.Select = SelectValues.SpecificAttributes;
                List<string> attributesToGet = storageConfig.AttributesToGet;
                queryConfig.AttributesToGet = attributesToGet;
            }
            else
            {
                queryConfig.Select = SelectValues.AllProjectedAttributes;
            }

            // table.Query() returns the ISearch interface but we explicitly cast it to a Search object since we rely on its internal behavior
            Search query = table.Query(queryConfig) as Search;

            return new ContextSearch(query, currentConfig);
        }

        private AsyncSearch<T> FromSearchAsync<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(ContextSearch contextSearch)
        {
            return new AsyncSearch<T>(this, contextSearch);
        }

        #endregion

        #region SearchVectors


        internal ContextSearchVectors ConvertSearchVectors<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(SearchVectorsOperationRequest searchVectorsOperationRequest, DynamoDBOperationConfig operationConfig)
        {
            if (searchVectorsOperationRequest == null)
                throw new ArgumentNullException(nameof(searchVectorsOperationRequest));
            if (searchVectorsOperationRequest.SearchVector == null || searchVectorsOperationRequest.SearchVector.Count == 0)
                throw new ArgumentException("Search vector cannot be null or empty.", nameof(searchVectorsOperationRequest));
            if (searchVectorsOperationRequest.TopK <= 0)
                throw new ArgumentOutOfRangeException(nameof(SearchVectorsOperationRequest.TopK), "TopK must be greater than 0.");

            var (table, flatConfig) = GetTableAndFlatConfig<T>(operationConfig);

            var storageConfig = StorageConfigCache.GetConfig<T>(flatConfig);
            var resolvedIndexName = GetSearchVectorIndexName(searchVectorsOperationRequest.IndexName, storageConfig);
            if (string.IsNullOrEmpty(resolvedIndexName))
                throw new ArgumentException("IndexName must be specified for SearchVectors.", nameof(searchVectorsOperationRequest));

            var operationRequest = new SearchVectorsOperationRequest
            {
                SearchVector = searchVectorsOperationRequest.SearchVector,
                IndexName = resolvedIndexName,
                TopK = searchVectorsOperationRequest.TopK,
                SearchConditionExpression = searchVectorsOperationRequest.SearchConditionExpression,
                ProjectionExpression = searchVectorsOperationRequest.ProjectionExpression,
                ReturnConsumedCapacity = searchVectorsOperationRequest.ReturnConsumedCapacity
            };

            var search = (SearchVectors)table.SearchVectors(operationRequest);
            return new ContextSearchVectors(search, flatConfig);
        }

        internal ContextSearchVectors ConvertSearchVectors<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(List<float> vector, int topk, DynamoDBOperationConfig operationConfig)
        {
            if (vector == null || vector.Count == 0)
            {
                throw new ArgumentException("Search vector cannot be null or empty.", nameof(vector));
            }

            if (topk <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(topk), "TopK must be greater than 0.");
            }

            if (operationConfig == null)
                throw new ArgumentNullException(nameof(operationConfig));

            var (table, flatConfig) = GetTableAndFlatConfig<T>(operationConfig);

            var storageConfig = StorageConfigCache.GetConfig<T>(flatConfig);
            var resolvedIndexName = GetSearchVectorIndexName(flatConfig.IndexName, storageConfig);
            if (string.IsNullOrEmpty(resolvedIndexName))
                throw new ArgumentException("IndexName must be specified for SearchVectors.", nameof(operationConfig));

            var searchConditionExpression = operationConfig?.Expression?.Filter != null ? 
                ComposeSearchConditionExpression(operationConfig.Expression.Filter, storageConfig, flatConfig) : null;

            var operationRequest = new SearchVectorsOperationRequest
            {
                SearchVector = vector,
                IndexName = resolvedIndexName,
                SearchConditionExpression = searchConditionExpression,
                TopK = topk
            };

            SearchVectors search = table.SearchVectors(operationRequest) as SearchVectors;
            return new ContextSearchVectors(search, flatConfig);
        }

        /// <summary>
        /// Reconciles the index name specified on the request/config with the search vector index names
        /// declared on the model via <see cref="DynamoDBSearchVectorAttribute"/>.
        /// If the model declares exactly one index and none is specified, that index is inferred.
        /// If a specified index does not match the model's declared index(es), an exception is thrown locally.
        /// When the model declares no search vector index, the specified value is used as-is.
        /// </summary>
        private static string GetSearchVectorIndexName(string specifiedIndexName, ItemStorageConfig storageConfig)
        {
            var indexNames = storageConfig.IndexNameToSearchVectorPropertiesMapping;

            // Model declares no search vector index; nothing to reconcile, use the specified value as-is.
            if (indexNames.Count == 0)
                return specifiedIndexName;

            if (string.IsNullOrEmpty(specifiedIndexName))
            {
                if (indexNames.Count == 1)
                    return indexNames.Keys.First();

                throw new InvalidOperationException(
                    "Multiple search vector indexes are declared on the model. Specify IndexName explicitly for SearchVectors.");
            }

            // A specified index that matches one of the declared indexes is accepted.
            if (indexNames.ContainsKey(specifiedIndexName))
                return specifiedIndexName;

            // A specified index that does not match the model's declared index(es) is rejected locally.
            if (indexNames.Count == 1)
                throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture,
                    "Specified index name {0} does not match with inferred index name {1}", specifiedIndexName, indexNames.Keys.First()));

            throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture,
                "Specified index name {0} does not match any search vector index declared on the model.", specifiedIndexName));
        }

        private AsyncSearchVectors<T> FromSearchVectorsAsync<[DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)] T>(ContextSearchVectors contextSearchVectors)
        {
            return new AsyncSearchVectors<T>(this, contextSearchVectors);
        }

        #endregion

        #region Expression Building

        private DocumentModel.Expression ComposeSearchConditionExpression(Expression filterExpression, ItemStorageConfig storageConfig,
            DynamoDBFlatConfig flatConfig)
        {
            if (filterExpression == null) return new DocumentModel.Expression();

            ValidateSearchConditionNodes(filterExpression);

            var expression = ComposeExpression(filterExpression, storageConfig, flatConfig);

            // Enforce the top-level-only requirement. The shared translator supports nested document
            // paths (e.g. "#C0.#C1") and collection indexing (e.g. "#C0[0]"), but search conditions
            // only allow top-level attribute equality. Flattened properties (e.g. e.Nested.FlatProp1
            // where Nested is [DynamoDBFlatten]) collapse to a single top-level attribute token and are
            // therefore permitted; genuine nested member paths are rejected here.
            if (expression.ExpressionStatement != null &&
                (expression.ExpressionStatement.IndexOf('.') >= 0 || expression.ExpressionStatement.IndexOf('[') >= 0))
            {
                throw new InvalidOperationException(
                    "Search condition only supports top-level property equality conditions.");
            }

            return expression;
        }

        private static void ValidateSearchConditionNodes(Expression expression)
        {
            switch (expression)
            {
                case LambdaExpression lambda:
                    ValidateSearchConditionNodes(lambda.Body);
                    break;

                case BinaryExpression binary when binary.NodeType == ExpressionType.AndAlso:
                    ValidateSearchConditionNodes(binary.Left);
                    ValidateSearchConditionNodes(binary.Right);
                    break;

                case BinaryExpression binary when binary.NodeType == ExpressionType.Equal:
                    if (!ContextExpressionsUtils.IsMember(binary.Left) &&
                        !ContextExpressionsUtils.IsMember(binary.Right))
                    {
                        throw new InvalidOperationException(
                            "Search condition requires a top-level member equality comparison.");
                    }
                    break;

                default:
                    throw new InvalidOperationException(
                        "Search condition only supports '=' comparisons joined by 'AND'.");
            }
        }

        private DocumentModel.Expression ComposeExpression(Expression filterExpression, ItemStorageConfig storageConfig,
            DynamoDBFlatConfig flatConfig)
        {
            DocumentModel.Expression filter = new DocumentModel.Expression();
            if (filterExpression == null) return filter;


            var aliasList = new KeyAttributeAliasList();
            var expressionNode = BuildExpressionNode(filterExpression, storageConfig, flatConfig);

            filter.ExpressionStatement = expressionNode.BuildExpressionString(aliasList, "C");
            if (aliasList.NamesList != null && aliasList.NamesList.Count != 0)
            {
                var namesDictionary = new Dictionary<string, string>();
                for (int i = 0; i < aliasList.NamesList.Count; i++)
                {
                    namesDictionary[$"#C{i}"] = aliasList.NamesList[i];
                }

                filter.ExpressionAttributeNames = namesDictionary;
            }

            if (aliasList.ValuesList != null && aliasList.ValuesList.Count != 0)
            {
                var values = new Dictionary<string, DynamoDBEntry>();
                for (int i = 0; i < aliasList.ValuesList.Count; i++)
                {
                    values[$":C{i}"] = aliasList.ValuesList[i];
                }

                filter.ExpressionAttributeValues = values;
            }

            return filter;
        }

        private ExpressionNode BuildExpressionNode(Expression expr, ItemStorageConfig storageConfig,
            DynamoDBFlatConfig flatConfig)
        {
            var node = new ExpressionNode();

            switch (expr)
            {
                case LambdaExpression lambda:
                    // Recursively process the body of the lambda
                    return BuildExpressionNode(lambda.Body, storageConfig, flatConfig);
                case BinaryExpression binary when ContextExpressionsUtils.IsComparison(binary.NodeType):
                    node = HandleBinaryComparison(binary, storageConfig, flatConfig);
                    break;

                case BinaryExpression binary:
                    // Handle AND/OR expressions
                    var left = BuildExpressionNode(binary.Left, storageConfig, flatConfig);
                    var right = BuildExpressionNode(binary.Right, storageConfig, flatConfig);
                    node.Children.Enqueue(left);
                    node.Children.Enqueue(right);
                    var condition = binary.NodeType == ExpressionType.AndAlso ? "AND" : "OR";
                    node.FormatedExpression = $"(#c) {condition} (#c)";
                    break;

                case MethodCallExpression method:
                    node = HandleMethodCall(method, storageConfig, flatConfig);
                    break;

                case UnaryExpression { NodeType: ExpressionType.Not } unary:
                    var notUnary = BuildExpressionNode(unary.Operand, storageConfig, flatConfig);
                    node.Children.Enqueue(notUnary);
                    node.FormatedExpression = ExpressionFormatConstants.Not;
                    break;

                default:
                    throw new InvalidOperationException($"Unsupported expression type: {expr.NodeType}");
            }

            return node;
        }

        private ExpressionNode HandleBinaryComparison(BinaryExpression expr, ItemStorageConfig storageConfig, DynamoDBFlatConfig flatConfig)
        {
            Expression member = null;
            object constant = null;

            if (ContextExpressionsUtils.IsMember(expr.Left))
            {
                member = expr.Left;
                constant = ContextExpressionsUtils.GetConstant(expr.Right);
            }
            else if (ContextExpressionsUtils.IsMember(expr.Right))
            {
                member = expr.Right;
                constant = ContextExpressionsUtils.GetConstant(expr.Left);
            }

            if (member == null)
                throw new NotSupportedException("Expected member access");

            var node = new ExpressionNode
            {
                FormatedExpression = expr.NodeType switch
                {
                    ExpressionType.Equal => ExpressionFormatConstants.Equal,
                    ExpressionType.NotEqual => ExpressionFormatConstants.NotEqual,
                    ExpressionType.LessThan => ExpressionFormatConstants.LessThan,
                    ExpressionType.LessThanOrEqual => ExpressionFormatConstants.LessThanOrEqual,
                    ExpressionType.GreaterThan => ExpressionFormatConstants.GreaterThan,
                    ExpressionType.GreaterThanOrEqual => ExpressionFormatConstants.GreaterThanOrEqual,
                    _ => throw new InvalidOperationException($"Unsupported mode: {expr.NodeType}")
                }
            };

            SetExpressionNodeAttributes(storageConfig, member, constant, node, flatConfig);

            return node;
        }

        private ExpressionNode HandleMethodCall(MethodCallExpression expr, ItemStorageConfig storageConfig,
            DynamoDBFlatConfig flatConfig)
        {
            // Handle method calls like Equals, Between, In, AttributeExists, AttributeNotExists, AttributeType, BeginsWith, Contains
            return expr.Method.Name switch
            {
                "Equals" => HandleEqualsMethodCall(expr, storageConfig, flatConfig),
                "Contains" => HandleContainsMethodCall(expr, storageConfig, flatConfig),
                "StartsWith" => HandleStartsWithMethodCall(expr, storageConfig, flatConfig),
                "In" => HandleInMethodCall(expr, storageConfig, flatConfig),
                "Between" => HandleBetweenMethodCall(expr, storageConfig, flatConfig),
                "AttributeExists" => HandleExistsMethodCall(expr, storageConfig, flatConfig),
                "IsNull" or "AttributeNotExists" => HandleIsNullMethodCall(expr, storageConfig, flatConfig),
                "AttributeType" => HandleAttributeTypeMethodCall(expr, storageConfig, flatConfig),
                _ => throw new NotSupportedException($"Unsupported method call: {expr.Method.Name}")
            };
        }

        private ExpressionNode HandleAttributeTypeMethodCall(MethodCallExpression expr, ItemStorageConfig storageConfig,
            DynamoDBFlatConfig flatConfig)
        {
            var node = new ExpressionNode
            {
                FormatedExpression = ExpressionFormatConstants.AttributeType
            };

            if (expr.Arguments.Count == 2 && expr.Object == null)
            {
                var memberObj = ContextExpressionsUtils.GetMember(expr.Arguments[0]);
                var typeExpr = ContextExpressionsUtils.GetConstant(expr.Arguments[1]);
                if (memberObj != null && typeExpr != null)
                {
                    SetExpressionNodeAttributes(storageConfig, memberObj, typeExpr, node, flatConfig);
                }
                else
                {
                    throw new NotSupportedException("Expected MemberExpression and ConstantExpression as arguments for AttributeType method call.");
                }
            }
            else
            {
                throw new NotSupportedException("Expected MemberExpression and ConstantExpression as arguments for AttributeType method call.");
            }
            return node;
        }

        private ExpressionNode HandleIsNullMethodCall(MethodCallExpression expr, ItemStorageConfig storageConfig,
            DynamoDBFlatConfig flatConfig)
        {
            var node = new ExpressionNode
            {
                FormatedExpression = ExpressionFormatConstants.AttributeNotExists
            };

            if (expr.Arguments.Count == 1 && expr.Object == null)
            {
                var collectionExpr = expr.Arguments[0] as MemberExpression;
                if (collectionExpr != null)
                {
                    SetExpressionNameNode(storageConfig, collectionExpr, node, flatConfig, out _);
                }
                else
                {
                    throw new NotSupportedException("Expected MemberExpression as argument for AttributeNotExists method call.");
                }
            }
            else
            {
                throw new NotSupportedException("Expected MemberExpression as argument for AttributeNotExists method call.");
            }

            return node;
        }

        private ExpressionNode HandleExistsMethodCall(MethodCallExpression expr, ItemStorageConfig storageConfig,
            DynamoDBFlatConfig flatConfig)
        {
            var node = new ExpressionNode
            {
                FormatedExpression = ExpressionFormatConstants.AttributeExists
            };

            if (expr.Arguments.Count == 1 && expr.Object == null)
            {
                var collectionExpr = expr.Arguments[0] as MemberExpression;
                if (collectionExpr != null)
                {
                    SetExpressionNameNode(storageConfig, collectionExpr, node, flatConfig, out _);
                }
                else
                {
                    throw new NotSupportedException("Expected MemberExpression as argument for AttributeExists method call.");
                }
            }

            return node;
        }

        private ExpressionNode HandleInMethodCall(MethodCallExpression expr, ItemStorageConfig storageConfig,
            DynamoDBFlatConfig flatConfig)
        {
            var node = new ExpressionNode
            {
                FormatedExpression = ExpressionFormatConstants.In
            };

            if (expr.Object is MemberExpression memberObj && expr.Arguments[0] is NewArrayExpression arrayExpr)
            {
                var propertyStorage = SetExpressionNameNode(storageConfig, memberObj, node, flatConfig, out var valueInheritedCasing);

                foreach (var arg in arrayExpr.Expressions)
                {
                    if (arg is not ConstantExpression constExpr) continue;

                    node.FormatedExpression += "#c, ";

                    SetExpressionValueNode(constExpr, node, propertyStorage, flatConfig, valueInheritedCasing);
                }
            }
            else
            {
                throw new NotSupportedException("Expected MemberExpression with NewArrayExpression as argument for In method call.");
            }

            if (node.FormatedExpression.EndsWith(", "))
            {
                node.FormatedExpression = node.FormatedExpression.Substring(0, node.FormatedExpression.Length - 2);
            }
            node.FormatedExpression += ")";
            return node;
        }

        private ExpressionNode HandleBetweenMethodCall(MethodCallExpression expr,
            ItemStorageConfig storageConfig, DynamoDBFlatConfig flatConfig)
        {
            var node = new ExpressionNode
            {
                FormatedExpression = ExpressionFormatConstants.Between
            };


            if (expr.Arguments.Count == 3 && expr.Object == null)
            {
                var collectionExpr = expr.Arguments[0] as MemberExpression;
                var constExprLeft = expr.Arguments[1] as ConstantExpression;
                var constExprRight = expr.Arguments[2] as ConstantExpression;

                if (collectionExpr != null && constExprLeft != null && constExprRight != null)
                {
                    var propertyStorage = SetExpressionNameNode(storageConfig, collectionExpr, node, flatConfig, out var valueInheritedCasing);

                    SetExpressionValueNode(ContextExpressionsUtils.GetConstant(constExprLeft), node, propertyStorage, flatConfig, valueInheritedCasing);
                    SetExpressionValueNode(ContextExpressionsUtils.GetConstant(constExprRight), node, propertyStorage, flatConfig, valueInheritedCasing);
                }
            }
            else
            {
                throw new NotSupportedException("Expected MemberExpression with NewArrayExpression as argument for In method call.");
            }

            return node;
        }

        private ExpressionNode HandleStartsWithMethodCall(MethodCallExpression expr, ItemStorageConfig storageConfig,
            DynamoDBFlatConfig flatConfig)
        {
            var node = new ExpressionNode
            {
                FormatedExpression = ExpressionFormatConstants.BeginsWith
            };
            if (expr.Object is MemberExpression memberObj && expr.Arguments[0] is ConstantExpression argConst)
            {
                var constantValue = ContextExpressionsUtils.GetConstant(argConst);
                SetExpressionNodeAttributes(storageConfig, memberObj, constantValue, node, flatConfig);
            }
            else
            {
                throw new NotSupportedException("Expected MemberExpression with ConstantExpression as argument for StartsWith method call.");
            }

            return node;
        }

        private ExpressionNode HandleContainsMethodCall(MethodCallExpression expr,
            ItemStorageConfig storageConfig, DynamoDBFlatConfig flatConfig)
        {
            var node = new ExpressionNode
            {
                FormatedExpression = ExpressionFormatConstants.Contains
            };
            if (expr.Object is MemberExpression memberObj && expr.Arguments[0] is ConstantExpression argConst)
            {
                SetExpressionNodeAttributes(storageConfig, memberObj, ContextExpressionsUtils.GetConstant(argConst), node, flatConfig);
            }
            else if (expr.Arguments.Count == 2 && expr.Object == null)
            {
                var collectionExpr = expr.Arguments[0] as MemberExpression;
                var constExpr = expr.Arguments[1] as ConstantExpression;

                if (collectionExpr != null && constExpr != null)
                {
                    SetExpressionNodeAttributes(storageConfig, collectionExpr, ContextExpressionsUtils.GetConstant(constExpr), node, flatConfig);
                }
                else
                {
                    throw new NotSupportedException(
                        "Expected MemberExpression with ConstantExpression as argument for Contains method call.");
                }
            }
            else
            {
                throw new NotSupportedException(
                    "Expected MemberExpression with ConstantExpression as argument for Contains method call.");
            }

            return node;
        }

        private ExpressionNode HandleEqualsMethodCall(MethodCallExpression expr, ItemStorageConfig storageConfig,
            DynamoDBFlatConfig flatConfig)
        {
            const string formatedExpression = ExpressionFormatConstants.Equal;
            var node = new ExpressionNode
            {
                FormatedExpression = formatedExpression
            };

            if (expr.Object is MemberExpression member &&
                expr.Arguments[0] is ConstantExpression constant &&
                constant.Value == null)
            {
                SetExpressionNodeAttributes(storageConfig, member, constant, node, flatConfig);
                return node;
            }
            else if (expr.Arguments.Count == 2 && expr.Object == null)
            {
                Expression memberObj = null;
                object argConst = null;

                if (ContextExpressionsUtils.IsMember(expr.Arguments[0]))
                {
                    memberObj = expr.Arguments[0];
                    argConst = ContextExpressionsUtils.GetConstant(expr.Arguments[1]);
                }
                else if (ContextExpressionsUtils.IsMember(expr.Arguments[1]))
                {
                    memberObj = expr.Arguments[1];
                    argConst = ContextExpressionsUtils.GetConstant(expr.Arguments[0]);
                }

                if (memberObj != null && argConst != null)
                {
                    SetExpressionNodeAttributes(storageConfig, memberObj, argConst, node, flatConfig);
                    return node;
                }
            }

            throw new NotSupportedException("Expected MemberExpression with ConstantExpression as argument for Equals method call.");
        }

        private void SetExpressionNodeAttributes(ItemStorageConfig storageConfig, Expression memberObj,
            object argConst, ExpressionNode node, DynamoDBFlatConfig flatConfig)
        {
            var propertyStorage = SetExpressionNameNode(storageConfig, memberObj, node, flatConfig, out var valueInheritedCasing);
            SetExpressionValueNode(argConst, node, propertyStorage, flatConfig, valueInheritedCasing);
        }

        private void SetExpressionValueNode(object argConst, ExpressionNode node, PropertyStorage propertyStorage, DynamoDBFlatConfig flatConfig, CaseMode? valueInheritedCasing = null)
        {
            // When the comparison value is itself a nested object (e.g. e.ShippingAddress == new Address { ... }),
            // it must serialize with the casing inherited from the property's enclosing type so the value's Map
            // keys match what is stored. Seed and restore InheritedAttributeCasing around the conversion.
            var previousInheritedCasing = flatConfig.InheritedAttributeCasing;
            flatConfig.InheritedAttributeCasing = valueInheritedCasing;
            DynamoDBEntry entry;
            try
            {
                entry = ToDynamoDBEntry(propertyStorage, argConst, flatConfig, canReturnScalarInsteadOfList: true);
            }
            finally
            {
                flatConfig.InheritedAttributeCasing = previousInheritedCasing;
            }
            var valuesNode = new ExpressionNode()
            {
                FormatedExpression = ExpressionFormatConstants.Value
            };
            valuesNode.Values.Enqueue(entry);
            node.Children.Enqueue(valuesNode);
        }

        private PropertyStorage ResolveNestedPropertyStorage(StorageConfig rootConfig, CaseMode rootCasing, DynamoDBFlatConfig flatConfig,
            List<PathNode> path, Queue<string> namesNodeNames, out string formattedExpression, out CaseMode? valueInheritedCasing)
        {
            StorageConfig currentConfig = rootConfig;
            // Track the enclosing type's casing as we descend so an undecorated nested type resolves with
            // the inherited casing (e.g. a CamelCase root makes e.ShippingAddress.City resolve to the
            // stored "city"). This mirrors PopulateItemStorage / PopulateInstance. flatConfig is shared,
            // so save and restore InheritedAttributeCasing.
            CaseMode currentCasing = rootCasing;
            // Casing of the type that ENCLOSES the finally-resolved property. When the comparison value is
            // itself a nested object (e.g. e.ShippingAddress == new Address { ... }), it must serialize with
            // this enclosing type's inheritable casing so the value's Map keys match what is stored.
            CaseMode resolvedEnclosingCasing = rootCasing;
            // When the resolved property is a flattened complex leaf (reached by descending through a
            // [DynamoDBFlatten] member), its value's casing is the flattened child's effective casing
            // (stamped on the leaf), NOT the enclosing root's. Capture the resolved flattened leaf so the
            // value-node serialization uses the same casing the leaf was stored with.
            PropertyStorage resolvedFlattenedLeaf = null;
            var previousInheritedCasing = flatConfig.InheritedAttributeCasing;
            try
            {
            PropertyStorage propertyStorage = null;
            // Format tokens are accumulated per enqueued name so the resulting expression contains
            // exactly one '#n' placeholder for every name in namesNodeNames. Flattened properties
            // collapse multiple path segments into a single top-level attribute (single token).
            var formatTokens = new List<string>(path.Count);
            for (int i = 0; i < path.Count; i++)
            {
                var pathNode = path[i];

                // If the path node is a map, just add the name to the queue
                if (pathNode.IsMap)
                {
                    namesNodeNames.Enqueue(pathNode.Path);
                    formatTokens.Add(pathNode.FormattedPath);
                    continue;
                }

                propertyStorage = currentConfig.GetPropertyStorage(pathNode.Path);
                if (propertyStorage == null)
                    throw new InvalidOperationException($"Property '{pathNode.Path}' not found in storage config.");
                // The property just resolved is enclosed by the current type, so its value inherits the
                // current type's casing.
                resolvedEnclosingCasing = currentCasing;
                // If the property is ignored, throw an exception
                if (propertyStorage.IsIgnored)
                {
                    throw new InvalidOperationException($"Property '{pathNode.Path}' is marked as ignored and cannot be used in a filter expression.");
                }
                
                if (propertyStorage.ShouldFlattenChildProperties && i < path.Count - 1)
                {
                    propertyStorage = ResolveFlattenedPropertyStorage(propertyStorage, path, i + 1, namesNodeNames);
                    // The resolved property is a flattened leaf; its value uses the flattened child's
                    // effective casing (stamped on the leaf), not the enclosing root's casing.
                    resolvedFlattenedLeaf = propertyStorage;
                    // The flattened tail resolves to a single top-level attribute name.
                    formatTokens.Add(ExpressionFormatConstants.Name);
                    // The flattened path has been fully consumed by the helper.
                    break;
                }

                namesNodeNames.Enqueue(propertyStorage.AttributeName);
                formatTokens.Add(pathNode.FormattedPath);
                // If not the last segment, descend into the nested StorageConfig
                if (i >= path.Count - 1) continue;

                // Only descend if the property is a complex type (not primitive/string)
                var propertyType = propertyStorage.MemberType;
                if (Utils.IsPrimitive(propertyType))
                    throw new InvalidOperationException($"Property '{pathNode.Path}' is not a complex type.");

                // Determine the element type if the property is a collection
                var nextPathNode = path[i + 1];

                Type elementType = null;
                var depth = pathNode.IndexDepth;
                if (nextPathNode is { IsMap: true })
                {
                    depth += nextPathNode.IndexDepth;
                }

                var node = new PropertyNode()
                {
                    PropertyType = propertyType
                };
                var currentDepth = 0;

                while (currentDepth <= depth && node.PropertyType != null && Utils.ImplementsInterface(node.PropertyType, typeof(ICollection<>))
                       && node.PropertyType != typeof(string))
                {
                    elementType = Utils.GetElementType(node.PropertyType) ?? GetDictionaryValueType(node.PropertyType);
                    node.PropertyType = elementType;
                    currentDepth++;
                }
                elementType ??= propertyType;

                // Propagate the enclosing type's inheritable casing so an undecorated nested type resolves
                // with the inherited casing (matching the stored attribute names).
                flatConfig.InheritedAttributeCasing = Utils.GetInheritableCasing(currentCasing);

                ItemStorageConfig config = StorageConfigCache.GetConfig(elementType, flatConfig, conversionOnly: true);
                currentConfig = config.BaseTypeStorageConfig;
                currentCasing = config.AttributeCasing;
            }

            formattedExpression = string.Join(".", formatTokens);
            // The comparison VALUE is serialized via ToDynamoDBEntry -> SerializeToDocument, which resolves
            // the value's member type against this seed and honors an explicitly-declared child casing. So
            // seeding the ENCLOSING casing is sufficient: the flattened child's effective casing for a
            // flattened complex leaf, otherwise the casing of the type that encloses the resolved property.
            valueInheritedCasing = resolvedFlattenedLeaf != null
                ? Utils.GetInheritableCasing(resolvedFlattenedLeaf.FlattenedEffectiveCasing)
                : Utils.GetInheritableCasing(resolvedEnclosingCasing);
            return propertyStorage;
            }
            finally
            {
                flatConfig.InheritedAttributeCasing = previousInheritedCasing;
            }
        }

       private PropertyStorage ResolveFlattenedPropertyStorage(PropertyStorage flatteningProperty,
            List<PathNode> path, int startIndex, Queue<string> namesNodeNames)
        {
            var currentProperty = flatteningProperty;
            PropertyStorage propertyStorage = null;

            for (int i = startIndex; i < path.Count; i++)
            {
                var pathNode = path[i];
                if (pathNode.IsMap || pathNode.IndexDepth != 0)
                {
                    throw new InvalidOperationException($"Property '{pathNode.Path}' is not a valid flattened property segment.");
                }

                propertyStorage = currentProperty.FlattenProperties
                    .FirstOrDefault(p => string.Equals(p.PropertyName, pathNode.Path, StringComparison.Ordinal));

                if (propertyStorage == null)
                    throw new InvalidOperationException($"Property '{pathNode.Path}' not found in storage config.");

                if (propertyStorage.IsIgnored)
                {
                    throw new InvalidOperationException($"Property '{pathNode.Path}' is marked as ignored and cannot be used in a filter expression.");
                }

                if (i < path.Count - 1)
                {
                    if (!propertyStorage.ShouldFlattenChildProperties)
                        throw new InvalidOperationException($"Property '{pathNode.Path}' is not a complex type.");

                    currentProperty = propertyStorage;
                }
            }

            namesNodeNames.Enqueue(propertyStorage.AttributeName);
            return propertyStorage;
        }


        [UnconditionalSuppressMessage("ReflectionAnalysis", "IL2073",
            Justification = "The user's type has been annotated with DynamicallyAccessedMemberTypes.All with the public API into the library. At this point the type will not be trimmed.")]
        [UnconditionalSuppressMessage("ReflectionAnalysis", "IL2063",
            Justification = "The user's type has been annotated with DynamicallyAccessedMemberTypes.All with the public API into the library. At this point the type will not be trimmed.")]
        [return: DynamicallyAccessedMembers(InternalConstants.DataModelModeledType)]
        private static Type GetDictionaryValueType([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.Interfaces)] Type type)
        {
            if (!(Utils.ImplementsInterface(type, typeof(IDictionary<,>)) &&
                  Utils.ImplementsInterface(type, typeof(IDictionary)))) { }
            else
            {
                var genericArguments = type.GetGenericArguments();
                if (genericArguments != null && genericArguments.Length == 2)
                    return genericArguments[1];
            }
            return null;
        }
        private PropertyStorage SetExpressionNameNode(ItemStorageConfig storageConfig, Expression memberObj,
            ExpressionNode node, DynamoDBFlatConfig flatConfig, out CaseMode? valueInheritedCasing)
        {
            var path = ContextExpressionsUtils.ExtractPathNodes(memberObj);
            if (path.Count == 0)
            {
                throw new InvalidOperationException("Expected a valid property path in the expression.");
            }
            var namesNode = new ExpressionNode();

            // The formatted expression is built by the resolver so that flattened properties,
            // which collapse multiple path segments into a single top-level attribute, emit exactly
            // one '#n' placeholder per enqueued name.
            var propertyStorage = ResolveNestedPropertyStorage(storageConfig.BaseTypeStorageConfig, storageConfig.AttributeCasing, flatConfig, path,
                namesNode.Names, out var formattedExpression, out valueInheritedCasing);
            namesNode.FormatedExpression = formattedExpression;
            node.Children.Enqueue(namesNode);

            return propertyStorage;
        }


        #endregion
    }
}
       