using MediatR;
using Microsoft.EntityFrameworkCore;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Application.Common.Extentions;
namespace Odyssey.Application.Search.NormalSearch;

public class SearchQueryHandler : IRequestHandler<SearchQuery, Odyssey.Domain.Hosts.Host[]>
{
    private readonly IHostDb _db;

    public SearchQueryHandler(IHostDb db)
    {
        _db = db;
    }

    public async Task<Odyssey.Domain.Hosts.Host[]> Handle(SearchQuery request, CancellationToken cancellationToken)
    {

        return await _db.Hosts
            .Search(request.q)
            .ToArrayAsync(cancellationToken);
    }
}
