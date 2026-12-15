using Application.Features.Products.Common;
using Application.Features.Products.List;
using Mediator;
using WebApi.Constants;
using WebApi.Endpoints.Abstractions;

namespace WebApi.Endpoints.Products;

public sealed class GetProductsEndpoint : ProductsEndpoint
{
    public override void Map(RouteGroupBuilder group)
    {
        group.MapGet(ProductRoutes.Root, async ([AsParameters] GetProductsQuery query, 
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(query, cancellationToken);
            return Results.Ok(result);
        })
        .AllowAnonymous()
        .WithName(EndpointNames.GetProducts)
        .WithDescription(EndpointDescriptions.GetProducts);
    }
}
