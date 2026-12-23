using System.ComponentModel.DataAnnotations;
 
namespace WalletApp.Domain.ServiceContracts.Dto
{
    // Transaction DTOs
    public class DepositRequestDto
    {
        [Required]
        public int AccountId { get; set; }
       
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }
       
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
       
        [MaxLength(100)]
        public string Reference { get; set; } = string.Empty;
    }
   
    public class WithdrawRequestDto
    {
        [Required]
        public int AccountId { get; set; }
       
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }
       
        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
       
        [MaxLength(100)]
        public string Reference { get; set; } = string.Empty;
    }
   
    public class TransferRequestDto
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
       
        [MaxLength(100)]
        public string Reference { get; set; } = string.Empty;
    }
   
    public class TransactionCreateDto
    {
        [Required]
        public int? FromAccountId { get; set; }
       
        public int? ToAccountId { get; set; }
       
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }
       
        [Required]
        [MaxLength(50)]
        public string Type { get; set; } = string.Empty; // "Deposit", "Withdrawal", "Transfer"
       
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
       
        [MaxLength(100)]
        public string Reference { get; set; } = string.Empty;
    }
   
    public class TransactionDto
    {
        public int Id { get; set; }
        public int? FromAccountId { get; set; }
        public string? FromAccountName { get; set; }
        public int? ToAccountId { get; set; }
        public string? ToAccountName { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
        public string InitiatedByUserId { get; set; } = string.Empty;
        public string InitiatedByUserName { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string? Notes { get; set; }
    }
   
    public class TransactionSummaryDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string InitiatedByUserName { get; set; } = string.Empty;
    }
}