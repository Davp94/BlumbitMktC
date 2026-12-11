using System;
using BlumbitMktC.Configs;
using BlumbitMktC.Dto;
using BlumbitMktC.Entities;
using BlumbitMktC.Exceptions;
using BlumbitMktC.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;

namespace BlumbitMktC.Services;

public class AuthService(
    IUsuarioRepository usuarioRepository,
    IOptions<JwtSetting> jwtOptions
) : IAuthService
{

    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;
    private readonly JwtSetting _jwtSettings = jwtOptions.Value;
    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto requestDto)
    {
        var usuario = await _usuarioRepository.GetUsuarioByEmailWithPermisos(requestDto.Email);
        if(usuario == null || !VerifyPassword(usuario.Password, requestDto.Password))
        {
            throw new UnauthorizedException("Credenciales inválidas");
        }

        return BuildAuthResponse(usuario);
    }

    public Task<AuthUserDto> GetCurrentUserAsync(string email)
    {
        throw new NotImplementedException();
    }

    private AuthResponseDto BuildAuthResponse(Usuarios usuario)
    {
        var token = "";
        return new AuthResponseDto(token, ExpiresAt, new AuthUserDto{});
    }

    private static bool VerifyPassword(string storedPassword, string reqPassword)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(reqPassword, storedPassword);
        }
        catch (Exception)
        {
            return false;
        }
    }


}
