using TFC.Domain.Users;

namespace TFC.Application.Abstractions.Authentication;

public interface IJwtProvider
{

    Task<string> Generate(User user);

}