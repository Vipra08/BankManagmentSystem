using BankManagmentSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Transactions;
using Transaction = BankManagmentSystem.Models.Transaction;

namespace BankManagmentSystem.Data
{
    public class BankDbContext:DbContext
    {
        public BankDbContext(DbContextOptions<BankDbContext>options):base(options)
        {

        }
        public DbSet<BankAccount>BankAccounts { get; set; }
        public DbSet<Transaction>Transactions { get; set; }
    }
}
