using System.ComponentModel.DataAnnotations;
 
namespace WalletApp.Domain.ServiceContracts.Dto
{
    // Project DTOs
    public class ProjectCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
       
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;
       
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Budget must be greater than 0")]
        public decimal Budget { get; set; }
       
        [Required]
        public DateTime StartDate { get; set; }
       
        [Required]
        public DateTime EndDate { get; set; }
    }
   
    public class ProjectUpdateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
       
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;
       
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Budget must be greater than 0")]
        public decimal Budget { get; set; }
       
        [Required]
        public DateTime StartDate { get; set; }
       
        [Required]
        public DateTime EndDate { get; set; }
    }
   
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ProjectAdminId { get; set; } = string.Empty;
        public string ProjectAdminName { get; set; } = string.Empty;
        public string OwnerEmail { get; set; } = string.Empty;
        public string OwnerId { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public int AccountsCount { get; set; }
        public decimal TotalBalance { get; set; }
        public int MasterAccountId { get; set; }
       
        // Additional properties for frontend compatibility (camelCase will be handled by JSON serialization)
        public int AccountCount => AccountsCount;
        public int TransactionCount { get; set; }
        public int PendingRequests { get; set; }
        public decimal Allocated { get; set; }
        public decimal Spent { get; set; }
    }
   
    public class ProjectSummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ProjectAdminName { get; set; } = string.Empty;
        public string OwnerEmail { get; set; } = string.Empty;
        public string OwnerId { get; set; } = string.Empty;
        public int AccountsCount { get; set; }
        public decimal TotalBalance { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }
}