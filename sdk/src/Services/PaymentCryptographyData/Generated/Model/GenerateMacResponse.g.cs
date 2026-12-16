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
    /// This is the response object from the GenerateMac operation.
    /// </summary>
    public partial class GenerateMacResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property KeyArn. 
        /// <para>
        /// The <c>keyARN</c> of the encryption key that Amazon Web Services Payment Cryptography
        /// uses for MAC generation.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 70, Max = 150)]
        public string KeyArn { get; set; }

        /// <summary>
        /// Checks to see if the KeyArn property is set.
        /// </summary>
        internal bool IsSetKeyArn() => this.KeyArn != null;

        /// <summary>
        /// Gets and sets the property KeyCheckValue. 
        /// <para>
        /// The key check value (KCV) of the encryption key. The KCV is used to check if all parties
        /// holding a given key have the same key or to detect that a key has changed.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services Payment Cryptography computes the KCV according to the CMAC specification.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 4, Max = 16)]
        public string KeyCheckValue { get; set; }

        /// <summary>
        /// Checks to see if the KeyCheckValue property is set.
        /// </summary>
        internal bool IsSetKeyCheckValue() => this.KeyCheckValue != null;

        /// <summary>
        /// Gets and sets the property Mac. 
        /// <para>
        /// The MAC cryptogram generated within Amazon Web Services Payment Cryptography.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 4, Max = 128)]
        public string Mac { get; set; }

        /// <summary>
        /// Checks to see if the Mac property is set.
        /// </summary>
        internal bool IsSetMac() => this.Mac != null;

        /// <summary>
        /// Gets and sets the property RandomValue. 
        /// <para>
        /// This is the random value used to derive the MAC session key. Amazon Web Services Payment
        /// Cryptography returns it only when <c>GenerationAttributes</c> is <c>ZkaGenerate</c>.
        /// If you provided a <c>RandomValue</c> in the request, this is the same value.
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
