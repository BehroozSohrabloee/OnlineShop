
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Common.Constants;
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
using OnlineShop.Application.Features.Catalog.Products.Images.UploadProductImage;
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
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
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
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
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
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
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
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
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
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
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
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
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
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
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
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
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
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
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
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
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

    [HttpPost("{productId:guid}/Images")]
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 6 * 1024 * 1024)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadProductImage(Guid productId,  IFormFile file, [FromForm] Guid? productVariantId, [FromForm] string? altText, [FromForm] bool isPrimary = false, [FromForm] int displayOrder = 0, CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
            return BadRequest("Please select an image.");

        var extension = Path.GetExtension(file.FileName)
            .ToLowerInvariant();

        //if (!await HasValidImageSignatureAsync(
        //        file,
        //        extension,
        //        cancellationToken))
        //{
        //    return BadRequest("The uploaded file is not a valid image.");
        //}

        var command = new UploadProductImageCommand(
            productId,
            productVariantId,
            file,
            altText,
            isPrimary,
            displayOrder);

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

        return CreatedAtAction(
            nameof(GetProductImages),
            new
            {
                productId,
                productVariantId
            },
            result.Value);
    }

    [HttpPost("{productId:guid}/Attributes")]
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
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
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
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
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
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
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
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
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.ProductManager)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProductVariantAttributeValue(Guid productId, Guid variantId, Guid attributeValueId, [FromBody] UpdateProductVariantAttributeValueCommand command, CancellationToken cancellationToken)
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
    public async Task<IActionResult> GetProductVariantAttributeValues(Guid productId, Guid variantId, CancellationToken cancellationToken)
    {
        var query = new GetProductVariantAttributeValuesQuery(productId, variantId);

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
    public async Task<IActionResult> GetProductVariants(Guid productId, CancellationToken cancellationToken)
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
    public async Task<IActionResult> GetProductVariantById(Guid productId, Guid variantId, CancellationToken cancellationToken)
    {
        var query = new GetProductVariantByIdQuery(productId, variantId);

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

    //private static async Task<bool> HasValidImageSignatureAsync(IFormFile file, string extension, CancellationToken cancellationToken)
    //{
    //    await using var stream = file.OpenReadStream();

    //    var header = new byte[12];

    //    var bytesRead = await stream.ReadAsync(
    //        header.AsMemory(0, header.Length),
    //        cancellationToken);

    //    return extension switch
    //    {
    //        ".jpg" or ".jpeg" =>
    //            bytesRead >= 3 &&
    //            header[0] == 0xFF &&
    //            header[1] == 0xD8 &&
    //            header[2] == 0xFF,

    //        ".png" =>
    //            bytesRead >= 8 &&
    //            header[0] == 0x89 &&
    //            header[1] == 0x50 &&
    //            header[2] == 0x4E &&
    //            header[3] == 0x47 &&
    //            header[4] == 0x0D &&
    //            header[5] == 0x0A &&
    //            header[6] == 0x1A &&
    //            header[7] == 0x0A,

    //        ".webp" =>
    //            bytesRead >= 12 &&
    //            header[0] == (byte)'R' &&
    //            header[1] == (byte)'I' &&
    //            header[2] == (byte)'F' &&
    //            header[3] == (byte)'F' &&
    //            header[8] == (byte)'W' &&
    //            header[9] == (byte)'E' &&
    //            header[10] == (byte)'B' &&
    //            header[11] == (byte)'P',

    //        _ => false
    //    };
    //}
}
