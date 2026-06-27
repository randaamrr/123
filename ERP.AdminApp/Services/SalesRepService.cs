using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class SalesRepService
{
    private const bool UseMockData = true;

    private static readonly List<SalesRep> _mockReps = new()
    {
        new SalesRep { Id=1, Name="أحمد سالم",  Phone="01001111111", LastLocation="القاهرة - مدينة نصر",    LastSeen=DateTime.Now.AddMinutes(-10), TodaySales=4250,  InvoiceCount=5 },
        new SalesRep { Id=2, Name="محمود علي",   Phone="01002222222", LastLocation="الإسكندرية - سيدي بشر", LastSeen=DateTime.Now.AddMinutes(-45), TodaySales=2100,  InvoiceCount=3 },
        new SalesRep { Id=3, Name="سارة محمد",   Phone="01003333333", LastLocation="الجيزة - المهندسين",    LastSeen=DateTime.Now.AddHours(-2),    TodaySales=6800,  InvoiceCount=8 },
        new SalesRep { Id=4, Name="علي حسن",     Phone="01004444444", LastLocation="القاهرة - عين شمس",     LastSeen=DateTime.Now.AddHours(-5),    TodaySales=0,     InvoiceCount=0 },
    };

    public Task<List<SalesRep>> GetAllRepsAsync() =>
        Task.FromResult(UseMockData ? _mockReps.ToList() : new List<SalesRep>());
}
