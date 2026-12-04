using Microsoft.EntityFrameworkCore;
using NpgsqlTypes;
using HostEntity = Odyssey.Domain.Hosts.Host;

namespace Odyssey.Application.Common.Extentions;

public static class HostQueryExtensions
{
    public static IQueryable<HostEntity> Search(this IQueryable<HostEntity> query, string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return query;

        return query.Where(h =>
            EF.Property<NpgsqlTsVector>(h, "SearchVector")
                .Matches(EF.Functions.PlainToTsQuery("english", searchTerm)));
    }
}