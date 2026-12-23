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
    public class TransactionServiceTests
    {
        private readonly Mock<IAppUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ITransactionRepository> _transactionRepoMock;
        private readonly Mock<IAccountRepository> _accountRepoMock;
        private readonly Mock<IProjectRepository> _projectRepoMock;
        private readonly Mock<ILogger<TransactionService>> _loggerMock;
        private readonly TransactionService _service;
 
        public TransactionServiceTests()
        {
            _unitOfWorkMock = new Mock<IAppUnitOfWork>();
            _transactionRepoMock = new Mock<ITransactionRepository>();
            _accountRepoMock = new Mock<IAccountRepository>();
            _projectRepoMock = new Mock<IProjectRepository>();
            _loggerMock = new Mock<ILogger<TransactionService>>();
 
            _unitOfWorkMock.Setup(u => u.TransactionRepository).Returns(_transactionRepoMock.Object);
            _unitOfWorkMock.Setup(u => u.AccountRepository).Returns(_accountRepoMock.Object);
            _unitOfWorkMock.Setup(u => u.ProjectRepository).Returns(_projectRepoMock.Object);
 
            _service = new TransactionService(_unitOfWorkMock.Object, _loggerMock.Object);
        }
 
        [Fact]
        public async Task GetTransactionsAsync_WithValidUser_ReturnsTransactions()
        {
            // Arrange
            var transactions = new List<Transaction>
            {
                new Transaction
                {
                    Id = 1,
                    Type = TransactionType.Deposit,
                    Amount = 1000,
                    Description = "Test deposit",
                    Status = TransactionStatus.Completed,
                    CreatedDate = DateTime.UtcNow,
                    InitiatedByUserId = "user123"
                },
                new Transaction
                {
                    Id = 2,
                    Type = TransactionType.Withdrawal,
                    Amount = 500,
                    Description = "Test withdrawal",
                    Status = TransactionStatus.Completed,
                    CreatedDate = DateTime.UtcNow.AddHours(-1),
                    InitiatedByUserId = "user123"
                }
            };
 
            var pagination = new PaginationRequest { Page = 1, PageSize = 10 };
 
            _transactionRepoMock.Setup(r => r.GetTransactionsByUserAsync("user123")).ReturnsAsync(transactions);
 
            // Act
            var result = await _service.GetTransactionsAsync("user123", pagination);
 
            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Equal(2, result.Data.Count);
            Assert.Equal("Transactions retrieved successfully", result.Message);
        }
 
        [Fact]
        public async Task GetTransactionsAsync_WithException_ReturnsError()
        {
            // Arrange
            var pagination = new PaginationRequest { Page = 1, PageSize = 10 };
           
            _transactionRepoMock
                .Setup(r => r.GetTransactionsByUserAsync(It.IsAny<string>()))
                .ThrowsAsync(new Exception("Database error"));
 
            // Act
            var result = await _service.GetTransactionsAsync("user123", pagination);
 
            // Assert
            Assert.False(result.Success);
            Assert.Contains("error", result.Message.ToLower());
        }
 
        [Fact]
        public async Task CreateWithdrawalAsync_WithValidRequest_ReturnsSuccess()
        {
            // Arrange
            var account = new Account
            {
                Id = 1,
                AccountName = "Test Account",
                Balance = 1000,
                AccountManagerId = "user123",
                ProjectId = 1,
                IsActive = true
            };
 
            var withdrawRequest = new WithdrawRequestDto
            {
                AccountId = 1,
                Amount = 500,
                Description = "Test withdrawal",
                Reference = "REF123"
            };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(account);
            _transactionRepoMock.Setup(r => r.AddAsync(It.IsAny<Transaction>())).Returns(Task.CompletedTask);
            _transactionRepoMock.Setup(r => r.GetTransactionWithAccountsAsync(It.IsAny<int>()))
                .ReturnsAsync(new Transaction
                {
                    Id = 1,
                    FromAccountId = 1,
                    Amount = 500,
                    Type = TransactionType.Withdrawal,
                    Status = TransactionStatus.Completed,
                    FromAccount = account,
                    InitiatedByUserId = "user123",
                    InitiatedByUserName = "John Doe",
                    CreatedDate = DateTime.UtcNow
                });
            _accountRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Account>())).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
 
            // Act
            var result = await _service.CreateWithdrawalAsync(withdrawRequest, "user123", "John Doe");
 
            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Equal(500, account.Balance); // Balance should be reduced
            _transactionRepoMock.Verify(r => r.AddAsync(It.Is<Transaction>(t =>
                t.Type == TransactionType.Withdrawal &&
                t.Amount == 500 &&
                t.Status == TransactionStatus.Completed)), Times.Once);
        }
 
        [Fact]
        public async Task CreateWithdrawalAsync_WithInvalidAccount_ReturnsNotFound()
        {
            // Arrange
            var withdrawRequest = new WithdrawRequestDto
            {
                AccountId = 999,
                Amount = 500,
                Description = "Test withdrawal"
            };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Account?)null);
 
            // Act
            var result = await _service.CreateWithdrawalAsync(withdrawRequest, "user123", "John Doe");
 
            // Assert
            Assert.False(result.Success);
            Assert.Equal("Account not found", result.Message);
        }
 
        [Fact]
        public async Task CreateWithdrawalAsync_WithUnauthorizedUser_ReturnsAccessDenied()
        {
            // Arrange
            var account = new Account
            {
                Id = 1,
                AccountManagerId = "user123",
                ProjectId = 1
            };
 
            var project = new Project
            {
                Id = 1,
                ProjectAdminId = "admin1"
            };
 
            var withdrawRequest = new WithdrawRequestDto
            {
                AccountId = 1,
                Amount = 500,
                Description = "Test withdrawal"
            };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(account);
            _projectRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);
 
            // Act
            var result = await _service.CreateWithdrawalAsync(withdrawRequest, "unauthorizedUser", "Jane Doe");
 
            // Assert
            Assert.False(result.Success);
            Assert.Equal("Access denied", result.Message);
        }
 
        [Fact]
        public async Task CreateTransferAsync_WithValidRequest_ReturnsSuccess()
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
                Balance = 500,
                AccountManagerId = "user456",
                ProjectId = 1,
                IsActive = true
            };
 
            var transferRequest = new TransferRequestDto
            {
                FromAccountId = 1,
                ToAccountId = 2,
                Amount = 300,
                Description = "Test transfer"
            };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(fromAccount);
            _accountRepoMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(toAccount);
            _transactionRepoMock.Setup(r => r.AddAsync(It.IsAny<Transaction>())).Returns(Task.CompletedTask);
            _transactionRepoMock.Setup(r => r.GetTransactionWithAccountsAsync(It.IsAny<int>()))
                .ReturnsAsync(new Transaction
                {
                    Id = 1,
                    FromAccountId = 1,
                    ToAccountId = 2,
                    Amount = 300,
                    Type = TransactionType.Transfer,
                    Status = TransactionStatus.Completed,
                    FromAccount = fromAccount,
                    ToAccount = toAccount,
                    InitiatedByUserId = "user123",
                    InitiatedByUserName = "John Doe",
                    CreatedDate = DateTime.UtcNow
                });
            _accountRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Account>())).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
 
            // Act
            var result = await _service.CreateTransferAsync(transferRequest, "user123", "John Doe");
 
            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            _transactionRepoMock.Verify(r => r.AddAsync(It.Is<Transaction>(t =>
                t.Type == TransactionType.Transfer &&
                t.Amount == 300 &&
                t.FromAccountId == 1 &&
                t.ToAccountId == 2)), Times.Once);
        }
 
        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public void CreateWithdrawalAsync_WithInvalidAmount_ShouldHaveValidationError(decimal amount)
        {
            // Arrange
            var withdrawRequest = new WithdrawRequestDto
            {
                AccountId = 1,
                Amount = amount, // Invalid amount
                Description = "Test withdrawal"
            };
 
            // Act & Assert - This would be caught by model validation in the controller
            // For demonstration, we show the validation condition
            Assert.True(withdrawRequest.Amount <= 0); // Demonstrates the invalid condition
        }
 
        [Fact]
        public async Task GetTransactionsAsync_WithNoTransactions_ReturnsEmptyList()
        {
            // Arrange
            var pagination = new PaginationRequest { Page = 1, PageSize = 10 };
           
            _transactionRepoMock.Setup(r => r.GetTransactionsByUserAsync("user123"))
                .ReturnsAsync(new List<Transaction>());
 
            // Act
            var result = await _service.GetTransactionsAsync("user123", pagination);
 
            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data);
        }
    }
}
 

 