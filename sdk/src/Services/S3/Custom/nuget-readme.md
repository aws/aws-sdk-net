## Uploading and downloading files

Besides the low-level client shown above, the package includes `TransferUtility`. It handles multipart uploads and downloads for you, transferring the parts of large files in parallel.

```csharp
using Amazon.S3;
using Amazon.S3.Transfer;

var client = new AmazonS3Client();
var transferUtility = new TransferUtility(client);

var upload = await transferUtility.UploadWithResponseAsync("report.pdf", "amzn-s3-demo-bucket", "reports/report.pdf");
var download = await transferUtility.DownloadWithResponseAsync("report-copy.pdf", "amzn-s3-demo-bucket", "reports/report.pdf");
```

`UploadDirectoryWithResponseAsync` and `DownloadDirectoryWithResponseAsync` do the same for a whole directory.

## Presigned URLs

A presigned URL gives access to an object for a limited time, without the caller needing AWS credentials.

```csharp
using Amazon.S3;
using Amazon.S3.Model;

var client = new AmazonS3Client();
var url = await client.GetPreSignedURLAsync(new GetPreSignedUrlRequest
{
    BucketName = "amzn-s3-demo-bucket",
    Key = "reports/report.pdf",
    Verb = HttpVerb.GET,
    Expires = DateTime.UtcNow.AddHours(1)
});
```

## Presigned POST

A presigned POST lets a browser upload a file straight to a bucket with an HTML form, and lets you restrict what can be uploaded.

```csharp
using Amazon.S3;
using Amazon.S3.Model;

const long maxUploadSizeInBytes = 10 * 1024 * 1024;

var client = new AmazonS3Client();
var response = await client.CreatePresignedPostAsync(new CreatePresignedPostRequest
{
    BucketName = "amzn-s3-demo-bucket",
    Key = "uploads/${filename}",
    Expires = DateTime.UtcNow.AddMinutes(15),
    Conditions = { S3PostCondition.ContentLengthRange(minimumLength: 1, maximumLength: maxUploadSizeInBytes) }
});
```

The response has two properties: `Url`, where the upload is sent, and `Fields`, the form fields that must be sent with the file.

## Client-side encryption

The [Amazon.Extensions.S3.Encryption](https://www.nuget.org/packages/Amazon.Extensions.S3.Encryption) package adds client-side encryption of objects.

## Resources

- [Using Amazon Simple Storage Service Internet storage](https://docs.aws.amazon.com/sdk-for-net/v4/developer-guide/s3-apis-intro.html)
- [Amazon S3 examples using SDK for .NET (v4)](https://docs.aws.amazon.com/sdk-for-net/v4/developer-guide/csharp_s3_code_examples.html)
- [Download and upload objects with presigned URLs](https://docs.aws.amazon.com/AmazonS3/latest/userguide/using-presigned-url.html)
- [API Reference](https://docs.aws.amazon.com/sdkfornet/v4/apidocs/)
