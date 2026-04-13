using MediatR;
using Ecommerce.Application.Features.Auth.DTOs;

namespace Ecommerce.Application.Features.Auth.Commands;

public record LoginUserCommand(string Email, string Password) : IRequest<AuthResponse>;
