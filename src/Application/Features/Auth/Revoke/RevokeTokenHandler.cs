using Application.Abstractions.Persistence;
using Application.Exceptions;
using Microsoft.EntityFrameworkCore;
using Mediator;

namespace Application.Features.Auth.Revoke;

public class RevokeTokenHandler(IAppDbContext db) : ICommandHandler<RevokeTokenCommand>
{
    public async ValueTask<Unit> Handle(RevokeTokenCommand request, CancellationToken cancellationToken)
    {
        var storedToken = await db.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == request.Token, cancellationToken)
            ?? throw new NotFoundException("Refresh token not found");

        storedToken.IsRevoked = true;
        storedToken.RevokedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
