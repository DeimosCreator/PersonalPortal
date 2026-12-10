using MediatR;
using Microsoft.AspNetCore.Mvc;
using PersonalPortal.Features.News.GetPersonalizedNews;
using PersonalPortal.Features.News.ResetAdaptation;
using PersonalPortal.Features.News.SubmitNewsFeedback;
using PersonalPortal.Models.Enums;

namespace PersonalPortal.Controllers;

[ApiController]
[Route("api/news")]
public class NewsController(ISender sender) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetPersonalizedNews([FromQuery] bool refresh = false, CancellationToken ct = default)
    {
        var result = await sender.Send(new GetPersonalizedNewsQuery(GetProfileKey(), refresh), ct);
        return Ok(result);
    }

    [HttpPost("feedback")]
    public async Task<IActionResult> SubmitFeedback([FromBody] SubmitNewsFeedbackRequest request, CancellationToken ct)
    {
        if (!Enum.TryParse<FeedbackReaction>(request.Reaction, ignoreCase: true, out var reaction))
        {
            return BadRequest(new { message = "Некорректная реакция. Используйте Interesting или NotInteresting." });
        }

        var command = new SubmitNewsFeedbackCommand(
            GetProfileKey(),
            request.ArticleId,
            reaction,
            request.Title,
            request.SourceName,
            request.Category,
            request.Keywords);

        var result = await sender.Send(command, ct);
        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }

        return Ok(new { appliedReaction = result.AppliedReaction, adaptation = result.Adaptation });
    }

    [HttpPost("adaptation/reset")]
    public async Task<IActionResult> ResetAdaptation(CancellationToken ct)
    {
        var result = await sender.Send(new ResetAdaptationCommand(GetProfileKey()), ct);
        return Ok(result);
    }
}