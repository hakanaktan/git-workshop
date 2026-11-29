using GitWorkshop.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace GitWorkshop.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> Products =
    [
        new() { Id = 1, Name = "Laptop", Price = 45000m },
        new() { Id = 2, Name = "Mouse", Price = 750m },
        new() { Id = 3, Name = "Keyboard", Price = 1500m }
    ];

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll() => Ok(Products);

    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public ActionResult<Product> Create(Product product)
    {
        product.Id = Products.Count == 0 ? 1 : Products.Max(p => p.Id) + 1;
        Products.Add(product);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Product product)
    {
        var existing = Products.FirstOrDefault(p => p.Id == id);
        if (existing is null) return NotFound();

        existing.Name = product.Name;
        existing.Price = product.Price;
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var existing = Products.FirstOrDefault(p => p.Id == id);
        if (existing is null) return NotFound();

        Products.Remove(existing);
        return NoContent();
    }
}