using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Marcelo_BSIT3A_API.Data;
using Marcelo_BSIT3A_API.Models;

namespace Marcelo_BSIT3A_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public EmployeesController(ApplicationDbContext db) { _db = db; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetAll()
            => Ok(await _db.Employees.Include(e => e.Department).ToListAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetById(int id)
        {
            var emp = await _db.Employees.Include(e => e.Department).FirstOrDefaultAsync(e => e.EmployeeId == id);
            return emp == null ? NotFound(new { message = "Employee not found" }) : Ok(emp);
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> Create(Employee emp)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _db.Employees.Add(emp);
            await _db.SaveChangesAsync();
            return Ok(emp);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Employee emp)
        {
            if (id != emp.EmployeeId)
                return BadRequest(new { message = "ID mismatch" });
            var existing = await _db.Employees.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Employee not found" });
            existing.FirstName = emp.FirstName;
            existing.LastName = emp.LastName;
            existing.Email = emp.Email;
            existing.Salary = emp.Salary;
            existing.DepartmentId = emp.DepartmentId;
            await _db.SaveChangesAsync();
            return Ok(new { message = "Employee updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _db.Employees.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Employee not found" });
            _db.Employees.Remove(existing);
            await _db.SaveChangesAsync();
            return Ok(new { message = "Employee deleted successfully" });
        }
    }
}