using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Api.Services;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoCafeteria.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtService _jwtService;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        JwtService jwtService)
    {
        _userManager = userManager;
        _jwtService = jwtService;
    }

    [HttpPost("registro")]
    public async Task<IActionResult> Registro(
        RegistroDto dto)
    {
        var usuarioExistente =
            await _userManager.FindByEmailAsync(dto.Email);

        if (usuarioExistente != null)
        {
            return Conflict(new
            {
                mensaje = "Ya existe un usuario registrado con este correo."
            });
        }

        var usuario = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            NombreCompleto = dto.NombreCompleto,
            EmailConfirmed = false,
            Activo = true
        };

        var resultado =
            await _userManager.CreateAsync(
                usuario,
                dto.Password);

        if (!resultado.Succeeded)
        {
            return BadRequest(new
            {
                mensaje = "No se pudo registrar el usuario.",
                errores = resultado.Errors.Select(
                    e => e.Description)
            });
        }

        var resultadoRol =
            await _userManager.AddToRoleAsync(
                usuario,
                "Cliente");

        if (!resultadoRol.Succeeded)
        {
            await _userManager.DeleteAsync(usuario);

            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new
                {
                    mensaje = "No se pudo asignar el rol Cliente.",
                    errores = resultadoRol.Errors.Select(
                        e => e.Description)
                });
        }

        return StatusCode(
            StatusCodes.Status201Created,
            new
            {
                mensaje = "Cliente registrado correctamente.",
                usuario.Id,
                usuario.NombreCompleto,
                usuario.Email,
                rol = "Cliente"
            });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginDto dto)
    {
        var usuario =
            await _userManager.FindByEmailAsync(dto.Email);

        if (usuario == null)
        {
            return Unauthorized(new
            {
                mensaje = "Correo o contraseña incorrectos."
            });
        }

        if (!usuario.Activo)
        {
            return Unauthorized(new
            {
                mensaje = "Correo o contraseña incorrectos."
            });
        }

        var passwordCorrecto =
            await _userManager.CheckPasswordAsync(
                usuario,
                dto.Password);

        if (!passwordCorrecto)
        {
            return Unauthorized(new
            {
                mensaje = "Correo o contraseña incorrectos."
            });
        }

        var roles =
            await _userManager.GetRolesAsync(usuario);

        var (token, expira) =
            _jwtService.GenerarToken(
                usuario,
                roles);

        return Ok(new
        {
            mensaje = "Inicio de sesión correcto.",
            token,
            expira,
            usuario = new
            {
                usuario.Id,
                usuario.NombreCompleto,
                usuario.Email,
                roles
            }
        });
    }
}
