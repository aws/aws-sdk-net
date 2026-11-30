using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Amazon.S3.Transfer.Internal;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.IO;

namespace AWSSDK.UnitTests
{
    [TestClass]
    public class TransferUtilityUseChunkEncodingTests
    {
        [TestMethod]
        [TestCategory("S3")]
        public void UseChunkEncoding_DefaultsToTrue()
        {
            Assert.IsTrue(new TransferUtilityUploadRequest().UseChunkEncoding);
            Assert.IsTrue(new TransferUtilityUploadDirectoryRequest().UseChunkEncoding);
        }

        /// <summary>
        /// PutObject always uses chunked encoding for non-seekable streams, so opting out must use multipart upload
        /// (even when the stream is smaller than the multipart threshold).
        /// </summary>
        [TestMethod]
        [DataRow(true, typeof(SimpleUploadCommand))]
        [DataRow(false, typeof(MultipartUploadCommand))]
        [TestCategory("S3")]
        public void UseChunkEncoding_NonSeekableStreamWithKnownLength_SelectsUploadCommand(bool useChunkEncoding, System.Type expectedCommand)
        {
            var stream = new Mock<Stream>();
            stream.SetupGet(s => s.CanRead).Returns(true);
            stream.SetupGet(s => s.CanSeek).Returns(false);
            stream.SetupGet(s => s.Length).Returns(1024);
            stream.SetupGet(s => s.Position).Returns(0);

            using (var client = new AmazonS3Client(new AnonymousAWSCredentials(), RegionEndpoint.USEast1))
            using (var utility = new TransferUtility(client))
            {
                var command = utility.GetUploadCommand(new TransferUtilityUploadRequest
                {
                    BucketName = "bucket",
                    Key = "key",
                    InputStream = stream.Object,
                    UseChunkEncoding = useChunkEncoding
                }, null);

                Assert.IsInstanceOfType(command, expectedCommand);
            }
        }

        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        [TestCategory("S3")]
        public void UseChunkEncoding_IsPassedToUnderlyingRequests(bool useChunkEncoding)
        {
            using (var client = new AmazonS3Client(new AnonymousAWSCredentials(), RegionEndpoint.USEast1))
            using (var utility = new TransferUtility(client))
            {
                var config = new TransferUtilityConfig();
                var uploadRequest = new TransferUtilityUploadRequest
                {
                    BucketName = "bucket",
                    Key = "key",
                    InputStream = new MemoryStream(new byte[16]),
                    UseChunkEncoding = useChunkEncoding
                };

                var putObjectRequest = new SimpleUploadCommand(client, config, uploadRequest).ConstructRequest();
                Assert.AreEqual(useChunkEncoding, putObjectRequest.UseChunkEncoding);

                var uploadPartRequest = new MultipartUploadCommand(client, config, uploadRequest)
                    .ConstructGenericUploadPartRequest(new InitiateMultipartUploadResponse { UploadId = "uploadId" });
                Assert.AreEqual(useChunkEncoding, uploadPartRequest.UseChunkEncoding);

                var directoryRequest = new TransferUtilityUploadDirectoryRequest
                {
                    BucketName = "bucket",
                    Directory = Path.GetTempPath(),
                    UseChunkEncoding = useChunkEncoding
                };
                var fileRequest = new UploadDirectoryCommand(utility, config, directoryRequest)
                    .ConstructRequest(Path.GetTempPath(), Path.Combine(Path.GetTempPath(), "file.txt"), string.Empty);
                Assert.AreEqual(useChunkEncoding, fileRequest.UseChunkEncoding);
            }
        }
    }
}
