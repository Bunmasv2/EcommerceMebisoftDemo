using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Common.Interfaces;

public interface IJwtProvider
{
    string GenerateToken(User user);
}
