using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BlumbitMktC.Configs;
using BlumbitMktC.Dto;
using BlumbitMktC.Entities;
using BlumbitMktC.Exceptions;
using BlumbitMktC.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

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

    public async Task<AuthUserDto> GetCurrentUserAsync(string email)
    {
        var usuario = await _usuarioRepository.GetUsuarioByEmailWithPermisos(email);
        
        var roles = usuario.UsuarioRoles.Where(ur=>ur.IsActive)
        .Select(ur=>ur.Rol).ToList();

        var permisos = roles.SelectMany(r=>r.Permisos).Select(p=>p.Subject+":"+p.Action)
        .ToList();

        var rolesNames = roles.Select(r=>r.Nombre).ToList();
        
        return new AuthUserDto(usuario.Email, rolesNames, permisos);
    }

    private AuthResponseDto BuildAuthResponse(Usuarios usuario)
    {
        var roles = usuario.UsuarioRoles.Where(ur=>ur.IsActive)
        .Select(ur=>ur.Rol).ToList();

        var permisos = roles.SelectMany(r=>r.Permisos).Select(p=>p.Subject+":"+p.Action)
        .ToList();

        var rolesNames = roles.Select(r=>r.Nombre).ToList();

        var userDto = new AuthUserDto(usuario.Email, rolesNames, permisos);

        var expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Name),
            new(ClaimTypes.Email, usuario.Email)
        };

        foreach(var role in rolesNames)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        foreach(var permiso in permisos)
        {
            claims.Add(new Claim("permiso", permiso));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expiration,
            signingCredentials: credentials
        );
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return new AuthResponseDto(tokenString, expiration.ToString(), userDto);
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
