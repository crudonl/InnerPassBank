using InnerPassBank.API.Entities;
using InnerPassBank.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InnerPassBank.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly InnerPassDbContext _context;

        public AccountsController(InnerPassDbContext context)
        {
            _context = context;
        }

        // 1. ОТРИМАТИ ВСІ РАХУНКИ (GET: api/accounts)
        // Включаючи інформацію про власника (.Include)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Account>>> GetAccounts()
        {
            return await _context.Accounts
                .Include(a => a.Client) // ЖАДІБНЕ ЗАВАНТАЖЕННЯ (Eager Loading): підтягни також дані клієнта
                .AsNoTracking()
                .ToListAsync();
        }

        // 2. ВІДКРИТИ ДЕПОЗИТ (POST: api/accounts/deposit)
        // Тут ми приймаємо не Entity, а спеціальний набір даних (DTO)
        [HttpPost("deposit")]
        public async Task<ActionResult<Deposit>> OpenDeposit(CreateDepositRequest request)
        {
            // А. Перевіряємо, чи існує клієнт
            var client = await _context.Clients.FindAsync(request.ClientId);
            if (client == null)
            {
                return NotFound($"Client with ID {request.ClientId} not found.");
            }

            // Б. Створюємо Депозит
            var deposit = new Deposit
            {
                ClientId = request.ClientId,
                Balance = request.Amount,
                Currency = "UAH",
                InterestRate = request.InterestRate,
                TermMonths = request.TermMonths,
                AccruedInterest = 0
            };

            // В. Зберігаємо
            _context.Deposits.Add(deposit); // EF сам зрозуміє, що це треба пхати в таблицю Accounts
            await _context.SaveChangesAsync();

            return Ok(deposit);
        }
    }

    // DTO (Data Transfer Object) - клас-контейнер для вхідних даних
    // Ми використовуємо його, щоб не змушувати клієнта слати складний JSON
    public class CreateDepositRequest
    {
        public int ClientId { get; set; }
        public decimal Amount { get; set; }
        public double InterestRate { get; set; }
        public int TermMonths { get; set; }
    }
}