using MediatR;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Features.Orders.Commands;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Application.Features.Orders.Handlers;

public class CreateOrderCommandHandler
    : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;

    public CreateOrderCommandHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
    }

    public async Task<Guid> Handle(
        CreateOrderCommand request,
        CancellationToken cancellationToken)
    {
        var order = new Order(request.UserId);

        foreach (var item in request.Items)
        {
            var product = await _productRepository
                .GetByIdAsync(item.ProductId, cancellationToken);

            if (product is null)
                throw new NotFoundException(nameof(Product), item.ProductId);

            // Reserve lanza InsufficientStockException si no hay stock
            // → GlobalExceptionHandler → 422 Unprocessable Entity
            product.Reserve(item.Quantity);

            order.AddItem(product, item.Quantity);

            await _productRepository.UpdateAsync(product, cancellationToken);
        }

        await _orderRepository.AddAsync(order, cancellationToken);

        return order.Id;
    }
}
