using Application.Features.Auth.Revoke;
using Mediator;
using WebApi.Constants;
using WebApi.Endpoints.Abstractions;

namespace WebApi.Endpoints.Auth;

public sealed class RevokeTokenEndpoint : AuthEndpoint
{
    public override void Map(RouteGroupBuilder group)
    {
        group.MapPost(AuthRoutes.Revoke, async (RevokeTokenRequest request, IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var command = new RevokeTokenCommand(request.RefreshToken);
            await mediator.Send(command, cancellationToken);
            return Results.NoContent();
        })
        .RequireAuthorization()
        .WithName(EndpointNames.RevokeToken)
        .WithDescription(EndpointDescriptions.RevokeToken);
    }
}
