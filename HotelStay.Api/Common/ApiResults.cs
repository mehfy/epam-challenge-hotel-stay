using HotelStay.Api.Dtos;

namespace HotelStay.Api.Common;

public static class ApiResults
{
    public static IResult ValidationError(string message, object? details = null) =>
        Results.Json(new ErrorResponse("ValidationError", message, details), statusCode: StatusCodes.Status400BadRequest);

    public static IResult UnprocessableEntity(string message, object? details = null) =>
        Results.Json(new ErrorResponse("UnprocessableEntity", message, details), statusCode: StatusCodes.Status422UnprocessableEntity);

    public static IResult NotFound(string message, object? details = null) =>
        Results.Json(new ErrorResponse("NotFound", message, details), statusCode: StatusCodes.Status404NotFound);
}
