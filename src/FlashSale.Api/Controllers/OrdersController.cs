using System.Security.Claims;
using FlashSale.Application.Common.Interfaces;
using FlashSale.Application.DTOs.Common;
using FlashSale.Application.DTOs.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FlashSale.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>
    /// Purchases a flash sale product (Requires Authentication and Rate Limiting).
    /// </summary>
    [HttpPost]
    [EnableRateLimiting("OrderPurchasePolicy")]
    [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDto dto, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User identity claim missing from token." });
        }

        try
        {
            // Extract optional Idempotency-Key HTTP header if provided
            var idempotencyKey = dto.IdempotencyKey;
            if (string.IsNullOrWhiteSpace(idempotencyKey) && Request.Headers.TryGetValue("Idempotency-Key", out var headerKey))
            {
                idempotencyKey = headerKey.ToString();
            }

            var request = dto with { IdempotencyKey = idempotencyKey };

            var result = await _orderService.CreateOrderAsync(userId, request, cancellationToken);
            return CreatedAtAction(nameof(GetOrderById), new { id = result.Id }, result);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Gets order details by ID for the authenticated user.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetOrderById(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User identity claim missing from token." });
        }

        var result = await _orderService.GetOrderByIdAsync(id, userId, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = $"Order with ID '{id}' was not found for the current user." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Retrieves a paginated list of purchase orders for the authenticated user.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<OrderResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetUserOrders([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User identity claim missing from token." });
        }

        var result = await _orderService.GetUserOrdersAsync(userId, pageNumber, pageSize, cancellationToken);
        return Ok(result);
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
    }
}
