using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Features.Catalog.ProductAttributes.CreateProductAttribute;
using OnlineShop.Application.Features.Catalog.ProductAttributes.DeleteProductAttribute;
using OnlineShop.Application.Features.Catalog.ProductAttributes.GetProductAttributes;
using OnlineShop.Application.Features.Catalog.ProductAttributes.Options.CreateProductAttributeOption;
using OnlineShop.Application.Features.Catalog.ProductAttributes.Options.DeleteProductAttributeOption;
using OnlineShop.Application.Features.Catalog.ProductAttributes.Options.GetProductAttributeOptions;
using OnlineShop.Application.Features.Catalog.ProductAttributes.Options.UpdateProductAttributeOption;
using OnlineShop.Application.Features.Catalog.ProductAttributes.UpdateProductAttribute;

namespace OnlineShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductAttributesController : ControllerBase
{
    private readonly ISender _sender;

    public ProductAttributesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> CreateProductAttribute(CreateProductAttributeCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "ProductAttribute.DuplicateName")
                return Conflict(result.Error);

            return BadRequest(result.Error);
        }

        return CreatedAtAction(
            nameof(CreateProductAttribute),
            new { id = result.Value },
            new
            {
                Id = result.Value,
                Message = "Product attribute created successfully."
            });
    }

    [HttpGet]
    public async Task<IActionResult> GetProductAttributes(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetProductAttributesQuery(), cancellationToken);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok(result.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateProductAttribute(Guid id, UpdateProductAttributeCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id) return BadRequest("Route ID and command ID do not match.");

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "ProductAttribute.NotFound") return NotFound(result.Error);

            if (result.Error.Code == "ProductAttribute.Duplicate") return Conflict(result.Error);

            return BadRequest(result.Error);
        }

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteProductAttribute(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteProductAttributeCommand(id), cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "ProductAttribute.NotFound")
                return NotFound(result.Error);

            if (result.Error.Code == "ProductAttribute.InUse")
                return Conflict(result.Error);

            return BadRequest(result.Error);
        }

        return NoContent();
    }

    [HttpPost("options")]
    public async Task<IActionResult> CreateProductAttributeOption(CreateProductAttributeOptionCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "ProductAttribute.NotFound")
                return NotFound(result.Error);

            if (result.Error.Code == "ProductAttributeOption.Duplicate")
                return Conflict(result.Error);

            return BadRequest(result.Error);
        }

        return StatusCode(StatusCodes.Status201Created, new
        {
            id = result.Value
        });
    }

    [HttpGet("{id:guid}/options")]
    public async Task<IActionResult> GetProductAttributeOptions(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetProductAttributeOptionsQuery(id), cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "ProductAttribute.NotFound")
                return NotFound(result.Error);

            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpPut("options/{id:guid}")]
    public async Task<IActionResult> UpdateProductAttributeOption(Guid id, UpdateProductAttributeOptionCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest("Route ID and command ID do not match.");

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "ProductAttributeOption.NotFound")
                return NotFound(result.Error);

            if (result.Error.Code == "ProductAttributeOption.Duplicate")
                return Conflict(result.Error);

            return BadRequest(result.Error);
        }

        return NoContent();
    }

    [HttpDelete("options/{id:guid}")]
    public async Task<IActionResult> DeleteProductAttributeOption(
    Guid id,
    CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteProductAttributeOptionCommand(id), cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "ProductAttributeOption.NotFound")
                return NotFound(result.Error);

            if (result.Error.Code == "ProductAttributeOption.InUse")
                return Conflict(result.Error);

            return BadRequest(result.Error);
        }

        return NoContent();
    }
}