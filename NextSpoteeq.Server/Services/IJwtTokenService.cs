using NextSpoteeq.Data.Entities;

namespace NextSpoteeq.Server.Services;

public interface IJwtTokenService
{
    string CreateToken(User user);
}
