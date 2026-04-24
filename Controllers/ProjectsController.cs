using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Marcelo_BSIT3A_API.Data;
using Marcelo_BSIT3A_API.Models;

namespace Marcelo_BSIT3A_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public ProjectsController(ApplicationDbContext db) { _db = db; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Project>>> GetAll()
            => Ok(await _db.Projects.Include(p => p.Client).ToListAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<Project>> GetById(int id)
        {
            var proj = await _db.Projects.Include(p => p.Client).FirstOrDefaultAsync(p => p.ProjectId == id);
            return proj == null ? NotFound(new { message = "Project not found" }) : Ok(proj);
        }

        [HttpPost]
        public async Task<ActionResult<Project>> Create(Project proj)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _db.Projects.Add(proj);
            await _db.SaveChangesAsync();
            return Ok(proj);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Project proj)
        {
            if (id != proj.ProjectId)
                return BadRequest(new { message = "ID mismatch" });
            var existing = await _db.Projects.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Project not found" });
            existing.ProjectName = proj.ProjectName;
            existing.Budget = proj.Budget;
            existing.StartDate = proj.StartDate;
            existing.IsActive = proj.IsActive;
            existing.ClientId = proj.ClientId;
            await _db.SaveChangesAsync();
            return Ok(new { message = "Project updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _db.Projects.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Project not found" });
            _db.Projects.Remove(existing);
            await _db.SaveChangesAsync();
            return Ok(new { message = "Project deleted successfully" });
        }
    }
}