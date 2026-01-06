using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankManagmentSystem.Models
{
    public class Transaction
    {

        [Key]
        public int TransactionId { get; set; }
        public DateTime Date { get; set; }=DateTime.Now;
        public string Type { get; set; }
        
        public decimal Amount { get; set; }
       
        public int BankAccountId { get; set; }
        
    }
}