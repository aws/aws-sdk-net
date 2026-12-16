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
    /// Parameters that are required for verifying a PIN by comparing two encrypted PIN blocks.
    /// Both the <c>VerificationKeyIdentifier</c> and <c>EncryptionKeyIdentifier</c> must
    /// be PIN Encryption Keys (PEKs). Each PEK must match the format of the PIN block it
    /// encrypts: a TDES PEK for an <c>ISO_FORMAT_0</c> or <c>ISO_FORMAT_3</c> PIN block,
    /// and an AES PEK for an <c>ISO_FORMAT_4</c> PIN block. The incoming PIN block is in
    /// the request's <c>PinBlockFormat</c>, encrypted under the <c>EncryptionKeyIdentifier</c>
    /// key or, if you specify <c>EncryptionWrappedKey</c>, under the key that it provides.
    /// The stored PIN block is in the <c>PinBlockFormat</c> of this structure, encrypted
    /// under the <c>VerificationKeyIdentifier</c> key. You must also specify a <c>PrimaryAccountNumber</c>
    /// of 12 to 19 digits. You can't use DUKPT with this method.
    /// </summary>
    public partial class StoredPinBlockVerification
    {
        /// <summary>
        /// Gets and sets the property EncryptedPinBlock. 
        /// <para>
        /// The encrypted PIN block to compare against, encrypted under the key identified by
        /// <c>VerificationKeyIdentifier</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 16, Max = 32)]
        public string EncryptedPinBlock { get; set; }

        /// <summary>
        /// Checks to see if the EncryptedPinBlock property is set.
        /// </summary>
        internal bool IsSetEncryptedPinBlock() => this.EncryptedPinBlock != null;

        /// <summary>
        /// Gets and sets the property PinBlockFormat. 
        /// <para>
        /// The PIN block format of the stored encrypted PIN block. Must be <c>ISO_FORMAT_0</c>,
        /// <c>ISO_FORMAT_3</c>, or <c>ISO_FORMAT_4</c>. It can differ from the <c>PinBlockFormat</c>
        /// value specified in the <c>VerifyPinData</c> request.
        /// </para>
        ///  <note> 
        /// <para>
        /// If the PAN is 12 digits and you compare an <c>ISO_FORMAT_4</c> PIN block with an <c>ISO_FORMAT_0</c>
        /// or <c>ISO_FORMAT_3</c> PIN block, Amazon Web Services Payment Cryptography derives
        /// the <c>ISO_FORMAT_0</c> or <c>ISO_FORMAT_3</c> PAN digits from the full PAN as specified
        /// in ISO 9564-1. For this comparison, specify the 12-digit PAN, and build the <c>ISO_FORMAT_0</c>
        /// or <c>ISO_FORMAT_3</c> PIN block with a 0 followed by the first 11 digits of the PAN
        /// as its PAN field. To build it with <c>GeneratePinData</c>, specify that 12-digit value
        /// as the <c>PrimaryAccountNumber</c>. If the <c>ISO_FORMAT_0</c> or <c>ISO_FORMAT_3</c>
        /// PIN block was built from the 12-digit PAN as provided, the result is not reliable:
        /// the comparison usually fails with a PIN verification failure (<c>VerificationFailedException</c>),
        /// and for some PANs a PIN other than the one in the PIN block can verify. Do not compare
        /// such PIN blocks. This issue doesn't affect PANs of 13 to 19 digits.
        /// </para>
        ///  </note>
        /// </summary>
        [AWSProperty(Required = true)]
        public PinBlockFormatForPinData PinBlockFormat { get; set; }

        /// <summary>
        /// Checks to see if the PinBlockFormat property is set.
        /// </summary>
        internal bool IsSetPinBlockFormat() => this.PinBlockFormat != null;
    }
}
