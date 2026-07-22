using FlashSale.Application.Common.Interfaces;
using FlashSale.Application.DTOs.Common;
using FlashSale.Application.DTOs.FlashSale;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlashSale.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class FlashSalesController : ControllerBase
{
    private readonly IFlashSaleService _flashSaleService;

    public FlashSalesController(IFlashSaleService flashSaleService)
    {
        _flashSaleService = flashSaleService;
    }

    /// <summary>
    /// Creates a new Flash Sale promotion (Requires Authentication).
    /// </summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(FlashSaleResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateFlashSale([FromBody] CreateFlashSaleRequestDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _flashSaleService.CreateFlashSaleAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetFlashSaleById), new { id = result.Id }, result);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retrieves currently active flash sale items.
    /// </summary>
    [HttpGet("active")]
    [ProducesResponseType(typeof(IEnumerable<FlashSaleResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveFlashSales(CancellationToken cancellationToken)
    {
        var result = await _flashSaleService.GetActiveFlashSalesAsync(cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Gets flash sale promotion details by unique ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(FlashSaleResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFlashSaleById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _flashSaleService.GetFlashSaleByIdAsync(id, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = $"Flash Sale with ID '{id}' was not found." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Retrieves a paginated list of all flash sale promotions.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<FlashSaleResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFlashSales([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _flashSaleService.GetFlashSalesAsync(pageNumber, pageSize, cancellationToken);
        return Ok(result);
    }
}
