using Application.Abstractions.Persistence;
using Application.Exceptions;
using Microsoft.EntityFrameworkCore;
using Mediator;
using Domain.Abstractions.Services;
using Domain.Settings;
using Application.Features.Auth.Refresh;
using Microsoft.Extensions.Options;

namespace Application.Features.Auth.Refresh;

public class RefreshTokenHandler(IAppDbContext db, IJwtService jwtService, IOptions<JwtOptions> jwtOptions) : ICommandHandler<RefreshTokenCommand, RefreshTokenResponse>
{
    public async ValueTask<RefreshTokenResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var storedToken = await db.RefreshTokens
            .Include(rt => rt.User)
            .ThenInclude(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(rt => rt.Token == request.Token, cancellationToken)
            ?? throw new UnauthorizedException("Invalid refresh token");

        if (!storedToken.IsActive)
            throw new UnauthorizedException("Refresh token is expired or revoked");

        storedToken.IsRevoked = true;
        storedToken.RevokedAt = DateTimeOffset.UtcNow;

        var user = storedToken.User;
        var roles = user.UserRoles.Select(ur => ur.Role.Name);
        var (newToken, expiresAt) = jwtService.GenerateAccessToken(user, roles);

        var newRefreshToken = new Domain.Entities.RefreshToken
        {
            UserId = user.Id,
            Token = jwtService.GenerateRefreshToken(),
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(Math.Max(1, jwtOptions.Value.RefreshTokenExpirationDays))
        };
        storedToken.ReplacedByToken = newRefreshToken.Token;

        db.RefreshTokens.Add(newRefreshToken);
        await db.SaveChangesAsync(cancellationToken);

        return new RefreshTokenResponse
        {
            Token = newToken,
            RefreshToken = newRefreshToken.Token,
            ExpiresAt = expiresAt
        };
    }
}
