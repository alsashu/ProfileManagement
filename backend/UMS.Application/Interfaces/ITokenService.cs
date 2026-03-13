using UMS.Domain.Entities;

namespace UMS.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}
