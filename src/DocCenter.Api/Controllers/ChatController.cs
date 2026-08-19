using DocCenter.Application.Chat.Commands.AskQuestion;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DocCenter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController(ISender sender) : ControllerBase
{
    public record AskRequest(string Question);

    [HttpPost("ask")]
    public async Task<ActionResult<AskQuestionResult>> Ask(AskRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new AskQuestionCommand(request.Question), cancellationToken);
        return Ok(result);
    }
}
