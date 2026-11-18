
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Features.Catalog.Categories.CreateCategory;
using OnlineShop.Application.Features.Catalog.Categories.DeleteCategory;
using OnlineShop.Application.Features.Catalog.Categories.GetCategories;
using OnlineShop.Application.Features.Catalog.Categories.GetCategoryById;
using OnlineShop.Application.Features.Catalog.Categories.GetCategoryTree;
using OnlineShop.Application.Features.Catalog.Categories.GetProductsByCategory;
using OnlineShop.Application.Features.Catalog.Categories.MoveCategory;
using OnlineShop.Application.Features.Catalog.Categories.UpdateCategory;
using OnlineShop.Application.Features.Catalog.Categories.UpdateCategoryDisplayOrder;

namespace OnlineShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ISender _sender;

    public CategoriesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoryCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Code switch
            {
                "Category.DuplicateSlug" =>
                    Conflict(new
                    {
                        result.Error.Code,
                        result.Error.Description
                    }),

                "Category.ParentNotFound" =>
                    NotFound(new
                    {
                        result.Error.Code,
                        result.Error.Description
                    }),

                _ => BadRequest(new
                {
                    result.Error.Code,
                    result.Error.Description
                })
            };
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value },
            new { id = result.Value });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetCategoriesQuery query, CancellationToken cancellationToken)
    {
        var categories = await _sender.Send(query, cancellationToken);
        return Ok(categories);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCategoryByIdQuery(id), cancellationToken);

        if (result.IsFailure)
        {
            return NotFound(new
            {
                result.Error.Code,
                result.Error.Description
            });
        }

        return Ok(result.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest(new
            {
                Code = "Category.IdMismatch",
                Description = "Route ID and request ID do not match."
            });
        }

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Code switch
            {
                "Category.NotFound" =>
                    NotFound(new
                    {
                        result.Error.Code,
                        result.Error.Description
                    }),

                "Category.DuplicateSlug" =>
                    Conflict(new
                    {
                        result.Error.Code,
                        result.Error.Description
                    }),

                "Category.ParentNotFound" =>
                    NotFound(new
                    {
                        result.Error.Code,
                        result.Error.Description
                    }),

                _ => BadRequest(new
                {
                    result.Error.Code,
                    result.Error.Description
                })
            };
        }

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteCategoryCommand(id), cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Code switch
            {
                "Category.NotFound" =>
                    NotFound(new
                    {
                        result.Error.Code,
                        result.Error.Description
                    }),

                "Category.HasProducts" or "Category.HasChildren" =>
                    Conflict(new
                    {
                        result.Error.Code,
                        result.Error.Description
                    }),

                _ => BadRequest(new
                {
                    result.Error.Code,
                    result.Error.Description
                })
            };
        }

        return NoContent();
    }

    [HttpGet("Tree")]
    [ProducesResponseType(typeof(List<CategoryTreeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategoryTree([FromQuery] bool? isActive, CancellationToken cancellationToken)
    {
        var query = new GetCategoryTreeQuery(isActive);

        var result = await _sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpGet("{categoryId:guid}/Products")]
    [ProducesResponseType(typeof(PagedResult<CategoryProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductsByCategory(Guid categoryId, [FromQuery] bool includeSubcategories = false, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var query = new GetProductsByCategoryQuery(categoryId, includeSubcategories, pageNumber, pageSize);

        var result = await _sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "Category.NotFound")
            {
                return NotFound(result.Error);
            }

            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpPut("{categoryId:guid}/Move")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> MoveCategory(Guid categoryId, [FromBody] MoveCategoryCommand command, CancellationToken cancellationToken)
    {
        command = command with
        {
            CategoryId = categoryId
        };

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "Category.NotFound" ||
                result.Error.Code == "ParentCategory.NotFound")
            {
                return NotFound(result.Error);
            }

            if (result.Error.Code == "Category.InvalidParent" ||
                result.Error.Code == "Category.CircularReference")
            {
                return Conflict(result.Error);
            }

            return BadRequest(result.Error);
        }

        return NoContent();
    }

    [HttpPut("{categoryId:guid}/DisplayOrder")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateDisplayOrder(Guid categoryId, [FromBody] UpdateCategoryDisplayOrderCommand command, CancellationToken cancellationToken)
    {
        command = command with
        {
            CategoryId = categoryId
        };

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error.Code == "Category.NotFound")
                return NotFound(result.Error);

            return BadRequest(result.Error);
        }

        return NoContent();
    }
}
