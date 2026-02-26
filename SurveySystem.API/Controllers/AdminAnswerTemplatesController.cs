using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SurveySystem.Application.Contracts.AnswerTemplates;
using SurveySystem.Application.Services;

namespace SurveySystem.API.Controllers;

[ApiController]
[Route("api/admin/answer-templates")]
[Authorize(Roles = "Admin")]
public class AdminAnswerTemplatesController : ControllerBase
{
    private readonly IAdminAnswerTemplatesService _svc;
    public AdminAnswerTemplatesController(IAdminAnswerTemplatesService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
        => Ok(ApiResponse<List<AnswerTemplateItemResponse>>.Ok(await _svc.ListAsync(ct)));

    [HttpPost]
    public async Task<IActionResult> Create(CreateTemplateRequest request, CancellationToken ct)
        => Ok(ApiResponse<AnswerTemplateItemResponse>.Ok(await _svc.CreateAsync(request, ct)));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, CreateTemplateRequest request, CancellationToken ct)
    {
        var updated = await _svc.UpdateAsync(id, request, ct);
        if (updated == null) return NotFound(ApiResponse<string>.Fail("Template not found."));
        return Ok(ApiResponse<AnswerTemplateItemResponse>.Ok(updated));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var ok = await _svc.DeleteAsync(id, ct);
        if (!ok) return NotFound(ApiResponse<string>.Fail("Template not found."));
        return Ok(ApiResponse<DeleteResponse>.Ok(new DeleteResponse { Id = id }));
    }
}