using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Queries;

namespace OnTrack.API.Extensions;

public static class ResultExtensions
{
    public static async Task<Result<TDestination>> MapResultTo<TSource, TDestination>(this Task<Result<TSource>> task, Func<TSource, TDestination> mapper)
    {
        Result<TSource> result = await task;
        return result.MapResultTo(mapper);
    }

    public static Result<TDestination> MapResultTo<TSource, TDestination>(this Result<TSource> result, Func<TSource, TDestination> mapper)
    {
        return result.IsSuccess
               ? Result<TDestination>.Success(result.Message, mapper(result.Data!))
               : Result<TDestination>.Failure(result.Message, result.ErrorType!.Value);
    }

    public static async Task<Result<GetItemsQueryResultDTO<TDestination>>> MapResultTo<TSource, TDestination>(this Task<Result<GetItemsQueryResultDTO<TSource>>> task, Func<TSource, TDestination> mapper)
    {
        Result<GetItemsQueryResultDTO<TSource>> result = await task;

        return result.MapResultTo(mapper);
    }

    public static Result<GetItemsQueryResultDTO<TDestination>> MapResultTo<TSource, TDestination>(this Result<GetItemsQueryResultDTO<TSource>> result,
                                                                                                  Func<TSource, TDestination> mapper)
    {
        if (result.IsSuccess)
        {
            GetItemsQueryResultDTO<TDestination> mappedData = new()
            {
                Limit = result.Data!.Limit,
                Offset = result.Data.Offset,
                TotalItems = result.Data.TotalItems,
                Results = [.. result.Data!.Results.Select(x => mapper(x))],
            };

            return Result<GetItemsQueryResultDTO<TDestination>>.Success(result.Message, mappedData);
        }

        return Result<GetItemsQueryResultDTO<TDestination>>.Failure(result.Message, result.ErrorType!.Value);
    }
}
