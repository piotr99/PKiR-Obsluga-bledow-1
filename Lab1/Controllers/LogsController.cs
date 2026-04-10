using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab1.Models;
using Lab1.Data;

namespace Lab1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogsController : Controller
    {
        private readonly ILogger _logger;
        private readonly ApplicationDbContext _dbContext;
        public LogsController(ILogger<LogsController> logger, ApplicationDbContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Log>>> GetAll()
        {
            try
            {
            _logger.LogInformation("Fetching all logs from the database.");
            var logs = await _dbContext.Logs
                .OrderByDescending(x => x.TimeStamp)
                .ToListAsync();

            return Ok(logs);
            }
            catch
            {
                _logger.LogError("Failed to fetch logs from the database.");
                return NotFound();
            }
        }
    }
}
