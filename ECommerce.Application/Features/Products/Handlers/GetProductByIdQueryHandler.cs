using MediatR;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Application.Features.Products.Queries;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Application.Features.Products.Handlers;

public class GetProductByIdQueryHandler
    : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    private readonly IProductRepository _repository;

    public GetProductByIdQueryHandler(IProductRepository repository)
        => _repository = repository;

    public async Task<ProductDto> Handle(
        GetProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(query.Id, cancellationToken);

        // El repositorio devuelve null — el Use Case lanza la excepción tipada
        if (product is null)
            throw new NotFoundException(nameof(Product), query.Id);

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock
        };
    }
}
