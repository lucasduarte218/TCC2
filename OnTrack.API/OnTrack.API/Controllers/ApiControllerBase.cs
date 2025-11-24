using Microsoft.AspNetCore.Mvc;
using OnTrack.API.Entities;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Queries;

namespace OnTrack.API.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected virtual IActionResult HandleResult(Result result, string? successCustomMessage = null)
    {
        return result.IsSuccess
            ? Ok(new ApiResponse
            {
                Message = successCustomMessage ?? result.Message,
                Success = true
            })
            : HandleError(result);
    }

    protected virtual IActionResult HandleResult<T>(Result<T> result, string? sucessCustomMessage = null)
    {
        if (result.IsSuccess)
        {
            ApiResponse apiResponse = new ApiResponseWithResult<T>
            {
                Success = true,
                Message = sucessCustomMessage ?? result.Message,
                Data = result.Data!
            };
            return Ok(apiResponse);
        }
        else
        {
            return HandleError(result);
        }
    }

    protected virtual IActionResult HandleResult<TType>(Result<GetItemsQueryResultDTO<TType>> result, string? sucessCustomMessage = null)
    {
        ApiResponse apiResponse;

        if (result.IsSuccess)
        {
            apiResponse = new ApiCollectionResponse<TType>
            {
                Success = true,
                Message = sucessCustomMessage ?? result.Message,
                Data = result.Data!.Results,
                Limit = result.Data.Limit,
                Offset = result.Data.Offset,
                TotalItems = result.Data.TotalItems,
            };
            return Ok(apiResponse);
        }
        else
        {
            return HandleError(result);
        }
    }

    protected virtual IActionResult HandleError(Result result, string? customMessage = null)
    {
        ApiResponse apiResponse = new()
        {
            Message = customMessage ?? result.Message,
            Success = result.IsSuccess,
        };

        return result.ErrorType switch
        {
            ResultErrorType.NotFound => NotFound(apiResponse),
            ResultErrorType.Unauthorized => Unauthorized(apiResponse),
            ResultErrorType.BusinessError => BadRequest(apiResponse),
            ResultErrorType.ValidationError => BadRequest(apiResponse),
            _ => StatusCode(StatusCodes.Status500InternalServerError, apiResponse)
        };
    }

    
    protected virtual IActionResult Ok<T>(string message, T data)
    {
        return base.Ok(new ApiResponseWithResult<T>()
        {
            Message = message,
            Data = data,
            Success = true
        });
    }

    protected virtual IActionResult BadRequest(string message, string? reason = null)
    {
        return base.BadRequest(new ApiResponse
        {
            Message = message,
            Success = false,
            Reason = reason
        });
    }

    private static ApiResponse ApiResponse(string message, bool success, string? reason = null)
    {
        return new ApiResponse
        {
            Message = message,
            Success = success,
            Reason = reason
        };
    }
}