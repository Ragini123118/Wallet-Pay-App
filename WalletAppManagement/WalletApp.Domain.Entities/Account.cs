using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
 
namespace WalletApp.Domain.Entities
{
    public class Account
    {
        public int Id { get; set; }
       
        [Required]
        [MaxLength(100)]
        public string AccountName { get; set; } = string.Empty;
       
        [Required]
        [MaxLength(20)]
        public string AccountNumber { get; set; } = string.Empty;
       
        public int ProjectId { get; set; }
       
        [Required]
        [MaxLength(450)] // Standard length for ASP.NET Identity UserId
        public string AccountManagerId { get; set; } = string.Empty;
       
        [MaxLength(100)]
        public string AccountManagerName { get; set; } = string.Empty;
       
        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; } = 0;
       
        public bool IsMasterAccount { get; set; } = false;
       
        public bool IsActive { get; set; } = true;
       
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
       
        public DateTime? LastModifiedDate { get; set; }
       
        [MaxLength(450)]
        public string? LastModifiedByUserId { get; set; }
       
        // Navigation properties
        public virtual Project Project { get; set; } = null!;
        public virtual ICollection<Transaction> FromTransactions { get; set; } = new List<Transaction>();
        public virtual ICollection<Transaction> ToTransactions { get; set; } = new List<Transaction>();
        public virtual ICollection<PaymentRequest> PaymentRequests { get; set; } = new List<PaymentRequest>();
    }
}