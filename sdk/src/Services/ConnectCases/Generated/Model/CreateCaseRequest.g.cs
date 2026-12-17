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

namespace Amazon.ConnectCases.Model
{
    /// <summary>
    /// Container for the parameters to the CreateCase operation. <note> <para> If you provide
    /// a value for <c>PerformedBy.UserArn</c>, you must also have the <a href="https://docs.aws.amazon.com/connect/latest/APIReference/API_DescribeUser.html">connect:DescribeUser</a>
    /// permission on the user ARN that you provide. </para> </note> <para> Creates a case
    /// in the specified Cases domain. Case system and custom fields are taken as an array
    /// id/value pairs with a declared data types. </para> <para> You can also set the title,
    /// status, and customer profile of the case through the top-level <c>title</c>, <c>status</c>,
    /// and <c>customerId</c> parameters. Don't set the same value both at the top level and
    /// in <c>fields</c>. </para> <para> When creating a case from a template that has tag
    /// propagation configurations, the specified tags are automatically applied to the case.
    /// </para> <para> The following field is always required when creating a case: </para>
    /// <ul> <li> <para> <c>title</c> - Provide it in <c>fields</c> or through the top-level
    /// <c>title</c> parameter. </para> </li> </ul> <para> The following field may be required
    /// depending on the template configuration: </para> <ul> <li> <para> <c>customer_id</c>
    /// - Required only if the template's <c>requiredFields</c> list includes <c>customer_id</c>.
    /// When required, provide the full customer profile ARN in this format: <c>arn:aws:profile:your_AWS_Region:your_AWS_account_ID:domains/your_profiles_domain_name/profiles/profile_ID</c>.
    /// When not required, the field is optional and can be omitted, added, changed, or removed
    /// after case creation. </para> </li> </ul>
    /// </summary>
    public partial class CreateCaseRequest : AmazonConnectCasesRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request. If not provided, the Amazon Web Services SDK populates this field. For
        /// more information about idempotency, see <a href="https://aws.amazon.com/builders-library/making-retries-safe-with-idempotent-APIs/">Making
        /// retries safe with idempotent APIs</a>.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property CustomerId. 
        /// <para>
        /// The ARN of the customer profile to associate with the case. You can set it here or
        /// as the <c>customer_id</c> field in <c>fields</c>, but not both.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 500)]
        public string CustomerId { get; set; }

        /// <summary>
        /// Checks to see if the CustomerId property is set.
        /// </summary>
        internal bool IsSetCustomerId() => this.CustomerId != null;

        /// <summary>
        /// Gets and sets the property DomainId. 
        /// <para>
        /// The unique identifier of the Cases domain. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 500)]
        public string DomainId { get; set; }

        /// <summary>
        /// Checks to see if the DomainId property is set.
        /// </summary>
        internal bool IsSetDomainId() => this.DomainId != null;

        /// <summary>
        /// Gets and sets the property Fields. 
        /// <para>
        /// An array of objects with field ID (matching ListFields/DescribeField) and value union
        /// data. You can identify a field by its name instead of its ID. You can omit this list
        /// when the top-level <c>title</c>, <c>status</c>, and <c>customerId</c> parameters provide
        /// all the values that you set.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 220)]
        public List<FieldValue> Fields { get; set; } = AWSConfigs.InitializeCollections ? new List<FieldValue>() : null;

        /// <summary>
        /// Checks to see if the Fields property is set.
        /// </summary>
        internal bool IsSetFields() => this.Fields != null && (this.Fields.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property PerformedBy.
        /// </summary>
        public UserUnion PerformedBy { get; set; }

        /// <summary>
        /// Checks to see if the PerformedBy property is set.
        /// </summary>
        internal bool IsSetPerformedBy() => this.PerformedBy != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the case. You can set the status here or as the <c>status</c> field
        /// in <c>fields</c>, but not both.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public string Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// A map of key-value pairs that represent tags on a resource. Tags are used to organize,
        /// track, or control access for this resource.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TemplateId. 
        /// <para>
        /// A unique identifier of a template. Provide <c>templateId</c> or <c>templateName</c>,
        /// not both.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 500)]
        public string TemplateId { get; set; }

        /// <summary>
        /// Checks to see if the TemplateId property is set.
        /// </summary>
        internal bool IsSetTemplateId() => this.TemplateId != null;

        /// <summary>
        /// Gets and sets the property TemplateName. 
        /// <para>
        /// The name of the template. You can provide <c>templateName</c> instead of <c>templateId</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public string TemplateName { get; set; }

        /// <summary>
        /// Checks to see if the TemplateName property is set.
        /// </summary>
        internal bool IsSetTemplateName() => this.TemplateName != null;

        /// <summary>
        /// Gets and sets the property Title. 
        /// <para>
        /// The title of the case. You can set the title here or as the <c>title</c> field in
        /// <c>fields</c>, but not both.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 500)]
        public string Title { get; set; }

        /// <summary>
        /// Checks to see if the Title property is set.
        /// </summary>
        internal bool IsSetTitle() => this.Title != null;
    }
}
