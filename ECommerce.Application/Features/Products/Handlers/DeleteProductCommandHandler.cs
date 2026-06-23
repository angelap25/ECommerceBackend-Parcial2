using MediatR;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Features.Products.Commands;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Application.Features.Products.Handlers;

public class DeleteProductCommandHandler
    : IRequestHandler<DeleteProductCommand, Unit>
{
    private readonly IProductRepository _repository;

    public DeleteProductCommandHandler(IProductRepository repository)
        => _repository = repository;

    public async Task<Unit> Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (product is null)
            throw new NotFoundException(nameof(Product), request.Id);

        await _repository.DeleteAsync(request.Id, cancellationToken);
        return Unit.Value;
    }
}
