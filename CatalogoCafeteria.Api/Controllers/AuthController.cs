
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
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        JwtService jwtService,
        IConfiguration configuration,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _configuration = configuration;
        _logger = logger;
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
            _logger.LogWarning(
                "Intento de registro con correo ya existente: {Email}",
                email);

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
            _logger.LogWarning(
                "No se pudo registrar el usuario {Email}. Códigos: {Errores}",
                email,
                string.Join(", ", resultado.Errors.Select(e => e.Code)));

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
            _logger.LogError(
                "No se pudo asignar el rol Cliente al usuario {Email}. Se revierte el registro.",
                email);

            await _userManager.DeleteAsync(usuario);

            return BadRequest(new
            {
                mensaje = "No se pudo asignar el rol Cliente.",
                errores = resultadoRol.Errors.Select(e => e.Description)
            });
        }

        _logger.LogInformation("Usuario registrado correctamente: {Email}", email);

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
        var email = dto.Email.Trim();

        var usuario =
            await _userManager.FindByEmailAsync(email);

        if (usuario == null)
        {
            _logger.LogWarning(
                "Inicio de sesión fallido: usuario no encontrado para {Email}",
                email);

            return Unauthorized(new
            {
                mensaje = "Correo o contraseña incorrectos."
            });
        }

        if (await _userManager.IsLockedOutAsync(usuario))
        {
            _logger.LogWarning(
                "Intento de inicio de sesión en cuenta bloqueada para {Email}. Bloqueo hasta {LockoutEnd}",
                email,
                usuario.LockoutEnd);
        }

        var passwordCorrecto =
            await _userManager.CheckPasswordAsync(
                usuario,
                dto.Password);

        if (!passwordCorrecto)
        {
            _logger.LogWarning(
                "Inicio de sesión fallido: contraseña incorrecta para {Email}",
                email);

            return Unauthorized(new
            {
                mensaje = "Correo o contraseña incorrectos."
            });
        }

        if (!usuario.Activo)
        {
            _logger.LogWarning(
                "Inicio de sesión rechazado: cuenta desactivada para {Email}",
                email);

            return Unauthorized(new
            {
                mensaje = "La cuenta se encuentra desactivada."
            });
        }

        var roles =
            await _userManager.GetRolesAsync(usuario);

        var resultado =
            _jwtService.GenerarToken(usuario, roles);

        _logger.LogInformation("Inicio de sesión exitoso para {Email}", email);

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
            _logger.LogError("Error de configuración: Google:ClientId no está configurado.");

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
            _logger.LogWarning("Inicio de sesión con Google fallido: credencial inválida.");

            return Unauthorized(new
            {
                mensaje = "La credencial de Google no es válida."
            });
        }

        if (string.IsNullOrWhiteSpace(payload.Email) ||
            !payload.EmailVerified)
        {
            _logger.LogWarning("Inicio de sesión con Google fallido: correo ausente o no verificado.");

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
                _logger.LogError(
                    "No se pudo crear el usuario de Google {Email}. Códigos: {Errores}",
                    payload.Email,
                    string.Join(", ", crearUsuario.Errors.Select(e => e.Code)));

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
                _logger.LogError(
                    "No se pudo asignar el rol Cliente al usuario de Google {Email}. Se revierte la creación.",
                    payload.Email);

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
                _logger.LogError(
                    "No se pudo marcar como confirmado el correo del usuario {Email}.",
                    payload.Email);

                return BadRequest(new
                {
                    mensaje = "No se pudo verificar el correo."
                });
            }
        }

        if (await _userManager.IsLockedOutAsync(usuario))
        {
            _logger.LogWarning(
                "Intento de inicio de sesión con Google en cuenta bloqueada para {Email}. Bloqueo hasta {LockoutEnd}",
                payload.Email,
                usuario.LockoutEnd);
        }

        if (!usuario.Activo)
        {
            _logger.LogWarning(
                "Inicio de sesión con Google rechazado: cuenta desactivada para {Email}",
                payload.Email);

            return Unauthorized(new
            {
                mensaje = "La cuenta se encuentra desactivada."
            });
        }

        var roles =
            await _userManager.GetRolesAsync(usuario);

        var resultado =
            _jwtService.GenerarToken(usuario, roles);

        _logger.LogInformation("Inicio de sesión con Google exitoso para {Email}", payload.Email);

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

