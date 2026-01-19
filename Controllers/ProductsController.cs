using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskApi.Data.Context;
using TaskApi.DTOs;
using TaskApi.Entities;

namespace TaskApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAll()
    {
        var products = await _context.Products
            .OrderByDescending(p => p.Id)
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
            return NotFound(new { message = $"Product with id={id} not found." });

        return Ok(product);
    }

   
    [HttpGet("by-name")]
    public async Task<ActionResult<List<Product>>> GetByName([FromQuery] string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return BadRequest(new { message = "Query parameter 'name' is required." });

        var products = await _context.Products
            .Where(p => p.Name.Contains(name))
            .OrderByDescending(p => p.Id)
            .ToListAsync();

        return Ok(products);
    }

    
    [HttpPost]
    public async Task<ActionResult<Product>> Create([FromBody] ProductCreateDto dto)
    {
        if (dto is null)
            return BadRequest(new { message = "Request body is required." });

        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new { message = "Name is required." });

        if (dto.Name.Length > 200)
            return BadRequest(new { message = "Name must be <= 200 characters." });

        if (dto.Price < 0)
            return BadRequest(new { message = "Price must be >= 0." });

        var product = new Product
        {
            Name = dto.Name.Trim(),
            Price = dto.Price,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

   
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProductUpdateDto dto)
    {
        if (dto is null)
            return BadRequest(new { message = "Request body is required." });

        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new { message = "Name is required." });

        if (dto.Name.Length > 200)
            return BadRequest(new { message = "Name must be <= 200 characters." });

        if (dto.Price < 0)
            return BadRequest(new { message = "Price must be >= 0." });

        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
            return NotFound(new { message = $"Product with id={id} not found." });

        product.Name = dto.Name.Trim();
        product.Price = dto.Price;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
            return NotFound(new { message = $"Product with id={id} not found." });

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent(); // 204
    }
}