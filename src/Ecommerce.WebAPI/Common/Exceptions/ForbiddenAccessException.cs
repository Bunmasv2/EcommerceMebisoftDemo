namespace Ecommerce.WebAPI.Common.Exceptions;

public class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException(string message) : base(message)
    {
    }

    public ForbiddenAccessException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public ForbiddenAccessException()
        : base("Bạn không có quyền truy cập resource này.")
    {
    }
}