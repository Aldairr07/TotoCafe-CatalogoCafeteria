
using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Api.Services;
using CatalogoCafeteria.Shared.DTOs;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace CatalogoCafeteria.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtService _jwtService;
    private readonly IConfiguration _configuration;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        JwtService jwtService,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _configuration = configuration;
    }

    // REGISTRO DE USUARIOS
    [HttpPost("registro")]
    public async Task<IActionResult> Registro(
        [FromBody] RegistroDto dto)
    {
        var email = dto.Email.Trim();

        var usuarioExistente =
            await _userManager.FindByEmailAsync(email);

        if (usuarioExistente != null)
        {
            return BadRequest(new
            {
                mensaje = "Ya existe un usuario registrado con este correo."
            });
        }

        var usuario = new ApplicationUser
        {
            UserName = email,
            Email = email,
            NombreCompleto = dto.NombreCompleto.Trim(),
            EmailConfirmed = false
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
                errores = resultado.Errors.Select(e => e.Description)
            });
        }

        var resultadoRol =
            await _userManager.AddToRoleAsync(
                usuario,
                "Cliente");

        if (!resultadoRol.Succeeded)
        {
            await _userManager.DeleteAsync(usuario);

            return BadRequest(new
            {
                mensaje = "No se pudo asignar el rol Cliente.",
                errores = resultadoRol.Errors.Select(e => e.Description)
            });
        }

        return Ok(new
        {
            mensaje = "Usuario registrado correctamente."
        });
    }

    // INICIO DE SESIÓN CON CORREO Y CONTRASEÑA
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginDto dto)
    {
        var usuario =
            await _userManager.FindByEmailAsync(dto.Email.Trim());

        if (usuario == null)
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

        if (!usuario.Activo)
        {
            return Unauthorized(new
            {
                mensaje = "La cuenta se encuentra desactivada."
            });
        }

        var roles =
            await _userManager.GetRolesAsync(usuario);

        var resultado =
            _jwtService.GenerarToken(usuario, roles);

        return Ok(new
        {
            Token = resultado.Token,
            Expira = resultado.Expira,
            Mensaje = "Inicio de sesión correcto."
        });
    }

    // INICIO DE SESIÓN CON GOOGLE
    [HttpPost("google")]
    public async Task<IActionResult> Google(
        [FromBody] GoogleLoginDto dto)
    {
        var clientId =
            _configuration["Google:ClientId"];

        if (string.IsNullOrWhiteSpace(clientId))
        {
            return StatusCode(500, new
            {
                mensaje = "No está configurado el ClientId de Google."
            });
        }

        GoogleJsonWebSignature.Payload payload;

        try
        {
            var settings =
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { clientId }
                };

            payload =
                await GoogleJsonWebSignature.ValidateAsync(
                    dto.Credential,
                    settings);
        }
        catch (InvalidJwtException)
        {
            return Unauthorized(new
            {
                mensaje = "La credencial de Google no es válida."
            });
        }

        if (string.IsNullOrWhiteSpace(payload.Email) ||
            !payload.EmailVerified)
        {
            return Unauthorized(new
            {
                mensaje = "No se pudo verificar el correo de Google."
            });
        }

        var usuario =
            await _userManager.FindByEmailAsync(payload.Email);

        if (usuario == null)
        {
            usuario = new ApplicationUser
            {
                UserName = payload.Email,
                Email = payload.Email,
                NombreCompleto = payload.Name ?? payload.Email,
                EmailConfirmed = true
            };

            var crearUsuario =
                await _userManager.CreateAsync(usuario);

            if (!crearUsuario.Succeeded)
            {
                return BadRequest(new
                {
                    mensaje = "No se pudo crear la cuenta de Google.",
                    errores = crearUsuario.Errors.Select(e => e.Description)
                });
            }

            var asignarRol =
                await _userManager.AddToRoleAsync(
                    usuario,
                    "Cliente");

            if (!asignarRol.Succeeded)
            {
                await _userManager.DeleteAsync(usuario);

                return BadRequest(new
                {
                    mensaje = "No se pudo asignar el rol Cliente."
                });
            }
        }
        else if (!usuario.EmailConfirmed)
        {
            usuario.EmailConfirmed = true;

            var actualizar =
                await _userManager.UpdateAsync(usuario);

            if (!actualizar.Succeeded)
            {
                return BadRequest(new
                {
                    mensaje = "No se pudo verificar el correo."
                });
            }
        }

        if (!usuario.Activo)
        {
            return Unauthorized(new
            {
                mensaje = "La cuenta se encuentra desactivada."
            });
        }

        var roles =
            await _userManager.GetRolesAsync(usuario);

        var resultado =
            _jwtService.GenerarToken(usuario, roles);

        return Ok(new
        {
            Token = resultado.Token,
            Expira = resultado.Expira,
            Mensaje = "Inicio de sesión con Google correcto."
        });
    }
}

// DTO para recibir la credencial de Google
public class GoogleLoginDto
{
    [Required(ErrorMessage = "La credencial de Google es obligatoria.")]
    public string Credential { get; set; } = string.Empty;
}

