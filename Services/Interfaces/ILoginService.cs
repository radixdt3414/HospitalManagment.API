using HospitalManagment.API.DTOs;

namespace HospitalManagment.API.Services.Interfaces
{
    public interface ILoginService
    {
        Task<LoginResponseDto> LoginHandler(LoginRequestDto request);
    }
}
