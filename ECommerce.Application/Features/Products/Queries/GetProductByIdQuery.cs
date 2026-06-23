using MediatR;
using ECommerce.Application.Features.Products.DTOs;

namespace ECommerce.Application.Features.Products.Queries;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;
