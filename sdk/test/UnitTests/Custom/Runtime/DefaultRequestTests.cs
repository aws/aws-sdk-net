using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests.Runtime
{
    [TestClass]
    public class DefaultRequestTests
    {
        private static DefaultRequest Create() => new DefaultRequest(new MockAmazonWebServiceRequest(), "Service");

        [TestMethod]
        [TestCategory("Runtime")]
        public void TheOrNullAccessorsAreNullUntilTheCollectionIsUsedAndThenTheSameInstance()
        {
            var request = Create();

            Assert.IsNull(DefaultRequest.ParameterCollectionOrNull(request));
            Assert.IsNull(DefaultRequest.SubResourcesOrNull(request));
            Assert.IsNull(DefaultRequest.PathResourcesOrNull(request));
            Assert.IsNull(DefaultRequest.TrailingHeadersOrNull(request));

            request.Parameters["p"] = "1";
            request.AddSubResource("s");
            request.AddPathResource("{k}", "v");
            request.TrailingHeaders["t"] = "2";

            Assert.AreSame(request.ParameterCollection, DefaultRequest.ParameterCollectionOrNull(request));
            Assert.AreSame(request.SubResources, DefaultRequest.SubResourcesOrNull(request));
            Assert.AreSame(request.PathResources, DefaultRequest.PathResourcesOrNull(request));
            Assert.AreSame(request.TrailingHeaders, DefaultRequest.TrailingHeadersOrNull(request));
        }

        [TestMethod]
        [TestCategory("Runtime")]
        public void TheParametersDictionaryWritesToTheParameterCollection()
        {
            var request = Create();

            request.Parameters["p"] = "1";

            Assert.AreEqual("1", ((StringParameterValue)request.ParameterCollection["p"]).Value);
        }

        [TestMethod]
        [TestCategory("Runtime")]
        public void TheRequestEventArgsHoldTheRequestsOwnParameterCollection()
        {
            var request = Create();
            var args = WebServiceRequestEventArgs.Create(request);

            args.ParameterCollection.Add("p", "1");

            Assert.AreSame(request.ParameterCollection, args.ParameterCollection);
            Assert.AreEqual("1", ((StringParameterValue)request.ParameterCollection["p"]).Value);
        }
    }
}
