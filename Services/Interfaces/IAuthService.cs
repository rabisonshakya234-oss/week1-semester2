using week1.DTOS.Request;
using week1.DTOS.Response;

namespace  week1.Services.Interfaces
{
    public interface IAuthService
    {
        public Task<LoginResponse> LoginAsync(LoginDTOs loginDTOs);
    }
}