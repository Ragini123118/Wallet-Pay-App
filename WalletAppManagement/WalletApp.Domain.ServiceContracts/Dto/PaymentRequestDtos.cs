using System.ComponentModel.DataAnnotations;
 
namespace WalletApp.Domain.ServiceContracts.Dto
{
    // Payment Request DTOs
    public class PaymentRequestCreateDto
    {
        [Required]
        public int FromAccountId { get; set; }
       
        [Required]
        public int ToAccountId { get; set; }
       
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }
       
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
       
        public DateTime? ExpiryDate { get; set; }
    }
   
    public class PaymentRequestDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string ProjectAdminId { get; set; } = string.Empty;
        public int FromAccountId { get; set; }
        public string FromAccountName { get; set; } = string.Empty;
        public string FromAccountManagerId { get; set; } = string.Empty;
        public bool IsFromMasterAccount { get; set; } = false;
        public bool IsFromAccountActive { get; set; } = true;
        public int ToAccountId { get; set; }
        public string ToAccountName { get; set; } = string.Empty;
        public bool IsToAccountActive { get; set; } = true;
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string RequestedByUserId { get; set; } = string.Empty;
        public string RequestedByUserName { get; set; } = string.Empty;
        public string? ApprovedByUserId { get; set; }
        public string? ApprovedByUserName { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string? ApprovalNotes { get; set; }
        public string? RejectionNotes { get; set; }
    }
   
    public class PaymentRequestActionDto
    {
        [MaxLength(1000)]
        public string? Notes { get; set; }
    }
   
    public class PaymentRequestSummaryDto
    {
        public int Id { get; set; }
        public string FromAccountName { get; set; } = string.Empty;
        public string ToAccountName { get; set; } = string.Empty;
        public string FromAccountManagerId { get; set; } = string.Empty;
        public string RequestedByUserId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string RequestedByUserName { get; set; } = string.Empty;
    }
}