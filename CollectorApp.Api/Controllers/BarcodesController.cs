using AutoMapper;
using CollectorApp.Api.Data;
using CollectorApp.Api.Dtos;
using CollectorApp.Api.Exceptions;
using CollectorApp.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace CollectorApp.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BarcodesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public BarcodesController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Barcode>>> GetBarcodes()
    {
        return await _context.Barcodes.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Barcode>> GetBarcode(int id)
    {
        var barcode = await _context.Barcodes.FindAsync(id);

        if (barcode == null) 
            throw new NotFoundException($"Barcode with ID {id} not found.");

        return barcode;
    }

    [HttpPost]
    public async Task<ActionResult<BarcodeResponseDto>> PostBarcode(BarcodeCreateDto dto)
    {

        var barcode = _mapper.Map<Barcode>(dto);
        barcode.CreatedAt = DateTime.UtcNow;

        _context.Barcodes.Add(barcode);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBarcode), new { id = barcode.Id }, _mapper.Map<BarcodeResponseDto>(barcode));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBarcode(int id)
    {
        var barcode = await _context.Barcodes.FindAsync(id);
        if (barcode == null) return NotFound();

        _context.Barcodes.Remove(barcode);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}