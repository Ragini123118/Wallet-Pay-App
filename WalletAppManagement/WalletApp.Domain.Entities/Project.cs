using System.ComponentModel.DataAnnotations;
 
namespace WalletApp.Domain.Entities
{
    public class Project
    {
        public int Id { get; set; }
       
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
       
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;
       
        public decimal Budget { get; set; }
       
        public DateTime StartDate { get; set; }
       
        public DateTime EndDate { get; set; }
       
        [Required]
        [MaxLength(450)] // Standard length for ASP.NET Identity UserId
        public string ProjectAdminId { get; set; } = string.Empty;
       
        [MaxLength(100)]
        public string ProjectAdminName { get; set; } = string.Empty;
       
        public bool IsActive { get; set; } = true;
       
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
       
        public DateTime? LastModifiedDate { get; set; }
       
        [MaxLength(450)]
        public string? LastModifiedByUserId { get; set; }
       
        // Navigation properties
        public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();
        public virtual ICollection<PaymentRequest> PaymentRequests { get; set; } = new List<PaymentRequest>();
    }
}