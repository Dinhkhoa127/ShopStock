using Microsoft.AspNetCore.Mvc;
using ShopStock.Repositories.Common;
using ShopStock.Services.DTOs.Warehouses;
using ShopStock.Services.Interfaces;

namespace ShopStock.API.Controllers;

/// <summary>Warehouses (FR-WH-01). Controllers only translate HTTP to service calls; no business logic here.</summary>
[ApiController]
[Route("api/warehouses")]
[Produces("application/json")]
public sealed class WarehousesController(IWarehouseService warehouseService) : ControllerBase
{
    /// <summary>One page of warehouses, ordered by code.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<WarehouseDto>>(StatusCodes.Status200OK)]
    public Task<PagedResult<WarehouseDto>> GetPaged(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = PageRequest.DefaultSize,
        CancellationToken cancellationToken = default) =>
        warehouseService.GetPagedAsync(new PageRequest(page, pageSize), cancellationToken);

    [HttpGet("{id:long}")]
    [ProducesResponseType<WarehouseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<WarehouseDto> GetById(long id, CancellationToken cancellationToken) =>
        warehouseService.GetByIdAsync(id, cancellationToken);

    [HttpPost]
    [ProducesResponseType<WarehouseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WarehouseDto>> Create(CreateWarehouseRequest request, CancellationToken cancellationToken)
    {
        var warehouse = await warehouseService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = warehouse.Id }, warehouse);
    }
}
