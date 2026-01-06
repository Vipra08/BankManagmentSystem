using BankManagmentSystem.Data;
using BankManagmentSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankAccountsController : ControllerBase
    {
        
        private readonly BankDbContext _context;

        public BankAccountsController(BankDbContext context)
        {
            _context = context;
        }

        // Create Account
        [HttpPost]
        public async Task<IActionResult> CreateAccount(string name, decimal initialDeposit)
        {
            var account = new BankAccount
            {
                AccountHolderName = name,
                Balance = initialDeposit
            };

            _context.BankAccounts.Add(account);
            await _context.SaveChangesAsync();

            return Ok(account);
        }

        // Get Account
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAccount(int id)
        {
            var account = await _context.BankAccounts
                .Include(a => a.Transactions)
                .FirstOrDefaultAsync(a => a.AccountId == id);

            if (account == null)
                return NotFound();

            return Ok(account);
        }

        // Deposit
        [HttpPost("{id}/deposit")]
        public async Task<IActionResult> Deposit(int id, decimal amount)
        {
            var account = await _context.BankAccounts.FindAsync(id);
            if (account == null) return NotFound();

            account.Balance += amount;

            _context.Transactions.Add(new Transaction
            {
                Amount = amount,
                Type = "Deposit",
                BankAccountId = id
            });

            await _context.SaveChangesAsync();
            return Ok(account);
        }

        // Withdraw
        [HttpPost("{id}/withdraw")]
        public async Task<IActionResult> Withdraw(int id, decimal amount)
        {
            var account = await _context.BankAccounts.FindAsync(id);
            if (account == null) return NotFound();

            if (account.Balance < amount)
                return BadRequest("Insufficient balance");

            account.Balance -= amount;

            _context.Transactions.Add(new Transaction
            {
                Amount = amount,
                Type = "Withdraw",
                BankAccountId = id
            });

            await _context.SaveChangesAsync();
            return Ok(account);
        }
    }

}
