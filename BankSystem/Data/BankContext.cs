using BankSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Data
{
    public class BankContext : DbContext
    {
        public DbSet<Branch> Branches => Set<Branch>();

        public DbSet<Manager> Managers => Set<Manager>();

        public DbSet<Customer> Customers => Set<Customer>();

        public DbSet<Account> Accounts => Set<Account>();

        public DbSet<CustomerAccount> CustomerAccounts => Set<CustomerAccount>();

        public DbSet<Transaction> Transactions => Set<Transaction>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=LAPTOP-9OGKTK28\\SQLEXPRESS01;Database=BankManagementDB;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Branch>()
                .HasOne(b => b.Manager)
                .WithOne(m => m.Branch)
                .HasForeignKey<Manager>(m => m.BranchId);


            modelBuilder.Entity<Branch>()
                .HasMany(b => b.Accounts)
                .WithOne(a => a.Branch)
                .HasForeignKey(a => a.BranchId);


            modelBuilder.Entity<Account>()
                .HasMany(a => a.Transactions)
                .WithOne(t => t.Account)
                .HasForeignKey(t => t.AccountId);


            modelBuilder.Entity<CustomerAccount>()
                .HasKey(ca => new
                {
                    ca.CustomerId,
                    ca.AccountId
                });

            modelBuilder.Entity<CustomerAccount>()
                .HasOne(ca => ca.Customer)
                .WithMany(c => c.CustomerAccounts)
                .HasForeignKey(ca => ca.CustomerId);

            modelBuilder.Entity<CustomerAccount>()
                .HasOne(ca => ca.Account)
                .WithMany(a => a.CustomerAccounts)
                .HasForeignKey(ca => ca.AccountId);


            modelBuilder.Entity<Branch>().HasData(

                new Branch
                {
                    Id = 1,
                    Name = "Cairo Branch",
                    Code = "BR001",
                    Address = "Cairo",
                    PhoneNumber = "0100000000"
                },

                new Branch
                {
                    Id = 2,
                    Name = "Alex Branch",
                    Code = "BR002",
                    Address = "Alexandria",
                    PhoneNumber = "0111111111"
                }
            );

            modelBuilder.Entity<Manager>().HasData(

                new Manager
                {
                    Id = 1,
                    FullName = "Ahmed Ali",
                    Email = "ahmed@bank.com",
                    PhoneNumber = "0123456789",
                    HireDate = new DateTime(2020, 1, 1),
                    BranchId = 1
                },

                new Manager
                {
                    Id = 2,
                    FullName = "Sara Mohamed",
                    Email = "sara@bank.com",
                    PhoneNumber = "0199999999",
                    HireDate = new DateTime(2021, 5, 10),
                    BranchId = 2
                }
            );
        }
    }
}