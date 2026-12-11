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

/*
 * Do not modify this file. This file is generated from the smithy.json service model.
 */
using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Text;
using System.IO;
using System.Net;
using Amazon.Runtime;
using Amazon.Runtime.Internal;

#pragma warning disable CS0612,CS0618,CS1570

namespace Amazon.JsonRpc10DataPlane.Model
{
    /// <summary>
    /// Container for the parameters to the PutItem operation. From Amazon DynamoDB. Serialization
    /// of recursive structures.
    /// </summary>
    public partial class PutItemRequest : AmazonJsonRpc10DataPlaneRequest
    {
        /// <summary>
        /// Gets and sets the property ConditionExpression.
        /// </summary>
        public string ConditionExpression { get; set; }

        /// <summary>
        /// Checks to see if the ConditionExpression property is set.
        /// </summary>
        internal bool IsSetConditionExpression() => this.ConditionExpression != null;

        /// <summary>
        /// Gets and sets the property ConditionalOperator.
        /// </summary>
        public string ConditionalOperator { get; set; }

        /// <summary>
        /// Checks to see if the ConditionalOperator property is set.
        /// </summary>
        internal bool IsSetConditionalOperator() => this.ConditionalOperator != null;

        /// <summary>
        /// Gets and sets the property Expected.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, ExpectedAttributeValue> Expected { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, ExpectedAttributeValue>() : null;

        /// <summary>
        /// Checks to see if the Expected property is set.
        /// </summary>
        internal bool IsSetExpected() => this.Expected != null && (this.Expected.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ExpressionAttributeNames.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, string> ExpressionAttributeNames { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the ExpressionAttributeNames property is set.
        /// </summary>
        internal bool IsSetExpressionAttributeNames() => this.ExpressionAttributeNames != null && (this.ExpressionAttributeNames.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ExpressionAttributeValues.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, AttributeValue> ExpressionAttributeValues { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, AttributeValue>() : null;

        /// <summary>
        /// Checks to see if the ExpressionAttributeValues property is set.
        /// </summary>
        internal bool IsSetExpressionAttributeValues() => this.ExpressionAttributeValues != null && (this.ExpressionAttributeValues.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Item.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true)]
        public Dictionary<string, AttributeValue> Item { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, AttributeValue>() : null;

        /// <summary>
        /// Checks to see if the Item property is set.
        /// </summary>
        internal bool IsSetItem() => this.Item != null && (this.Item.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ReturnConsumedCapacity.
        /// </summary>
        public string ReturnConsumedCapacity { get; set; }

        /// <summary>
        /// Checks to see if the ReturnConsumedCapacity property is set.
        /// </summary>
        internal bool IsSetReturnConsumedCapacity() => this.ReturnConsumedCapacity != null;

        /// <summary>
        /// Gets and sets the property ReturnItemCollectionMetrics.
        /// </summary>
        public string ReturnItemCollectionMetrics { get; set; }

        /// <summary>
        /// Checks to see if the ReturnItemCollectionMetrics property is set.
        /// </summary>
        internal bool IsSetReturnItemCollectionMetrics() => this.ReturnItemCollectionMetrics != null;

        /// <summary>
        /// Gets and sets the property ReturnValues.
        /// </summary>
        public string ReturnValues { get; set; }

        /// <summary>
        /// Checks to see if the ReturnValues property is set.
        /// </summary>
        internal bool IsSetReturnValues() => this.ReturnValues != null;

        /// <summary>
        /// Gets and sets the property ReturnValuesOnConditionCheckFailure.
        /// </summary>
        public string ReturnValuesOnConditionCheckFailure { get; set; }

        /// <summary>
        /// Checks to see if the ReturnValuesOnConditionCheckFailure property is set.
        /// </summary>
        internal bool IsSetReturnValuesOnConditionCheckFailure() => this.ReturnValuesOnConditionCheckFailure != null;

        /// <summary>
        /// Gets and sets the property TableName.
        /// </summary>
        [AWSProperty(Required = true)]
        public string TableName { get; set; }

        /// <summary>
        /// Checks to see if the TableName property is set.
        /// </summary>
        internal bool IsSetTableName() => this.TableName != null;
    }
}
