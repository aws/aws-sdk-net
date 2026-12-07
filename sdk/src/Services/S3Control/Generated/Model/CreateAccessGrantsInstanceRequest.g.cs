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

namespace Amazon.S3Control.Model
{
    /// <summary>
    /// Container for the parameters to the CreateAccessGrantsInstance operation. Creates
    /// an S3 Access Grants instance, which serves as a logical grouping for access grants.
    /// You can create one S3 Access Grants instance per Region per account. <dl> <dt>Permissions</dt>
    /// <dd> <para> You must have the <c>s3:CreateAccessGrantsInstance</c> permission to use
    /// this operation. </para> </dd> <dt>Additional Permissions</dt> <dd> <para> To associate
    /// an IAM Identity Center instance with your S3 Access Grants instance, you must also
    /// have the <c>sso:DescribeInstance</c>, <c>sso:CreateApplication</c>, <c>sso:PutApplicationGrant</c>,
    /// and <c>sso:PutApplicationAuthenticationMethod</c> permissions. </para> </dd> </dl>
    /// </summary>
    public partial class CreateAccessGrantsInstanceRequest : AmazonS3ControlRequest
    {
        /// <summary>
        /// Gets and sets the property AccountId. 
        /// <para>
        /// The Amazon Web Services account ID of the S3 Access Grants instance.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 64)]
        public string AccountId { get; set; }

        /// <summary>
        /// Checks to see if the AccountId property is set.
        /// </summary>
        internal bool IsSetAccountId() => this.AccountId != null;

        /// <summary>
        /// Gets and sets the property IdentityCenterArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the Amazon Web Services IAM Identity Center instance
        /// that you are associating with your S3 Access Grants instance. Pass this field only
        /// if your IAM Identity Center instance uses the legacy experience. IAM Identity Center
        /// instances, including new ones, use the legacy experience until you turn on the simplified
        /// experience for trusted identity propagation. Instances that use the simplified experience
        /// don't need an association. Neither do users who sign in through IAM federation. An
        /// IAM Identity Center instance is your corporate identity directory that you added to
        /// the IAM Identity Center. You can use the <a href="https://docs.aws.amazon.com/singlesignon/latest/APIReference/API_ListInstances.html">ListInstances</a>
        /// API operation to retrieve a list of your Identity Center instances and their ARNs.
        /// 
        /// </para>
        /// </summary>
        [AWSProperty(Min = 10, Max = 1224)]
        public string IdentityCenterArn { get; set; }

        /// <summary>
        /// Checks to see if the IdentityCenterArn property is set.
        /// </summary>
        internal bool IsSetIdentityCenterArn() => this.IdentityCenterArn != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The Amazon Web Services resource tags that you are adding to the S3 Access Grants
        /// instance. Each tag is a label consisting of a user-defined key and value. Tags can
        /// help you manage, identify, organize, search for, and filter resources. 
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
