
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Features.Catalog.Products.Attributes.AssignProductAttributeValue;
using OnlineShop.Application.Features.Catalog.Products.Attributes.DeleteProductAttributeValue;
using OnlineShop.Application.Features.Catalog.Products.Attributes.UpdateProductAttributeValue;
using OnlineShop.Application.Features.Catalog.Products.CreateProduct;
using OnlineShop.Application.Features.Catalog.Products.DeleteProduct;
using OnlineShop.Application.Features.Catalog.Products.GetProductById;
using OnlineShop.Application.Features.Catalog.Products.GetProducts;
using OnlineShop.Application.Features.Catalog.Products.Images.DeleteProductImage;
using OnlineShop.Application.Features.Catalog.Products.Images.GetProductImages;
using OnlineShop.Application.Features.Catalog.Products.Images.UpdateProductImage;
using OnlineShop.Application.Features.Catalog.Products.UpdateProduct;
using OnlineShop.Application.Features.Catalog.Products.Variants.AdjustProductVariantStock;
using OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.AssignProductVariantAttributeValue;
using OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.GetProductVariantAttributeValues;
using OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.UpdateProductVariantAttributeValue;
using OnlineShop.Application.Features.Catalog.Products.Variants.CreateProductVariant;
using OnlineShop.Application.Features.Catalog.Products.Variants.DeleteProductVariant;
using OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariantById;
using OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariants;
using OnlineShop.Application.Features.Catalog.Products.Variants.SearchProductVariants;
using OnlineShop.Application.Features.Catalog.Products.Variants.SetDefaultProductVariant;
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

    [HttpPut("{productId:guid}/Variants/{variantId:guid}/SetDefault")]
    public async Task<IActionResult> SetDefaultProductVariant(Guid productId, Guid variantId, CancellationToken cancellationToken)
    {
        var command = new SetDefaultProductVariantCommand(
            productId,
            variantId);

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "Product.NotFound" ||
                result.Error.Code == "ProductVariant.NotFound")
            {
                return NotFound(result.Error);
            }

            return BadRequest(result.Error);
        }

        return Ok(new
        {
            Id = result.Value,
            Message = "Default variant updated successfully."
        });
    }

    [HttpDelete("{productId:guid}/Variants/{variantId:guid}")]
    public async Task<IActionResult> DeleteProductVariant(Guid productId, Guid variantId, CancellationToken cancellationToken)
    {
        var command = new DeleteProductVariantCommand(productId, variantId);

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "Product.NotFound" || result.Error.Code == "ProductVariant.NotFound")
            {
                return NotFound(result.Error);
            }

            if (result.Error.Code == "ProductVariant.CannotDeleteLastVariant")
            {
                return Conflict(result.Error);
            }

            return BadRequest(result.Error);
        }

        return Ok(new
        {
            Id = result.Value,
            Message = "Product variant deleted successfully."
        });
    }

    [HttpPut("{productId:guid}/Images/{imageId:guid}")]
    public async Task<IActionResult> UpdateProductImage(Guid productId, Guid imageId, UpdateProductImageCommand command, CancellationToken cancellationToken)
    {
        command = command with
        {
            ProductId = productId,
            ImageId = imageId
        };

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "ProductImage.NotFound")
                return NotFound(result.Error);

            return BadRequest(result.Error);
        }

        return Ok(new
        {
            Id = result.Value,
            Message = "Product image updated successfully."
        });
    }

    [HttpDelete("{productId:guid}/Images/{imageId:guid}")]
    public async Task<IActionResult> DeleteProductImage(Guid productId, Guid imageId, CancellationToken cancellationToken)
    {
        var command = new DeleteProductImageCommand(
            productId,
            imageId);

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "ProductImage.NotFound")
                return NotFound(result.Error);

            return BadRequest(result.Error);
        }

        return Ok(new
        {
            Id = result.Value,
            Message = "Product image deleted successfully."
        });
    }

    [HttpGet("{productId:guid}/Images")]
    public async Task<IActionResult> GetProductImages(Guid productId, [FromQuery] Guid? productVariantId, CancellationToken cancellationToken)
    {
        var query = new GetProductImagesQuery(productId, productVariantId);

        var result = await _sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "Product.NotFound" ||
                result.Error.Code == "ProductVariant.NotFound")
            {
                return NotFound(result.Error);
            }

            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpPost("{productId:guid}/Attributes")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AssignProductAttributeValue(Guid productId, [FromBody] AssignProductAttributeValueCommand command, CancellationToken cancellationToken)
    {
        command = command with
        {
            ProductId = productId
        };

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Code switch
            {
                "Product.NotFound" or
                "ProductAttribute.NotFound" or
                "ProductAttributeOption.NotFound" =>
                    NotFound(result.Error),

                "ProductAttribute.Inactive" or
                "ProductAttribute.IsVariantAttribute" or
                "ProductAttributeValue.AlreadyAssigned" =>
                    Conflict(result.Error),

                _ => BadRequest(result.Error)
            };
        }

        return StatusCode(
            StatusCodes.Status201Created,
            new
            {
                Id = result.Value,
                Message = "Product attribute value assigned successfully."
            });
    }

    [HttpPut("{productId:guid}/Attributes/{attributeValueId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProductAttributeValue(Guid productId, Guid attributeValueId, [FromBody] UpdateProductAttributeValueCommand command, CancellationToken cancellationToken)
    {
        command = command with
        {
            ProductId = productId,
            ProductAttributeValueId = attributeValueId
        };

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "ProductAttributeValue.NotFound" ||
                result.Error.Code == "ProductAttributeOption.NotFound")
            {
                return NotFound(result.Error);
            }

            return BadRequest(result.Error);
        }

        return NoContent();
    }


    [HttpDelete("{productId:guid}/Attributes/{attributeValueId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProductAttributeValue(Guid productId, Guid attributeValueId, CancellationToken cancellationToken)
    {
        var command = new DeleteProductAttributeValueCommand(productId, attributeValueId);

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "ProductAttributeValue.NotFound")
            {
                return NotFound(result.Error);
            }

            return BadRequest(result.Error);
        }

        return NoContent();
    }

    [HttpPost("{productId:guid}/Variants/{variantId:guid}/Attributes")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AssignProductVariantAttributeValue(Guid productId, Guid variantId, [FromBody] AssignProductVariantAttributeValueCommand command, CancellationToken cancellationToken)
    {
        command = command with
        {
            ProductId = productId,
            ProductVariantId = variantId
        };

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Code switch
            {
                "Product.NotFound" or
                "ProductVariant.NotFound" or
                "ProductAttribute.NotFound" or
                "ProductAttributeOption.NotFound" =>
                    NotFound(result.Error),

                "ProductAttribute.Inactive" or
                "ProductAttribute.NotVariantAttribute" or
                "ProductVariantAttributeValue.AlreadyAssigned" =>
                    Conflict(result.Error),

                _ => BadRequest(result.Error)
            };
        }

        return StatusCode(
            StatusCodes.Status201Created,
            new
            {
                Id = result.Value,
                Message = "Product variant attribute value assigned successfully."
            });
    }

    [HttpPut("{productId:guid}/Variants/{variantId:guid}/Attributes/{attributeValueId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProductVariantAttributeValue(    Guid productId,    Guid variantId,    Guid attributeValueId,    [FromBody] UpdateProductVariantAttributeValueCommand command,    CancellationToken cancellationToken)
    {
        command = command with
        {
            ProductId = productId,
            ProductVariantId = variantId,
            ProductVariantAttributeValueId = attributeValueId
        };

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "ProductVariantAttributeValue.NotFound" ||
                result.Error.Code == "ProductAttributeOption.NotFound")
            {
                return NotFound(result.Error);
            }

            return BadRequest(result.Error);
        }

        return NoContent();
    }

    [HttpGet("{productId:guid}/Variants/{variantId:guid}/Attributes")]
    [ProducesResponseType(typeof(List<ProductVariantAttributeValueDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductVariantAttributeValues(    Guid productId,    Guid variantId,    CancellationToken cancellationToken)
    {
        var query = new GetProductVariantAttributeValuesQuery(            productId,            variantId);

        var result = await _sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "ProductVariant.NotFound")
            {
                return NotFound(result.Error);
            }

            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpGet("{productId:guid}/Variants")]
    [ProducesResponseType(typeof(List<ProductVariantDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductVariants(    Guid productId,    CancellationToken cancellationToken)
    {
        var query = new GetProductVariantsQuery(productId);

        var result = await _sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "Product.NotFound")
            {
                return NotFound(result.Error);
            }

            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpGet("{productId:guid}/Variants/{variantId:guid}")]
    [ProducesResponseType(typeof(ProductVDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductVariantById(    Guid productId,    Guid variantId,    CancellationToken cancellationToken)
    {
        var query = new GetProductVariantByIdQuery(            productId,            variantId);

        var result = await _sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "ProductVariant.NotFound")
            {
                return NotFound(result.Error);
            }

            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpGet("{productId:guid}/Variants/Search")]
    [ProducesResponseType(typeof(PagedResult<ProductVariantDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SearchProductVariants(
    Guid productId,
    [FromQuery] string? searchTerm,
    [FromQuery] bool? isActive,
    [FromQuery] bool? inStock,
    [FromQuery] decimal? minPrice,
    [FromQuery] decimal? maxPrice,
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 20,
    CancellationToken cancellationToken = default)
    {
        var query = new SearchProductVariantsQuery(
            productId,
            searchTerm,
            isActive,
            inStock,
            minPrice,
            maxPrice,
            pageNumber,
            pageSize);

        var result = await _sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "Product.NotFound")
            {
                return NotFound(result.Error);
            }

            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }
}
