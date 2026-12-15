using Application.Abstractions.Persistence;
using Application.Exceptions;
using Microsoft.EntityFrameworkCore;
using Mediator;
using Domain.Abstractions.Services;
using Application.Features.Auth.Me;

namespace Application.Features.Auth.Me;

public class GetCurrentUserHandler(IAppDbContext db, ICurrentUserService currentUser) : IQueryHandler<GetCurrentUserQuery, CurrentUserResponse>
{
    public async ValueTask<CurrentUserResponse> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException("Not authenticated");

        var user = await db.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new NotFoundException("User not found");

        return new CurrentUserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Roles = user.UserRoles.Select(ur => ur.Role.Name).ToList()
        };
    }
}
