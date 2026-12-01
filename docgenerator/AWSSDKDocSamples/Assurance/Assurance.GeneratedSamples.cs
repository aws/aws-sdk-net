using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.Assurance;
using Amazon.Assurance.Model;

namespace AWSSDKDocSamples.Amazon.Assurance.Generated
{
    class AssuranceSamples : ISample
    {
        public void AssuranceAcceptInvitation()
        {
            #region AcceptInvitation-1

            var client = new AmazonAssuranceClient();
            var response = client.AcceptInvitation(new AcceptInvitationRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111"
            });

            InvitationStatus status = response.Status;

            #endregion
        }

        public void AssuranceAssignPermissionSet()
        {
            #region AssignPermissionSet-1

            var client = new AmazonAssuranceClient();
            var response = client.AssignPermissionSet(new AssignPermissionSetRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                PermissionSetId = "a1b2c3d4-5678-90ab-cdef-EXAMPLE88888",
                PrincipalId = "a1b2c3d4-5678-90ab-cdef-EXAMPLE12345",
                PrincipalType = "USER",
                Scopes = new List<AssignmentScope> {
                    new AssignmentScope {
                        Id = "payments-prod",
                        Type = "PROJECT"
                    }
                }
            });

            List<string> assignmentIds = response.AssignmentIds;

