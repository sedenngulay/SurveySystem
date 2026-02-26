using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SurveySystem.Application.Contracts.Questions;
using SurveySystem.Application.Services;
using SurveySystem.API.Contracts.Questions;

namespace SurveySystem.API.Controllers;

[ApiController]
[Route("api/admin/questions")]
[Authorize(Roles = "Admin")]
public class AdminQuestionsController : ControllerBase
{
    private readonly IAdminQuestionsService _svc;
    public AdminQuestionsController(IAdminQuestionsService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
        => Ok(ApiResponse<List<QuestionItemResponse>>.Ok(await _svc.ListAsync(ct)));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var dto = await _svc.GetByIdAsync(id, ct);
        if (dto == null) return NotFound(ApiResponse<string>.Fail("Question not found."));
        return Ok(ApiResponse<QuestionItemResponse>.Ok(dto));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateQuestionRequest request, CancellationToken ct)
        => Ok(ApiResponse<QuestionItemResponse>.Ok(await _svc.CreateAsync(request, ct)));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, CreateQuestionRequest request, CancellationToken ct)
    {
        var dto = await _svc.UpdateAsync(id, request, ct);
        if (dto == null) return NotFound(ApiResponse<string>.Fail("Question not found."));
        return Ok(ApiResponse<QuestionItemResponse>.Ok(dto));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var ok = await _svc.DeleteAsync(id, ct);
        if (!ok) return NotFound(ApiResponse<string>.Fail("Question not found."));
        return Ok(ApiResponse<DeleteResponse>.Ok(new DeleteResponse { Id = id }));
    }
}