using System;
using AutoMapper;
using CleanShop.Api.DTOs;
using CleanShop.Application.Abstractions;
using CleanShop.Application.Products;
using CleanShop.Domain.Entities;
using CleanShop.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CleanShop.Api.Controllers;

[ApiController]
[Route("api/v1/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductRepository _repo;
    private readonly IMapper _mapper;

    public ProductsController(IProductRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }
    [HttpGet("all")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll(CancellationToken ct)
    {
        var products = await _repo.GetAllAsync(ct); // necesitas este método en IProductRepository
        var dto = _mapper.Map<IEnumerable<ProductDto>>(products);
        return Ok(dto);
    }
    // GET: /api/v1/products?page=1&pageSize=20&search=key
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetPaged(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        if (page <= 0 || pageSize <= 0) return BadRequest();

        var total = await _repo.CountAsync(search, ct);              // requiere método en repo (ver abajo)
        var items = await _repo.GetPagedAsync(page, pageSize, search, ct);

        Response.Headers["X-Total-Count"] = total.ToString();
        Response.Headers["X-Page"] = page.ToString();
        Response.Headers["X-Page-Size"] = pageSize.ToString();

        var dto = _mapper.Map<IEnumerable<ProductDto>>(items);
        return Ok(dto);
    }

    // GET: /api/v1/products/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductDto>> GetById(Guid id, CancellationToken ct)
    {
        var product = await _repo.GetByIdAsync(id, ct);
        if (product is null) return NotFound();

        return Ok(_mapper.Map<ProductDto>(product));
    }

    // POST: /api/v1/products
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest body, CancellationToken ct)
    {
        // Regla de unicidad por SKU
        var sku = Sku.Create(body.Sku);
        if (await _repo.ExistsSkuAsync(sku, ct))
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "SKU ya existe");

        var product = _mapper.Map<Product>(body);
        await _repo.AddAsync(product, ct);

        var dto = _mapper.Map<ProductDto>(product);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    // PUT: /api/v1/products/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductRequest body, CancellationToken ct)
    {
        var current = await _repo.GetByIdAsync(id, ct);
        if (current is null) return NotFound();

        // Si cambian el SKU, validar unicidad
        var newSku = Sku.Create(body.Sku);
        if (!string.Equals(current.Sku?.Value, newSku.Value, StringComparison.OrdinalIgnoreCase)
            && await _repo.ExistsSkuAsync(newSku, ct))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "SKU ya existe");
        }

        // Puedes actualizar campo a campo o recrear y copiar Id/CreatedAt
        current = new Product(body.Name, newSku, body.Price, body.Stock);
        typeof(Product).GetProperty("Id")!.SetValue(current, id); // si tus setters son privados
        // (si tienes métodos de dominio, mejor usarlos: current.UpdatePrice(...), etc.)

        await _repo.UpdateAsync(current, ct);
        return NoContent();
    }

    // DELETE: /api/v1/products/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var product = await _repo.GetByIdAsync(id, ct);
        if (product is null) return NotFound();

        await _repo.RemoveAsync(product, ct);
        return NoContent();
    }
}