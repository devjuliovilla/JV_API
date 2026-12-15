using Mediator;

namespace Application.Features.Products.Delete;

public record DeleteProductCommand(long Id) : ICommand;
