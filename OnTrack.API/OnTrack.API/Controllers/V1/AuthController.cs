using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnTrack.API.Entities;
using OnTrack.API.Entities.Auth;
using OnTrack.API.Mappers;
using OnTrack.Application.Entities.Auth;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Domain.Utils;

namespace OnTrack.API.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[AllowAnonymous]
public class AuthController(IAuthService authService) : ApiControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponseWithResult<AuthenticateResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> Login([FromBody] AuthenticateRequest authRequest, CancellationToken cancellationToken)
    {
        try
        {
            if (authRequest is null || string.IsNullOrWhiteSpace(authRequest.Username) || string.IsNullOrWhiteSpace(authRequest.Password))
            {
                return BadRequest("O campo 'Username' e 'Password' são obrigatórios");
            }

            AuthenticateDTO authenticateDTO = authRequest.ToDTO();

            AuthenticateResultDTO result = await authService.AuthenticateAsync(authenticateDTO, cancellationToken);

            AuthenticateResponse response = result.ToResponse();

            return Ok("Usuário autenticado com sucesso", response);
        }
        catch (UnauthorizedAccessException)
        {
            return BadRequest("Usuário ou senha incorretos. Verifique e tente novamente.");
        }
    }

    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(ApiResponseWithResult<AuthenticateResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> RefreshTokenAsync([FromBody] RefreshTokenRequest refreshTokenRequest, CancellationToken cancellationToken)
    {
        if (refreshTokenRequest is null || string.IsNullOrWhiteSpace(refreshTokenRequest.RefreshToken))
        {
            return BadRequest("O campo 'RefreshToken' é obrigatório");
        }

        RefreshTokenDTO refreshTokenDTO = refreshTokenRequest.ToDTO();

        try
        {
            AuthenticateResultDTO result = await authService.RefreshTokenAsync(refreshTokenDTO, cancellationToken);
            AuthenticateResponse response = result.ToResponse();

            return Ok("Usuário autenticado com sucesso", response);
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse
            {
                Message = "Token inválido",
                Success = false,
                Reason = ex.Message,
            });
        }
    }
}