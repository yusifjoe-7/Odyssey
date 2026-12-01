using MediatR;

namespace Odyssey.Application.Search.NormalSearch;

public record SearchCommand(string q) : IRequest<Odyssey.Domain.Hosts.Host[]>;
