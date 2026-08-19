using DocCenter.Application.Notes.Commands.CreateNote;
using DocCenter.Application.Notes.Queries.GetNotes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DocCenter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotesController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<NoteDto>>> GetAll(CancellationToken cancellationToken)
    {
        var notes = await sender.Send(new GetNotesQuery(), cancellationToken);
        return Ok(notes);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateNoteCommand command, CancellationToken cancellationToken)
    {
        var id = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id }, id);
    }
}
