using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.WorkSpaces;
using Amazon.WorkSpaces.Model;

namespace AWSSDKDocSamples.Amazon.WorkSpaces.Generated
{
    class WorkSpacesSamples : ISample
    {
        public void WorkSpacesAssociateAccountModels()
        {
            #region AssociateAccountModels-1

            var client = new AmazonWorkSpacesClient();
            var response = client.AssociateAccountModels(new AssociateAccountModelsRequest
            {
                ModelIds = new List<string> {
                    "anthropic.claude-sonnet-5-5",
                    "anthropic.claude-opus-5-5",
                    "anthropic.claude-haiku-5-5"
                }
            });


            #endregion
        }

        public void WorkSpacesAssociateAgentEnforcedPolicy()
        {
            #region AssociateAgentEnforcedPolicy-1

            var client = new AmazonWorkSpacesClient();
            var response = client.AssociateAgentEnforcedPolicy(new AssociateAgentEnforcedPolicyRequest
            {
                PolicyId = "wsae-a1b2c3d4",
                WorkspaceId = "ws-dk1example1"
            });


            #endregion
        }

        public void WorkSpacesAssociateWorkspaceAgenticConnectors()
        {
            #region AssociateWorkspaceAgenticConnectors-1

            var client = new AmazonWorkSpacesClient();
            var response = client.AssociateWorkspaceAgenticConnectors(new AssociateWorkspaceAgenticConnectorsRequest
            {
                AgenticConnectorIds = new List<string> {
                    "wsacn-jira"
                },
                WorkspaceId = "ws-dk1example1"
            });


            #endregion
        }

        public void WorkSpacesAssociateWorkspaceAgenticContexts()
        {
            #region AssociateWorkspaceAgenticContexts-1

            var client = new AmazonWorkSpacesClient();
            var response = client.AssociateWorkspaceAgenticContexts(new AssociateWorkspaceAgenticContextsRequest
            {
                AgenticContextIds = new List<string> {
                    "wsactx-e5f6g7h8"
                },
                WorkspaceId = "ws-dk1example1"
            });


            #endregion
        }

        public void WorkSpacesAssociateWorkspaceEnforcedPolicy()
        {
            #region AssociateWorkspaceEnforcedPolicy-1

            var client = new AmazonWorkSpacesClient();
            var response = client.AssociateWorkspaceEnforcedPolicy(new AssociateWorkspaceEnforcedPolicyRequest
            {
                PolicyId = "wsep-a1b2c3d4",
                WorkspaceId = "ws-dk1example1"
            });


            #endregion
        }

        public void WorkSpacesAssociateWorkspaceModels()
        {
            #region AssociateWorkspaceModels-1

            var client = new AmazonWorkSpacesClient();
            var response = client.AssociateWorkspaceModels(new AssociateWorkspaceModelsRequest
            {
                ModelIds = new List<string> {
                    "anthropic.claude-opus-5-5"
                },
                WorkspaceId = "ws-dk1example1"
            });


            #endregion
        }

        public void WorkSpacesBatchGetAgentEnforcedPolicy()
        {
            #region BatchGetAgentEnforcedPolicy-1

            var client = new AmazonWorkSpacesClient();
            var response = client.BatchGetAgentEnforcedPolicy(new BatchGetAgentEnforcedPolicyRequest
            {
                PolicyIds = new List<string> {
                    "wsae-a1b2c3d4"
                }
            });

            List<AgentEnforcedPolicyError> errors = response.Errors;
            List<AgentEnforcedPolicy> policies = response.Policies;

            #endregion
        }

        public void WorkSpacesBatchGetAgenticConnector()
        {
            #region BatchGetAgenticConnector-1

            var client = new AmazonWorkSpacesClient();
            var response = client.BatchGetAgenticConnector(new BatchGetAgenticConnectorRequest
            {
                AgenticConnectorIds = new List<string> {
                    "wsacn-github"
                }
            });

            List<AgenticConnector> connectors = response.Connectors;
            List<AgenticConnectorError> errors = response.Errors;

            #endregion
        }

        public void WorkSpacesBatchGetAgenticContextMetadata()
        {
            #region BatchGetAgenticContextMetadata-1

            var client = new AmazonWorkSpacesClient();
            var response = client.BatchGetAgenticContextMetadata(new BatchGetAgenticContextMetadataRequest
            {
                AgenticContextIds = new List<string> {
                    "wsactx-a1b2c3d4",
                    "wsactx-e5f6g7h8"
                }
            });

            List<AgenticContextMetadata> agenticContextMetadata = response.AgenticContextMetadata;
            List<AgenticContextError> errors = response.Errors;

            #endregion
        }

