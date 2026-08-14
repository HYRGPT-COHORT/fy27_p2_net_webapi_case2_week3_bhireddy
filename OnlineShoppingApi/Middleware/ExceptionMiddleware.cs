using System.Text.Json;
using OnlineShoppingApi.Exceptions;

namespace OnlineShoppingApi.Middleware;

public sealed class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (BadRequestException exception)
        {
            await WriteResponseAsync(
                context,
                StatusCodes.Status400BadRequest,
                exception.Message);
        }
        catch (ConflictException exception)
        {
            await WriteResponseAsync(
                context,
                StatusCodes.Status409Conflict,
                exception.Message);
        }
        catch (UserNotFoundException exception)
        {
            await WriteResponseAsync(
                context,
                StatusCodes.Status404NotFound,
                exception.Message);
        }
        catch (ProductNotFoundException exception)
        {
            await WriteResponseAsync(
                context,
                StatusCodes.Status404NotFound,
                exception.Message);
        }
        catch (CartNotFoundException exception)
        {
            await WriteResponseAsync(
                context,
                StatusCodes.Status404NotFound,
                exception.Message);
        }
        catch (OrderNotFoundException exception)
        {
            await WriteResponseAsync(
                context,
                StatusCodes.Status404NotFound,
                exception.Message);
        }
        catch (Exception)
        {
            await WriteResponseAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred.");
        }
    }

    private static async Task WriteResponseAsync(
        HttpContext context,
        int statusCode,
        string message)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = new
        {
            message
        };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response));
    }
}