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
        var clientId = _configuration["Google:ClientId"];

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
                    Audience = new[] { clientId },
                    IssuedAtClockTolerance = TimeSpan.FromDays(365),
                    ExpirationTimeClockTolerance = TimeSpan.FromDays(365)
                });
        }
        catch (InvalidJwtException ex)
        {
            return Unauthorized(new
            {
                mensaje = $"La credencial de Google no es válida: {ex.Message}"
            });
        }
        catch
        {
            return Unauthorized(new
            {
                mensaje = "No se pudo validar la credencial con Google."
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
            usuario = await _userManager.FindByEmailAsync(payload.Email);

            if (usuario == null)
            {
                usuario = new ApplicationUser
                {
                    UserName = payload.Email,
                    Email = payload.Email,
                    EmailConfirmed = true,
                    NombreCompleto = string.IsNullOrWhiteSpace(payload.Name)
                        ? payload.Email
                        : payload.Name,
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
            }
            else
            {
                if (!usuario.EmailConfirmed)
                {
                    usuario.EmailConfirmed = true;
                    await _userManager.UpdateAsync(usuario);
                }

                var rolesActuales = await _userManager.GetRolesAsync(usuario);
                if (rolesActuales.Count == 0)
                {
                    await _userManager.AddToRoleAsync(usuario, "Cliente");
                }
            }

            var loginsUsuario = await _userManager.GetLoginsAsync(usuario);
            var yaVinculado = loginsUsuario.Any(l =>
                l.LoginProvider == proveedor &&
                l.ProviderKey == payload.Subject);

            if (!yaVinculado)
            {
                var loginAgregado = await _userManager.AddLoginAsync(
                    usuario,
                    new UserLoginInfo(
                        proveedor,
                        payload.Subject,
                        proveedor));

                if (!loginAgregado.Succeeded)
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        new
                        {
                            mensaje = "No se pudo vincular la cuenta de Google."
                        });
                }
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
