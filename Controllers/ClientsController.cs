using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Marcelo_BSIT3A_API.Data;
using Marcelo_BSIT3A_API.Models;

namespace Marcelo_BSIT3A_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public ClientsController(ApplicationDbContext db) { _db = db; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Client>>> GetAll()
            => Ok(await _db.Clients.ToListAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<Client>> GetById(int id)
        {
            var client = await _db.Clients.FindAsync(id);
            return client == null ? NotFound(new { message = "Client not found" }) : Ok(client);
        }

        [HttpPost]
        public async Task<ActionResult<Client>> Create(Client client)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _db.Clients.Add(client);
            await _db.SaveChangesAsync();
            return Ok(client);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Client client)
        {
            if (id != client.ClientId)
                return BadRequest(new { message = "ID mismatch" });
            var existing = await _db.Clients.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Client not found" });
            existing.CompanyName = client.CompanyName;
            existing.ContactEmail = client.ContactEmail;
            existing.PhoneNumber = client.PhoneNumber;
            await _db.SaveChangesAsync();
            return Ok(new { message = "Client updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _db.Clients.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Client not found" });
            _db.Clients.Remove(existing);
            await _db.SaveChangesAsync();
            return Ok(new { message = "Client deleted successfully" });
        }
    }
}