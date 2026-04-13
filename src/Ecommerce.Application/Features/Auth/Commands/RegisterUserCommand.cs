using MediatR;
using Ecommerce.Application.Features.Auth.DTOs;

namespace Ecommerce.Application.Features.Auth.Commands;

public record RegisterUserCommand(string Username, string Email, string Password) : IRequest<AuthResponse>;
