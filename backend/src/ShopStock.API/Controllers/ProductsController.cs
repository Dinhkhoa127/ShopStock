using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopStock.API.Authorization;
using ShopStock.Repositories.Common;
using ShopStock.Repositories.Entities.Enums;
using ShopStock.Services.DTOs.Products;
using ShopStock.Services.Interfaces;

namespace ShopStock.API.Controllers;

/// <summary>Products (FR-PRD-01, FR-PRD-02, FR-PRD-04).</summary>
[ApiController]
[Route("api/products")]
[Produces("application/json")]
public sealed class ProductsController(IProductService productService) : ControllerBase
{
    /// <summary>One page of products, ordered by name.</summary>
    /// <param name="search">Part of the name, SKU or barcode.</param>
    /// <param name="status">active or inactive. Leave out for both.</param>
    [HttpGet]
    [Authorize(Policy = Permissions.ViewProductsAndStock)]
    [ProducesResponseType<PagedResult<ProductDto>>(StatusCodes.Status200OK)]
    public Task<PagedResult<ProductDto>> Search(
        [FromQuery, StringLength(200, ErrorMessage = "Từ khóa tối đa 200 ký tự.")] string? search = null,
        [FromQuery] ProductStatus? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = PageRequest.DefaultSize,
        CancellationToken cancellationToken = default) =>
        productService.SearchAsync(search, status, new PageRequest(page, pageSize), cancellationToken);

    [HttpGet("{id:long}")]
    [Authorize(Policy = Permissions.ViewProductsAndStock)]
    [ProducesResponseType<ProductDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<ProductDto> GetById(long id, CancellationToken cancellationToken) =>
        productService.GetByIdAsync(id, cancellationToken);

    /// <summary>A new product has no selling price until the Owner sets one.</summary>
    [HttpPost]
    [Authorize(Policy = Permissions.ManageProducts)]
    [ProducesResponseType<ProductDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductDto>> Create(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var product = await productService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    /// <summary>Replaces every field except the selling price. To stop selling a product, send it with status inactive.</summary>
    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.ManageProducts)]
    [ProducesResponseType<ProductDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<ProductDto> Update(long id, UpdateProductRequest request, CancellationToken cancellationToken) =>
        productService.UpdateAsync(id, request, cancellationToken);

    /// <summary>Sets the selling price. An endpoint of its own, because only the Owner may do it.</summary>
    [HttpPut("{id:long}/selling-price")]
    [Authorize(Policy = Permissions.SetSellingPrices)]
    [ProducesResponseType<ProductDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<ProductDto> SetSellingPrice(long id, SetSellingPriceRequest request, CancellationToken cancellationToken) =>
        productService.SetSellingPriceAsync(id, request, cancellationToken);
}
