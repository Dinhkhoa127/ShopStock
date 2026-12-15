using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopStock.API.Authorization;
using ShopStock.Repositories.Common;
using ShopStock.Services.DTOs.Suppliers;
using ShopStock.Services.Interfaces;

namespace ShopStock.API.Controllers;

/// <summary>Suppliers (FR-PUR-01). Warehouse staff can look them up to receive goods; only the Owner edits them.</summary>
[ApiController]
[Route("api/suppliers")]
[Produces("application/json")]
public sealed class SuppliersController(ISupplierService supplierService) : ControllerBase
{
    /// <summary>One page of suppliers, ordered by name.</summary>
    /// <param name="search">Part of the name.</param>
    /// <param name="isActive">Leave out for both.</param>
    [HttpGet]
    [Authorize(Policy = Permissions.ViewSuppliers)]
    [ProducesResponseType<PagedResult<SupplierDto>>(StatusCodes.Status200OK)]
    public Task<PagedResult<SupplierDto>> Search(
        [FromQuery, StringLength(200, ErrorMessage = "Từ khóa tối đa 200 ký tự.")] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = PageRequest.DefaultSize,
        CancellationToken cancellationToken = default) =>
        supplierService.SearchAsync(search, isActive, new PageRequest(page, pageSize), cancellationToken);

    [HttpGet("{id:long}")]
    [Authorize(Policy = Permissions.ViewSuppliers)]
    [ProducesResponseType<SupplierDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<SupplierDto> GetById(long id, CancellationToken cancellationToken) =>
        supplierService.GetByIdAsync(id, cancellationToken);

    [HttpPost]
    [Authorize(Policy = Permissions.ManageSuppliers)]
    [ProducesResponseType<SupplierDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SupplierDto>> Create(CreateSupplierRequest request, CancellationToken cancellationToken)
    {
        var supplier = await supplierService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = supplier.Id }, supplier);
    }

    /// <summary>Replaces every field. To stop buying from a supplier, send it with isActive false.</summary>
    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.ManageSuppliers)]
    [ProducesResponseType<SupplierDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<SupplierDto> Update(long id, UpdateSupplierRequest request, CancellationToken cancellationToken) =>
        supplierService.UpdateAsync(id, request, cancellationToken);
}
