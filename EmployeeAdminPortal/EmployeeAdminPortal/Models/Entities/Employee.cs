namespace EmployeeAdminPortal.Models.Entities;

//1. Create entity class for Employee

public class Employee
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; } //Optional property
    public decimal Salary { get; set; }
    public int? EmployeeId { get; set; }
}
