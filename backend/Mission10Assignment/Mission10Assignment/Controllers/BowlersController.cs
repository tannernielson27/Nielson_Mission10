using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission10Assignment.Data;

namespace Mission10Assignment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BowlersController : ControllerBase
    {
        private readonly BowlingDbContext _context;

        public BowlersController(BowlingDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetBowlers()
        {
            var bowlers = await _context.Bowlers
                .Include(b => b.Team)
                .Where(b => b.Team != null && (b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks"))
                .Select(b => new
                {
                    b.BowlerId,
                    b.FirstName,
                    b.MiddleInit,
                    b.LastName,
                    TeamName = b.Team!.TeamName,
                    b.Address,
                    b.City,
                    b.State,
                    b.Zip,
                    b.PhoneNumber
                })
                .ToListAsync();

            return Ok(bowlers);
        }
    }
}
