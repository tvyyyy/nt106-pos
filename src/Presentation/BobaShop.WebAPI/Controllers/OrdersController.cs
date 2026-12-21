using System.Security.Claims;
using BobaShop.Domain.Entities;
using BobaShop.Domain.Enums;
using BobaShop.Persistence.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BobaShop.WebAPI.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController(ApplicationDbContext db) : ControllerBase
{
    public sealed record UpdateOrderStatusRequest(string Status);

    [HttpGet("my")]
    public async Task<IActionResult> GetMyOrders(CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ." });

        var orders = await db.Orders
            .AsNoTracking()
            .Where(o => o.UserID == userId.Value)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new
            {
                o.OrderID,
                orderType = o.OrderType.ToString(),
                paymentMethod = o.PaymentMethod.ToString(),
                paymentStatus = o.PaymentStatus.ToString(),
                status = o.Status.ToString(),
                o.TotalAmount,
                o.DiscountAmount,
                o.FinalAmount,
                o.CreatedAt
            })
            .ToListAsync(ct);

        return Ok(orders);
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllOrders([FromQuery] string? status, CancellationToken ct)
    {
        var query = db.Orders.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) &&
            !string.Equals(status, "All", StringComparison.OrdinalIgnoreCase) &&
            Enum.TryParse<OrderStatus>(status.Trim(), true, out var parsedStatus))
        {
            query = query.Where(o => o.Status == parsedStatus);
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new
            {
                orderId = o.OrderID,
                customerName = o.User != null ? o.User.FullName : $"Khách #{o.UserID}",
                customerPhone = o.User != null ? o.User.Phone : "",
                orderType = o.OrderType.ToString(),
                paymentMethod = o.PaymentMethod.ToString(),
                paymentStatus = o.PaymentStatus.ToString(),
                status = o.Status.ToString(),
                totalAmount = o.TotalAmount,
                discountAmount = o.DiscountAmount,
                finalAmount = o.FinalAmount,
                createdAt = o.CreatedAt,
                items = o.OrderDetails.Select(d => new
                {
                    productName = d.Product != null ? d.Product.ProductName : $"SP #{d.ProductID}",
                    quantity = d.Quantity,
                    size = d.Size.ToString(),
                    sugarLevel = d.SugarLevel.ToString(),
                    iceLevel = d.IceLevel.ToString(),
                    unitPrice = d.UnitPrice,
                    note = d.Note,
                    toppings = d.OrderDetailToppings.Select(t => new
                    {
                        toppingName = t.Topping != null ? t.Topping.ToppingName : $"Topping #{t.ToppingID}",
                        price = t.Price
                    }).ToList()
                }).ToList()
            })
            .ToListAsync(ct);

        return Ok(orders);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateOrderStatus(
        int id,
        [FromBody] UpdateOrderStatusRequest request,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Status) ||
            !Enum.TryParse<OrderStatus>(request.Status.Trim(), true, out var newStatus))
        {
            return BadRequest(new { message = "Trạng thái đơn hàng không hợp lệ." });
        }

        var order = await db.Orders.FirstOrDefaultAsync(o => o.OrderID == id, ct);
        if (order is null)
            return NotFound(new { message = $"Không tìm thấy đơn hàng #{id}." });

        if (order.Status == OrderStatus.Completed || order.Status == OrderStatus.Cancelled)
            return BadRequest(new { message = "Đơn hàng đã kết thúc, không thể thay đổi trạng thái." });

        order.Status = newStatus;

        if (newStatus == OrderStatus.Completed && order.PaymentMethod == PaymentMethod.Cash)
        {
            order.PaymentStatus = PaymentStatus.Paid;
        }

        await db.SaveChangesAsync(ct);

        return Ok(new
        {
            orderId = order.OrderID,
            status = order.Status.ToString(),
            paymentStatus = order.PaymentStatus.ToString(),
            message = $"Đã cập nhật đơn #{id} sang trạng thái {order.Status}."
        });
    }

    private int? GetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? User.FindFirstValue("sub")
               ?? User.FindFirstValue("userId")
               ?? User.FindFirstValue("UserID");

        return int.TryParse(raw, out var id) ? id : null;
    }
}