        public void WorkSpacesBatchGetAgenticPersonaConfiguration()
        {
            #region BatchGetAgenticPersonaConfiguration-1

            var client = new AmazonWorkSpacesClient();
            var response = client.BatchGetAgenticPersonaConfiguration(new BatchGetAgenticPersonaConfigurationRequest
            {
                AgenticPersonaConfigurationIds = new List<string> {
                    "wsapc-a1b2c3d4"
                }
            });

            List<AgenticPersonaConfiguration> agenticPersonaConfigurations = response.AgenticPersonaConfigurations;
            List<AgenticPersonaConfigurationError> errors = response.Errors;

            #endregion
        }

        public void WorkSpacesBatchGetAgentRuntime()
        {
            #region BatchGetAgentRuntime-1

            var client = new AmazonWorkSpacesClient();
            var response = client.BatchGetAgentRuntime(new BatchGetAgentRuntimeRequest
            {
                AgentRuntimeIds = new List<string> {
                    "wsart-claudecode"
                }
            });

            List<AgentRuntime> agentRuntimes = response.AgentRuntimes;
            List<AgentRuntimeError> errors = response.Errors;

            #endregion
        }

        public void WorkSpacesBatchGetModel()
        {
            #region BatchGetModel-1

            var client = new AmazonWorkSpacesClient();
            var response = client.BatchGetModel(new BatchGetModelRequest
            {
                ModelIds = new List<string> {
                    "anthropic.claude-sonnet-5-5",
                    "example.unknown-model"
                }
            });

            List<ModelError> errors = response.Errors;
            List<Model> models = response.Models;

            #endregion
        }

        public void WorkSpacesBatchGetWorkspaceEnforcedPolicy()
        {
            #region BatchGetWorkspaceEnforcedPolicy-1

            var client = new AmazonWorkSpacesClient();
            var response = client.BatchGetWorkspaceEnforcedPolicy(new BatchGetWorkspaceEnforcedPolicyRequest
            {
                PolicyIds = new List<string> {
                    "wsep-a1b2c3d4"
                }
            });

            List<WorkspaceEnforcedPolicyError> errors = response.Errors;
            List<WorkspaceEnforcedPolicy> policies = response.Policies;

            #endregion
        }

        public void WorkSpacesCreateAgentEnforcedPolicy()
        {
            #region CreateAgentEnforcedPolicy-1

            var client = new AmazonWorkSpacesClient();
            var response = client.CreateAgentEnforcedPolicy(new CreateAgentEnforcedPolicyRequest
            {
                ClientToken = "a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Name = "no-user-extensions",
                PolicyBody = "{\"allowUserExtensions\":false}"
            });

            AgentEnforcedPolicySummary policySummary = response.PolicySummary;

            #endregion
        }

        public void WorkSpacesCreateAgenticContext()
        {
            #region CreateAgenticContext-1

            var client = new AmazonWorkSpacesClient();
            var response = client.CreateAgenticContext(new CreateAgenticContextRequest
            {
                ClientToken = "a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                ContextBody = "# Coding standards\n\nWrite unit tests for every change.",
                ContextType = "STEERING",
                Description = "Team coding standards for agents.",
                Name = "coding-standards",
                Tags = new List<Tag> {
                    new Tag {
                        Key = "team",
                        Value = "platform"
                    }
                },
                TargetFilePath = "coding-standards.md"
            });

            string agenticContextId = response.AgenticContextId;

            #endregion
        }

        public void WorkSpacesCreateAgenticPersonaConfiguration()
        {
            #region CreateAgenticPersonaConfiguration-1

            var client = new AmazonWorkSpacesClient();
            var response = client.CreateAgenticPersonaConfiguration(new CreateAgenticPersonaConfigurationRequest
            {
                AgentEnforcedPolicyId = "wsae-a1b2c3d4",
                AgenticConnectorIds = new List<string> {
                    "wsacn-github"
                },
                AgenticContextIds = new List<string> {
                    "wsactx-a1b2c3d4"
                },
                ClientToken = "a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Description = "Persona for backend developers.",
                ModelIds = new List<string> {
                    "anthropic.claude-sonnet-5-5",
                    "anthropic.claude-opus-5-5"
                },
                Name = "backend-developer",
                Tags = new List<Tag> {
                    new Tag {
                        Key = "team",
                        Value = "platform"
                    }
                },
                WorkspaceEnforcedPolicyId = "wsep-a1b2c3d4"
            });

            string agenticPersonaConfigurationId = response.AgenticPersonaConfigurationId;

            #endregion
        }

