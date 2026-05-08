using AutoMapper;
using CollectorApp.Api.Data;
using CollectorApp.Api.Dtos;
using CollectorApp.Api.Exceptions;
using CollectorApp.Api.Interfaces;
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
    private readonly IBarcodeService _barcodeService;

    public BarcodesController(IBarcodeService barcodeService)
    {
        _barcodeService = barcodeService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BarcodeResponseDto>>> GetBarcodes()
    {
        return Ok(await _barcodeService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BarcodeResponseDto>> GetBarcode(int id)
    {
        return Ok(await _barcodeService.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<BarcodeResponseDto>> PostBarcode(BarcodeCreateDto dto)
    {

        var response = await _barcodeService.CreateAsync(dto);

        return CreatedAtAction(nameof(GetBarcode), new { id = response.Id }, response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBarcode(int id)
    {
        await _barcodeService.DeleteAsync(id);
        return NoContent();
    }
}