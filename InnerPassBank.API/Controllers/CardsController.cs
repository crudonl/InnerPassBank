using System.Security.Cryptography;
using System.Text;
using InnerPassBank.API.Entities;
using InnerPassBank.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InnerPassBank.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CardsController : ControllerBase
    {
        private readonly InnerPassDbContext _context;

        public CardsController(InnerPassDbContext context)
        {
            _context = context;
        }

        // 1. ОТРИМАТИ КАРТКИ ЗА ID РАХУНКУ
        // GET: api/cards/account/2
        [HttpGet("account/{accountId}")]
        public async Task<ActionResult<IEnumerable<Card>>> GetCardsByAccount(int accountId)
        {
            var cards = await _context.Cards
                .Where(c => c.AccountId == accountId)
                .AsNoTracking()
                .ToListAsync();

            return Ok(cards);
        }

        // 2. ВИПУСТИТИ НОВУ КАРТКУ
        // POST: api/cards/issue
        [HttpPost("issue")]
        public async Task<ActionResult<Card>> IssueCard(CreateCardRequest request)
        {
            // Перевіряємо, чи існує рахунок
            var account = await _context.Accounts.FindAsync(request.AccountId);
            if (account == null)
                return NotFound("Account not found");

            // Генеруємо випадковий номер картки (16 цифр)
            string cardNumber = GenerateRandomCardNumber();

            // Генеруємо CVV (3 цифри)
            string cvv = new Random().Next(100, 999).ToString();

            // Хешуємо PIN-код (безпека!)
            string pinHash = HashPin(request.Pin);

            var newCard = new Card
            {
                AccountId = request.AccountId,
                CardNumber = cardNumber,
                CVV = cvv,
                ExpiryDate = DateTime.UtcNow.AddYears(4), // Картка дійсна 4 роки
                PINHash = pinHash,
                IsBlocked = false
            };

            _context.Cards.Add(newCard);
            await _context.SaveChangesAsync();

            return Ok(newCard);
        }

        // --- ДОПОМІЖНІ МЕТОДИ (PRIVATES) ---

        // Генерація псевдо-випадкового номера картки
        private string GenerateRandomCardNumber()
        {
            var random = new Random();
            string start = "4149"; // Типовий початок для Visa
            string part2 = random.Next(1000, 9999).ToString();
            string part3 = random.Next(1000, 9999).ToString();
            string part4 = random.Next(1000, 9999).ToString();
            return $"{start}{part2}{part3}{part4}";
        }

        // Хешування PIN-коду (SHA256)
        // Ми перетворюємо "1234" у "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4"
        private string HashPin(string pin)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(pin));
            return Convert.ToHexString(bytes);
        }
    }

    // DTO для запиту
    public class CreateCardRequest
    {
        public int AccountId { get; set; }
        public string Pin { get; set; } = string.Empty; // Клієнт задає пін-код при створенні
    }
}