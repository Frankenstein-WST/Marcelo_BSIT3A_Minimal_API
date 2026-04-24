using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Marcelo_BSIT3A_API.Data;
using Marcelo_BSIT3A_API.Models;

namespace Marcelo_BSIT3A_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public DepartmentsController(ApplicationDbContext db) { _db = db; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Department>>> GetAll()
            => Ok(await _db.Departments.ToListAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<Department>> GetById(int id)
        {
            var dept = await _db.Departments.FindAsync(id);
            return dept == null ? NotFound(new { message = "Department not found" }) : Ok(dept);
        }

        [HttpPost]
        public async Task<ActionResult<Department>> Create(Department dept)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _db.Departments.Add(dept);
            await _db.SaveChangesAsync();
            return Ok(dept);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Department dept)
        {
            if (id != dept.DepartmentId)
                return BadRequest(new { message = "ID mismatch" });
            var existing = await _db.Departments.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Department not found" });
            existing.Name = dept.Name;
            existing.Description = dept.Description;
            await _db.SaveChangesAsync();
            return Ok(new { message = "Department updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _db.Departments.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Department not found" });
            _db.Departments.Remove(existing);
            await _db.SaveChangesAsync();
            return Ok(new { message = "Department deleted successfully" });
        }
    }
}