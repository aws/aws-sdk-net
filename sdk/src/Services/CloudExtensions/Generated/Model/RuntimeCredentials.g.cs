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
    /// Verifies clients against the Cloud Extensions Runtime's own AWS credentials. Works
    /// only when the credential source returns the same credentials to every process that
    /// reads it, such as an instance profile, an ECS task role, a Lambda function's environment,
    /// or static keys in a shared credentials file. Credentials minted separately for each
    /// reader, such as from an assumed-role, IAM Identity Center, or web identity profile,
    /// can't be verified.
    /// </summary>
    public partial class RuntimeCredentials
    {
    }
}
