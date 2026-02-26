using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SurveySystem.Application.Contracts.Surveys;
using SurveySystem.Application.Services;
using System.Security.Claims;

namespace SurveySystem.API.Controllers;

[ApiController]
[Route("api/me/surveys")]
[Authorize(Roles = "User")]
public class MeSurveysController : ControllerBase
{
    private readonly IMeSurveysService _svc;
    public MeSurveysController(IMeSurveysService svc) => _svc = svc;

    private Guid CurrentUserId()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(idStr!);
    }

    [HttpGet("assigned-active")]
    public async Task<IActionResult> AssignedActive(CancellationToken ct)
    {
        var dto = await _svc.ListAssignedActiveAsync(CurrentUserId(), DateTime.UtcNow, ct);
        return Ok(ApiResponse<List<AssignedSurveyResponse>>.Ok(dto));
    }

    [HttpGet("{surveyId:guid}")]
    public async Task<IActionResult> GetDetail(Guid surveyId, CancellationToken ct)
    {
        var dto = await _svc.GetDetailAsync(CurrentUserId(), surveyId, DateTime.UtcNow, ct);
        if (dto == null) return NotFound(ApiResponse<string>.Fail("Survey not found."));
        return Ok(ApiResponse<SurveyDetailResponse>.Ok(dto));
    }

    [HttpPost("{surveyId:guid}/submit")]
    public async Task<IActionResult> Submit(Guid surveyId, SubmitSurveyRequest request, CancellationToken ct)
    {
        var dto = await _svc.SubmitAsync(CurrentUserId(), surveyId, request, DateTime.UtcNow, ct);
        if (dto == null) return NotFound(ApiResponse<string>.Fail("Survey not found."));
        return Ok(ApiResponse<SubmitSurveyResponse>.Ok(dto));
    }
}