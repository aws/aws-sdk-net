using Amazon.Runtime.Internal.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;

namespace AWSSDK.UnitTests
{
    [TestClass]
    public class TransformServiceIdTests
    {
        // tr-TR is included because its casing rules for "i" differ from the invariant culture.
        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        [DataRow("en-US", "IoT Data Plane", "AWS_ENDPOINT_URL_IOT_DATA_PLANE", "iot_data_plane")]
        [DataRow("en-US", "ApiGatewayV2", "AWS_ENDPOINT_URL_APIGATEWAYV2", "apigatewayv2")]
        [DataRow("en-US", "Elastic Load Balancing v2", "AWS_ENDPOINT_URL_ELASTIC_LOAD_BALANCING_V2", "elastic_load_balancing_v2")]
        [DataRow("en-US", "Cost and Usage Report Service", "AWS_ENDPOINT_URL_COST_AND_USAGE_REPORT_SERVICE", "cost_and_usage_report_service")]
        [DataRow("en-US", "m2", "AWS_ENDPOINT_URL_M2", "m2")]
        [DataRow("tr-TR", "IoT Data Plane", "AWS_ENDPOINT_URL_IOT_DATA_PLANE", "iot_data_plane")]
        public void TransformsServiceId(string culture, string serviceId, string expectedEnvVariable, string expectedConfigVariable)
        {
            var originalCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo(culture);
                Assert.AreEqual(expectedEnvVariable, TransformServiceId.TransformServiceIdToEnvVariable(serviceId));
                Assert.AreEqual(expectedConfigVariable, TransformServiceId.TransformServiceIdToConfigVariable(serviceId));
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }
    }
}
