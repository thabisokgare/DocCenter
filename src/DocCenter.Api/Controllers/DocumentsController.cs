using DocCenter.Application.Documents.Commands.DeleteDocument;
using DocCenter.Application.Documents.Commands.UploadDocument;
using DocCenter.Application.Documents.Queries.GetDocuments;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DocCenter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<DocumentSummaryDto>>> GetAll(CancellationToken cancellationToken)
    {
        var documents = await sender.Send(new GetDocumentsQuery(), cancellationToken);
        return Ok(documents);
    }

    [HttpPost]
    [RequestSizeLimit(50_000_000)]
    public async Task<ActionResult<Guid>> Upload(
        [FromForm] string title,
        [FromForm] string extractedText,
        [FromForm] string tags,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();

        var id = await sender.Send(new UploadDocumentCommand(
            title,
            file.FileName,
            file.ContentType,
            extractedText,
            tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
            stream), cancellationToken);

        return CreatedAtAction(nameof(GetAll), new { id }, id);
    }



    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        // await sender.Send(new DeleteDocumentCommand(id), cancellationToken);
        try 
        {

            await sender.Send(new DeleteDocumentCommand(id), cancellationToken);
            return NoContent();
        }
        // return NoContent(); — or NotFound() if you added not-found handling
        catch (KeyNotFoundException ex)
        {
            // Log the exception (ex) here if needed
            return NotFound(ex.Message);
        }

    }

}
