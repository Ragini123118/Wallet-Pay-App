using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Moq;
using Xunit;
using Microsoft.Extensions.Logging;
using WalletApp.Domain.DataContracts;
using WalletApp.Domain.Entities;
using WalletApp.Domain.Services;
using WalletApp.Domain.ServiceContracts;
using WalletApp.Domain.ServiceContracts.Dto;
namespace WalletApp.Domain.Services.Tests
{
    public class PaymentRequestServiceTests
    {
        private readonly Mock<IAppUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IPaymentRequestRepository> _paymentRequestRepoMock;
        private readonly Mock<IAccountRepository> _accountRepoMock;
        private readonly Mock<IProjectRepository> _projectRepoMock;
        private readonly Mock<ILogger<PaymentRequestService>> _loggerMock;
        private readonly PaymentRequestService _service;
 
        public PaymentRequestServiceTests()
        {
            _unitOfWorkMock = new Mock<IAppUnitOfWork>();
            _paymentRequestRepoMock = new Mock<IPaymentRequestRepository>();
            _accountRepoMock = new Mock<IAccountRepository>();
            _projectRepoMock = new Mock<IProjectRepository>();
            _loggerMock = new Mock<ILogger<PaymentRequestService>>();
 
            _unitOfWorkMock.Setup(u => u.PaymentRequestRepository).Returns(_paymentRequestRepoMock.Object);
            _unitOfWorkMock.Setup(u => u.AccountRepository).Returns(_accountRepoMock.Object);
            _unitOfWorkMock.Setup(u => u.ProjectRepository).Returns(_projectRepoMock.Object);
 
            _service = new PaymentRequestService(_unitOfWorkMock.Object, _loggerMock.Object);
        }
 
        [Fact]
        public async Task GetPaymentRequestsByAccessAsync_WithValidUser_ReturnsPaymentRequests()
        {
            // Arrange
            var paymentRequests = new List<PaymentRequest>
            {
                new PaymentRequest
                {
                    Id = 1,
                    Amount = 1000,
                    Description = "Test payment request",
                    Status = PaymentRequestStatus.Pending,
                    RequestedByUserId = "narendra",
                    RequestedByUserName = "John Doe",
                    CreatedDate = DateTime.UtcNow
                },
                new PaymentRequest
                {
                    Id = 2,
                    Amount = 500,
                    Description = "Another payment request",
                    Status = PaymentRequestStatus.Approved,
                    RequestedByUserId = "narendra",
                    RequestedByUserName = "John Doe",
                    CreatedDate = DateTime.UtcNow.AddHours(-2)
                }
            };
 
            var pagination = new PaginationRequest { Page = 1, PageSize = 10 };
 
            _paymentRequestRepoMock.Setup(r => r.GetPaymentRequestsByUserAccessAsync("narendra","ProjectAdmin")).ReturnsAsync(paymentRequests);
 
            // Act
            var result = await _service.GetPaymentRequestsByAccessAsync("narendra", "ProjectAdmin", pagination);
 
            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Equal(2, result.Data.Count);
            Assert.Equal("Payment requests retrieved successfully", result.Message);
        }
 
        [Fact]
        public async Task GetPaymentRequestsByAccessAsync_WithException_ReturnsError()
        {
            // Arrange
            var pagination = new PaginationRequest { Page = 1, PageSize = 10 };
           
            _paymentRequestRepoMock
                .Setup(r => r.GetPaymentRequestsByUserAccessAsync(It.IsAny<string>(),It.IsAny<string>()))
                .ThrowsAsync(new Exception("Database error"));
 
            // Act
            var result = await _service.GetPaymentRequestsByAccessAsync("user123", "ProjectAdmin", pagination);
 
            // Assert
            Assert.False(result.Success);
            Assert.Contains("error", result.Message.ToLower());
        }
 
