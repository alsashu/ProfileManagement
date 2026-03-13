using UMS.Application.DTOs;

namespace UMS.Application.Interfaces;

public interface IUserAuthorizationService
{
    Task<UserAuthorizationResponse?> GetUserAuthorizationAsync(string appId, string emailId);
}
