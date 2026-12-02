using MediatR;
using Microsoft.AspNetCore.Http;

namespace Odyssey.Application.Users.Owners.AddHostRequest;

public record AddHostRequestCommand(
    string OwnerUserName,
    string Description,
    decimal PricePerNight,
    int PropertyArea,
    string PropertyLocation,
    IFormFile MainImage,
    List<IFormFile> HostImages
) : IRequest;
