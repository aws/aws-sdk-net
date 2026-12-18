using System;
using Amazon;
using Amazon.Runtime.Internal.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    [TestClass]
    [DoNotParallelize]
    public class SdkCacheTests
    {
        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void ClearByTypeClearsEntryThatOutlivedItsLifespan()
        {
            var cacheType = "SdkCacheTests-" + Guid.NewGuid().ToString("N");
            var originalUtcNowSource = AWSConfigs.utcNowSource;
            try
            {
                var expired = originalUtcNowSource() - Cache<string, string>.DefaultMaximumItemLifespan - TimeSpan.FromMinutes(1);
                AWSConfigs.utcNowSource = () => expired;
                var cache = SdkCache.GetCache<string, string>((object)null, cacheType, null);
                cache.GetValue("key", k => "value");

                AWSConfigs.utcNowSource = originalUtcNowSource;
                SdkCache.Clear(cacheType);

                Assert.AreEqual(0, cache.ItemCount);
                // Clearing must not renew the expired entry.
                Assert.AreNotSame(cache, SdkCache.GetCache<string, string>((object)null, cacheType, null));
            }
            finally
            {
                AWSConfigs.utcNowSource = originalUtcNowSource;
            }
        }
    }
}