            #endregion
        }

        public void AssuranceBatchGetComment()
        {
            #region BatchGetComment-1

            var client = new AmazonAssuranceClient();
            var response = client.BatchGetComment(new BatchGetCommentRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Keys = new List<CommentKey> {
                    new CommentKey {
                        CommentId = "1773484200000",
                        ControlId = "8.2.1",
                        Framework = "AWS:PCI-DSS",
                        FrameworkVersion = "4"
                    }
                },
                Project = "payments-prod"
            });

            List<Comment> comments = response.Comments;
            List<BatchGetCommentError> errors = response.Errors;

            #endregion
        }

        public void AssuranceBatchGetControl()
        {
            #region BatchGetControl-1

            var client = new AmazonAssuranceClient();
            var response = client.BatchGetControl(new BatchGetControlRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Keys = new List<ControlKey> {
                    new ControlKey {
                        ControlId = "8.2.1",
                        Framework = "AWS:PCI-DSS",
                        FrameworkVersion = "4"
                    },
                    new ControlKey {
                        ControlId = "99.1.1",
                        Framework = "AWS:PCI-DSS",
                        FrameworkVersion = "4"
                    }
                }
            });

            List<Control> controls = response.Controls;
            List<BatchGetControlError> errors = response.Errors;

            #endregion
        }

        public void AssuranceBatchGetTask()
        {
            #region BatchGetTask-1

            var client = new AmazonAssuranceClient();
            var response = client.BatchGetTask(new BatchGetTaskRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Keys = new List<TaskKey> {
                    new TaskKey {
                        ControlId = "8.2.1",
                        Framework = "AWS:PCI-DSS",
                        FrameworkVersion = "4",
                        TaskId = "a1b2c3d4-5678-90ab-cdef-EXAMPLE66666"
                    },
                    new TaskKey {
                        ControlId = "8.2.1",
                        Framework = "AWS:PCI-DSS",
                        FrameworkVersion = "4",
                        TaskId = "a1b2c3d4-5678-90ab-cdef-EXAMPLE88888"
                    }
                },
                Project = "payments-prod"
            });

            List<BatchGetTaskError> errors = response.Errors;
            List<Task> tasks = response.Tasks;

            #endregion
        }

        public void AssuranceChat()
        {
            #region Chat-1

            var client = new AmazonAssuranceClient();
            var response = client.Chat(new ChatRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                ExpectedSequenceNumber = 2,
                Message = "Summarize the open controls in my PCI-DSS assessment.",
                SessionId = "a1b2c3d4-5678-90ab-cdef-EXAMPLE88888"
            });

            ChatEventStream eventStream = response.EventStream;
            long? sequenceNumber = response.SequenceNumber;
            string sessionId = response.SessionId;

            #endregion
        }

        public void AssuranceCreateComment()
        {
            #region CreateComment-1

            var client = new AmazonAssuranceClient();
            var response = client.CreateComment(new CreateCommentRequest
            {
                Content = "Attach the Q1 cardholder data environment scan as evidence for this control.",
                ControlId = "8.2.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod",
                TaskId = "a1b2c3d4-5678-90ab-cdef-EXAMPLE66666"
            });

            string commentId = response.CommentId;

            #endregion
        }

        public void AssuranceCreateControl()
        {
            #region CreateControl-1

            var client = new AmazonAssuranceClient();
            var response = client.CreateControl(new CreateControlRequest
            {
                ControlId = "PAY-1.1",
                ControlIntents = new List<string> {
                    "storageEncryptionConfiguration"
                },
                Description = "Requires that stored cardholder data is encrypted with a customer-managed key.",
                DisplayOrder = 1,
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "payments-pci-dss",
                FrameworkVersion = "1.0",
                ParentControlId = "PAY-1",
                Requirements = new List<Requirement> {
                    new Requirement {
                        Description = "Confirm that storage holding cardholder data has encryption enabled.",
                        Id = "PAY-1.1-R1"
                    }
                },
                Title = "Encrypt cardholder data at rest",
                WorkflowType = "automated-scan"
            });


            #endregion
        }

        public void AssuranceCreateControlGroup()
        {
            #region CreateControlGroup-1

            var client = new AmazonAssuranceClient();
            var response = client.CreateControlGroup(new CreateControlGroupRequest
            {
                ControlId = "PAY-1",
                Description = "Custom controls the payments team tracks for cardholder data handling.",
                DisplayOrder = 1,
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "payments-pci-dss",
                FrameworkVersion = "1.0",
                Title = "Payments data protection"
            });


            #endregion
        }

        public void AssuranceCreateEnvironment()
        {
            #region CreateEnvironment-1

            var client = new AmazonAssuranceClient();
            var response = client.CreateEnvironment(new CreateEnvironmentRequest
            {
                Description = "Governance environment for the payments team's PCI-DSS assessment.",
                DomainPrefix = "payments-prod",
                EnvironmentName = "payments-governance",
                EnvironmentScope = "SINGLE_ACCOUNT"
            });

            string environmentArn = response.EnvironmentArn;

            #endregion
        }

        public void AssuranceCreateEnvironmentConnection()
        {
            #region CreateEnvironmentConnection-1

            var client = new AmazonAssuranceClient();
            var response = client.CreateEnvironmentConnection(new CreateEnvironmentConnectionRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                ProviderConfig = new ConnectionProviderConfig { S3 = new S3ConnectionConfig {
                    ExpectedBucketOwner = "111122223333",
                    SourceUri = "s3://payments-prod-evidence/pci-dss/"
                } }
            });

            ConnectionStatus status = response.Status;

            #endregion
        }

        public void AssuranceCreateFramework()
        {
            #region CreateFramework-1

            var client = new AmazonAssuranceClient();
            var response = client.CreateFramework(new CreateFrameworkRequest
            {
                Description = "Custom control framework for the payments team PCI-DSS v4 assessment.",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "payments-pci-dss",
                FrameworkVersion = "1.0",
                Title = "Payments PCI-DSS v4 Framework"
            });

            Framework framework = response.Framework;

            #endregion
        }

        public void AssuranceCreateInvitation()
        {
            #region CreateInvitation-1

            var client = new AmazonAssuranceClient();
            var response = client.CreateInvitation(new CreateInvitationRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                InviteeAccountId = "444455556666"
            });

            DateTime? expiresAt = response.ExpiresAt;
            InvitationStatus status = response.Status;

            #endregion
        }

        public void AssuranceCreatePermissionSet()
        {
            #region CreatePermissionSet-1

            var client = new AmazonAssuranceClient();
            var response = client.CreatePermissionSet(new CreatePermissionSetRequest
            {
                Description = "Access for the payments compliance team to review the PCI-DSS assessment and manage its projects.",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Name = "Payments Auditor",
                Permissions = new List<string> {
                    "view_assessments",
                    "manage_projects"
                }
            });

            string permissionSetId = response.PermissionSetId;

            #endregion
        }

        public void AssuranceCreateProject()
        {
            #region CreateProject-1

            var client = new AmazonAssuranceClient();
            var response = client.CreateProject(new CreateProjectRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Project = "payments-prod",
                ResourceFilters = new List<string> {
                    "tag:app=payments-prod",
                    "region:us-east-1 resourcetype:rds:db"
                }
            });

            string project = response.Project;
            List<string> resourceFilters = response.ResourceFilters;

            #endregion
        }

        public void AssuranceDeleteComment()
        {
            #region DeleteComment-1

            var client = new AmazonAssuranceClient();
            var response = client.DeleteComment(new DeleteCommentRequest
            {
                CommentId = "1773484200000",
                ControlId = "8.2.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod"
            });


            #endregion
        }

        public void AssuranceDeleteControl()
        {
            #region DeleteControl-1

            var client = new AmazonAssuranceClient();
            var response = client.DeleteControl(new DeleteControlRequest
            {
                ControlId = "PAY-1.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "payments-pci-dss",
                FrameworkVersion = "1.0"
            });


            #endregion
        }

        public void AssuranceDeleteControlGroup()
        {
            #region DeleteControlGroup-1

            var client = new AmazonAssuranceClient();
            var response = client.DeleteControlGroup(new DeleteControlGroupRequest
            {
                ControlId = "PAY-1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "payments-pci-dss",
                FrameworkVersion = "1.0"
            });


            #endregion
        }

        public void AssuranceDeleteEnvironment()
        {
            #region DeleteEnvironment-1

            var client = new AmazonAssuranceClient();
            var response = client.DeleteEnvironment(new DeleteEnvironmentRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111"
            });


            #endregion
        }

        public void AssuranceDeleteEnvironmentConnection()
        {
            #region DeleteEnvironmentConnection-1

            var client = new AmazonAssuranceClient();
            var response = client.DeleteEnvironmentConnection(new DeleteEnvironmentConnectionRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                ProviderConfig = new ConnectionProviderKey { S3 = new S3ConnectionKey { SourceUri = "s3://payments-prod-evidence/pci-dss/" } }
            });


            #endregion
        }

        public void AssuranceDeleteEvidence()
        {
            #region DeleteEvidence-1

            var client = new AmazonAssuranceClient();
            var response = client.DeleteEvidence(new DeleteEvidenceRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                EvidenceId = "assurance://PCI-DSS-user-access-review.pdf",
                Project = "payments-prod"
            });


            #endregion
        }

        public void AssuranceDeleteFramework()
        {
            #region DeleteFramework-1

            var client = new AmazonAssuranceClient();
            var response = client.DeleteFramework(new DeleteFrameworkRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "payments-pci-dss",
                FrameworkVersion = "1.0"
            });


            #endregion
        }

        public void AssuranceDeleteInvitation()
        {
            #region DeleteInvitation-1

            var client = new AmazonAssuranceClient();
            var response = client.DeleteInvitation(new DeleteInvitationRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                InviteeAccountId = "444455556666"
            });


            #endregion
        }

        public void AssuranceDeletePermissionSet()
        {
            #region DeletePermissionSet-1

            var client = new AmazonAssuranceClient();
            var response = client.DeletePermissionSet(new DeletePermissionSetRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                PermissionSetId = "a1b2c3d4-5678-90ab-cdef-EXAMPLE88888"
            });


            #endregion
        }

        public void AssuranceDeleteProject()
        {
            #region DeleteProject-1

            var client = new AmazonAssuranceClient();
            var response = client.DeleteProject(new DeleteProjectRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Project = "payments-prod"
            });

            string message = response.Message;

            #endregion
        }

        public void AssuranceDeregisterOrganizationDelegatedAdmin()
        {
            #region DeregisterOrganizationDelegatedAdmin-1

            var client = new AmazonAssuranceClient();
            var response = client.DeregisterOrganizationDelegatedAdmin(new DeregisterOrganizationDelegatedAdminRequest
            {
                AccountId = "444455556666"
            });

            string accountId = response.AccountId;
            string organizationId = response.OrganizationId;

            #endregion
        }

        public void AssuranceDisableFramework()
        {
            #region DisableFramework-1

            var client = new AmazonAssuranceClient();
            var response = client.DisableFramework(new DisableFrameworkRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod"
            });

            string environment = response.Environment;
            string framework = response.Framework;
            string project = response.Project;

            #endregion
        }

        public void AssuranceEnableFramework()
        {
            #region EnableFramework-1

            var client = new AmazonAssuranceClient();
            var response = client.EnableFramework(new EnableFrameworkRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod"
            });

            string environment = response.Environment;
            string framework = response.Framework;
            string frameworkVersion = response.FrameworkVersion;
            string project = response.Project;
            FrameworkType type = response.Type;

            #endregion
        }

        public void AssuranceGetAnnotation()
        {
            #region GetAnnotation-1

            var client = new AmazonAssuranceClient();
            var response = client.GetAnnotation(new GetAnnotationRequest
            {
                AssessmentId = "1773480600000",
                ControlId = "8.2.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                EvidenceId = "assurance://PCI-DSS-user-access-review.pdf",
                EvidenceVersion = 1,
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod"
            });

            string assessmentId = response.AssessmentId;
            string controlId = response.ControlId;
            DateTime? createdAt = response.CreatedAt;
            string environmentArn = response.EnvironmentArn;
            string evidenceId = response.EvidenceId;
            int? evidenceVersion = response.EvidenceVersion;
            string framework = response.Framework;
            string frameworkVersion = response.FrameworkVersion;
            string notes = response.Notes;
            string project = response.Project;

            #endregion
        }

        public void AssuranceGetAssessment()
        {
            #region GetAssessment-1

            var client = new AmazonAssuranceClient();
            var response = client.GetAssessment(new GetAssessmentRequest
            {
                AssessmentId = "1773480600000",
                ControlId = "8.2.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod"
            });

            string assessmentId = response.AssessmentId;
            string controlId = response.ControlId;
            DateTime? createdAt = response.CreatedAt;
            string environment = response.Environment;
            string framework = response.Framework;
            string frameworkVersion = response.FrameworkVersion;
            float? outcomePercentage = response.OutcomePercentage;
            string project = response.Project;
            string result = response.Result;
            AssessmentStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void AssuranceGetAssessmentReportContent()
        {
            #region GetAssessmentReportContent-1

            var client = new AmazonAssuranceClient();
            var response = client.GetAssessmentReportContent(new GetAssessmentReportContentRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                ExportId = "a3f29c1d4b5e4a7c8d9e1a2b3c4d5e6f",
                Project = "payments-prod"
            });

            MemoryStream content = response.Content;
            AssessmentReportContentType contentType = response.ContentType;

            #endregion
        }

        public void AssuranceGetAssessmentReportExport()
        {
            #region GetAssessmentReportExport-1

            var client = new AmazonAssuranceClient();
            var response = client.GetAssessmentReportExport(new GetAssessmentReportExportRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                ExportId = "a3f29c1d4b5e4a7c8d9e1a2b3c4d5e6f",
                Project = "payments-prod"
            });

            List<string> controlIds = response.ControlIds;
            DateTime? createdAt = response.CreatedAt;
            string exportId = response.ExportId;
            string framework = response.Framework;
            string frameworkVersion = response.FrameworkVersion;
            ExportStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void AssuranceGetChatMessages()
        {
            #region GetChatMessages-1

            var client = new AmazonAssuranceClient();
            var response = client.GetChatMessages(new GetChatMessagesRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                SessionId = "a1b2c3d4-5678-90ab-cdef-EXAMPLE88888"
            });

            List<ChatMessage> messages = response.Messages;

            #endregion
        }

        public void AssuranceGetComment()
        {
            #region GetComment-1

            var client = new AmazonAssuranceClient();
            var response = client.GetComment(new GetCommentRequest
            {
                CommentId = "1773484200000",
                ControlId = "8.2.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod"
            });

            Comment comment = response.Comment;

            #endregion
        }

        public void AssuranceGetControl()
        {
            #region GetControl-1

            var client = new AmazonAssuranceClient();
            var response = client.GetControl(new GetControlRequest
            {
                ControlId = "8.2.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4"
            });

            Control control = response.Control;

            #endregion
        }

        public void AssuranceGetControlGroup()
        {
            #region GetControlGroup-1

            var client = new AmazonAssuranceClient();
            var response = client.GetControlGroup(new GetControlGroupRequest
            {
                ControlId = "8.",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4"
            });

            ControlGroup controlGroup = response.ControlGroup;

            #endregion
        }

        public void AssuranceGetEnvironment()
        {
            #region GetEnvironment-1

            var client = new AmazonAssuranceClient();
            var response = client.GetEnvironment(new GetEnvironmentRequest
            {
                Lookup = new EnvironmentLookup { EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111" }
            });

            Environment environment = response.Environment;

            #endregion
        }

        public void AssuranceGetEvidence()
        {
            #region GetEvidence-1

            var client = new AmazonAssuranceClient();
            var response = client.GetEvidence(new GetEvidenceRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                EvidenceId = "assurance://PCI-DSS-user-access-review.pdf",
                Project = "payments-prod"
            });

            DateTime? createdAt = response.CreatedAt;
            string evidenceId = response.EvidenceId;
            EvidenceStatus status = response.Status;
            string title = response.Title;
            int? version = response.Version;

            #endregion
        }

        public void AssuranceGetEvidenceContent()
        {
            #region GetEvidenceContent-1

            var client = new AmazonAssuranceClient();
            var response = client.GetEvidenceContent(new GetEvidenceContentRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                EvidenceId = "assurance://PCI-DSS-user-access-review.pdf",
                Project = "payments-prod"
            });

            string checksum = response.Checksum;
            MemoryStream content = response.Content;
            string contentType = response.ContentType;
            string title = response.Title;
            int? version = response.Version;

            #endregion
        }

        public void AssuranceGetFramework()
        {
            #region GetFramework-1

            var client = new AmazonAssuranceClient();
            var response = client.GetFramework(new GetFrameworkRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "payments-pci-dss",
                FrameworkVersion = "1.0"
            });

            Framework framework = response.Framework;

            #endregion
        }

        public void AssuranceGetInvitation()
        {
            #region GetInvitation-1

            var client = new AmazonAssuranceClient();
            var response = client.GetInvitation(new GetInvitationRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                InviteeAccountId = "444455556666"
            });

            DateTime? createdAt = response.CreatedAt;
            string environmentArn = response.EnvironmentArn;
            string inviteeAccountId = response.InviteeAccountId;
            string roleArn = response.RoleArn;
            InvitationStatus status = response.Status;
            DateTime? updatedAt = response.UpdatedAt;

            #endregion
        }

        public void AssuranceGetPermissionSet()
        {
            #region GetPermissionSet-1

            var client = new AmazonAssuranceClient();
            var response = client.GetPermissionSet(new GetPermissionSetRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                PermissionSetId = "a1b2c3d4-5678-90ab-cdef-EXAMPLE88888"
            });

            PermissionSetDetail permissionSet = response.PermissionSet;

            #endregion
        }

        public void AssuranceGetProject()
        {
            #region GetProject-1

            var client = new AmazonAssuranceClient();
            var response = client.GetProject(new GetProjectRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Project = "payments-prod"
            });

            string project = response.Project;
            List<string> resourceFilters = response.ResourceFilters;

            #endregion
        }

        public void AssuranceGetTask()
        {
            #region GetTask-1

            var client = new AmazonAssuranceClient();
            var response = client.GetTask(new GetTaskRequest
            {
                ControlId = "8.2.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod",
                TaskId = "a1b2c3d4-5678-90ab-cdef-EXAMPLE66666"
            });

            Task task = response.Task;

            #endregion
        }

        public void AssuranceListAssessmentAnnotations()
        {
            #region ListAssessmentAnnotations-1

            var client = new AmazonAssuranceClient();
            var response = client.ListAssessmentAnnotations(new ListAssessmentAnnotationsRequest
            {
                AssessmentId = "1773480600000",
                ControlId = "8.2.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod"
            });

            List<AnnotationSummary> annotations = response.Annotations;

            #endregion
        }

        public void AssuranceListAssessmentJournalRecords()
        {
            #region ListAssessmentJournalRecords-1

            var client = new AmazonAssuranceClient();
            var response = client.ListAssessmentJournalRecords(new ListAssessmentJournalRecordsRequest
            {
                AssessmentId = "1773480600000",
                ControlId = "8.2.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod"
            });

            List<AssessmentJournalRecord> records = response.Records;

            #endregion
        }

        public void AssuranceListAssessmentOutcomes()
        {
            #region ListAssessmentOutcomes-1

            var client = new AmazonAssuranceClient();
            var response = client.ListAssessmentOutcomes(new ListAssessmentOutcomesRequest
            {
                ControlId = "8.2.1",
                EndTime = new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc),
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Period = "ONE_DAY",
                Project = "payments-prod",
                ResourceIdentifier = "arn:aws:s3:::payments-prod-transaction-logs",
                StartTime = new DateTime(2026, 3, 12, 0, 0, 0, DateTimeKind.Utc),
                Statistic = "LAST"
            });

            List<AssessmentOutcomeDataPoint> assessmentOutcomes = response.AssessmentOutcomes;

            #endregion
        }

        public void AssuranceListAssessmentOutcomes()
        {
            #region ListAssessmentOutcomes-2

            var client = new AmazonAssuranceClient();
            var response = client.ListAssessmentOutcomes(new ListAssessmentOutcomesRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod"
            });

            List<AssessmentOutcomeDataPoint> assessmentOutcomes = response.AssessmentOutcomes;

            #endregion
        }

        public void AssuranceListAssessments()
        {
            #region ListAssessments-1

            var client = new AmazonAssuranceClient();
            var response = client.ListAssessments(new ListAssessmentsRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Project = "payments-prod"
            });

            List<AssessmentSummary> assessments = response.Assessments;

            #endregion
        }

        public void AssuranceListChatSessions()
        {
            #region ListChatSessions-1

            var client = new AmazonAssuranceClient();
            var response = client.ListChatSessions(new ListChatSessionsRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111"
            });

            List<ChatSessionSummary> sessions = response.Sessions;

            #endregion
        }

        public void AssuranceListComments()
        {
            #region ListComments-1

            var client = new AmazonAssuranceClient();
            var response = client.ListComments(new ListCommentsRequest
            {
                ControlId = "8.2.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Filters = new List<CommentFilter> {
                    new CommentFilter {
                        Name = "task-id",
                        Values = new List<string> {
                            "a1b2c3d4-5678-90ab-cdef-EXAMPLE66666"
                        }
                    }
                },
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod"
            });

            List<CommentSummary> comments = response.Comments;

            #endregion
        }

        public void AssuranceListConnectionItems()
        {
            #region ListConnectionItems-1

            var client = new AmazonAssuranceClient();
            var response = client.ListConnectionItems(new ListConnectionItemsRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                ProviderConfig = new ConnectionProviderKey { S3 = new S3ConnectionKey { SourceUri = "s3://payments-prod-evidence/pci-dss/" } }
            });

            List<ConnectionItem> items = response.Items;

            #endregion
        }

        public void AssuranceListControlGroups()
        {
            #region ListControlGroups-1

            var client = new AmazonAssuranceClient();
            var response = client.ListControlGroups(new ListControlGroupsRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4"
            });

            List<ControlGroupSummary> controlGroups = response.ControlGroups;

            #endregion
        }

        public void AssuranceListControlResources()
        {
            #region ListControlResources-1

            var client = new AmazonAssuranceClient();
            var response = client.ListControlResources(new ListControlResourcesRequest
            {
                ControlId = "8.2.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod"
            });

            List<DiscoveredResource> resources = response.Resources;

            #endregion
        }

        public void AssuranceListControls()
        {
            #region ListControls-1

            var client = new AmazonAssuranceClient();
            var response = client.ListControls(new ListControlsRequest
            {
                ControlGroupId = "8.",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4"
            });

            List<ControlSummary> controls = response.Controls;

            #endregion
        }

        public void AssuranceListDiscoveredResources()
        {
            #region ListDiscoveredResources-1

            var client = new AmazonAssuranceClient();
            var response = client.ListDiscoveredResources(new ListDiscoveredResourcesRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Project = "payments-prod"
            });

            List<DiscoveredResource> resourceIdentifiers = response.ResourceIdentifiers;

            #endregion
        }

        public void AssuranceListEnabledFrameworks()
        {
            #region ListEnabledFrameworks-1

            var client = new AmazonAssuranceClient();
            var response = client.ListEnabledFrameworks(new ListEnabledFrameworksRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Project = "payments-prod"
            });

            List<EnabledFrameworkSummary> enabledFrameworks = response.EnabledFrameworks;

            #endregion
        }

        public void AssuranceListEnvironmentConnections()
        {
            #region ListEnvironmentConnections-1

            var client = new AmazonAssuranceClient();
            var response = client.ListEnvironmentConnections(new ListEnvironmentConnectionsRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111"
            });

            List<EnvironmentConnectionSummary> items = response.Items;

            #endregion
        }

        public void AssuranceListEnvironmentConnections()
        {
            #region ListEnvironmentConnections-2

            var client = new AmazonAssuranceClient();
            var response = client.ListEnvironmentConnections(new ListEnvironmentConnectionsRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Filters = new List<ConnectionFilter> {
                    new ConnectionFilter {
                        Name = "connection-type",
                        Values = new List<string> {
                            "s3"
                        }
                    }
                }
            });

            List<EnvironmentConnectionSummary> items = response.Items;

            #endregion
        }

        public void AssuranceListEnvironments()
        {
            #region ListEnvironments-1

            var client = new AmazonAssuranceClient();
            var response = client.ListEnvironments(new ListEnvironmentsRequest
            {
                MaxResults = 10
            });

            List<EnvironmentSummary> environments = response.Environments;

            #endregion
        }

        public void AssuranceListEvidence()
        {
            #region ListEvidence-1

            var client = new AmazonAssuranceClient();
            var response = client.ListEvidence(new ListEvidenceRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Filters = new List<EvidenceFilter> {
                    new EvidenceFilter {
                        Name = "status",
                        Values = new List<string> {
                            "VALID"
                        }
                    }
                },
                Project = "payments-prod"
            });

            List<EvidenceSummary> evidence = response.Evidence;

            #endregion
        }

        public void AssuranceListEvidenceAnnotations()
        {
            #region ListEvidenceAnnotations-1

            var client = new AmazonAssuranceClient();
            var response = client.ListEvidenceAnnotations(new ListEvidenceAnnotationsRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                EvidenceId = "assurance://PCI-DSS-user-access-review.pdf",
                EvidenceVersion = 1,
                Project = "payments-prod"
            });

            List<AnnotationSummary> annotations = response.Annotations;

            #endregion
        }

        public void AssuranceListFrameworks()
        {
            #region ListFrameworks-1

            var client = new AmazonAssuranceClient();
            var response = client.ListFrameworks(new ListFrameworksRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Type = "MANAGED"
            });

            List<FrameworkSummary> frameworks = response.Frameworks;

            #endregion
        }

        public void AssuranceListInboundInvitations()
        {
            #region ListInboundInvitations-1

            var client = new AmazonAssuranceClient();
            var response = client.ListInboundInvitations(new ListInboundInvitationsRequest
            {
                Status = "PENDING"
            });

            List<InboundInvitationSummary> invitationSummaries = response.InvitationSummaries;

            #endregion
        }

        public void AssuranceListOutboundInvitations()
        {
            #region ListOutboundInvitations-1

            var client = new AmazonAssuranceClient();
            var response = client.ListOutboundInvitations(new ListOutboundInvitationsRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Status = "ACTIVE"
            });

            List<InvitationSummary> invitationSummaries = response.InvitationSummaries;

            #endregion
        }

        public void AssuranceListPermissionSetAssignments()
        {
            #region ListPermissionSetAssignments-1

            var client = new AmazonAssuranceClient();
            var response = client.ListPermissionSetAssignments(new ListPermissionSetAssignmentsRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111"
            });

            List<PermissionSetAssignment> assignments = response.Assignments;

            #endregion
        }

        public void AssuranceListPermissionSets()
        {
            #region ListPermissionSets-1

            var client = new AmazonAssuranceClient();
            var response = client.ListPermissionSets(new ListPermissionSetsRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111"
            });

            List<PermissionSetSummary> permissionSets = response.PermissionSets;

            #endregion
        }

        public void AssuranceListProjects()
        {
            #region ListProjects-1

            var client = new AmazonAssuranceClient();
            var response = client.ListProjects(new ListProjectsRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                MaxResults = 25
            });

            List<ProjectSummary> projects = response.Projects;

            #endregion
        }

        public void AssuranceListTagsForResource()
        {
            #region ListTagsForResource-1

            var client = new AmazonAssuranceClient();
            var response = client.ListTagsForResource(new ListTagsForResourceRequest
            {
                ResourceArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111"
            });

            List<Tag> tags = response.Tags;

            #endregion
        }

        public void AssuranceListTaskHistory()
        {
            #region ListTaskHistory-1

            var client = new AmazonAssuranceClient();
            var response = client.ListTaskHistory(new ListTaskHistoryRequest
            {
                ControlId = "8.2.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod",
                TaskId = "a1b2c3d4-5678-90ab-cdef-EXAMPLE66666"
            });

            List<TaskHistoryEntry> history = response.History;

            #endregion
        }

        public void AssuranceListTasks()
        {
            #region ListTasks-1

            var client = new AmazonAssuranceClient();
            var response = client.ListTasks(new ListTasksRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Filters = new List<TaskFilter> {
                    new TaskFilter {
                        Name = "status",
                        Values = new List<string> {
                            "OPEN"
                        }
                    }
                },
                MaxResults = 20,
                Project = "payments-prod"
            });

            List<TaskSummary> tasks = response.Tasks;

            #endregion
        }

        public void AssurancePublishFramework()
        {
            #region PublishFramework-1

            var client = new AmazonAssuranceClient();
            var response = client.PublishFramework(new PublishFrameworkRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "payments-pci-dss",
                FrameworkVersion = "1.0"
            });

            Framework framework = response.Framework;

            #endregion
        }

        public void AssurancePutEvidence()
        {
            #region PutEvidence-1

            var client = new AmazonAssuranceClient();
            var response = client.PutEvidence(new PutEvidenceRequest
            {
                Content = new MemoryStream(JVBERi0xLjQK),
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Project = "payments-prod",
                Title = "PCI-DSS user access review.pdf"
            });

            string evidenceId = response.EvidenceId;
            int? version = response.Version;

            #endregion
        }

        public void AssuranceRegisterOrganizationDelegatedAdmin()
        {
            #region RegisterOrganizationDelegatedAdmin-1

            var client = new AmazonAssuranceClient();
            var response = client.RegisterOrganizationDelegatedAdmin(new RegisterOrganizationDelegatedAdminRequest
            {
                AccountId = "444455556666"
            });

            string accountId = response.AccountId;
            string organizationId = response.OrganizationId;

            #endregion
        }

        public void AssuranceRejectInvitation()
        {
            #region RejectInvitation-1

            var client = new AmazonAssuranceClient();
            var response = client.RejectInvitation(new RejectInvitationRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111"
            });


            #endregion
        }

        public void AssuranceRevokePermissionSet()
        {
            #region RevokePermissionSet-1

            var client = new AmazonAssuranceClient();
            var response = client.RevokePermissionSet(new RevokePermissionSetRequest
            {
                AssignmentId = "a1b2c3d4-5678-90ab-cdef-EXAMPLE99999",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111"
            });


            #endregion
        }

        public void AssuranceStartAssessment()
        {
            #region StartAssessment-1

            var client = new AmazonAssuranceClient();
            var response = client.StartAssessment(new StartAssessmentRequest
            {
                ControlId = "8.2.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod"
            });

            string assessmentId = response.AssessmentId;

            #endregion
        }

        public void AssuranceStartAssessmentReportExport()
        {
            #region StartAssessmentReportExport-1

            var client = new AmazonAssuranceClient();
            var response = client.StartAssessmentReportExport(new StartAssessmentReportExportRequest
            {
                ControlIds = new List<string> {
                    "8.2.1"
                },
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod"
            });

            string exportId = response.ExportId;

            #endregion
        }

        public void AssuranceTagResource()
        {
            #region TagResource-1

            var client = new AmazonAssuranceClient();
            var response = client.TagResource(new TagResourceRequest
            {
                ResourceArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Tags = new List<Tag> {
                    new Tag {
                        Key = "compliance-program",
                        Value = "pci-dss"
                    },
                    new Tag {
                        Key = "team",
                        Value = "payments"
                    }
                }
            });


            #endregion
        }

        public void AssuranceUntagResource()
        {
            #region UntagResource-1

            var client = new AmazonAssuranceClient();
            var response = client.UntagResource(new UntagResourceRequest
            {
                ResourceArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                TagKeys = new List<string> {
                    "team"
                }
            });


            #endregion
        }

        public void AssuranceUpdateComment()
        {
            #region UpdateComment-1

            var client = new AmazonAssuranceClient();
            var response = client.UpdateComment(new UpdateCommentRequest
            {
                CommentId = "1773484200000",
                Content = "Evidence attached; the Q1 cardholder data environment scan is complete.",
                ControlId = "8.2.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod"
            });


            #endregion
        }

        public void AssuranceUpdateControl()
        {
            #region UpdateControl-1

            var client = new AmazonAssuranceClient();
            var response = client.UpdateControl(new UpdateControlRequest
            {
                ControlId = "PAY-1.1",
                Description = "Requires cardholder data at rest to be encrypted with a customer-managed KMS key.",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "payments-pci-dss",
                FrameworkVersion = "1.0"
            });


            #endregion
        }

        public void AssuranceUpdateControlGroup()
        {
            #region UpdateControlGroup-1

            var client = new AmazonAssuranceClient();
            var response = client.UpdateControlGroup(new UpdateControlGroupRequest
            {
                ControlId = "PAY-1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "payments-pci-dss",
                FrameworkVersion = "1.0",
                Title = "Payments data protection (payments-prod)"
            });


            #endregion
        }

        public void AssuranceUpdateEnvironment()
        {
            #region UpdateEnvironment-1

            var client = new AmazonAssuranceClient();
            var response = client.UpdateEnvironment(new UpdateEnvironmentRequest
            {
                Description = "Governance environment for the payments team's PCI-DSS assessment (Q1 scope).",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111"
            });


            #endregion
        }

        public void AssuranceUpdateEvidence()
        {
            #region UpdateEvidence-1

            var client = new AmazonAssuranceClient();
            var response = client.UpdateEvidence(new UpdateEvidenceRequest
            {
                AddControlReferenceLinks = new List<ControlReference> {
                    new ControlReference {
                        ControlId = "8.2.1",
                        Framework = "AWS:PCI-DSS",
                        FrameworkVersion = "4"
                    }
                },
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                EvidenceId = "assurance://PCI-DSS-user-access-review.pdf",
                Project = "payments-prod"
            });


            #endregion
        }

        public void AssuranceUpdateFramework()
        {
            #region UpdateFramework-1

            var client = new AmazonAssuranceClient();
            var response = client.UpdateFramework(new UpdateFrameworkRequest
            {
                Description = "Updated custom control framework for the payments team PCI-DSS v4 assessment.",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "payments-pci-dss",
                FrameworkVersion = "1.0",
                Title = "Payments PCI-DSS v4 Framework (2026)"
            });

            Framework framework = response.Framework;

            #endregion
        }

        public void AssuranceUpdatePermissionSet()
        {
            #region UpdatePermissionSet-1

            var client = new AmazonAssuranceClient();
            var response = client.UpdatePermissionSet(new UpdatePermissionSetRequest
            {
                Description = "Access for the payments compliance team to run the PCI-DSS assessment and manage its projects.",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                PermissionSetId = "a1b2c3d4-5678-90ab-cdef-EXAMPLE88888",
                Permissions = new List<string> {
                    "run_assessments",
                    "manage_projects"
                }
            });


            #endregion
        }

        public void AssuranceUpdateProject()
        {
            #region UpdateProject-1

            var client = new AmazonAssuranceClient();
            var response = client.UpdateProject(new UpdateProjectRequest
            {
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Project = "payments-prod",
                ResourceFilters = new List<string> {
                    "tag:app=payments-prod",
                    "region:us-east-1 resourcetype:rds:db",
                    "region:us-east-1 resourcetype:s3:bucket"
                }
            });

            string project = response.Project;
            List<string> resourceFilters = response.ResourceFilters;

            #endregion
        }

        public void AssuranceUpdateTask()
        {
            #region UpdateTask-1

            var client = new AmazonAssuranceClient();
            var response = client.UpdateTask(new UpdateTaskRequest
            {
                ControlId = "8.2.1",
                EnvironmentArn = "arn:aws:assurance:us-east-1:111122223333:environment/a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Framework = "AWS:PCI-DSS",
                FrameworkVersion = "4",
                Project = "payments-prod",
                Status = "COMPLETED",
                TaskId = "a1b2c3d4-5678-90ab-cdef-EXAMPLE66666"
            });

            Task task = response.Task;

            #endregion
        }

        #region ISample Members
        public virtual void Run()
        {
        }
        #endregion
    }
}