        public void WorkSpacesCreateWorkspaceEnforcedPolicy()
        {
            #region CreateWorkspaceEnforcedPolicy-1

            var client = new AmazonWorkSpacesClient();
            var response = client.CreateWorkspaceEnforcedPolicy(new CreateWorkspaceEnforcedPolicyRequest
            {
                ClientToken = "a1b2c3d4-5678-90ab-cdef-EXAMPLE11111",
                Name = "default-network",
                PolicyBody = "{\"disableInternetAccess\":false,\"deniedPaths\":[]}"
            });

            WorkspaceEnforcedPolicySummary policySummary = response.PolicySummary;

            #endregion
        }

        public void WorkSpacesDeleteAgentEnforcedPolicy()
        {
            #region DeleteAgentEnforcedPolicy-1

            var client = new AmazonWorkSpacesClient();
            var response = client.DeleteAgentEnforcedPolicy(new DeleteAgentEnforcedPolicyRequest
            {
                PolicyId = "wsae-a1b2c3d4"
            });


            #endregion
        }

        public void WorkSpacesDeleteAgenticContext()
        {
            #region DeleteAgenticContext-1

            var client = new AmazonWorkSpacesClient();
            var response = client.DeleteAgenticContext(new DeleteAgenticContextRequest
            {
                AgenticContextId = "wsactx-e5f6g7h8"
            });


            #endregion
        }

        public void WorkSpacesDeleteAgenticPersonaConfiguration()
        {
            #region DeleteAgenticPersonaConfiguration-1

            var client = new AmazonWorkSpacesClient();
            var response = client.DeleteAgenticPersonaConfiguration(new DeleteAgenticPersonaConfigurationRequest
            {
                AgenticPersonaConfigurationId = "wsapc-a1b2c3d4"
            });


            #endregion
        }

        public void WorkSpacesDeleteWorkspaceEnforcedPolicy()
        {
            #region DeleteWorkspaceEnforcedPolicy-1

            var client = new AmazonWorkSpacesClient();
            var response = client.DeleteWorkspaceEnforcedPolicy(new DeleteWorkspaceEnforcedPolicyRequest
            {
                PolicyId = "wsep-a1b2c3d4"
            });


            #endregion
        }

        public void WorkSpacesDisassociateAccountModels()
        {
            #region DisassociateAccountModels-1

            var client = new AmazonWorkSpacesClient();
            var response = client.DisassociateAccountModels(new DisassociateAccountModelsRequest
            {
                ModelIds = new List<string> {
                    "anthropic.claude-opus-5-5",
                    "anthropic.claude-haiku-5-5"
                }
            });


            #endregion
        }

        public void WorkSpacesDisassociateWorkspaceAgenticConnectors()
        {
            #region DisassociateWorkspaceAgenticConnectors-1

            var client = new AmazonWorkSpacesClient();
            var response = client.DisassociateWorkspaceAgenticConnectors(new DisassociateWorkspaceAgenticConnectorsRequest
            {
                AgenticConnectorIds = new List<string> {
                    "wsacn-jira"
                },
                WorkspaceId = "ws-dk1example1"
            });


            #endregion
        }

        public void WorkSpacesDisassociateWorkspaceAgenticContexts()
        {
            #region DisassociateWorkspaceAgenticContexts-1

            var client = new AmazonWorkSpacesClient();
            var response = client.DisassociateWorkspaceAgenticContexts(new DisassociateWorkspaceAgenticContextsRequest
            {
                AgenticContextIds = new List<string> {
                    "wsactx-e5f6g7h8"
                },
                WorkspaceId = "ws-dk1example1"
            });


            #endregion
        }

        public void WorkSpacesDisassociateWorkspaceModels()
        {
            #region DisassociateWorkspaceModels-1

            var client = new AmazonWorkSpacesClient();
            var response = client.DisassociateWorkspaceModels(new DisassociateWorkspaceModelsRequest
            {
                ModelIds = new List<string> {
                    "anthropic.claude-opus-5-5"
                },
                WorkspaceId = "ws-dk1example1"
            });


            #endregion
        }

        public void WorkSpacesGetAgenticAccountSetup()
        {
            #region GetAgenticAccountSetup-1

            var client = new AmazonWorkSpacesClient();
            var response = client.GetAgenticAccountSetup(new GetAgenticAccountSetupRequest
            {
            });

            AgenticAccountSetup agenticAccountSetup = response.AgenticAccountSetup;

            #endregion
        }

        public void WorkSpacesGetAgenticContext()
        {
            #region GetAgenticContext-1

            var client = new AmazonWorkSpacesClient();
            var response = client.GetAgenticContext(new GetAgenticContextRequest
            {
                AgenticContextId = "wsactx-a1b2c3d4"
            });

            AgenticContext agenticContext = response.AgenticContext;

            #endregion
        }

