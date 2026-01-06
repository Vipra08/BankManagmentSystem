using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankManagmentSystem.Models
{
    public class BankAccount
    {
        [Key]
        public int AccountId { get; set; }
        [Required]
        [MaxLength(100)]
        public string AccountHolderName { get; set; }
        
        public decimal Balance { get; set; }
        public List<Transaction> Transactions { get; set; }
    }
}
