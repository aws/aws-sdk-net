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
using System.Text;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Transform;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Model.Internal.MarshallTransformations;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// Customization hooks write these members by hand. Without its hook the generated marshaller can still build but write
    /// the modeled XML (a plain Grantee, every RedirectAllRequestsTo member), and the integration tests don't check these.
    /// </summary>
    [TestClass]
    public class NestedStructureMarshallTests
    {
        [TestMethod]
        [TestCategory("S3")]
        public void WebsiteConfiguration_WritesErrorAndIndexDocumentsAndRedirect()
        {
            var body = Body(new PutBucketWebsiteRequestMarshaller(), new PutBucketWebsiteRequest
            {
                BucketName = "bucket",
                WebsiteConfiguration = new WebsiteConfiguration
                {
                    ErrorDocument = "error.html",
                    IndexDocumentSuffix = "index.html",
                    RedirectAllRequestsTo = new RoutingRuleRedirect { HostName = "example.com", Protocol = "https", ReplaceKeyWith = "ignored" }
                }
            });

            StringAssert.Contains(body, "<ErrorDocument><Key>error.html</Key></ErrorDocument>");
            StringAssert.Contains(body, "<IndexDocument><Suffix>index.html</Suffix></IndexDocument>");
            StringAssert.Contains(body, "<RedirectAllRequestsTo><HostName>example.com</HostName><Protocol>https</Protocol></RedirectAllRequestsTo>");
        }

        [TestMethod]
        [TestCategory("S3")]
        public void LoggingConfig_WritesAnEmptyTargetPrefixWhenUnset()
        {
            var body = Body(new PutBucketLoggingRequestMarshaller(), new PutBucketLoggingRequest
            {
                BucketName = "bucket",
                LoggingConfig = new S3BucketLoggingConfig { TargetBucketName = "logs" }
            });

            StringAssert.Contains(body, "<TargetPrefix />");
        }

        [TestMethod]
        [TestCategory("S3")]
        public void S3Location_WritesUserMetadataAndAccessControlList()
        {
            var location = new S3Location { BucketName = "out", Prefix = "p/", AccessControlList = new S3AccessControlList(), UserMetadata = new MetadataCollection() };
            location.AccessControlList.AddGrant(new S3Grantee { CanonicalUser = "id" }, S3Permission.READ);
            location.UserMetadata.Add("k", "v");

            var body = Body(new RestoreObjectRequestMarshaller(), new RestoreObjectRequest
            {
                BucketName = "bucket",
                Key = "key",
                RestoreRequestType = RestoreRequestType.SELECT,
                OutputLocation = new OutputLocation { S3 = location }
            });

            StringAssert.Contains(body, "<UserMetadata><MetadataEntry><Name>k</Name><Value>v</Value></MetadataEntry></UserMetadata>");
            StringAssert.Contains(body, "<AccessControlList><Grant>");
        }

        [TestMethod]
        [TestCategory("S3")]
        public void Grant_WritesGranteeInTheXsiNamespace()
        {
            var policy = new S3AccessControlList { Owner = new Owner { Id = "owner" } };
            policy.AddGrant(new S3Grantee { CanonicalUser = "id" }, S3Permission.READ);

            var body = Body(new PutBucketAclRequestMarshaller(), new PutBucketAclRequest { BucketName = "bucket", AccessControlPolicy = policy });

            StringAssert.Contains(body, "<xsi:Grantee xsi:type=\"CanonicalUser\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"><ID>id</ID></xsi:Grantee>");
        }

        [TestMethod]
        [TestCategory("S3")]
        public void VersioningConfig_WritesMfaDelete()
        {
            var body = Body(new PutBucketVersioningRequestMarshaller(), new PutBucketVersioningRequest
            {
                BucketName = "bucket",
                VersioningConfig = new S3BucketVersioningConfig { Status = VersionStatus.Enabled, EnableMfaDelete = true }
            });

            StringAssert.Contains(body, "<MfaDelete>Enabled</MfaDelete>");
        }

        private static string Body<T>(IMarshaller<IRequest, T> marshaller, T request)
        {
            using var iRequest = marshaller.Marshall(request);
            var contentBytes = iRequest.Content
#if !NETFRAMEWORK
                ?? ((PooledContentStream)iRequest.ContentStream).Content.ToArray()
#endif
                ;
            return Encoding.UTF8.GetString(contentBytes);
        }
    }
}
