
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Features.Carts.Commands.AddToCart;
using OnlineShop.Application.Features.Carts.Commands.ClearCart;
using OnlineShop.Application.Features.Carts.Commands.CreateCart;
using OnlineShop.Application.Features.Carts.Commands.MergeGuestCart;
using OnlineShop.Application.Features.Carts.Commands.RemoveCartItem;
using OnlineShop.Application.Features.Carts.Commands.UpdateCartItem;
using OnlineShop.Application.Features.Carts.Queries.GetCart;
using Microsoft.AspNetCore.Authorization;
using OnlineShop.Application.Features.Carts.Commands.MergeGuestCart;

namespace OnlineShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ISender _sender;

    public CartController(ISender sender)
    {
        _sender = sender;
    }

    // POST: api/cart
    [HttpPost]
    public async Task<IActionResult> CreateCart(CancellationToken cancellationToken)
    {
        var cartId = await _sender.Send(
            new CreateCartCommand(),
            cancellationToken);

        return CreatedAtAction(
            nameof(GetCart),
            new { cartId },
            new { cartId });
    }

    // GET: api/cart/{cartId}
    [HttpGet("{cartId:guid}")]
    public async Task<IActionResult> GetCart(Guid cartId, CancellationToken cancellationToken)
    {
        var cart = await _sender.Send(
            new GetCartQuery(cartId),
            cancellationToken);

        if (cart is null)
            return NotFound("Cart not found.");

        return Ok(cart);
    }

    // POST: api/cart/{cartId}/items
    [HttpPost("{cartId:guid}/items")]
    public async Task<IActionResult> AddItem(Guid cartId, [FromBody] AddCartItemRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var cart = await _sender.Send(
                new AddToCartCommand(
                    cartId,
                    request.ProductVariantId,
                    request.Quantity),
                cancellationToken);

            if (cart is null)
                return NotFound("Cart or active product variant not found.");

            return Ok(cart);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/cart/{cartId}/items/{cartItemId}
    [HttpPut("{cartId:guid}/items/{cartItemId:guid}")]
    public async Task<IActionResult> UpdateItem(Guid cartId, Guid cartItemId, [FromBody] UpdateCartItemRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var cart = await _sender.Send(
                new UpdateCartItemCommand(
                    cartId,
                    cartItemId,
                    request.Quantity),
                cancellationToken);

            if (cart is null)
                return NotFound("Cart item not found.");

            return Ok(cart);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE: api/cart/{cartId}/items/{cartItemId}
    [HttpDelete("{cartId:guid}/items/{cartItemId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid cartId, Guid cartItemId, CancellationToken cancellationToken)
    {
        var cart = await _sender.Send(
            new RemoveCartItemCommand(cartId, cartItemId),
            cancellationToken);

        if (cart is null)
            return NotFound("Cart item not found.");

        return Ok(cart);
    }

    // DELETE: api/cart/{cartId}/items
    [HttpDelete("{cartId:guid}/items")]
    public async Task<IActionResult> ClearCart(Guid cartId, CancellationToken cancellationToken)
    {
        var cart = await _sender.Send(
            new ClearCartCommand(cartId),
            cancellationToken);

        if (cart is null)
            return NotFound("Cart not found.");

        return Ok(cart);
    }

    // POST: api/cart/merge
    [Authorize]
    [HttpPost("merge")]
    public async Task<IActionResult> MergeGuestCart([FromBody] MergeGuestCartRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _sender.Send(
                new MergeGuestCartCommand(request.GuestCartId),
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public record AddCartItemRequest(Guid ProductVariantId, int Quantity);

public record UpdateCartItemRequest(int Quantity);

public record MergeGuestCartRequest(Guid GuestCartId);
