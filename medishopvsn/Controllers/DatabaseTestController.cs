using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using System.Diagnostics;

namespace Project.Controllers
{
    public class DatabaseTestController : Controller
    {
        private readonly CandidateContext _context;

        public DatabaseTestController(CandidateContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> TestConnection()
        {
            try
            {
                var stopwatch = Stopwatch.StartNew();
                
                // Test basic connection
                var canConnect = await _context.Database.CanConnectAsync();
                stopwatch.Stop();
                
                var result = new
                {
                    CanConnect = canConnect,
                    ConnectionTime = stopwatch.ElapsedMilliseconds,
                    ConnectionString = _context.Database.GetConnectionString(),
                    Timestamp = DateTime.Now
                };

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    CanConnect = false,
                    Error = ex.Message,
                    InnerException = ex.InnerException?.Message,
                    Timestamp = DateTime.Now
                });
            }
        }

        public async Task<IActionResult> TestQuery()
        {
            try
            {
                var stopwatch = Stopwatch.StartNew();
                
                // Test a simple query
                var cartCount = await _context.Carts.CountAsync();
                stopwatch.Stop();
                
                var result = new
                {
                    Success = true,
                    CartCount = cartCount,
                    QueryTime = stopwatch.ElapsedMilliseconds,
                    Timestamp = DateTime.Now
                };

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Success = false,
                    Error = ex.Message,
                    InnerException = ex.InnerException?.Message,
                    Timestamp = DateTime.Now
                });
            }
        }
    }
}
