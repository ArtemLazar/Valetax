using FxNet.Test.Application.Models.Partner;

namespace FxNet.Test.Application.Interfaces.Auth;

public interface IJwtService
{
    string GenerateToken(RememberMeRequest query);
}