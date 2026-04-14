namespace Ecommerce.WebAPI.Common.Exceptions;

public class ErrorException : Exception
{
    public int StatusCode { get; set; } = 500;
    public string ErrorMessage { get; set; }
    public string ErrorCode { get; set; }

    public ErrorException(string message)
    {
        ErrorMessage = message;
        ErrorCode = "INTERNAL_SERVER_ERROR";
    }

    public ErrorException(int statusCode, string message, string errorCode = "ERROR")
    {
        StatusCode = statusCode;
        ErrorMessage = message;
        ErrorCode = errorCode;
    }
}