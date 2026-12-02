
namespace Odyssey.Application.Common.Auth;

public interface ITokenService
{
    string CreateAccessToken(Odyssey.Domain.Users.User user);
    string CreateRefreshToken();
}
