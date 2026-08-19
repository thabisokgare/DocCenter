using DocCenter.Application.Documents.Queries.SearchDocuments;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DocCenter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<SearchResultDto>>> Search([FromQuery] string q, CancellationToken cancellationToken)
    {
        var results = await sender.Send(new SearchDocumentsQuery(q), cancellationToken);
        return Ok(results);
    }
}
