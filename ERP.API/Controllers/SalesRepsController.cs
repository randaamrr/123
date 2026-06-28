using ERP.Application.Interfaces;
using ERP.Domain.Enums;
using ERP.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SalesRepsController : ControllerBase
{
    private readonly AppDbContext _context;

    public SalesRepsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var reps = await _context.Users
            .Where(u => u.Role == UserRole.SalesRep)
            .Select(u => new
            {
                u.Id,
                u.Username,
                u.FullName,
                u.IsActive
            })
            .ToListAsync();

        var today = DateTime.UtcNow.Date;
        var result = new List<object>();

        foreach (var rep in reps)
        {
            var todayInvoices = await _context.Invoices
                .Where(i => i.SalesRepId == rep.Id && i.InvoiceDate.Date == today)
                .ToListAsync();

            result.Add(new
            {
                rep.Id,
                rep.Username,
                rep.FullName,
                rep.IsActive,
                TodaySales   = todayInvoices.Sum(i => i.NetAmount),
                InvoiceCount = todayInvoices.Count
            });
        }

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var rep = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id && u.Role == UserRole.SalesRep);

        if (rep == null) return NotFound();

        var today = DateTime.UtcNow.Date;
        var todayInvoices = await _context.Invoices
            .Where(i => i.SalesRepId == id && i.InvoiceDate.Date == today)
            .ToListAsync();

        return Ok(new
        {
            rep.Id,
            rep.Username,
            rep.FullName,
            rep.IsActive,
            TodaySales   = todayInvoices.Sum(i => i.NetAmount),
            InvoiceCount = todayInvoices.Count
        });
    }

    [HttpPatch("{id}/toggle")]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var rep = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id && u.Role == UserRole.SalesRep);

        if (rep == null) return NotFound();

        rep.IsActive = !rep.IsActive;
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
