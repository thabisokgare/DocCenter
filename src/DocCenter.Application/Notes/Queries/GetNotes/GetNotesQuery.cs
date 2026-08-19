using DocCenter.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DocCenter.Application.Notes.Queries.GetNotes;

public record NoteDto(Guid Id, string Title, string Content, string[] Tags, DateTimeOffset CreatedAt);

public record GetNotesQuery : IRequest<List<NoteDto>>;

public class GetNotesQueryHandler(IApplicationDbContext dbContext) : IRequestHandler<GetNotesQuery, List<NoteDto>>
{
    public async Task<List<NoteDto>> Handle(GetNotesQuery request, CancellationToken cancellationToken)
    {
        return await dbContext.KnowledgeNotes
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NoteDto(n.Id, n.Title, n.Content, n.Tags, n.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
