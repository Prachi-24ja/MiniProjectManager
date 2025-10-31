using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniProjectManager.API.Data;

namespace MiniProjectManager.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/projects/{projectId}/[controller]")]
    public class SchedulerController : ControllerBase
    {
        private readonly AppDbContext _db;
        public SchedulerController(AppDbContext db) { _db = db; }

        [HttpPost]
        public async Task<IActionResult> Schedule(int projectId)
        {
            var tasks = await _db.ProjectTasks.Where(t => t.ProjectId == projectId && !t.IsCompleted).OrderBy(t => t.DueDate ?? DateTime.MaxValue).ToListAsync();
            var schedule = new List<object>();
            var current = DateTime.UtcNow;
            foreach (var t in tasks)
            {
                schedule.Add(new { taskId = t.Id, title = t.Title, suggestedStart = current, suggestedEnd = current.AddHours(1) });
                current = current.AddHours(1);
            }
            return Ok(new { projectId, schedule });
        }
    }
}
