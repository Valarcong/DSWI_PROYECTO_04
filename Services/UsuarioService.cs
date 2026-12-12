using Microsoft.AspNetCore.Identity;
using RGMotors.Models;
using RGMotors.Repositories;

namespace RGMotors.Services;

public class UsuarioService
{
    private readonly UsuarioRepository _repository;
    private readonly PasswordHasher<Usuario> _passwordHasher;

    public UsuarioService(UsuarioRepository repository)
    {
        _repository = repository;
        _passwordHasher = new PasswordHasher<Usuario>();
    }

    public async Task<Usuario?> AutenticarAsync(
        string correo, string password)
    {
        var usuario = await _repository
            .ObtenerPorCorreoAsync(correo.Trim());

        if (usuario == null)
            return null;

        var resultado = _passwordHasher.VerifyHashedPassword(
            usuario,
            usuario.PasswordHash,
            password);

        if (resultado == PasswordVerificationResult.Failed)
            return null;

        if (usuario.IdRolNavigation.Nombre != "Administrador" &&
            usuario.IdRolNavigation.Nombre != "Ventas")
            return null;

        return usuario;
    }
}