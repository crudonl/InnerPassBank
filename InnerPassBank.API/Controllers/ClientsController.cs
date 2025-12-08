using InnerPassBank.API.Entities;
using InnerPassBank.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InnerPassBank.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly InnerPassDbContext _context;

        // Впроваджуємо базу даних через конструктор
        public ClientsController(InnerPassDbContext context)
        {
            _context = context;
        }

        // 1. Отримати всіх клієнтів (GET: api/clients)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Client>>> GetClients()
        {
            return await _context.Clients.AsNoTracking().ToListAsync();
        }

        // 2. Отримати клієнта по ID (GET: api/clients/5)
        [HttpGet("{id}")]
        public async Task<ActionResult<Client>> GetClient(int id)
        {
            var client = await _context.Clients.FindAsync(id);

            if (client == null)
            {
                return NotFound();
            }

            return client;
        }

        // 3. Створити клієнта (POST: api/clients)
        [HttpPost]
        public async Task<ActionResult<Client>> CreateClient(Client client)
        {
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetClient), new { id = client.Id }, client);
        }
    }
}