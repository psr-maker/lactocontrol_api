using LactoSurControl_web.DB_Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static LactoSurControl_web.Models.LsControl;
namespace LactoSurControl_web.Controllers
{
    [Route("api/Dashboard")]
    [ApiController]
    public class DashboardController : ControllerBase
    {

        private readonly ApplicationDbContext _context;


        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }



        [HttpPost("getdealerchange")]
        public async Task<IActionResult> Create(DealerChangeHistoryDto dto)
        {

            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.UId == dto.UserId);


            if (user == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "User not found"
                });
            }


            var history = new DealerchangeHistory
            {
                UserId = dto.UserId,

                Name = user.Name,

                Date = DateTime.Now,

                Dealer1 = dto.Dealer1,

                Dealer2 = dto.Dealer2,

                Dealer3 = dto.Dealer3
            };


            _context.DealerchangeHistory.Add(history);


            await _context.SaveChangesAsync();


            return Ok(new
            {
                success = true,
                message = "Dealer history saved",
                data = history
            });
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {

            var totalChanges = await _context.DealerchangeHistory.CountAsync();

            var totalUsers = await _context.Users.CountAsync();

            var activeUsers = await _context.Users
                .Where(x => x.Status == true)
                .CountAsync();


            var inactiveUsers = await _context.Users
                .Where(x => x.Status == false)
                .CountAsync();



            return Ok(new
            {
                totalChanges,
                totalUsers,
                activeUsers,
                inactiveUsers
            });

        }



        // Audit History
        [HttpGet("history")]
        public async Task<IActionResult> GetHistory()
        {

            var history = await _context.DealerchangeHistory
                .OrderByDescending(x => x.Date)
                .ToListAsync();


            return Ok(history);

        }

        // GET: api/Dashboard/history/5
        [HttpGet("userhistory/{userId}")]
        public async Task<IActionResult> GetHistory(int userId)
        {
            var history = await _context.DealerchangeHistory
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.Date)
                .ToListAsync();

            return Ok(history);
        }
    }
}