
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Features.Catalog.Products.CreateProduct;
using OnlineShop.Application.Features.Catalog.Products.DeleteProduct;
using OnlineShop.Application.Features.Catalog.Products.GetProductById;
using OnlineShop.Application.Features.Catalog.Products.GetProducts;
using OnlineShop.Application.Features.Catalog.Products.UpdateProduct;
using OnlineShop.Application.Features.Catalog.Products.Variants.AdjustProductVariantStock;
using OnlineShop.Application.Features.Catalog.Products.Variants.CreateProductVariant;
using OnlineShop.Application.Features.Catalog.Products.Variants.UpdateProductVariant;

namespace OnlineShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ISender _sender;

    public ProductsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Code switch
            {
                "Product.CategoryNotFound" =>
                    NotFound(new
                    {
                        Code = result.Error.Code,
                        Message = result.Error.Description
                    }),

                "Product.DuplicateSlug" or "Product.DuplicateSKU" =>
                    Conflict(new
                    {
                        Code = result.Error.Code,
                        Message = result.Error.Description
                    }),

                _ => BadRequest(new
                {
                    Code = result.Error.Code,
                    Message = result.Error.Description
                })
            };
        }

        return StatusCode(
            StatusCodes.Status201Created,
            new
            {
                Id = result.Value,
                Message = "Product created successfully."
            });
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetProducts([FromQuery] GetProductsQuery query, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(new
            {
                Code = result.Error.Code,
                Message = result.Error.Description
            });
        }

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetProductByIdQuery(id),
            cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Code switch
            {
                "Product.NotFound" => NotFound(new
                {
                    Code = result.Error.Code,
                    Message = result.Error.Description
                }),

                _ => BadRequest(new
                {
                    Code = result.Error.Code,
                    Message = result.Error.Description
                })
            };
        }

        return Ok(result.Value);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductCommand command, CancellationToken cancellationToken)
    {
        // Route ID is the source of truth
        command = command with { Id = id };

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Code switch
            {
                "Product.NotFound" or "Product.CategoryNotFound" =>
                    NotFound(new
                    {
                        Code = result.Error.Code,
                        Message = result.Error.Description
                    }),

                "Product.DuplicateSlug" =>
                    Conflict(new
                    {
                        Code = result.Error.Code,
                        Message = result.Error.Description
                    }),

                _ => BadRequest(new
                {
                    Code = result.Error.Code,
                    Message = result.Error.Description
                })
            };
        }

        return Ok(new
        {
            Id = result.Value,
            Message = "Product updated successfully."
        });
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new DeleteProductCommand(id),
            cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Code switch
            {
                "Product.NotFound" => NotFound(new
                {
                    Code = result.Error.Code,
                    Message = result.Error.Description
                }),

                _ => BadRequest(new
                {
                    Code = result.Error.Code,
                    Message = result.Error.Description
                })
            };
        }

        return Ok(new
        {
            Id = result.Value,
            Message = "Product deleted successfully."
        });
    }

    [HttpPost("{productId:guid}/Variants")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateVariant(Guid productId, [FromBody] CreateProductVariantCommand command, CancellationToken cancellationToken)
    {
        command = command with { ProductId = productId };

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Code switch
            {
                "Product.NotFound" => NotFound(new
                {
                    Code = result.Error.Code,
                    Message = result.Error.Description
                }),

                "ProductVariant.DuplicateSKU" or
                "ProductVariant.DefaultAlreadyExists" => Conflict(new
                {
                    Code = result.Error.Code,
                    Message = result.Error.Description
                }),

                _ => BadRequest(new
                {
                    Code = result.Error.Code,
                    Message = result.Error.Description
                })
            };
        }

        return StatusCode(
            StatusCodes.Status201Created,
            new
            {
                Id = result.Value,
                Message = "Product variant created successfully."
            });
    }

    [HttpPut("{productId:guid}/Variants/{variantId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateVariant(Guid productId, Guid variantId, [FromBody] UpdateProductVariantCommand command, CancellationToken cancellationToken)
    {
        command = command with
        {
            ProductId = productId,
            VariantId = variantId
        };

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Code switch
            {
                "ProductVariant.NotFound" => NotFound(new
                {
                    Code = result.Error.Code,
                    Message = result.Error.Description
                }),

                "ProductVariant.DuplicateSKU" => Conflict(new
                {
                    Code = result.Error.Code,
                    Message = result.Error.Description
                }),

                _ => BadRequest(new
                {
                    Code = result.Error.Code,
                    Message = result.Error.Description
                })
            };
        }

        return Ok(new
        {
            Id = result.Value,
            Message = "Product variant updated successfully."
        });
    }

    [HttpPatch("{productId:guid}/Variants/{variantId:guid}/stock")]
    public async Task<IActionResult> AdjustProductVariantStock(Guid productId, Guid variantId, [FromBody] AdjustProductVariantStockCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            command with
            {
                ProductId = productId,
                VariantId = variantId
            },
            cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Code switch
            {
                "ProductVariant.NotFound" =>
                    NotFound(result.Error),

                "ProductVariant.InsufficientStock" =>
                    Conflict(result.Error),

                "ProductVariant.StockOverflow" =>
                    Conflict(result.Error),

                _ => BadRequest(result.Error)
            };
        }

        return Ok(new
        {
            VariantId = variantId,
            StockQuantity = result.Value
        });
    }

}
