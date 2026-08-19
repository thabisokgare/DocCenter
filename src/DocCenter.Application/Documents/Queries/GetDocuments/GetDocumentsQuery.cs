using DocCenter.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DocCenter.Application.Documents.Queries.GetDocuments;

public record DocumentSummaryDto(Guid Id, string Title, string FileName, string[] Tags, DateTimeOffset UploadedAt);

public record GetDocumentsQuery : IRequest<List<DocumentSummaryDto>>;

public class GetDocumentsQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetDocumentsQuery, List<DocumentSummaryDto>>
{
    public async Task<List<DocumentSummaryDto>> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
    {
        return await dbContext.Documents
            .OrderByDescending(d => d.UploadedAt)
            .Select(d => new DocumentSummaryDto(d.Id, d.Title, d.FileName, d.Tags, d.UploadedAt))
            .ToListAsync(cancellationToken);
    }
}
