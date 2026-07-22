using FlashSale.Application.Common.Interfaces;
using FlashSale.Application.DTOs.Inventory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlashSale.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    /// <summary>
    /// Gets real-time inventory status for a flash sale item.
    /// </summary>
    [HttpGet("{flashSaleItemId:guid}")]
    [ProducesResponseType(typeof(InventoryStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetInventoryStatus(Guid flashSaleItemId, CancellationToken cancellationToken)
    {
        var status = await _inventoryService.GetInventoryStatusAsync(flashSaleItemId, cancellationToken);
        if (status == null)
        {
            return NotFound(new { message = $"Flash Sale item with ID '{flashSaleItemId}' was not found." });
        }

        return Ok(status);
    }

    /// <summary>
    /// Manually deducts inventory stock for testing (Requires Authentication).
    /// </summary>
    [HttpPost("deduct")]
    [Authorize]
    [ProducesResponseType(typeof(ReserveStockResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeductStock([FromBody] ReserveStockRequestDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _inventoryService.DeductStockAsync(dto.FlashSaleItemId, dto.Quantity, cancellationToken);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
