using System.ComponentModel.DataAnnotations.Schema;

namespace InnerPassBank.API.Entities
{
    public class Transaction
    {
        public int Id { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow; // Час операції

        // Звідки гроші (може бути null, якщо це поповнення через термінал)
        public int? SourceAccountId { get; set; }

        // Куди гроші
        public int DestinationAccountId { get; set; }

        // Тип операції (Transfer, Deposit, Withdrawal)
        public string Type { get; set; } = "Transfer";
    }
}