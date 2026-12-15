using Mediator;
using Application.Features.Products.Common;

namespace Application.Features.Products.Get;

public record GetProductQuery(long Id) : IQuery<ProductResponse>;
