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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// Container for the parameters to the PutEvidence operation. Adds evidence to support
    /// a compliance assessment. To add a new version of existing evidence, specify <c>evidenceId</c>.
    /// <para> Provide either the file content in <c>content</c> or a link to the document
    /// in <c>reference</c>, but not both. </para>
    /// </summary>
    public partial class PutEvidenceRequest : AmazonAssuranceRequest
    {
        /// <summary>
        /// Gets and sets the property ConnectionId. 
        /// <para>
        /// The ID of the connection to read <c>reference</c> through, as returned by <c>ListEnvironmentConnections</c>.
        /// Each new version of the document uses this connection too.
        /// </para>
        ///  
        /// <para>
        /// Use this parameter only with <c>reference</c>.
        /// </para>
        ///  
        /// <para>
        /// If you omit this parameter, the operation uses the single connection that can read
        /// the document. If the environment has more than one connection to the same provider,
        /// specify this parameter.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 36, Max = 36)]
        public string ConnectionId { get; set; }

        /// <summary>
        /// Checks to see if the ConnectionId property is set.
        /// </summary>
        internal bool IsSetConnectionId() => this.ConnectionId != null;

        /// <summary>
        /// Gets and sets the property Content. 
        /// <para>
        /// The file content. Required for a direct upload. You can't specify both <c>content</c>
        /// and <c>reference</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 10485760)]
        public MemoryStream Content { get; set; }

        /// <summary>
        /// Checks to see if the Content property is set.
        /// </summary>
        internal bool IsSetContent() => this.Content != null;

        /// <summary>
        /// Gets and sets the property ContentMIMEType. 
        /// <para>
        /// The declared Multipurpose Internet Mail Extensions (MIME) type of the file, for example
        /// <c>application/pdf</c>. AWS Assurance checks the declared type against the actual
        /// file content. For the list of registered types, see <a href="https://www.iana.org/assignments/media-types/media-types.xhtml">Media
        /// Types</a> on the IANA website.
        /// </para>
        /// </summary>
        public string ContentMIMEType { get; set; }

        /// <summary>
        /// Checks to see if the ContentMIMEType property is set.
        /// </summary>
        internal bool IsSetContentMIMEType() => this.ContentMIMEType != null;

        /// <summary>
        /// Gets and sets the property ControlReferences. 
        /// <para>
        /// The controls to link the evidence to when you add it. You can specify control links
        /// only when <c>purpose</c> is <c>CONTROL_EVIDENCE</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<ControlReference> ControlReferences { get; set; } = AWSConfigs.InitializeCollections ? new List<ControlReference>() : null;

        /// <summary>
        /// Checks to see if the ControlReferences property is set.
        /// </summary>
        internal bool IsSetControlReferences() => this.ControlReferences != null && (this.ControlReferences.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The optional description of the evidence.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 4096)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property EnvironmentArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of this governance environment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 2048)]
        public string EnvironmentArn { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentArn property is set.
        /// </summary>
        internal bool IsSetEnvironmentArn() => this.EnvironmentArn != null;

        /// <summary>
        /// Gets and sets the property EvidenceId. 
        /// <para>
        /// The ID of existing evidence. Specify it to add a new version of that evidence. Omit
        /// it to create new evidence.
        /// </para>
        /// </summary>
        public string EvidenceId { get; set; }

        /// <summary>
        /// Checks to see if the EvidenceId property is set.
        /// </summary>
        internal bool IsSetEvidenceId() => this.EvidenceId != null;

        /// <summary>
        /// Gets and sets the property LinkMode. 
        /// <para>
        /// Specifies whether AWS Assurance analyzes the evidence and links it to relevant controls.
        /// A link shows that the evidence is relevant to a control, not that you meet the control.
        /// An assessment determines whether you meet the control. Specify one of the following
        /// values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>AUTO</c> – AWS Assurance analyzes the evidence and adds control links.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>MANUAL</c> – AWS Assurance doesn't analyze the evidence. You add control links
        /// yourself.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Automatic linking is available only to some accounts during the preview. If you omit
        /// this parameter, the default is <c>AUTO</c> for those accounts and <c>MANUAL</c> for
        /// all other accounts. Evidence whose <c>purpose</c> isn't <c>CONTROL_EVIDENCE</c> always
        /// has the mode <c>DISABLED</c>, which means that it can't be linked to controls. You
        /// can't specify <c>AUTO</c> for that evidence.
        /// </para>
        /// </summary>
        public LinkMode LinkMode { get; set; }

        /// <summary>
        /// Checks to see if the LinkMode property is set.
        /// </summary>
        internal bool IsSetLinkMode() => this.LinkMode != null;

        /// <summary>
        /// Gets and sets the property Project. 
        /// <para>
        /// Project scope for the evidence.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string Project { get; set; }

        /// <summary>
        /// Checks to see if the Project property is set.
        /// </summary>
        internal bool IsSetProject() => this.Project != null;

        /// <summary>
        /// Gets and sets the property Purpose. 
        /// <para>
        /// What the evidence is for. Specify one of the following values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>CONTROL_EVIDENCE</c> – Evidence that supports controls.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FRAMEWORK_SOURCE</c> – The document that you create a custom framework from. AWS
        /// Assurance never links this evidence to controls.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can't specify <c>SCAN_EVIDENCE</c>. If you omit this parameter, a new version
        /// keeps the purpose of the existing evidence, and new evidence uses <c>CONTROL_EVIDENCE</c>.
        /// You can't change the purpose in a new version.
        /// </para>
        /// </summary>
        public EvidencePurpose Purpose { get; set; }

        /// <summary>
        /// Checks to see if the Purpose property is set.
        /// </summary>
        internal bool IsSetPurpose() => this.Purpose != null;

        /// <summary>
        /// Gets and sets the property Reference. 
        /// <para>
        /// A link to the document. You can't specify both <c>reference</c> and <c>content</c>.
        /// Supported formats:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// For a file in GitHub, a link in the form https://github.com/{owner}/{repo}/blob/{ref}/{path}.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For a document in SharePoint, any link to the document in the form https://{tenant}.sharepoint.com/{path},
        /// including a sharing link.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For an object in Amazon S3, a URI in the form s3://{bucket}/{key}. The bucket must
        /// be the evidence bucket configured for the environment.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 2048)]
        public string Reference { get; set; }

        /// <summary>
        /// Checks to see if the Reference property is set.
        /// </summary>
        internal bool IsSetReference() => this.Reference != null;

        /// <summary>
        /// Gets and sets the property Title. 
        /// <para>
        /// The title of the evidence. When you create new evidence, AWS Assurance derives the
        /// evidence ID from the title, in the form <c>assurance://{sanitized-title}</c>.
        /// </para>
        ///  
        /// <para>
        /// Required when you specify <c>content</c>. Optional when you specify <c>reference</c>.
        /// If you omit it, AWS Assurance uses the name of the referenced document.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 1024)]
        public string Title { get; set; }

        /// <summary>
        /// Checks to see if the Title property is set.
        /// </summary>
        internal bool IsSetTitle() => this.Title != null;
    }
}
