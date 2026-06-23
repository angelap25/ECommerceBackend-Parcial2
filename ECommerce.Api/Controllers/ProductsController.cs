using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Application.Features.Products.Commands;
using ECommerce.Application.Features.Products.Queries;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
        => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllProductsQuery(), ct);
        return Ok(result);
    }

    /// <summary>Obtiene un producto por ID.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetProductByIdQuery(id), ct);
        return Ok(result);
    }

    /// <summary>Crea un nuevo producto. Requiere rol Admin.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateProductCommand command,
        CancellationToken ct)
    {
        var id = await _mediator.Send(command, ct);
        // 201 Created con Location header apuntando al recurso
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    /// <summary>Actualiza un producto existente. Requiere rol Admin.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateProductCommand command,
        CancellationToken ct)
    {
        if (id != command.Id)
            return BadRequest(new { Message = "El id de la ruta debe coincidir con el id del cuerpo." });

        await _mediator.Send(command, ct);
        return NoContent();
    }

    /// <summary>Elimina un producto existente. Requiere rol Admin.</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteProductCommand(id), ct);
        return NoContent();
    }
}
