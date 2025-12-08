using InnerPassBank.API.Entities;
using InnerPassBank.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InnerPassBank.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly InnerPassDbContext _context;

        public TransactionsController(InnerPassDbContext context)
        {
            _context = context;
        }

        // POST: api/transactions/transfer
        [HttpPost("transfer")]
        public async Task<IActionResult> MakeTransfer(TransferRequest request)
        {
            // 1. Початок Транзакції БД (Це ACID - Atomic, Consistent, Isolated, Durable)
            // Якщо щось піде не так, ми скасуємо ВСІ зміни.
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 2. Знаходимо рахунки
                var fromAccount = await _context.Accounts.FindAsync(request.FromAccountId);
                var toAccount = await _context.Accounts.FindAsync(request.ToAccountId);

                if (fromAccount == null || toAccount == null)
                    return BadRequest("Invalid account IDs.");

                // 3. Перевіряємо баланс
                if (fromAccount.Balance < request.Amount)
                    return BadRequest("Insufficient funds.");

                // 4. Рух коштів
                fromAccount.Balance -= request.Amount;
                toAccount.Balance += request.Amount;

                // 5. Записуємо в історію
                var historyRecord = new Transaction
                {
                    SourceAccountId = fromAccount.Id,
                    DestinationAccountId = toAccount.Id,
                    Amount = request.Amount,
                    Timestamp = DateTime.UtcNow,
                    Type = "Transfer"
                };
                _context.Transactions.Add(historyRecord);

                // 6. Зберігаємо зміни
                await _context.SaveChangesAsync();

                // 7. Підтверджуємо транзакцію БД
                await transaction.CommitAsync();

                return Ok(new { Message = "Transfer successful", TransactionId = historyRecord.Id });
            }
            catch (Exception ex)
            {
                // Якщо помилка - скасовуємо все
                await transaction.RollbackAsync();
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
    }

    // DTO
    public class TransferRequest
    {
        public int FromAccountId { get; set; } // ID рахунку-відправника (наприклад, 2)
        public int ToAccountId { get; set; }   // ID рахунку-отримувача
        public decimal Amount { get; set; }
    }
}