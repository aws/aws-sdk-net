using System.Threading.Tasks;
using Amazon.Lambda.Core;
using Amazon.Lambda.Serialization.SystemTextJson;

[assembly: LambdaSerializer(typeof(DefaultLambdaJsonSerializer))]

namespace ColdStartBenchmark;

public class Function
{
    /// <summary>Makes one call to the service this build was published for.</summary>
    public async Task<string> FunctionHandler(object input, ILambdaContext context)
    {
#if STS
        var response = await new Amazon.SecurityToken.AmazonSecurityTokenServiceClient()
            .GetCallerIdentityAsync(new Amazon.SecurityToken.Model.GetCallerIdentityRequest());
        return response.Arn;
#elif S3
        var response = await new Amazon.S3.AmazonS3Client().ListBucketsAsync(new Amazon.S3.Model.ListBucketsRequest());
        return $"Found {response.Buckets?.Count ?? 0} buckets";
#elif EC2
        var response = await new Amazon.EC2.AmazonEC2Client().DescribeRegionsAsync(new Amazon.EC2.Model.DescribeRegionsRequest());
        return $"Found {response.Regions?.Count ?? 0} regions";
#endif
    }

#if NATIVEAOT
    public static Task Main() => Amazon.Lambda.RuntimeSupport.LambdaBootstrapBuilder
        .Create<object, string>(new Function().FunctionHandler, new DefaultLambdaJsonSerializer())
        .Build()
        .RunAsync();
#endif
}
