using MediatR;

namespace Odyssey.Application.Search.NormalSearch;

public record SearchQuery(string q) : IRequest<Odyssey.Domain.Hosts.Host[]>;
