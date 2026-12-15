using Mediator;
using Application.Features.Auth.Revoke;

namespace Application.Features.Auth.Revoke;

public record RevokeTokenCommand(string Token) : ICommand;
