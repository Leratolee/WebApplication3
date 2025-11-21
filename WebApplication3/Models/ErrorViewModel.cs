namespace WebApplication3.Models;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;




public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}

public class ApplicationUser : IdentityUser
{
    public string Fullnames { get; set; }
}
public class ClaimSubmission
{
    public int Id { get; set; }
    public string LecturerId { get; set; }
    public string FullNames { get; set; }
    public int HoursWorked { get; set; }
    public decimal HourlyRate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Month { get; set; }
    public string Notes { get; set; }
    public string Status { get; set; } = "Pending";
}

