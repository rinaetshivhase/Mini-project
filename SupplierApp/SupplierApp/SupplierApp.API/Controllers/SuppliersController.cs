using Microsoft.AspNetCore.Mvc;
using SupplierApp.API.DTOs;
using SupplierApp.Repository.Models;
using SupplierApp.Repository.Repositories;

namespace SupplierApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierRepository _repo;

    public SuppliersController(ISupplierRepository repo)
    {
        _repo = repo;
    }

    // GET api/suppliers
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SupplierDto>>> GetAll()
    {
        var suppliers = await _repo.GetAllAsync();
        return Ok(suppliers.Select(ToDto));
    }

    // GET api/suppliers/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<SupplierDto>> GetById(int id)
    {
        var supplier = await _repo.GetByIdAsync(id);
        return supplier is null ? NotFound() : Ok(ToDto(supplier));
    }

    // GET api/suppliers/search?name=eskom
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<SupplierDto>>> Search([FromQuery] string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return BadRequest("Search term cannot be empty.");

        var results = await _repo.SearchByNameAsync(name);
        return Ok(results.Select(ToDto));
    }

    // POST api/suppliers
    [HttpPost]
    public async Task<ActionResult<SupplierDto>> Create([FromBody] CreateSupplierDto dto)
    {
        var supplier = new Supplier
        {
            Code        = dto.Code.Trim(),
            Name        = dto.Name.Trim(),
            TelephoneNo = dto.TelephoneNo.Trim()
        };

        var created = await _repo.AddAsync(supplier);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, ToDto(created));
    }

    // PUT api/suppliers/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<SupplierDto>> Update(int id, [FromBody] UpdateSupplierDto dto)
    {
        var updated = await _repo.UpdateAsync(id, new Supplier
        {
            Name        = dto.Name.Trim(),
            TelephoneNo = dto.TelephoneNo.Trim()
        });

        return updated is null ? NotFound() : Ok(ToDto(updated));
    }

    // DELETE api/suppliers/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repo.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    // ── helpers ──────────────────────────────────────────────────────────────
    private static SupplierDto ToDto(Supplier s)
        => new(s.Id, s.Code, s.Name, s.TelephoneNo, s.CreatedAt, s.UpdatedAt);
}
