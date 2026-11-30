using System;
using System.Collections.Generic;
using System.Text;
using Amazon.Util;

namespace Amazon.Runtime.Internal.Util
{
    public static class TransformServiceId
    {

        public static string TransformServiceIdToConfigVariable(string serviceId)
        {
#pragma warning disable CA1308 // Shared config keys are defined as lowercase; invariant culture avoids tr-TR/az issues
            var lowercasedString = serviceId.ToLowerInvariant();
#pragma warning restore CA1308
            var lowercasedAndUnderscoredString = lowercasedString.Replace(' ', '_');
            return lowercasedAndUnderscoredString;
           
        }
        public static string TransformServiceIdToEnvVariable(string serviceId)
        {
            var uppercasedString = serviceId.ToUpperInvariant();
            var uppercasedAndUnderscoredString = uppercasedString.Replace(' ', '_');
            return String.Concat(EnvironmentVariables.SERVICE_SPECIFIC_ENDPOINT_ENVIRONMENT_VARIABLE_PREFIX, uppercasedAndUnderscoredString);
        }
    }
}
