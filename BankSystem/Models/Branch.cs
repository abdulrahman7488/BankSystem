namespace BankSystem.Models
{
    public class Branch
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public Manager Manager { get; set; } = null!;

        public ICollection<Account> Accounts { get; set; }
            = new List<Account>();
    }
}