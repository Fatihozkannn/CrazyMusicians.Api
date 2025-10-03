using CrazyMusicians.Api.Data;
using CrazyMusicians.Api.DTOs;
using CrazyMusicians.Api.Models;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrazyMusicians.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class MusiciansController : ControllerBase
{
    private readonly AppDbContext _context;

    public MusiciansController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MusicianDto>>> GetAll()
    {
        var items = await _context.Musicians
            .OrderBy(m => m.Id)
            .Select(m => new MusicianDto { Id = m.Id, Name = m.Name, Profession = m.Profession, FunFeature = m.FunFeature })
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MusicianDto>> GetById(int id)
    {
        var m = await _context.Musicians.FindAsync(id);
        if (m == null) return NotFound();
        return Ok(new MusicianDto { Id = m.Id, Name = m.Name, Profession = m.Profession, FunFeature = m.FunFeature });
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<MusicianDto>>> Search([FromQuery] string? term, [FromQuery] int page = 1, [FromQuery] int pageSize = 5)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0 || pageSize > 50) pageSize = 5;

        var q = _context.Musicians.AsQueryable();

        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim().ToLower();
            q = q.Where(x => x.Name.ToLower().Contains(t) || x.Profession.ToLower().Contains(t) || x.FunFeature.ToLower().Contains(t));
        }

        var result = await q
            .OrderBy(m => m.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new MusicianDto { Id = m.Id, Name = m.Name, Profession = m.Profession, FunFeature = m.FunFeature })
            .ToListAsync();

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<MusicianDto>> Create([FromBody] CreateMusicianDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var m = new Musician { Name = dto.Name.Trim(), Profession = dto.Profession.Trim(), FunFeature = dto.FunFeature.Trim() };
        _context.Musicians.Add(m);
        await _context.SaveChangesAsync();

        var res = new MusicianDto { Id = m.Id, Name = m.Name, Profession = m.Profession, FunFeature = m.FunFeature };
        return CreatedAtAction(nameof(GetById), new { version = "1.0", id = m.Id }, res);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMusicianDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var m = await _context.Musicians.FindAsync(id);
        if (m == null) return NotFound();

        m.Name = dto.Name.Trim();
        m.Profession = dto.Profession.Trim();
        m.FunFeature = dto.FunFeature.Trim();

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id, [FromBody] JsonPatchDocument<UpdateMusicianDto> patchDoc)
    {
        if (patchDoc == null) return BadRequest();

        var m = await _context.Musicians.FindAsync(id);
        if (m == null) return NotFound();

        var dto = new UpdateMusicianDto { Name = m.Name, Profession = m.Profession, FunFeature = m.FunFeature };
        patchDoc.ApplyTo(dto, ModelState);

        if (!TryValidateModel(dto)) return BadRequest(ModelState);

        m.Name = dto.Name.Trim();
        m.Profession = dto.Profession.Trim();
        m.FunFeature = dto.FunFeature.Trim();

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var m = await _context.Musicians.FindAsync(id);
        if (m == null) return NotFound();

        _context.Musicians.Remove(m);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
