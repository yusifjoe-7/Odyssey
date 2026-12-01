using MediatR;
using Microsoft.AspNetCore.Http;

namespace Odyssey.Application.Users.Admins.AddHostRequest;

public record AddHostRequestCommand(
    string OwnerUserName,
    string Description,
    decimal PricePerNight,
    int PropertyArea,
    IFormFile MainImageKey,
    List<IFormFile> HostImages
) : IRequest;
