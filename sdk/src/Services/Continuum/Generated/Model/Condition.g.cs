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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// A single condition: a signal, an operator, and a value. The service checks that the
    /// operator and value are valid for the signal when the policy is created or updated.
    /// </summary>
    public partial class Condition
    {
        /// <summary>
        /// Gets and sets the property Operator. 
        /// <para>
        /// How the signal is compared with the value.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public Operator Operator { get; set; }

        /// <summary>
        /// Checks to see if the Operator property is set.
        /// </summary>
        internal bool IsSetOperator() => this.Operator != null;

        /// <summary>
        /// Gets and sets the property Signal. 
        /// <para>
        /// The package attribute that the condition tests.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public Signal Signal { get; set; }

        /// <summary>
        /// Checks to see if the Signal property is set.
        /// </summary>
        internal bool IsSetSignal() => this.Signal != null;

        /// <summary>
        /// Gets and sets the property Value. 
        /// <para>
        /// The value to compare the signal with. Omit it for the PRESENT operator, which takes
        /// no value.
        /// </para>
        /// </summary>
        public ConditionValue Value { get; set; }

        /// <summary>
        /// Checks to see if the Value property is set.
        /// </summary>
        internal bool IsSetValue() => this.Value != null;
    }
}
