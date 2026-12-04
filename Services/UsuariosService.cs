using System;
using BlumbitMktC.Dto;
using BlumbitMktC.Mappers;
using BlumbitMktC.Repository;

namespace BlumbitMktC.Services;

public class UsuariosService(IUsuarioRepository usuarioRepository) : IUsuariosService
{
    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;

    public async Task<IEnumerable<UsuarioDto>> GetAllUsuarios()
    {
        var usuarios = await _usuarioRepository.GetAllUsuarios();
        return usuarios.Select(u=>UsuariosMapper.ToResponseDto(u));
    }

    public async Task<UsuarioDto> GetUsuarioById(int id)
    {
        var usuario = await _usuarioRepository.GetUsuarioById(id);
        return UsuariosMapper.ToResponseDto(usuario);
    }

    public async Task<UsuarioDto> CreateUsuario(CreateUsuarioDto dto)
    {
        var usuario = UsuariosMapper.ToEntity(dto);
        var createdUsuario = await _usuarioRepository.CreateUsuario(usuario);
        return UsuariosMapper.ToResponseDto(createdUsuario);
    }

    public async Task<UsuarioDto> UpdateUsuario(int id, UpdateUsuarioDto dto)
    {
        var usuarioRetrieved = await _usuarioRepository.GetUsuarioById(id);
        if(usuarioRetrieved == null)
        {
            return null;
        }
        UsuariosMapper.ApplyUpdate(usuarioRetrieved, dto);
        var updated = await _usuarioRepository.UpdateUsuario(usuarioRetrieved);
        return UsuariosMapper.ToResponseDto(updated);
    }

    public async Task DeleteUsuario(int id)
    {
        var usuarioRetrieved = await _usuarioRepository.GetUsuarioById(id);
        if(usuarioRetrieved!= null)
        {
            await _usuarioRepository.DeleteUsuario(usuarioRetrieved);
        }
    }




}
