using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Odyssey.Application.Common.Persistence.Interfaces;
using Odyssey.Application.Common.Storage;
using Odyssey.Domain.Common;
using Odyssey.Domain.Exceptions;
using Odyssey.Domain.Hosts;

namespace Odyssey.Application.Users.Owners.AddHostRequest;

public class AddHostRequestCommandHandler : IRequestHandler<AddHostRequestCommand>
{
    private const int MaxHostRequests = 5;

    private readonly IAddHostRequestDb _db;
    private readonly IOwnerDb _ownerDb;
    private readonly IUploadFileStorage _uploadFileStorage;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AddHostRequestCommandHandler(
        IAddHostRequestDb db,
        IOwnerDb ownerDb,
        IUploadFileStorage uploadFileStorage,
        IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _ownerDb = ownerDb;
        _uploadFileStorage = uploadFileStorage;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task Handle(AddHostRequestCommand request, CancellationToken cancellationToken)
    {
        // Owner user name comes from the auth claims, not the request.
        var ownerUserName = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Name);

        if (string.IsNullOrWhiteSpace(ownerUserName))
            throw new UnauthorizedAccessException("No user name in claims.");

        var owner = await _ownerDb.Owners
            .FirstOrDefaultAsync(o => o.UserName == ownerUserName, cancellationToken)
            ?? throw new NotFoundException($"Owner {ownerUserName} not found");

        // Check: only allowed while under 5.
        if (owner.RequestLimet >= MaxHostRequests)
            throw new OutOfHostRequestLimet($"Owner {owner.UserName} has reached the host request limit ({MaxHostRequests}).");

        // 1) Add the images first (MinIO). Main image is separate; the rest are HostImages.
        var mainImageKey = await _uploadFileStorage.UploadAsync(request.MainImage, cancellationToken);

        var hostImageKeys = request.HostImages.Count > 0
            ? await _uploadFileStorage.UploadManyAsync(request.HostImages, cancellationToken)
            : Enumerable.Empty<string>();

        // 2) Then the data itselfs.
        var addHostRequest = new Odyssey.Domain.Hosts.AddHostRequest
        {
            OwnerUserName = ownerUserName,
            Owner = owner,
            Description = request.Description,
            PricePerNight = request.PricePerNight,
            PropertyAreaSize = request.PropertyArea,
            MainImage = mainImageKey,
            Situation = AddRequestState.WAITING,
        };

        foreach (var imageKey in hostImageKeys)
            addHostRequest.HostImages.Add(new HostImages { ImageKey = imageKey });

        _db.AddHostRequests.Add(addHostRequest);

        // At the end, add one.
        owner.RequestLimet++;

        await _db.SaveChangesAsync(cancellationToken);
    }
}
