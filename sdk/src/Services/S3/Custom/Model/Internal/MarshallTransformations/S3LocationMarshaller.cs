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

using System.Xml;

namespace Amazon.S3.Model.Internal.MarshallTransformations
{
    public partial class S3LocationMarshaller
    {
        // UserMetadata needs a custom marshall because the model defines usermetadata as a list but the custom code had this as a dictionary. Even though S3 models this as a list
        // upon closer inspection the list has only two members which are Name and Value, so a dictionary makes more sense here anyways.
        void UserMetadataCustomMarshall(XmlWriter xmlWriter, S3Location s3Location)
        {
            if (s3Location.IsSetUserMetadata())
                s3Location.UserMetadata.Marshall("UserMetadata", xmlWriter);
        }

        // AccessControlList needs a custom marshall because even though the model defines this as an AccessControlList which is just a list of grants, we created S3AccessControlList which contains
        // both a list of grants and an Owner shape. S3AccessControlList is shared across different operations as well, and in this specific case, it has its own marshall which only marshalls the 
        // grants and not the owner.
        void AccessControlListCustomMarshall(XmlWriter xmlWriter, S3Location s3Location)
        {
            if (s3Location.IsSetAccessControlList())
            {
                s3Location.AccessControlList.Marshall("AccessControlList", xmlWriter);
            }
        }
    }
}
