using System.ComponentModel.DataAnnotations.Schema;

namespace InnerPassBank.API.Entities
{
    // Спадкування від Account (: Account)
    // Deposit автоматично отримує Id, Balance, ClientId від "батька".
    public class Deposit : Account
    {
        public double InterestRate { get; set; } // Відсоткова ставка
        public int TermMonths { get; set; }      // Термін вкладу

        [Column(TypeName = "decimal(18,2)")]
        public decimal AccruedInterest { get; set; } // Нараховані відсотки
    }
}