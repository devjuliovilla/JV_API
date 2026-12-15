using Application.Features.Products.Delete;
using Mediator;
using WebApi.Constants;
using WebApi.Endpoints.Abstractions;

namespace WebApi.Endpoints.Products;

public sealed class DeleteProductEndpoint : ProductsEndpoint
{
    public override void Map(RouteGroupBuilder group)
    {
        group.MapDelete(ProductRoutes.ById, async (long id, 
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            await mediator.Send(new DeleteProductCommand(id), cancellationToken);
            return Results.NoContent();
        })
        .RequireAuthorization()
        .WithName(EndpointNames.DeleteProduct)
        .WithDescription(EndpointDescriptions.DeleteProduct);
    }
}
