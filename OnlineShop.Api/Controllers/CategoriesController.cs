
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Features.Catalog.Categories.CreateCategory;
using OnlineShop.Application.Features.Catalog.Categories.GetCategories;
using OnlineShop.Application.Features.Catalog.Categories.GetCategoryById;
using OnlineShop.Application.Features.Catalog.Categories.UpdateCategory;
using OnlineShop.Application.Features.Catalog.Categories.DeleteCategory;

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
}
