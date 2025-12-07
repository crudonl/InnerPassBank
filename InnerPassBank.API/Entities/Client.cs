using System.Security.Principal;

namespace InnerPassBank.API.Entities
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty; // Паролі зберігаємо тільки як хеш!

        // Навігаційна властивість: Один клієнт -> Багато рахунків
        // Entity Framework автоматично зрозуміє, що це зв'язок "один-до-багатьох"
        public List<Account> Accounts { get; set; } = new List<Account>();
    }
}