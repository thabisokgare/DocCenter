using DocCenter.Application.Common.Interfaces;
using DocCenter.Domain.Entities;
using MediatR;

namespace DocCenter.Application.Notes.Commands.CreateNote;

public record CreateNoteCommand(string Title, string Content, string[] Tags) : IRequest<Guid>;

public class CreateNoteCommandHandler(IApplicationDbContext dbContext) : IRequestHandler<CreateNoteCommand, Guid>
{
    public async Task<Guid> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
    {
        var note = new KnowledgeNote
        {
            Title = request.Title,
            Content = request.Content,
            Tags = request.Tags,
        };

        dbContext.KnowledgeNotes.Add(note);
        await dbContext.SaveChangesAsync(cancellationToken);

        return note.Id;
    }
}
