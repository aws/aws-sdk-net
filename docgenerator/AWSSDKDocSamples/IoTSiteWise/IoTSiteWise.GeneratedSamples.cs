using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.IoTSiteWise;
using Amazon.IoTSiteWise.Model;

namespace AWSSDKDocSamples.Amazon.IoTSiteWise.Generated
{
    class IoTSiteWiseSamples : ISample
    {
        public void IoTSiteWiseDeletePipelineExecutionArtifacts()
        {
            #region DeletePipelineExecutionArtifacts-1

            var client = new AmazonIoTSiteWiseClient();
            var response = client.DeletePipelineExecutionArtifacts(new DeletePipelineExecutionArtifactsRequest
            {
                PipelineExecutionId = "a1b2c3d4-5678-90ab-cdef-111122223333",
                PipelineName = "my-pipeline",
                WorkspaceName = "my-workspace"
            });

            ArtifactsPersistenceStatus artifactsPersistenceStatus = response.ArtifactsPersistenceStatus;

            #endregion
        }

        public void IoTSiteWiseRedrivePipelineExecution()
        {
            #region RedrivePipelineExecution-1

            var client = new AmazonIoTSiteWiseClient();
            var response = client.RedrivePipelineExecution(new RedrivePipelineExecutionRequest
            {
                PipelineExecutionId = "a1b2c3d4-5678-90ab-cdef-111122223333",
                PipelineName = "my-pipeline",
                WorkspaceName = "my-workspace"
            });

            List<string> computeNodeNames = response.ComputeNodeNames;
            string pipelineExecutionId = response.PipelineExecutionId;

            #endregion
        }

        #region ISample Members
        public virtual void Run()
        {
        }
        #endregion
    }
}
