// DeleteDocumentCommand.cs — fill in the handler yourself
using DocCenter.Application.Common.Interfaces;
using MediatR;

namespace DocCenter.Application.Documents.Commands.DeleteDocument;

public record DeleteDocumentCommand(Guid Id) : IRequest;

public class DeleteDocumentCommandHandler(IApplicationDbContext dbContext) : IRequestHandler<DeleteDocumentCommand>
{
    public async Task Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
    {




        // 1. Find the document by request.Id (dbContext.Documents.FindAsync / FirstOrDefaultAsync)

        var document  = await  dbContext.Documents.FindAsync(new object[] { request.Id }, cancellationToken);
        // 2. If not found, decide how to signal that (throw a custom NotFoundException? return early?)

            if (document  == null)
            {
                // Document not found, handle accordingly (e.g., throw an exception or return)
                throw new KeyNotFoundException($"Document with Id {request.Id} not found.");
            }

        // 3. dbContext.Documents.Remove(document)
        dbContext.Documents.Remove(document);
        // 4. await dbContext.SaveChangesAsync(cancellationToken)
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
