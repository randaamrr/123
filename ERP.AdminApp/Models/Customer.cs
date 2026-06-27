namespace ERP.AdminApp.Models;

public class Customer
{
    public int     Id          { get; set; }
    public string  Code        { get; set; } = string.Empty;
    public string  Name        { get; set; } = string.Empty;
    public string  Phone       { get; set; } = string.Empty;
    public string  Address     { get; set; } = string.Empty;
    public decimal CreditLimit { get; set; }
    public decimal Balance     { get; set; }  // ← الدين الحالي
    public bool    IsActive    { get; set; }

    public bool   IsOverLimit => Balance >= CreditLimit;
    public string DebtColor   => IsOverLimit ? "#F44336" : "#333333";
    // للعرض في الـ UI
    public string AssignedRep { get; set; } = string.Empty;
    public decimal CurrentDebt => Balance;
}
