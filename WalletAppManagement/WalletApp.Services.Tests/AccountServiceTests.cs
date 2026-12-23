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
    public class AccountServiceTests
    {
        private readonly Mock<IAppUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IAccountRepository> _accountRepoMock;
        private readonly Mock<IProjectRepository> _projectRepoMock;
        private readonly Mock<ITransactionRepository> _transactionRepoMock;
        private readonly Mock<ILogger<AccountService>> _loggerMock;
        private readonly AccountService _service;
 
        public AccountServiceTests()
        {
            _unitOfWorkMock = new Mock<IAppUnitOfWork>();
            _accountRepoMock = new Mock<IAccountRepository>();
            _projectRepoMock = new Mock<IProjectRepository>();
            _transactionRepoMock = new Mock<ITransactionRepository>();
            _loggerMock = new Mock<ILogger<AccountService>>();
 
            _unitOfWorkMock.Setup(u => u.AccountRepository).Returns(_accountRepoMock.Object);
            _unitOfWorkMock.Setup(u => u.ProjectRepository).Returns(_projectRepoMock.Object);
            _unitOfWorkMock.Setup(u => u.TransactionRepository).Returns(_transactionRepoMock.Object);
 
            _service = new AccountService(_unitOfWorkMock.Object, _loggerMock.Object);
        }
 
        [Fact]
        public async Task CreateAccountAsync_WithValidRequest_ReturnsSuccess()
        {
            // Arrange
            var createDto = new AccountCreateDto
            {
                AccountName = "Test Account",
                ProjectId = 1,
                AccountManagerId = "user123",
                AccountManagerName = "John Doe",
                InitialBalance = 1000,
                IsMasterAccount = false
            };
 
            var project = new Project { Id = 1, Name = "Test Project", ProjectAdminId = "admin1", ProjectAdminName = "Admin User" };
            var accounts = new List<Account>(); // Empty list for account number generation
 
            _projectRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);
            _accountRepoMock.Setup(r => r.GetAccountsByProjectIdAsync(1)).ReturnsAsync(accounts);
            _accountRepoMock.Setup(r => r.AddAsync(It.IsAny<Account>())).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
 
            // Act
            var result = await _service.CreateAccountAsync(createDto, "currentUser");
 
            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Equal("Test Account", result.Data.AccountName);
            _accountRepoMock.Verify(r => r.AddAsync(It.Is<Account>(a =>
                a.AccountName == "Test Account" &&
                a.Balance == 1000 &&
                a.ProjectId == 1)), Times.Once);
        }
 
        [Fact]
        public async Task CreateAccountAsync_WithInvalidProject_ReturnsError()
        {
            // Arrange
            var createDto = new AccountCreateDto
            {
                AccountName = "Test Account",
                ProjectId = 999,
                AccountManagerId = "user123",
                AccountManagerName = "John Doe"
            };
 
            _projectRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Project?)null);
 
            // Act
            var result = await _service.CreateAccountAsync(createDto, "currentUser");
 
            // Assert
            Assert.False(result.Success);
            Assert.Equal("Project not found", result.Message);
        }
 
        [Fact]
        public async Task GetAccountByIdAsync_WithValidId_ReturnsAccount()
        {
            // Arrange
            var account = new Account
            {
                Id = 1,
                AccountName = "Test Account",
                AccountManagerId = "user123",
                ProjectId = 1,
                Balance = 500
            };
 
            var project = new Project { Id = 1, Name = "Test Project", ProjectAdminId = "admin1" };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(account);
            _projectRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);
 
            // Act
            var result = await _service.GetAccountByIdAsync(1, "user123");
 
            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.Equal("Test Account", result.Data.AccountName);
        }
 
        [Fact]
        public async Task GetAccountByIdAsync_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            _accountRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Account?)null);
 
            // Act
            var result = await _service.GetAccountByIdAsync(999, "user123");
 
            // Assert
            Assert.False(result.Success);
            Assert.Equal("Account not found", result.Message);
        }
 
        [Fact]
        public async Task GetAccountByIdAsync_WithUnauthorizedUser_ReturnsAccessDenied()
        {
            // Arrange
            var account = new Account
            {
                Id = 1,
                AccountName = "Test Account",
                AccountManagerId = "user123",
                ProjectId = 1
            };
 
            var project = new Project { Id = 1, ProjectAdminId = "admin1" };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(account);
            _projectRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);
 
            // Act
            var result = await _service.GetAccountByIdAsync(1, "unauthorizedUser");
 
            // Assert
            Assert.False(result.Success);
            Assert.Equal("Access denied", result.Message);
        }
 
        [Fact]
        public async Task UpdateAccountAsync_WithValidData_ReturnsSuccess()
        {
            // Arrange
            var account = new Account
            {
                Id = 1,
                AccountName = "Old Name",
                AccountManagerId = "user123",
                ProjectId = 1
            };
 
            var project = new Project { Id = 1, Name = "Test Project", ProjectAdminId = "admin1" };
 
            var updateDto = new AccountUpdateDto
            {
                AccountName = "New Name",
                AccountManagerId = "user123",
                AccountManagerName = "John Doe"
            };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(account);
            _projectRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);
            _accountRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Account>())).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
 
            // Act
            var result = await _service.UpdateAccountAsync(1, updateDto, "user123");
 
            // Assert
            Assert.True(result.Success);
            Assert.Equal("New Name", account.AccountName);
            _accountRepoMock.Verify(r => r.UpdateAsync(account), Times.Once);
        }
 
        [Fact]
        public async Task DeleteAccountAsync_WithMasterAccount_ReturnsError()
        {
            // Arrange
            var masterAccount = new Account
            {
                Id = 1,
                AccountName = "Master Account",
                IsMasterAccount = true,
                ProjectId = 1
            };
 
            var project = new Project { Id = 1, ProjectAdminId = "admin1" };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(masterAccount);
            _projectRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);
 
            // Act
            var result = await _service.DeleteAccountAsync(1, "admin1");
 
            // Assert
            Assert.False(result.Success);
            Assert.Contains("Cannot delete master account", result.Message);
        }
 
        [Fact]
        public async Task DeleteAccountAsync_WithUnauthorizedUser_ReturnsAccessDenied()
        {
            // Arrange
            var account = new Account
            {
                Id = 1,
                AccountName = "Test Account",
                IsMasterAccount = false,
                ProjectId = 1
            };
 
            var project = new Project { Id = 1, ProjectAdminId = "admin1" };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(account);
            _projectRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);
 
            // Act
            var result = await _service.DeleteAccountAsync(1, "unauthorizedUser");
 
            // Assert
            Assert.False(result.Success);
            Assert.Contains("Access denied", result.Message);
        }
 
        [Fact]
        public async Task ChangeAccountOwnerAsync_WithValidData_ReturnsSuccess()
        {
            // Arrange
            var account = new Account
            {
                Id = 1,
                AccountName = "Test Account",
                AccountManagerId = "oldUser",
                ProjectId = 1
            };
 
            var project = new Project { Id = 1, ProjectAdminId = "admin1" };
 
            var changeOwnerDto = new ChangeAccountOwnerDto
            {
                NewAccountManagerId = "newUser",
                NewAccountManagerName = "New Manager"
            };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(account);
            _projectRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);
            _accountRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Account>())).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
 
            // Act
            var result = await _service.ChangeAccountOwnerAsync(1, changeOwnerDto, "admin1");
 
            // Assert
            Assert.True(result.Success);
            Assert.Equal("newUser", account.AccountManagerId);
            Assert.Equal("New Manager", account.AccountManagerName);
            _accountRepoMock.Verify(r => r.UpdateAsync(account), Times.Once);
        }
 
        [Fact]
        public async Task GetAccountsAsync_WithException_ReturnsError()
        {
            // Arrange
            var pagination = new PaginationRequest { Page = 1, PageSize = 10 };
           
            _accountRepoMock
                .Setup(r => r.GetAccountsByManagerIdAsync(It.IsAny<string>()))
                .ThrowsAsync(new Exception("Database error"));
 
            // Act
            var result = await _service.GetAccountsAsync("user123", pagination);
 
            // Assert
            Assert.False(result.Success);
            Assert.Contains("error", result.Message.ToLower());
        }
 
        [Fact]
        public async Task GetMasterAccountByProjectIdAsync_WithValidProject_ReturnsMasterAccount()
        {
            // Arrange
            var masterAccount = new Account
            {
                Id = 1,
                AccountName = "Master Account",
                IsMasterAccount = true,
                ProjectId = 1,
                AccountManagerId = "admin1"
            };
 
            var project = new Project { Id = 1, Name = "Test Project", ProjectAdminId = "admin1" };
 
            _accountRepoMock.Setup(r => r.GetMasterAccountAsync(1)).ReturnsAsync(masterAccount);
            _projectRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);
 
            // Act
            var result = await _service.GetMasterAccountByProjectIdAsync(1, "admin1");
 
            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.IsMasterAccount);
        }
 
        [Fact]
        public async Task ValidateAccountAccessAsync_WithProjectAdmin_ReturnsSuccess()
        {
            // Arrange
            var account = new Account
            {
                Id = 1,
                ProjectId = 1,
                AccountManagerId = "user1"
            };
 
            var project = new Project { Id = 1, ProjectAdminId = "admin1" };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(account);
            _projectRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);
 
            // Act
            var result = await _service.ValidateAccountAccessAsync(1, "admin1", "ProjectAdmin");
 
            // Assert
            Assert.True(result.Success);
            Assert.Equal("Access granted", result.Message);
        }
 
        [Fact]
        public async Task ValidateAccountAccessAsync_WithAccountManager_ReturnsSuccess()
        {
            // Arrange
            var account = new Account
            {
                Id = 1,
                ProjectId = 1,
                AccountManagerId = "user1"
            };
 
            var project = new Project { Id = 1, ProjectAdminId = "admin1" };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(account);
            _projectRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);
 
            // Act
            var result = await _service.ValidateAccountAccessAsync(1, "user1", "AccountManager");
 
            // Assert
            Assert.True(result.Success);
            Assert.Equal("Access granted", result.Message);
        }
 
        [Fact]
        public async Task ValidateAccountAccessAsync_WithInvalidRole_ReturnsAccessDenied()
        {
            // Arrange
            var account = new Account
            {
                Id = 1,
                ProjectId = 1,
                AccountManagerId = "user1"
            };
 
            var project = new Project { Id = 1, ProjectAdminId = "admin1" };
 
            _accountRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(account);
            _projectRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);
 
            // Act
            var result = await _service.ValidateAccountAccessAsync(1, "unauthorizedUser", "ProjectAdmin");
 
            // Assert
            Assert.False(result.Success);
            Assert.Equal("Access denied", result.Message);
        }
    }
}