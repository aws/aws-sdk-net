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

namespace Amazon.BedrockAgentCore.Model
{
    /// <summary>
    /// Stripe token request. Intentionally empty: the vend takes no parameters. The member
    /// exists because paymentTokenRequest is @required and a union needs exactly one member
    /// set, so a Stripe caller has to select this one. Nothing about the request varies the
    /// result. No requestPath: unlike Coinbase and Privy, Stripe is a bearer partner, so
    /// the declared path cannot constrain anything. A signature is valid only over the call
    /// it was computed for; a restricted key is not, and the caller can send it to any path
    /// Stripe accepts. What limits a restricted key is the scope the merchant set on it in
    /// the Stripe Dashboard. No requestHost: there is a single Stripe host, api.stripe.com,
    /// in live and test mode alike, and the mode comes from the key rather than from the
    /// caller.
    /// </summary>
    public partial class StripeTokenRequestInput
    {
    }
}
