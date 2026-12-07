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
    /// Defines the data type and validation constraints for a setting value. Exactly one
    /// member must be set.
    /// </summary>
    public partial class SettingDefinition
    {
        /// <summary>
        /// Gets and sets the property Array. The setting's value is a JSON array whose items
        /// share one definition.
        /// </summary>
        public ArraySetting Array { get; set; }

        /// <summary>
        /// Checks to see if the Array property is set.
        /// </summary>
        internal bool IsSetArray() => this.Array != null;

        /// <summary>
        /// Gets and sets the property Boolean. The setting's value is true or false.
        /// </summary>
        public BooleanSetting Boolean { get; set; }

        /// <summary>
        /// Checks to see if the Boolean property is set.
        /// </summary>
        internal bool IsSetBoolean() => this.Boolean != null;

        /// <summary>
        /// Gets and sets the property Float. The setting's value is a number that may have a
        /// fractional part.
        /// </summary>
        public FloatSetting Float { get; set; }

        /// <summary>
        /// Checks to see if the Float property is set.
        /// </summary>
        internal bool IsSetFloat() => this.Float != null;

        /// <summary>
        /// Gets and sets the property Group. The setting's value is a JSON object holding a nested
        /// set of settings.
        /// </summary>
        public GroupSetting Group { get; set; }

        /// <summary>
        /// Checks to see if the Group property is set.
        /// </summary>
        internal bool IsSetGroup() => this.Group != null;

        /// <summary>
        /// Gets and sets the property Integer. The setting's value is a whole number.
        /// </summary>
        public IntegerSetting Integer { get; set; }

        /// <summary>
        /// Checks to see if the Integer property is set.
        /// </summary>
        internal bool IsSetInteger() => this.Integer != null;

        /// <summary>
        /// Gets and sets the property String. The setting's value is a string.
        /// </summary>
        public StringSetting String { get; set; }

        /// <summary>
        /// Checks to see if the String property is set.
        /// </summary>
        internal bool IsSetString() => this.String != null;
    }
}
