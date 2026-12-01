using Microsoft.AspNetCore.Http;

namespace Odyssey.Application.DOTs;

public class AddHostRequestRequest
{
    public string OwnerUserName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal PricePerNight { get; set; }

    public int PropertyArea { get; set; }

    public IFormFile? MainImage { get; set; }

    public List<IFormFile> HostImages { get; set; } = new();
}
