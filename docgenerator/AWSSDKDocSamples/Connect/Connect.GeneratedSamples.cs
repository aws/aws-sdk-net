using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Amazon.Connect;
using Amazon.Connect.Model;

namespace AWSSDKDocSamples.Amazon.Connect.Generated
{
    class ConnectSamples : ISample
    {
        public void ConnectSearchRules()
        {
            #region SearchRules-1

            var client = new AmazonConnectClient();
            var response = client.SearchRules(new SearchRulesRequest
            {
                InstanceId = "12345678-1234-1234-1234-123456789012",
                MaxResults = 10,
                SearchCriteria = new RulesSearchCriteria { StringCondition = new StringCondition {
                    ComparisonType = "EXACT",
                    FieldName = "PublishStatus",
                    Value = "PUBLISHED"
                } }
            });

            long? approximateTotalCount = response.ApproximateTotalCount;
            List<RuleSearchSummary> rules = response.Rules;

            #endregion
        }

        public void ConnectSearchTaskTemplates()
        {
            #region SearchTaskTemplates-1

            var client = new AmazonConnectClient();
            var response = client.SearchTaskTemplates(new SearchTaskTemplatesRequest
            {
                InstanceId = "a1b2c3d4-5678-90ab-cdef-EXAMPLE33333",
                MaxResults = 10,
                SearchCriteria = new TaskTemplateSearchCriteria { StringCondition = new StringCondition {
                    ComparisonType = "STARTS_WITH",
                    FieldName = "templateName",
                    Value = "Customer"
                } }
            });

            long? approximateTotalCount = response.ApproximateTotalCount;
            List<TaskTemplateSearchSummary> taskTemplates = response.TaskTemplates;

            #endregion
        }

        #region ISample Members
        public virtual void Run()
        {
        }
        #endregion
    }
}