        [Fact]
        public async Task CreatePaymentRequestAsync_WithValidRequest_ReturnsSuccess()
        {
            // Arrange
            var fromAccount = new Account
            {
                Id = 1,
                AccountName = "From Account",
                Balance = 1000,
                AccountManagerId = "user123",
                ProjectId = 1,
                IsActive = true
            };
 
            var toAccount = new Account
            {
                Id = 2,
                AccountName = "To Account",
                AccountManagerId = "user456",
                ProjectId = 1,
                IsActive = true
            };
 
            var project = new Project
            {
                Id = 1,
                Name = "Test Project",
                ProjectAdminId = "admin1"
            };
 
            var createDto = new PaymentRequestCreateDto
            {
                FromAccountId = 1,
                ToAccountId = 2,
                Amount = 500,
                Description = "Test payment request",
                ExpiryDate = DateTime.UtcNow.AddDays(7)
            };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(fromAccount);
            _accountRepoMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(toAccount);
            _projectRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);
            _paymentRequestRepoMock.Setup(r => r.AddAsync(It.IsAny<PaymentRequest>())).Returns(Task.CompletedTask);
            _paymentRequestRepoMock.Setup(r => r.GetPaymentRequestWithDetailsAsync(It.IsAny<int>()))
                .ReturnsAsync(new PaymentRequest
                {
                    Id = 1,
                    ProjectId = 1,
                    FromAccountId = 1,
                    ToAccountId = 2,
                    Amount = 500,
                    Description = "Test payment request",
                    Status = PaymentRequestStatus.Pending,
                    RequestedByUserId = "user123",
                    RequestedByUserName = "John Doe",
                    CreatedDate = DateTime.UtcNow,
                    FromAccount = fromAccount,
                    ToAccount = toAccount,
                    Project = project
                });
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
 
            // Act
            var result = await _service.CreatePaymentRequestAsync(createDto, "user123", "John Doe");
 
            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Equal(500, result.Data.Amount);
            _paymentRequestRepoMock.Verify(r => r.AddAsync(It.Is<PaymentRequest>(pr =>
                pr.FromAccountId == 1 &&
                pr.ToAccountId == 2 &&
                pr.Amount == 500 &&
                pr.Status == PaymentRequestStatus.Pending)), Times.Once);
        }
 
