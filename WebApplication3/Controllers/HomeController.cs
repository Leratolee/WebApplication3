using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication3.Models;


namespace WebApplication3.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult SubmitClaim()
        {
            return View();
        }
        public IActionResult ClaimTracking()
        {
            return View();
        }
        public IActionResult CoordinatorApproval()
        {
            return View();
        }
        public IActionResult HRBoard()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public class ClaimsController : Controller
        {
            public IActionResult SubmitClaimform(WebApplication3 claim)
            {
                if (claim == null)
                    return BadRequest();

                if (claim.HoursWorked <= 0 || claim.HourlyRate <= 0)
                    return BadRequest();

                if (claim.File == null || claim.File.Length == 0)
                    return BadRequest();

                // pretend we save claim
                return Ok("Claim submitted successfully");
            }
        }

        public class WebApplication3
        {
            public string FullNames { get; set; }
            public int HoursWorked { get; set; }
            public decimal HourlyRate { get; set; }
            public string Month { get; set; }
            public string Notes { get; set; }
            public IFormFile File { get; set; }
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

    

