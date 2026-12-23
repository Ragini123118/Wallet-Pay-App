using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
 
namespace WalletApp.Domain.Entities
{
    public enum TransactionType
    {
        Deposit,
        Withdrawal,
        Transfer,
        PaymentRequest
    }
   
    public enum TransactionStatus
    {
        Pending,
        Completed,
        Failed,
        Cancelled
    }
   
    public class Transaction
    {
        public int Id { get; set; }
       
        public int? FromAccountId { get; set; }
       
        public int? ToAccountId { get; set; }
       
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
       
        public TransactionType Type { get; set; }
       
        public TransactionStatus Status { get; set; } = TransactionStatus.Pending;
       
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
       
        [MaxLength(100)]
        public string Reference { get; set; } = string.Empty;
       
        [Required]
        [MaxLength(450)] // Standard length for ASP.NET Identity UserId
        public string InitiatedByUserId { get; set; } = string.Empty;
       
        [MaxLength(100)]
        public string InitiatedByUserName { get; set; } = string.Empty;
       
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
       
        public DateTime? CompletedDate { get; set; }
       
        public int? PaymentRequestId { get; set; }
       
        [MaxLength(1000)]
        public string? Notes { get; set; }
       
        // Navigation properties
        public virtual Account? FromAccount { get; set; }
        public virtual Account? ToAccount { get; set; }
        public virtual PaymentRequest? PaymentRequest { get; set; }
    }
}