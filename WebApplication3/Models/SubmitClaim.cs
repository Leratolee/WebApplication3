using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.Models
{
    public class SubmitClaim : Controller
    {
        public IActionResult Index()
        {
            return View();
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
            public string Status { get; set; } = "Pending";  // Pending → Coordinator → HR
        }

    }
}
