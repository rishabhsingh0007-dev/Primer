using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Primer.Api.Auth;
using Primer.Application.Questions;
using Primer.Application.Reports;

namespace Primer.Api.Controllers;

[ApiController]
[Authorize]
public sealed class QuestionsController : ControllerBase
{
    private readonly IQuestionService _questions;
    private readonly ICohortReportService _reports;

    public QuestionsController(IQuestionService questions, ICohortReportService reports)
    {
        _questions = questions;
        _reports = reports;
    }

    [HttpPost("api/cohorts/{cohortId:guid}/questions")]
    public async Task<ActionResult<QuestionView>> Ask(Guid cohortId, QuestionRequest request, CancellationToken cancellationToken)
    {
        var question = await _questions.AskAsync(CurrentUser.Id(User), CurrentUser.Role(User), cohortId, request.Text, cancellationToken);
        return Created($"/api/questions/{question.Id}", question);
    }

    [HttpGet("api/cohorts/{cohortId:guid}/questions")]
    public async Task<ActionResult<IReadOnlyList<QuestionView>>> List(Guid cohortId, [FromQuery] string? status, CancellationToken cancellationToken)
    {
        return Ok(await _questions.ListAsync(CurrentUser.Id(User), CurrentUser.Role(User), cohortId, status, cancellationToken));
    }

    [HttpPut("api/questions/{questionId:guid}")]
    public async Task<ActionResult<QuestionView>> Revise(Guid questionId, QuestionRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _questions.ReviseAsync(CurrentUser.Id(User), questionId, request.Text, cancellationToken));
    }

    [HttpGet("api/questions/{questionId:guid}")]
    public async Task<ActionResult<QuestionView>> Get(Guid questionId, CancellationToken cancellationToken)
    {
        return Ok(await _questions.GetAsync(CurrentUser.Id(User), CurrentUser.Role(User), questionId, cancellationToken));
    }

    [HttpGet("api/questions/{questionId:guid}/draft")]
    public async Task<ActionResult<QuestionView>> Draft(Guid questionId, CancellationToken cancellationToken)
    {
        return Ok(await _questions.GetAsync(CurrentUser.Id(User), CurrentUser.Role(User), questionId, cancellationToken));
    }

    [HttpPost("api/questions/{questionId:guid}/draft/generate")]
    public async Task<ActionResult<QuestionView>> Generate(Guid questionId, CancellationToken cancellationToken)
    {
        return Ok(await _questions.GenerateDraftAsync(CurrentUser.Id(User), CurrentUser.Role(User), questionId, cancellationToken));
    }

    [HttpPost("api/questions/{questionId:guid}/verdict")]
    public async Task<ActionResult<QuestionView>> Verdict(Guid questionId, VerdictRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _questions.VerdictAsync(
            CurrentUser.Id(User),
            CurrentUser.Role(User),
            questionId,
            request.Type,
            request.Correction,
            request.Remark,
            request.ShortAnswer,
            cancellationToken));
    }

    [HttpGet("api/reports/ai-wrong")]
    public async Task<IActionResult> AiWrong([FromQuery] Guid cohortId, CancellationToken cancellationToken)
    {
        var count = await _reports.AiWrongCountAsync(CurrentUser.Id(User), CurrentUser.Role(User), cohortId, cancellationToken);
        return Ok(new { cohortId, aiWrongCount = count });
    }

    [HttpGet("api/reports/cohort")]
    public async Task<ActionResult<CohortReport>> CohortReport([FromQuery] Guid cohortId, CancellationToken cancellationToken)
    {
        return Ok(await _reports.ReportAsync(CurrentUser.Id(User), CurrentUser.Role(User), cohortId, cancellationToken));
    }
}

public sealed record QuestionRequest(string Text);

public sealed record VerdictRequest(string Type, string? Correction, string? Remark, string? ShortAnswer);
