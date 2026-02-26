using SurveySystem.Application.Contracts.Reports;

namespace SurveySystem.Application.Services;

public interface IAdminReportsService
{
    Task<ReportCompletionResponse?> GetCompletionAsync(Guid surveyId, CancellationToken ct = default);
    Task<ReportDistributionResponse?> GetDistributionAsync(Guid surveyId, CancellationToken ct = default);
}
