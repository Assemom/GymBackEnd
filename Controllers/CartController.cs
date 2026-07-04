using System.Security.Claims;
using GymBackEnd.Data;
using GymBackEnd.DTOs;
using GymBackEnd.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymBackEnd.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly AppDbContext _db;

    public CartController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<CartResponse>> GetCart()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var cart = await GetOrCreateCart(userId);
        var items = await _db.CartItems
            .Include(c => c.Product).ThenInclude(p => p.Images)
            .Where(c => c.CartId == cart.Id)
            .Select(c => new CartItemResponse(
                c.Id, c.ProductId, c.Product.Name,
                c.Product.Images.FirstOrDefault(i => i.IsPrimary)!.Url ?? "",
                c.Product.Price, c.Product.DiscountPrice, c.Quantity
            ))
            .ToListAsync();

        var total = items.Sum(i => (i.DiscountPrice ?? i.Price) * i.Quantity);
        return Ok(new CartResponse(cart.Id, items, total));
    }

    [HttpPost("items")]
    public async Task<ActionResult<CartResponse>> AddItem(AddCartItemRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var cart = await GetOrCreateCart(userId);
        var existing = await _db.CartItems.FirstOrDefaultAsync(c => c.CartId == cart.Id && c.ProductId == request.ProductId);

        if (existing != null)
        {
            existing.Quantity += request.Quantity;
        }
        else
        {
            _db.CartItems.Add(new CartItem { CartId = cart.Id, ProductId = request.ProductId, Quantity = request.Quantity });
        }

        await _db.SaveChangesAsync();
        return await GetCart();
    }

    [HttpPut("items/{cartItemId}")]
    public async Task<ActionResult<CartResponse>> UpdateItem(int cartItemId, UpdateCartItemRequest request)
    {
        var item = await _db.CartItems.FindAsync(cartItemId);
        if (item == null) return NotFound();
        if (request.Quantity < 1) return BadRequest(new { message = "Quantity must be at least 1" });

        item.Quantity = request.Quantity;
        await _db.SaveChangesAsync();
        return await GetCart();
    }

    [HttpDelete("items/{cartItemId}")]
    public async Task<ActionResult<CartResponse>> RemoveItem(int cartItemId)
    {
        var item = await _db.CartItems.FindAsync(cartItemId);
        if (item == null) return NotFound();
        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
        return await GetCart();
    }

    [HttpPost("checkout")]
    public async Task<ActionResult> Checkout()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var cart = await _db.Carts.Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null || !cart.Items.Any())
            return BadRequest(new { message = "Cart is empty" });

        var items = cart.Items.ToList();
        var order = new Order
        {
            UserId = userId,
            TotalAmount = items.Sum(i => (i.Product.DiscountPrice ?? i.Product.Price) * i.Quantity),
            Status = "Confirmed",
            Items = items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.Product.DiscountPrice ?? i.Product.Price
            }).ToList()
        };

        _db.Orders.Add(order);
        _db.CartItems.RemoveRange(items);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Order confirmed", orderId = order.Id });
    }

    private async Task<Cart> GetOrCreateCart(string userId)
    {
        var cart = await _db.Carts.FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            _db.Carts.Add(cart);
            await _db.SaveChangesAsync();
        }
        return cart;
    }
}