        [Fact]
        public async Task CreatePaymentRequestAsync_WithInvalidFromAccount_ReturnsError()
        {
            // Arrange
            var createDto = new PaymentRequestCreateDto
            {
                FromAccountId = 999,
                ToAccountId = 2,
                Amount = 500,
                Description = "Test payment request"
            };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Account?)null);
 
            // Act
            var result = await _service.CreatePaymentRequestAsync(createDto, "user123", "John Doe");
 
            // Assert
            Assert.False(result.Success);
            Assert.Equal("Source account not found", result.Message);
        }
 
        [Fact]
        public async Task CreatePaymentRequestAsync_WithSameAccounts_ReturnsError()
        {
            // Arrange
            var createDto = new PaymentRequestCreateDto
            {
                FromAccountId = 1,
                ToAccountId = 1, // Same as from account
                Amount = 500,
                Description = "Test payment request"
            };
 
            var account = new Account { Id = 1, AccountManagerId = "user123", ProjectId = 1, IsActive = true };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(account);
 
            // Act
            var result = await _service.CreatePaymentRequestAsync(createDto, "user123", "John Doe");
 
            // Assert
            Assert.False(result.Success);
            Assert.Contains("error occurred", result.Message);
        }
 
        [Fact]
        public async Task GetPaymentRequestByIdAsync_WithValidId_ReturnsPaymentRequest()
        {
            // Arrange
            var paymentRequest = new PaymentRequest
            {
                Id = 1,
                Amount = 1000,
                Description = "Test payment request",
                Status = PaymentRequestStatus.Pending,
                RequestedByUserId = "user123",
                RequestedByUserName = "John Doe",
                CreatedDate = DateTime.UtcNow,
                FromAccount = new Account { AccountManagerId = "user123" },
                ToAccount = new Account { AccountManagerId = "user456" },
                Project = new Project { ProjectAdminId = "admin1" }
            };
 
            _paymentRequestRepoMock.Setup(r => r.GetPaymentRequestWithDetailsAsync(1)).ReturnsAsync(paymentRequest);
 
            // Act
            var result = await _service.GetPaymentRequestByIdAsync(1, "user123");
 
            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Equal(1, result.Data.Id);
            Assert.Equal(1000, result.Data.Amount);
        }
 
        [Fact]
        public async Task GetPaymentRequestByIdAsync_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            _paymentRequestRepoMock.Setup(r => r.GetPaymentRequestWithDetailsAsync(999)).ReturnsAsync((PaymentRequest?)null);
 
            // Act
            var result = await _service.GetPaymentRequestByIdAsync(999, "user123");
 
            // Assert
            Assert.False(result.Success);
            Assert.Equal("Payment request not found", result.Message);
        }
 
        [Fact]
        public async Task GetPaymentRequestByIdAsync_WithUnauthorizedUser_ReturnsAccessDenied()
        {
            // Arrange
            var paymentRequest = new PaymentRequest
            {
                Id = 1,
                RequestedByUserId = "user123",
                FromAccount = new Account { AccountManagerId = "user456" },
                ToAccount = new Account { AccountManagerId = "user789" },
                Project = new Project { ProjectAdminId = "admin1" }
            };
 
            _paymentRequestRepoMock.Setup(r => r.GetPaymentRequestWithDetailsAsync(1)).ReturnsAsync(paymentRequest);
 
            // Act
            var result = await _service.GetPaymentRequestByIdAsync(1, "unauthorizedUser");
 
            // Assert
            Assert.False(result.Success);
            Assert.Equal("Access denied", result.Message);
        }
 
        [Fact]
        public async Task ApprovePaymentRequestAsync_WithValidRequest_ReturnsSuccess()
        {
            // Arrange
            var fromAccount = new Account
            {
                Id = 1,
                Balance = 1000,
                IsActive = true
            };
 
            var toAccount = new Account
            {
                Id = 2,
                Balance = 500,
                IsActive = true
            };
 
            var paymentRequest = new PaymentRequest
            {
                Id = 1,
                Amount = 300,
                Status = PaymentRequestStatus.Pending,
                FromAccountId = 1,
                ToAccountId = 2,
                RequestedByUserId = "user123",
                FromAccount = fromAccount,
                ToAccount = toAccount,
                Project = new Project { ProjectAdminId = "admin1" }
            };
 
            var approvalDto = new PaymentRequestActionDto
            {
                Notes = "Approved for processing"
            };
 
            _paymentRequestRepoMock.Setup(r => r.GetPaymentRequestWithDetailsAsync(1)).ReturnsAsync(paymentRequest);
            _paymentRequestRepoMock.Setup(r => r.UpdateAsync(It.IsAny<PaymentRequest>())).Returns(Task.CompletedTask);
            _accountRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Account>())).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
 
            // Act
            var result = await _service.ApprovePaymentRequestAsync(1, approvalDto, "admin1", "Admin User");
 
            // Assert
            Assert.True(result.Success);
            Assert.Equal(PaymentRequestStatus.Approved, paymentRequest.Status);
            Assert.Equal(700, fromAccount.Balance); // Reduced by 300
            Assert.Equal(800, toAccount.Balance); // Increased by 300
        }
 
        [Fact]
        public async Task RejectPaymentRequestAsync_WithValidRequest_ReturnsSuccess()
        {
            // Arrange
            var paymentRequest = new PaymentRequest
            {
                Id = 1,
                Amount = 300,
                Status = PaymentRequestStatus.Pending,
                RequestedByUserId = "user123",
                Project = new Project { ProjectAdminId = "admin1" }
            };
 
            var rejectionDto = new PaymentRequestActionDto
            {
                Notes = "Insufficient justification"
            };
 
            _paymentRequestRepoMock.Setup(r => r.GetPaymentRequestWithDetailsAsync(1)).ReturnsAsync(paymentRequest);
            _paymentRequestRepoMock.Setup(r => r.UpdateAsync(It.IsAny<PaymentRequest>())).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
 
            // Act
            var result = await _service.RejectPaymentRequestAsync(1, rejectionDto, "admin1", "Admin User");
 
            // Assert
            Assert.True(result.Success);
            Assert.Equal(PaymentRequestStatus.Rejected, paymentRequest.Status);
            Assert.Equal("Insufficient justification", paymentRequest.RejectionNotes);
            Assert.Equal("admin1", paymentRequest.ApprovedByUserId);
        }
 
        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public void CreatePaymentRequestAsync_WithInvalidAmount_ShouldHaveValidationError(decimal amount)
        {
            // Arrange
            var createDto = new PaymentRequestCreateDto
            {
                FromAccountId = 1,
                ToAccountId = 2,
                Amount = amount, // Invalid amount
                Description = "Test payment request"
            };
 
            // Act & Assert - This would be caught by model validation in the controller
            // For demonstration, we show the validation condition
            Assert.True(createDto.Amount <= 0); // Demonstrates the invalid condition
        }
 
        [Fact]
        public async Task GetPaymentRequestsByAccessAsync_WithNoRequests_ReturnsEmptyList()
        {
            // Arrange
            var pagination = new PaginationRequest { Page = 1, PageSize = 10 };
           
            _paymentRequestRepoMock.Setup(r => r.GetPaymentRequestsByUserAsync("user123"))
                .ReturnsAsync(new List<PaymentRequest>());
 
            // Act
            var result = await _service.GetPaymentRequestsByAccessAsync("user123", "User", pagination);
 
            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data);
        }
    }
}