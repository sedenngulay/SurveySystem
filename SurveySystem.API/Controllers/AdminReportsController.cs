using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SurveySystem.Application.Contracts.Reports;
using SurveySystem.Application.Services;

namespace SurveySystem.API.Controllers;

[ApiController]
[Route("api/admin/reports")]
[Authorize(Roles = "Admin")]
public class AdminReportsController : ControllerBase
{
    private readonly IAdminReportsService _svc;
    public AdminReportsController(IAdminReportsService svc) => _svc = svc;

    [HttpGet("surveys/{surveyId:guid}/completion")]
    public async Task<IActionResult> Completion(Guid surveyId, CancellationToken ct)
    {
        var dto = await _svc.GetCompletionAsync(surveyId, ct);
        if (dto == null) return NotFound(ApiResponse<string>.Fail("Survey not found."));
        return Ok(ApiResponse<ReportCompletionResponse>.Ok(dto));
    }

    [HttpGet("surveys/{surveyId:guid}/distribution")]
    public async Task<IActionResult> Distribution(Guid surveyId, CancellationToken ct)
    {
        var dto = await _svc.GetDistributionAsync(surveyId, ct);
        if (dto == null) return NotFound(ApiResponse<string>.Fail("Survey not found."));
        return Ok(ApiResponse<ReportDistributionResponse>.Ok(dto));
    }
}