namespace BankSystem.Models
{
    public class CustomerAccount
    {
        public int CustomerId { get; set; }

        public Customer Customer { get; set; } = null!;

        public int AccountId { get; set; }

        public Account Account { get; set; } = null!;

        public DateTime OwnershipStartDate { get; set; }

        public string OwnershipType { get; set; } = string.Empty;

        public bool AccountStatus { get; set; }
    }
}