        public void WorkSpacesGetAgenticWorkspaceConfiguration()
        {
            #region GetAgenticWorkspaceConfiguration-1

            var client = new AmazonWorkSpacesClient();
            var response = client.GetAgenticWorkspaceConfiguration(new GetAgenticWorkspaceConfigurationRequest
            {
                WorkspaceId = "ws-dk1example1"
            });

            AgenticWorkspaceConfiguration agenticWorkspaceConfiguration = response.AgenticWorkspaceConfiguration;

            #endregion
        }

        public void WorkSpacesListAccountModels()
        {
            #region ListAccountModels-1

            var client = new AmazonWorkSpacesClient();
            var response = client.ListAccountModels(new ListAccountModelsRequest
            {
                MaxResults = 25
            });

            List<AccountModel> models = response.Models;

            #endregion
        }

        public void WorkSpacesListAgentEnforcedPolicies()
        {
            #region ListAgentEnforcedPolicies-1

            var client = new AmazonWorkSpacesClient();
            var response = client.ListAgentEnforcedPolicies(new ListAgentEnforcedPoliciesRequest
            {
                MaxResults = 10,
                Owner = "SELF"
            });

            List<AgentEnforcedPolicyListSummary> policySummaries = response.PolicySummaries;

            #endregion
        }

        public void WorkSpacesListAgenticConnectors()
        {
            #region ListAgenticConnectors-1

            var client = new AmazonWorkSpacesClient();
            var response = client.ListAgenticConnectors(new ListAgenticConnectorsRequest
            {
                ActivationStatus = "ACTIVATED",
                MaxResults = 25
            });

            List<AgenticConnectorSummary> agenticConnectorSummaries = response.AgenticConnectorSummaries;

            #endregion
        }

        public void WorkSpacesListAgenticContexts()
        {
            #region ListAgenticContexts-1

            var client = new AmazonWorkSpacesClient();
            var response = client.ListAgenticContexts(new ListAgenticContextsRequest
            {
                ContextType = "STEERING",
                MaxResults = 10
            });

            List<AgenticContextSummary> agenticContextSummaries = response.AgenticContextSummaries;

            #endregion
        }

        public void WorkSpacesListAgenticPersonaConfigurations()
        {
            #region ListAgenticPersonaConfigurations-1

            var client = new AmazonWorkSpacesClient();
            var response = client.ListAgenticPersonaConfigurations(new ListAgenticPersonaConfigurationsRequest
            {
                MaxResults = 10
            });

            List<AgenticPersonaConfigurationSummary> agenticPersonaConfigurationSummaries = response.AgenticPersonaConfigurationSummaries;

            #endregion
        }

        public void WorkSpacesListSupportedModels()
        {
            #region ListSupportedModels-1

            var client = new AmazonWorkSpacesClient();
            var response = client.ListSupportedModels(new ListSupportedModelsRequest
            {
                MaxResults = 2
            });

            List<ModelSummary> modelSummaries = response.ModelSummaries;
            string nextToken = response.NextToken;

            #endregion
        }

        public void WorkSpacesListWorkspaceEnforcedPolicies()
        {
            #region ListWorkspaceEnforcedPolicies-1

            var client = new AmazonWorkSpacesClient();
            var response = client.ListWorkspaceEnforcedPolicies(new ListWorkspaceEnforcedPoliciesRequest
            {
                MaxResults = 10,
                Owner = "SELF"
            });

            List<WorkspaceEnforcedPolicyListSummary> policySummaries = response.PolicySummaries;

            #endregion
        }

        public void WorkSpacesStartAgenticAccountSetup()
        {
            #region StartAgenticAccountSetup-1

            var client = new AmazonWorkSpacesClient();
            var response = client.StartAgenticAccountSetup(new StartAgenticAccountSetupRequest
            {
                ClientToken = "a1b2c3d4-5678-90ab-cdef-EXAMPLE11111"
            });

            AgenticAccountSetup agenticAccountSetup = response.AgenticAccountSetup;

            #endregion
        }

        public void WorkSpacesUpdateAgenticConnectorActivationStatus()
        {
            #region UpdateAgenticConnectorActivationStatus-1

            var client = new AmazonWorkSpacesClient();
            var response = client.UpdateAgenticConnectorActivationStatus(new UpdateAgenticConnectorActivationStatusRequest
            {
                ActivationStatus = "ACTIVATED",
                AgenticConnectorId = "wsacn-github"
            });

            AgenticConnector agenticConnector = response.AgenticConnector;

            #endregion
        }

        #region ISample Members
        public virtual void Run()
        {
        }
        #endregion
    }
}
