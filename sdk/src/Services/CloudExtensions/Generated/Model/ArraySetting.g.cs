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

namespace Amazon.CloudExtensions.Model
{
    /// <summary>
    /// Specification for an array-typed setting. The element type is described in the itemDefinition.
    /// </summary>
    public partial class ArraySetting
    {
        /// <summary>
        /// Gets and sets the property ItemDefinition. The definition for each element in the
        /// array.
        /// </summary>
        [AWSProperty(Required = true)]
        public SettingDefinition ItemDefinition { get; set; }

        /// <summary>
        /// Checks to see if the ItemDefinition property is set.
        /// </summary>
        internal bool IsSetItemDefinition() => this.ItemDefinition != null;

        /// <summary>
        /// Gets and sets the property MaxLength. The most items the array may hold, between 1
        /// and 100. Must be at least minLength.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxLength { get; set; }

        /// <summary>
        /// Checks to see if the MaxLength property is set.
        /// </summary>
        internal bool IsSetMaxLength() => this.MaxLength.HasValue;

        /// <summary>
        /// Gets and sets the property MinLength. The fewest items the array may hold.
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? MinLength { get; set; }

        /// <summary>
        /// Checks to see if the MinLength property is set.
        /// </summary>
        internal bool IsSetMinLength() => this.MinLength.HasValue;
    }
}
