using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Api.Services;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Google.Apis.Auth;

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

    [HttpPost("google")]
    public async Task<IActionResult> LoginGoogle(
        [FromBody] GoogleLoginDto dto)
    {
        var clientId = HttpContext.RequestServices
            .GetRequiredService<IConfiguration>()["Google:ClientId"];

        if (string.IsNullOrWhiteSpace(clientId) ||
            string.IsNullOrWhiteSpace(dto.Credential))
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { mensaje = "La configuración de Google está incompleta." });
        }

        GoogleJsonWebSignature.Payload payload;

        try
        {
            payload = await GoogleJsonWebSignature.ValidateAsync(
                dto.Credential,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { clientId }
                });
        }
        catch
        {
            return Unauthorized(new
            {
                mensaje = "La credencial de Google no es válida."
            });
        }

        if (string.IsNullOrWhiteSpace(payload.Subject) ||
            string.IsNullOrWhiteSpace(payload.Email) ||
            !payload.EmailVerified)
        {
            return Unauthorized(new
            {
                mensaje = "Google no confirmó una cuenta válida."
            });
        }

        const string proveedor = "Google";

        var usuario = await _userManager.FindByLoginAsync(
            proveedor,
            payload.Subject);

        if (usuario == null)
        {
            var usuarioConCorreo =
                await _userManager.FindByEmailAsync(payload.Email);

            if (usuarioConCorreo != null)
            {
                return Conflict(new
                {
                    mensaje = "Ya existe una cuenta con ese correo. "
                        + "Inicia sesión con tu método habitual antes "
                        + "de vincular Google."
                });
            }

            usuario = new ApplicationUser
            {
                UserName = payload.Email,
                Email = payload.Email,
                EmailConfirmed = true,
                NombreCompleto = payload.Name ?? payload.Email,
                Activo = true
            };

            var creado = await _userManager.CreateAsync(usuario);

            if (!creado.Succeeded)
            {
                return BadRequest(new
                {
                    mensaje = "No se pudo crear el usuario.",
                    errores = creado.Errors.Select(e => e.Description)
                });
            }

            var rolAgregado = await _userManager.AddToRoleAsync(
                usuario,
                "Cliente");

            if (!rolAgregado.Succeeded)
            {
                await _userManager.DeleteAsync(usuario);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        mensaje = "No se pudo asignar el rol Cliente."
                    });
            }

            var loginAgregado = await _userManager.AddLoginAsync(
                usuario,
                new UserLoginInfo(
                    proveedor,
                    payload.Subject,
                    proveedor));

            if (!loginAgregado.Succeeded)
            {
                await _userManager.DeleteAsync(usuario);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        mensaje = "No se pudo vincular la cuenta de Google."
                    });
            }
        }

        if (!usuario.Activo)
        {
            return Unauthorized(new
            {
                mensaje = "La cuenta está desactivada."
            });
        }

        var roles = await _userManager.GetRolesAsync(usuario);

        var (token, expira) = _jwtService.GenerarToken(
            usuario,
            roles);

        return Ok(new
        {
            mensaje = "Inicio de sesión con Google correcto.",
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
