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

namespace Amazon.CertificateManager.Model
{
    /// <summary>
    /// Container for the parameters to the GetInventoryConfiguration operation. Returns the
    /// organization's configuration for Certificate inventory for organizations. The certificate
    /// inventory is the set of certificates observed in the organization's accounts. The
    /// configuration says which Regions and accounts are collected, how long data is kept,
    /// and whether collection is on. It also shows how far setup has progressed, the organization's
    /// AWS Certificate Manager (ACM) plan (Essentials or Pro), and whether Certificate actions
    /// for organizations are on. Certificate actions are the operations that act on certificates
    /// and certificate authorities in the organization's member accounts. The caller must
    /// be the organization's management account or its delegated administrator. If the caller's
    /// account is not in an organization, or the caller is neither of these accounts, the
    /// operation returns AccessDeniedException. The message names the unmet condition. Before
    /// the first PutInventoryConfiguration call, the operation returns ResourceNotFoundException.
    /// </summary>
    public partial class GetInventoryConfigurationRequest : AmazonCertificateManagerRequest
    {
    }
}
