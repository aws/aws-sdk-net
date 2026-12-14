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

namespace Amazon.PaymentCryptographyData.Model
{
    /// <summary>
    /// Parameters required for DK (ZKA) MAC generation.
    /// </summary>
    public partial class MacAlgorithmZkaGenerate
    {
        /// <summary>
        /// Gets and sets the property Algorithm. 
        /// <para>
        /// The encryption algorithm for MAC generation.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ZkaMacAlgorithm Algorithm { get; set; }

        /// <summary>
        /// Checks to see if the Algorithm property is set.
        /// </summary>
        internal bool IsSetAlgorithm() => this.Algorithm != null;

        /// <summary>
        /// Gets and sets the property RandomValue. 
        /// <para>
        /// The random value to derive the MAC session key. If no value is provided, Amazon Web
        /// Services Payment Cryptography generates one and returns it in the response.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 32, Max = 32)]
        public string RandomValue { get; set; }

        /// <summary>
        /// Checks to see if the RandomValue property is set.
        /// </summary>
        internal bool IsSetRandomValue() => this.RandomValue != null;
    }
}
