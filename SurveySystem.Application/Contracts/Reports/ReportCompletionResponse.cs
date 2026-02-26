using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveySystem.Application.Contracts.Reports
{
    public class ReportCompletionResponse
    {
        public Guid SurveyId { get; init; }

        public int AssignedCount { get; init; }
        public int CompletedCount { get; init; }
        public int NotCompletedCount { get; init; }

        public List<CompletedUserItem> Completed { get; init; } = new();
        public List<NotCompletedUserItem> NotCompleted { get; init; } = new();
    }

    public class CompletedUserItem
    {
        public Guid Id { get; init; }
        public string Email { get; init; } = null!;
        public DateTime SubmittedAt { get; init; }
    }

    public class NotCompletedUserItem
    {
        public Guid Id { get; init; }
        public string Email { get; init; } = null!;
    }
}
