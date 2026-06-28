using ERP.Application.DTOs;
using ERP.Domain.Entities;
using ERP.Domain.Enums;
using ERP.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LocationController : ControllerBase
{
    private readonly AppDbContext _context;
    private const double MaxDistanceMeters = 50.0;

    public LocationController(AppDbContext context)
    {
        _context = context;
    }

    // ① المندوب يبعت موقعه
    [HttpPost("update")]
    public async Task<IActionResult> UpdateLocation([FromBody] SendLocationDto dto)
    {
        var repIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(repIdClaim, out int repId))
            return Unauthorized();

        var log = new RepLocationLog
        {
            RepId     = repId,
            Latitude  = dto.Latitude,
            Longitude = dto.Longitude,
            CreatedAt = DateTime.UtcNow
        };

        _context.RepLocationLogs.Add(log);
        await _context.SaveChangesAsync();

        return Ok(new { message = "تم تحديث الموقع" });
    }

    // ② الأدمن يشوف آخر موقع لكل المناديب
    [HttpGet("reps")]
    public async Task<ActionResult<List<RepLocationDto>>> GetAllRepsLocations()
    {
        var reps = await _context.Users
            .Where(u => u.Role == UserRole.SalesRep && u.IsActive)
            .ToListAsync();

        var result = new List<RepLocationDto>();

        foreach (var rep in reps)
        {
            var lastLog = await _context.RepLocationLogs
                .Where(l => l.RepId == rep.Id)
                .OrderByDescending(l => l.CreatedAt)
                .FirstOrDefaultAsync();

            if (lastLog != null)
            {
                result.Add(new RepLocationDto
                {
                    RepId     = rep.Id,
                    RepName   = rep.FullName,
                    Latitude  = lastLog.Latitude,
                    Longitude = lastLog.Longitude,
                    LastSeen  = lastLog.CreatedAt
                });
            }
        }

        return Ok(result);
    }

    // ③ التحقق من قرب المندوب من العميل (50 متر)
    [HttpPost("check-proximity")]
    public async Task<ActionResult<ProximityResultDto>> CheckProximity([FromBody] CheckProximityDto dto)
    {
        var customer = await _context.Customers.FindAsync(dto.CustomerId);
        if (customer == null) return NotFound("العميل غير موجود");

        // لو العميل مفيش له إحداثيات → رفض
        if (customer.Latitude == null || customer.Longitude == null)
            return Ok(new ProximityResultDto
            {
                IsNearby       = false,
                DistanceMeters = 0,
                GpsOverride    = false
            });

        double distance = CalculateDistance(
            dto.RepLatitude, dto.RepLongitude,
            customer.Latitude.Value, customer.Longitude.Value);

        return Ok(new ProximityResultDto
        {
            IsNearby       = distance <= MaxDistanceMeters,
            DistanceMeters = Math.Round(distance, 1),
            GpsOverride    = false
        });
    }

    // ④ المدير يفتح الفاتورة يدوي (Override)
    [HttpPost("override/{customerId}")]
    [Authorize] // ممكن تضيفي [Authorize(Roles = "Admin")] لو عندك Roles
    public async Task<IActionResult> OverrideProximity(int customerId)
    {
        var customer = await _context.Customers.FindAsync(customerId);
        if (customer == null) return NotFound();

        // بنرجع Override Token مؤقت صالح 10 دقايق
        var overrideToken = $"OVR-{customerId}-{DateTime.UtcNow.Ticks}";
        // في الإنتاج نحطها في Cache أو DB - دلوقتي بنرجعها بس
        return Ok(new { overrideToken, expiresAt = DateTime.UtcNow.AddMinutes(10) });
    }

    // Haversine Formula - حساب المسافة بين نقطتين
    private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371000; // نصف قطر الأرض بالمتر
        double dLat = ToRad(lat2 - lat1);
        double dLon = ToRad(lon2 - lon1);
        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double ToRad(double deg) => deg * Math.PI / 180;
}
