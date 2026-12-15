using Application.Features.Auth.Me;
using Mediator;
using WebApi.Constants;
using WebApi.Endpoints.Abstractions;

namespace WebApi.Endpoints.Auth;

public sealed class GetCurrentUserEndpoint : AuthEndpoint
{
    public override void Map(RouteGroupBuilder group)
    {
        group.MapGet(AuthRoutes.Me, async (IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetCurrentUserQuery(), cancellationToken);
            return Results.Ok(result);
        })
        .RequireAuthorization()
        .WithName(EndpointNames.GetCurrentUser)
        .WithDescription(EndpointDescriptions.GetCurrentUser);
    }
}
