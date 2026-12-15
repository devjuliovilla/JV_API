using Mediator;
using Application.Features.Auth.Refresh;

namespace Application.Features.Auth.Refresh;

public record RefreshTokenCommand(string Token) : ICommand<RefreshTokenResponse>;
