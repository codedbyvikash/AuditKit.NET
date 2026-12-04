using AuditKit.Sample.API.Entities;
using AuditKit.Sample.API.Models;
using AuditKit.Sample.API.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuditKit.Sample.API.Controllers;

/// <summary>
/// Provides product APIs to verify automatic audit logging.
/// </summary>
[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Returns all products.
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var products = await _context.Products
            .AsNoTracking()
            .Select(product => new
            {
                product.Id,
                product.Name,
                product.Price,
                product.Quantity
            })
            .ToListAsync(cancellationToken);

        return Ok(products);
    }

    // Returns a product by ID.
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id,
                x.Name,
                x.Price,
                x.Quantity
            })
            .FirstOrDefaultAsync(cancellationToken);

        return product == null
            ? NotFound()
            : Ok(product);
    }

    // Creates a product and an automatic audit log.
    [HttpPost]
    public async Task<IActionResult> Create(
        ProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            Quantity = request.Quantity,
            InternalCode = request.InternalCode,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);

        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            new
            {
                product.Id,
                product.Name,
                product.Price,
                product.Quantity
            });
    }

    // Updates a product and records changed values.
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        ProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FindAsync(new object[] { id }, cancellationToken);

        if (product == null)
            return NotFound();

        product.Name = request.Name;
        product.Price = request.Price;
        product.Quantity = request.Quantity;
        product.InternalCode = request.InternalCode;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    // Deletes a product and records its old values.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FindAsync(new object[] { id }, cancellationToken);

        if (product == null)
            return NotFound();

        _context.Products.Remove(product);

        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}