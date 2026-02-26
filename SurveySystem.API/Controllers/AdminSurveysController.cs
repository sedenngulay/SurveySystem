using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SurveySystem.Application.Contracts.Surveys;
using SurveySystem.Application.Services;

namespace SurveySystem.API.Controllers;

[ApiController]
[Route("api/admin/surveys")]
[Authorize(Roles = "Admin")]
public class AdminSurveysController : ControllerBase
{
    private readonly IAdminSurveysService _svc;
    public AdminSurveysController(IAdminSurveysService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
        => Ok(ApiResponse<List<SurveyDetailResponse>>.Ok(await _svc.ListAsync(ct)));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var dto = await _svc.GetByIdAsync(id, ct);
        if (dto == null) return NotFound(ApiResponse<string>.Fail("Survey not found."));
        return Ok(ApiResponse<SurveyDetailResponse>.Ok(dto));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSurveyRequest request, CancellationToken ct)
        => Ok(ApiResponse<SurveyDetailResponse>.Ok(await _svc.CreateAsync(request, ct)));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, CreateSurveyRequest request, CancellationToken ct)
    {
        var dto = await _svc.UpdateAsync(id, request, ct);
        if (dto == null) return NotFound(ApiResponse<string>.Fail("Survey not found."));
        return Ok(ApiResponse<SurveyDetailResponse>.Ok(dto));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var ok = await _svc.DeleteAsync(id, ct);
        if (!ok) return NotFound(ApiResponse<string>.Fail("Survey not found."));
        return Ok(ApiResponse<DeleteResponse>.Ok(new DeleteResponse { Id = id }));
    }
}