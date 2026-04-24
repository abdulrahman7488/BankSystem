namespace BankSystem.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        public string TransactionNumber { get; set; } = string.Empty;

        public DateTime TransactionDate { get; set; }

        public decimal Amount { get; set; }

        public string TransactionType { get; set; } = string.Empty;

        public string Note { get; set; } = string.Empty;

        public int AccountId { get; set; }

        public Account Account { get; set; } = null!;
    }
}