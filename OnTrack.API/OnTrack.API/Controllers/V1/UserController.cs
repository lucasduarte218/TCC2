using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnTrack.API.Entities;
using OnTrack.API.Entities.Users;
using OnTrack.API.Entities.Users.Requests;
using OnTrack.API.Entities.Users.Responses;
using OnTrack.API.Extensions;
using OnTrack.API.Mappers;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Queries;
using OnTrack.Application.Entities.Users;
using OnTrack.Application.Interfaces.Services;
using OnTrack.Application.Interfaces.UseCases.Users;
using OnTrack.Domain.Utils;

namespace OnTrack.API.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class UsersController(ILogger<UsersController> logger, IUsersService userService, IMapper mapper) : ApiControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseWithResult<CreateUserResponse>), StatusCodes.Status201Created, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [Authorize]
    public async Task<IActionResult> Create([FromServices] ICreateUserUseCase useCase,
                                            [FromBody] CreateUserRequest request,
                                            CancellationToken cancellationToken)
    {
        CreateUserDTO dto = mapper.Map<CreateUserDTO>(request);

        Result<CreateUserResponse> result = await useCase.ExecuteAsync(dto, cancellationToken)
                                                         .MapResultTo(mapper.Map<CreateUserResponse>);

        return HandleResult(result);
    }

    [HttpPatch("{username}")]
    [ProducesResponseType(typeof(ApiResponseWithResult<UpdateUserResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [Authorize]
    public async Task<IActionResult> Update([FromRoute] string username, [FromBody] UpdateUserRequest updateUserRequest, CancellationToken cancellationToken)
    {
        try
        {
            UpdateUserDTO dto = updateUserRequest.ToDTO();

            UpdateUserResultDTO result = await userService.UpdateAsync(username, dto, cancellationToken);

            UpdateUserResponse response = result.ToResponse();

            return Ok("Usuário atualizado com sucesso", response);
        }
        catch (Exception ex)
        {
            logger?.LogError(ex, message: "erro generico");
            throw;
        }
    }

    [HttpGet("{username}")]
    [ProducesResponseType(typeof(ApiResponseWithResult<GetUserResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [Authorize]
    public async Task<IActionResult> Get([FromRoute] string username, CancellationToken cancellationToken)
    {
        GetUserResultDTO result = await userService.GetAsync(username, cancellationToken);

        GetUserResponse response = result.ToResponse();

        return Ok("Usuário encontrado com sucesso", response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiCollectionResponse<GetUserResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [Authorize]
    public async Task<IActionResult> GetUsersAsync([FromQuery] GetUsersRequest getUsersRequest, CancellationToken cancellationToken)
    {
        QueryUsersDTO getUsersDTO = getUsersRequest.ToDTO();

        GetItemsQueryResultDTO<GetUserResultDTO> result = await userService.QueryAsync(getUsersDTO, cancellationToken);

        ApiCollectionResponse<GetUserResponse> response = result.ToResponse(UserMapper.ToResponse, "Usuários obtidos com sucesso");

        return Ok(response);
    }

    [HttpDelete("{username}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [Authorize]
    public async Task<IActionResult> DeleteAsync(string username, CancellationToken cancellationToken)
    {
        await userService.DeleteAsync(username, cancellationToken);

        return Ok(new ApiResponse
        {
            Message = "Usuário deletado com sucesso",
            Success = true,
        });
    }

    [HttpPost("activate")]
    [ProducesResponseType(typeof(ApiResponseWithResult<ActivateUserResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [AllowAnonymous]
    public async Task<IActionResult> Active([FromServices] IActivateUserUseCase useCase,
                                           [FromBody] ActivateUserRequest request,
                                           CancellationToken cancellationToken)
    {
        ActivateUserDTO dto = mapper.Map<ActivateUserDTO>(request);

        Result<ActivateUserResponse> result = await useCase.ExecuteAsync(dto, cancellationToken)
                                                           .MapResultTo(mapper.Map<ActivateUserResponse>);

        return HandleResult(result);
    }

    [HttpPost("reset-password")]
    [ProducesResponseType(typeof(ApiResponseWithResult<ResetPasswordResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromServices] IResetPasswordUseCase useCase,
                                                   [FromBody] ResetPasswordRequest request,
                                                   CancellationToken cancellationToken)
    {
        ResetPasswordDTO dto = mapper.Map<ResetPasswordDTO>(request);

        Result<ResetPasswordResultDTO> result = await useCase.ExecuteAsync(dto, cancellationToken)
                                                             .MapResultTo(mapper.Map<ResetPasswordResultDTO>);

        return HandleResult(result);
    }

    [HttpPost("request-reset-password")]
    [ProducesResponseType(typeof(ApiResponseWithResult<RequestPasswordResetResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [AllowAnonymous]
    public async Task<IActionResult> RequestPasswordReset([FromServices] IRequestPasswordResetUseCase useCase,
                                                          [FromBody] RequestPasswordResetRequest request,
                                                          CancellationToken cancellationToken)
    {
        RequestPasswordResetDTO dto = mapper.Map<RequestPasswordResetDTO>(request);

        Result<RequestPasswordResetResponse> result = await useCase.ExecuteAsync(dto, cancellationToken)
                                                                   .MapResultTo(mapper.Map<RequestPasswordResetResponse>);

        return HandleResult(result);
    }

    [HttpPost("checkUsernameAvailability")]
    [ProducesResponseType(typeof(ApiResponseWithResult<CheckUsernameAvailabilityResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [AllowAnonymous]
    public async Task<IActionResult> CheckUsernameAvailability([FromBody] CheckUsernameAvailabilityRequest checkUsernameAvailabilityRequest, CancellationToken cancellationToken)
    {
        // Convertendo a requisição para o DTO utilizado no serviço
        CheckUsernameAvailabilityDTO checkUsernameAvailabilityDTO = checkUsernameAvailabilityRequest.ToDTO();

        // Chamando o serviço
        CheckUsernameAvailabilityResultDTO result = await userService.CheckUsernameAvailability(checkUsernameAvailabilityDTO, cancellationToken);

        // Convertendo o resultado para a resposta da API
        CheckUsernameAvailabilityResponse response = result.ToResponse();

        return Ok("Verificação concluída com sucesso", response);
    }
}
