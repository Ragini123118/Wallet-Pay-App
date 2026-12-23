using System.ComponentModel.DataAnnotations;
 
namespace WalletApp.Domain.ServiceContracts.Dto
{
    // Account DTOs
    public class AccountCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string AccountName { get; set; } = string.Empty;
       
        [Required]
        public int ProjectId { get; set; }
       
        [Required]
        [MaxLength(450)] // Standard length for ASP.NET Identity UserId
        public string AccountManagerId { get; set; } = string.Empty;
       
        [Required]
        [MaxLength(100)]
        public string AccountManagerName { get; set; } = string.Empty;
       
        public bool IsMasterAccount { get; set; } = false;
       
        public decimal InitialBalance { get; set; } = 0;
    }
   
    public class AccountUpdateDto
    {
        [Required]
        [MaxLength(100)]
        public string AccountName { get; set; } = string.Empty;
       
        [Required]
        [MaxLength(450)] // Standard length for ASP.NET Identity UserId
        public string AccountManagerId { get; set; } = string.Empty;
       
        [Required]
        [MaxLength(100)]
        public string AccountManagerName { get; set; } = string.Empty;
    }
   
    public class AccountDto
    {
        public int Id { get; set; }
        public string AccountName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string ProjectAdminId { get; set; } = string.Empty;
        public string ProjectAdminName { get; set; } = string.Empty;
        public string AccountManagerId { get; set; } = string.Empty;
        public string AccountManagerName { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public bool IsMasterAccount { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastModifiedDate { get; set; }
    }
   
    public class AccountSummaryDto
    {
        public int Id { get; set; }
        public string AccountName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public int ProjectId { get; set; }
        public decimal Balance { get; set; }
        public bool IsMasterAccount { get; set; }
        public bool IsActive { get; set; }
        public string AccountManagerId { get; set; } = string.Empty; // Added missing field
        public string AccountManagerName { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string ProjectAdminId { get; set; } = string.Empty;
        public string ProjectAdminName { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }
   
    public class ChangeAccountOwnerDto
    {
        [Required]
        [MaxLength(450)] // Standard length for ASP.NET Identity UserId
        public string NewAccountManagerId { get; set; } = string.Empty;
       
        [Required]
        [MaxLength(100)]
        public string NewAccountManagerName { get; set; } = string.Empty;
    }
}