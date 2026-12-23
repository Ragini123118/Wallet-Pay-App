using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
 
namespace WalletApp.Domain.Entities
{
    public enum PaymentRequestStatus
    {
        Pending,
        Approved,
        Rejected,
        Cancelled,
        Expired,
        Completed
    }
   
    public class PaymentRequest
    {
        public int Id { get; set; }
       
        public int ProjectId { get; set; }
       
        public int FromAccountId { get; set; }
       
        public int ToAccountId { get; set; }
       
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
       
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
       
        public PaymentRequestStatus Status { get; set; } = PaymentRequestStatus.Pending;
       
        [Required]
        [MaxLength(450)] // Standard length for ASP.NET Identity UserId
        public string RequestedByUserId { get; set; } = string.Empty;
       
        [MaxLength(100)]
        public string RequestedByUserName { get; set; } = string.Empty;
       
        [MaxLength(450)]
        public string? ApprovedByUserId { get; set; }
       
        [MaxLength(100)]
        public string? ApprovedByUserName { get; set; }
       
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
       
        public DateTime? ApprovedDate { get; set; }
       
        public DateTime ExpiryDate { get; set; }
       
        [MaxLength(1000)]
        public string? ApprovalNotes { get; set; }
       
        [MaxLength(1000)]
        public string? RejectionNotes { get; set; }
       
        // Navigation properties
        public virtual Project Project { get; set; } = null!;
        public virtual Account FromAccount { get; set; } = null!;
        public virtual Account ToAccount { get; set; } = null!;
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}