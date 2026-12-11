using System;
using BlumbitMktC.Dto;

namespace BlumbitMktC.Services;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginRequestDto requestDto);
    Task<AuthUserDto> GetCurrentUserAsync(string email);
}
