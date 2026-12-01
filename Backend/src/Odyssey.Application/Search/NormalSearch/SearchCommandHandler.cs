using MediatR;
using Microsoft.EntityFrameworkCore;
using NpgsqlTypes;
using Odyssey.Application.Common.Persistence.Interfaces;

namespace Odyssey.Application.Search.NormalSearch;

public class SearchCommandHandler : IRequestHandler<SearchCommand, Odyssey.Domain.Hosts.Host[]>
{
    private readonly IHostDb _db;

    public SearchCommandHandler(IHostDb db)
    {
        _db = db;
    }

    public async Task<Odyssey.Domain.Hosts.Host[]> Handle(SearchCommand request, CancellationToken cancellationToken)
    {
        NpgsqlTsQuery tsQuery = EF.Functions.PlainToTsQuery("english", request.q);

        return await _db.Hosts
            .AsNoTracking()
            .Where(h => h.SearchVector.Matches(tsQuery))
            .ToArrayAsync(cancellationToken);
    }
}
