namespace InnerPassBank.API.Entities
{
    public class Card
    {
        public int Id { get; set; }
        public string CardNumber { get; set; } = string.Empty; // 16 цифр
        public string CVV { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public string PINHash { get; set; } = string.Empty;
        public bool IsBlocked { get; set; } = false;

        // Зовнішній ключ (Foreign Key) до Рахунку
        public int AccountId { get; set; }
        public Account? Account { get; set; }
    }
}