using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveySystem.Application.Contracts.Reports
{
    public class ReportDistributionResponse
    {
        public Guid SurveyId { get; init; }
        public int TotalResponses { get; init; }
        public List<SurveyDistributionQuestionItem> Questions { get; init; } = new();
    }

    public class SurveyDistributionQuestionItem
    {
        public Guid QuestionId { get; init; }
        public string QuestionText { get; init; } = null!;
        public List<SurveyDistributionOptionItem> Options { get; init; } = new();
    }

    public class SurveyDistributionOptionItem
    {
        public Guid Id { get; init; }
        public string Text { get; init; } = null!;
        public int Order { get; init; }
        public int Count { get; init; }
    }
}
