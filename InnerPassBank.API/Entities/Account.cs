using System.ComponentModel.DataAnnotations.Schema; // Потрібно для налаштування типів БД

namespace InnerPassBank.API.Entities
{
    // abstract означає, що ми не зможемо створити запис просто "Рахунок". 
    // Ми мусимо створити конкретно "Депозит" або "Скарбничку".
    public abstract class Account
    {
        public int Id { get; set; }

        // ПИТАННЯ НА ТЕСТІ: Який тип для грошей?
        // ВІДПОВІДЬ: decimal. Double/Float мають похибку при округленні.
        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; }

        public string Currency { get; set; } = "UAH";

        // Зв'язок з Клієнтом (Foreign Key)
        public int ClientId { get; set; }
        public Client? Client { get; set; } // "?" дозволяє уникнути попереджень про null

        // Композиція згідно ЛБ3: Рахунок володіє Картками 
        public List<Card> Cards { get; set; } = new List<Card>();
    }
}