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

using System;
using System.Collections.Generic;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Serde.Internal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AWSSDK.UnitTests
{
    /// <summary>
    /// The logic in the operation-level schema pieces: the <c>http</c> trait splits its pattern once, an operation joins its
    /// awsJson target once, and finds an error by shape name and then by alias.
    /// </summary>
    [TestClass]
    public class OperationSchemaTests
    {
        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void HttpTraitSplitsPathLabelsAndQueryLiterals()
        {
            var http = new HttpTrait("PUT", "/buckets/{Bucket}/{Key+}?x-id=PutObject&uploads&a=b=c");

            Assert.AreEqual("PUT", http.Method);
            Assert.AreEqual(200, http.StatusCode);
            Assert.AreEqual("/buckets/{Bucket}/{Key+}", http.PathPattern);

            Assert.AreEqual(2, http.Labels.Length);
            Assert.AreEqual("Bucket", http.Labels[0].Name);
            Assert.IsFalse(http.Labels[0].Greedy);
            Assert.AreEqual("{Bucket}", http.Labels[0].PathResourceKey);
            Assert.AreEqual("Key", http.Labels[1].Name);
            Assert.IsTrue(http.Labels[1].Greedy);
            Assert.AreEqual("{Key+}", http.Labels[1].PathResourceKey);
            Assert.AreSame(http.Labels[1], http.FindLabel("Key"));
            Assert.IsNull(http.FindLabel("Missing"));

            CollectionAssert.AreEqual(
                new[]
                {
                    new KeyValuePair<string, string>("x-id", "PutObject"),
                    new KeyValuePair<string, string>("uploads", null),
                    new KeyValuePair<string, string>("a", "b=c"),
                },
                http.QueryLiterals.ToArray());
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void HttpTraitWithoutLabelsOrQuery()
        {
            var http = new HttpTrait("POST", "/", 201);

            Assert.AreEqual("/", http.PathPattern);
            Assert.AreEqual(201, http.StatusCode);
            Assert.AreEqual(0, http.Labels.Length);
            Assert.AreEqual(0, http.QueryLiterals.Length);
            Assert.AreEqual(0, new HttpTrait("GET", "/things?").QueryLiterals.Length);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void AwsJsonTargetJoinsServiceAndOperationNamesOnce()
        {
            var service = new ServiceSchema("DynamoDB_20120810", "com.amazonaws.dynamodb") { Version = "2012-08-10" };
            var operation = new OperationSchema("GetItem") { Service = service };

            Assert.AreEqual("DynamoDB_20120810.GetItem", operation.AwsJsonTarget);
            Assert.AreSame(operation.AwsJsonTarget, operation.AwsJsonTarget);
        }

        [TestMethod]
        [TestCategory("UnitTest")]
        [TestCategory("Runtime")]
        public void FindErrorMatchesTheShapeNameThenTheAliasAndNothingElse()
        {
            Func<ErrorResponse, AmazonServiceException> factory = response => new AmazonServiceException(response.Message);
            var limit = new ErrorSchema("LimitExceededException", factory);
            var notFound = new ErrorSchema("ThingNotFound", factory);
            var operation = new OperationSchema("PutThing")
            {
                Errors = [limit, notFound],
                ErrorAliases = new Dictionary<string, ErrorSchema> { ["LimitExceededFault"] = limit },
            };

            Assert.AreSame(notFound, operation.FindError("ThingNotFound"));
            Assert.AreSame(limit, operation.FindError("LimitExceededFault"));
            Assert.IsNull(operation.FindError("thingnotfound"));
            Assert.IsNull(operation.FindError("Unknown"));
            Assert.IsNull(operation.FindError(null));
        }
    }
}
