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

namespace Amazon.Connect.Model
{
    /// <summary>
    /// Defines who the synthetic customer is, including how they communicate, what they know,
    /// and how they behave.
    /// </summary>
    public partial class SyntheticCustomerPersona
    {
        /// <summary>
        /// Gets and sets the property CommunicationStyle. 
        /// <para>
        /// How the synthetic customer communicates.
        /// </para>
        /// </summary>
        public PersonaCommunicationStyle CommunicationStyle { get; set; }

        /// <summary>
        /// Checks to see if the CommunicationStyle property is set.
        /// </summary>
        internal bool IsSetCommunicationStyle() => this.CommunicationStyle != null;

        /// <summary>
        /// Gets and sets the property Cooperativeness. 
        /// <para>
        /// How cooperative the synthetic customer is.
        /// </para>
        /// </summary>
        public PersonaCooperativeness Cooperativeness { get; set; }

        /// <summary>
        /// Checks to see if the Cooperativeness property is set.
        /// </summary>
        internal bool IsSetCooperativeness() => this.Cooperativeness != null;

        /// <summary>
        /// Gets and sets the property DomainKnowledge. 
        /// <para>
        /// The background knowledge that the synthetic customer brings to the conversation.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string DomainKnowledge { get; set; }

        /// <summary>
        /// Checks to see if the DomainKnowledge property is set.
        /// </summary>
        internal bool IsSetDomainKnowledge() => this.DomainKnowledge != null;

        /// <summary>
        /// Gets and sets the property EmotionalState. 
        /// <para>
        /// How the synthetic customer feels during the conversation.
        /// </para>
        /// </summary>
        public PersonaEmotionalState EmotionalState { get; set; }

        /// <summary>
        /// Checks to see if the EmotionalState property is set.
        /// </summary>
        internal bool IsSetEmotionalState() => this.EmotionalState != null;

        /// <summary>
        /// Gets and sets the property Language. 
        /// <para>
        /// The language that the synthetic customer uses, for example <c>en-US</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string Language { get; set; }

        /// <summary>
        /// Checks to see if the Language property is set.
        /// </summary>
        internal bool IsSetLanguage() => this.Language != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the persona.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Voice. 
        /// <para>
        /// The Amazon Polly voice for the synthetic customer, for example <c>Joanna</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string Voice { get; set; }

        /// <summary>
        /// Checks to see if the Voice property is set.
        /// </summary>
        internal bool IsSetVoice() => this.Voice != null;

        /// <summary>
        /// Gets and sets the property VoiceEngine. 
        /// <para>
        /// The Amazon Polly engine that synthesizes the speech of the synthetic customer. Choose
        /// an engine that the selected <c>Voice</c> supports. If you don't specify an engine,
        /// Amazon Polly uses the standard engine.
        /// </para>
        /// </summary>
        public PersonaVoiceEngine VoiceEngine { get; set; }

        /// <summary>
        /// Checks to see if the VoiceEngine property is set.
        /// </summary>
        internal bool IsSetVoiceEngine() => this.VoiceEngine != null;
    }
}
