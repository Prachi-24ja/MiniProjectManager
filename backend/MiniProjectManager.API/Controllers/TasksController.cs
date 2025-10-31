using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniProjectManager.API.Data;
using MiniProjectManager.API.DTOs;
using MiniProjectManager.API.Models;
using System.Security.Claims;

namespace MiniProjectManager.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/projects/{projectId}/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TasksController(AppDbContext db) { _db = db; }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub) ?? "0");

        [HttpPost]
        public async Task<IActionResult> AddTask(int projectId, [FromBody] CreateTaskDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId && p.OwnerId == CurrentUserId);
            if (project == null) return NotFound();
            var task = new ProjectTask { Title = dto.Title, DueDate = dto.DueDate, ProjectId = projectId };
            _db.ProjectTasks.Add(task);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTask), new { projectId = projectId, taskId = task.Id }, task);
        }

        [HttpGet("{taskId}")]
        public async Task<IActionResult> GetTask(int projectId, int taskId)
        {
            var task = await _db.ProjectTasks.Include(t => t.Project).FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId && t.Project!.OwnerId == CurrentUserId);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPut("{taskId}")]
        public async Task<IActionResult> UpdateTask(int projectId, int taskId, [FromBody] UpdateTaskDto dto)
        {
            var task = await _db.ProjectTasks.Include(t => t.Project).FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId && t.Project!.OwnerId == CurrentUserId);
            if (task == null) return NotFound();
            task.Title = dto.Title;
            task.DueDate = dto.DueDate;
            task.IsCompleted = dto.IsCompleted;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{taskId}/toggle")]
        public async Task<IActionResult> ToggleTask(int projectId, int taskId)
        {
            var task = await _db.ProjectTasks.Include(t => t.Project).FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId && t.Project!.OwnerId == CurrentUserId);
            if (task == null) return NotFound();
            task.IsCompleted = !task.IsCompleted;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{taskId}")]
        public async Task<IActionResult> DeleteTask(int projectId, int taskId)
        {
            var task = await _db.ProjectTasks.Include(t => t.Project).FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId && t.Project!.OwnerId == CurrentUserId);
            if (task == null) return NotFound();
            _db.ProjectTasks.Remove(task);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
