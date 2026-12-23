using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using WalletApp.EFCore.Sqlite;
using WalletApp.IntegrationTests.Fixtures;
using WalletApp.IntegrationTests.Infrastructure;
using WalletApp.IntegrationTests.Helpers;
using WalletApp.Domain.DataContracts;
using WalletApp.Domain.Entities;
using WalletApp.Domain.ServiceContracts.Dto;
using NUnit.Framework;

namespace WalletApp.IntegrationTests.Controllers
{
    //nunit keyword which indicates the below class is containing tests
    [TestFixture]
    public class ComprehensiveTransactionControllerTests
    {
        private TestWebApplicationFactory _factory = null!;
        private HttpClient _client = null!;
        private WalletProjectDbContext _dbContext = null!;
        private string _jwtToken = null!;
//setup method to initialize test environment
        [SetUp]
        public void Setup()
        {
            _factory = new TestWebApplicationFactory();
            _client = _factory.CreateClient();
            _dbContext = _factory.GetDbContext();
            _jwtToken = JwtTokenGenerator.GenerateValidToken("user123", "Test User", "test@example.com");
        }
//Teardown method to clean up after tests
        [TearDown]
        public void TearDown()
        {
            _client?.Dispose();
            _dbContext?.Dispose();
            _factory?.Dispose();
        }

        [Test]
        public async Task CreateWithdrawal_WithSufficientBalance_ShouldReturnSuccess()
        {
            // Arrange
            var testProject = TestDataBuilder.CreateTestProject("user123", "Test Project", 10000);
            _dbContext.Projects.Add(testProject);
            await _dbContext.SaveChangesAsync();

            var testAccount = TestDataBuilder.CreateTestAccount(testProject.Id, "user123", "Test Account", 2000);
            _dbContext.Accounts.Add(testAccount);
            await _dbContext.SaveChangesAsync();

            var withdrawRequest = TestDataBuilder.CreateWithdrawRequestDto(testAccount.Id, 500);

            // Act
            var response = await _client.PostAsJsonWithAuth("/api/transactions/withdraw", withdrawRequest, _jwtToken);

            // Assert
            response.Should().BeSuccessful();
            var transactionResponse = await response.ReadAsApiResponseAsync<TransactionDto>();

            transactionResponse.Should().NotBeNull();
            transactionResponse!.Type.Should().Be("Withdrawal");
            transactionResponse.Amount.Should().Be(500);
            transactionResponse.Status.Should().Be("Completed");

            // Verify account balance was reduced
            var updatedAccount = await _dbContext.Accounts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == testAccount.Id);
            updatedAccount!.Balance.Should().Be(1500);
        }

        [Test]
        public async Task CreateWithdrawal_WithInsufficientBalance_ShouldReturnBadRequest()
        {
            // Arrange
            var testProject = TestDataBuilder.CreateTestProject("user123", "Test Project", 10000);
            _dbContext.Projects.Add(testProject);
            await _dbContext.SaveChangesAsync();

            var testAccount = TestDataBuilder.CreateTestAccount(testProject.Id, "user123", "Test Account", 100);
            _dbContext.Accounts.Add(testAccount);
            await _dbContext.SaveChangesAsync();

            var withdrawRequest = TestDataBuilder.CreateWithdrawRequestDto(testAccount.Id, 500); // More than available

            // Act
            var response = await _client.PostAsJsonWithAuth("/api/transactions/withdraw", withdrawRequest, _jwtToken);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Test]
        public async Task CreateTransfer_WithSufficientBalance_ShouldReturnSuccess()
        {
            // Arrange
            var testProject = TestDataBuilder.CreateTestProject("user123", "Test Project", 10000);
            _dbContext.Projects.Add(testProject);
            await _dbContext.SaveChangesAsync();

            var fromAccount = TestDataBuilder.CreateTestAccount(testProject.Id, "user123", "From Account", 2000);
            var toAccount = TestDataBuilder.CreateTestAccount(testProject.Id, "user456", "To Account", 1000);
            _dbContext.Accounts.AddRange(new[] { fromAccount, toAccount });
            await _dbContext.SaveChangesAsync();

            var transferRequest = TestDataBuilder.CreateTransferRequestDto(fromAccount.Id, toAccount.Id, 300);

            // Act
            var response = await _client.PostAsJsonWithAuth("/api/transactions/transfer", transferRequest, _jwtToken);

            // Assert
            response.Should().BeSuccessful();
            var transactionResponse = await response.ReadAsApiResponseAsync<TransactionDto>();

            transactionResponse.Should().NotBeNull();
            transactionResponse!.Type.Should().Be("Transfer");
            transactionResponse.Amount.Should().Be(300);
            transactionResponse.FromAccountId.Should().Be(fromAccount.Id);
            transactionResponse.ToAccountId.Should().Be(toAccount.Id);

            // Verify account balances were updated
            var updatedFromAccount = await _dbContext.Accounts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == fromAccount.Id);
            var updatedToAccount = await _dbContext.Accounts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == toAccount.Id);
            
            updatedFromAccount!.Balance.Should().Be(1700);
            updatedToAccount!.Balance.Should().Be(1300);
        }

        [Test]
        public async Task CreateTransfer_WithNonExistentToAccount_ShouldReturnBadRequest()
        {
            // Arrange
            var testProject = TestDataBuilder.CreateTestProject("user123", "Test Project", 10000);
            _dbContext.Projects.Add(testProject);
            await _dbContext.SaveChangesAsync();

            var fromAccount = TestDataBuilder.CreateTestAccount(testProject.Id, "user123", "From Account", 2000);
            _dbContext.Accounts.Add(fromAccount);
            await _dbContext.SaveChangesAsync();

            var transferRequest = TestDataBuilder.CreateTransferRequestDto(fromAccount.Id, 999, 300); // Non-existent to account

            // Act
            var response = await _client.PostAsJsonWithAuth("/api/transactions/transfer", transferRequest, _jwtToken);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Test]
        public async Task GetTransactions_WithValidUser_ShouldReturnTransactions()
        {
            // Arrange
            var testProject = TestDataBuilder.CreateTestProject("user123", "Test Project", 10000);
            _dbContext.Projects.Add(testProject);
            await _dbContext.SaveChangesAsync();

            var testAccount = TestDataBuilder.CreateTestAccount(testProject.Id, "user123", "Test Account", 2000);
            _dbContext.Accounts.Add(testAccount);
            await _dbContext.SaveChangesAsync();

            var testTransactions = TestDataBuilder.CreateTestTransactionsForAccount(testAccount.Id, "user123", 3);
            _dbContext.Transactions.AddRange(testTransactions);
            await _dbContext.SaveChangesAsync();

            // Act
            var response = await _client.GetWithAuth("/api/transactions?page=1&pageSize=10", _jwtToken);

            // Assert
            response.Should().BeSuccessful();
            var content = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<TransactionSummaryDto>>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            apiResponse.Should().NotBeNull();
            apiResponse!.Success.Should().BeTrue();
            apiResponse.Data.Should().NotBeNull();
            apiResponse.Data!.Count.Should().BeGreaterOrEqualTo(3);
        }

        [Test]
        public async Task CreateWithdrawal_WithUnauthorizedUser_ShouldReturnForbidden()
        {
            // Arrange
            var testProject = TestDataBuilder.CreateTestProject("user123", "Test Project", 10000);
            _dbContext.Projects.Add(testProject);
            await _dbContext.SaveChangesAsync();

            var testAccount = TestDataBuilder.CreateTestAccount(testProject.Id, "user123", "Test Account", 2000);
            _dbContext.Accounts.Add(testAccount);
            await _dbContext.SaveChangesAsync();

            var unauthorizedToken = JwtTokenGenerator.GenerateValidToken("unauthorizedUser", "Unauthorized User", "unauthorized@example.com");
            var withdrawRequest = TestDataBuilder.CreateWithdrawRequestDto(testAccount.Id, 500);

            // Act
            var response = await _client.PostAsJsonWithAuth("/api/transactions/withdraw", withdrawRequest, unauthorizedToken);

            // Assert
            response.StatusCode.Should().BeOneOf(HttpStatusCode.Forbidden, HttpStatusCode.BadRequest);
        }

        [Test]
        public async Task CreateTransfer_WithUnauthorizedFromAccount_ShouldReturnForbidden()
        {
            // Arrange
            var testProject = TestDataBuilder.CreateTestProject("user123", "Test Project", 10000);
            _dbContext.Projects.Add(testProject);
            await _dbContext.SaveChangesAsync();

            var fromAccount = TestDataBuilder.CreateTestAccount(testProject.Id, "user123", "From Account", 2000);
            var toAccount = TestDataBuilder.CreateTestAccount(testProject.Id, "user456", "To Account", 1000);
            _dbContext.Accounts.AddRange(new[] { fromAccount, toAccount });
            await _dbContext.SaveChangesAsync();

            var unauthorizedToken = JwtTokenGenerator.GenerateValidToken("unauthorizedUser", "Unauthorized User", "unauthorized@example.com");
            var transferRequest = TestDataBuilder.CreateTransferRequestDto(fromAccount.Id, toAccount.Id, 300);

            // Act
            var response = await _client.PostAsJsonWithAuth("/api/transactions/transfer", transferRequest, unauthorizedToken);

            // Assert
            response.StatusCode.Should().BeOneOf(HttpStatusCode.Forbidden, HttpStatusCode.BadRequest);
        }

        [Test]
        public async Task TransactionOperations_WithoutAuthentication_ShouldReturnUnauthorized()
        {
            // Arrange
            var withdrawRequest = TestDataBuilder.CreateWithdrawRequestDto(1, 500);
            var transferRequest = TestDataBuilder.CreateTransferRequestDto(1, 2, 300);

            // Act & Assert - Withdraw without auth
            var withdrawResponse = await _client.PostAsJsonAsync("/api/transactions/withdraw", withdrawRequest);
            withdrawResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            // Act & Assert - Transfer without auth
            var transferResponse = await _client.PostAsJsonAsync("/api/transactions/transfer", transferRequest);
            transferResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            // Act & Assert - Get transactions without auth
            var getResponse = await _client.GetAsync("/api/transactions");
            getResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Test]
        public async Task CreateWithdrawal_WithInvalidAmount_ShouldReturnBadRequest()
        {
            // Arrange
            var testProject = TestDataBuilder.CreateTestProject("user123", "Test Project", 10000);
            _dbContext.Projects.Add(testProject);
            await _dbContext.SaveChangesAsync();

            var testAccount = TestDataBuilder.CreateTestAccount(testProject.Id, "user123", "Test Account", 2000);
            _dbContext.Accounts.Add(testAccount);
            await _dbContext.SaveChangesAsync();

            var invalidWithdrawRequest = new WithdrawRequestDto
            {
                AccountId = testAccount.Id,
                Amount = -100, // Invalid - negative amount
                Description = "Invalid withdrawal",
                Reference = "REF-INVALID"
            };

            // Act
            var response = await _client.PostAsJsonWithAuth("/api/transactions/withdraw", invalidWithdrawRequest, _jwtToken);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Test]
        public async Task CreateTransfer_WithSameFromAndToAccount_ShouldReturnBadRequest()
        {
            // Arrange
            var testProject = TestDataBuilder.CreateTestProject("user123", "Test Project", 10000);
            _dbContext.Projects.Add(testProject);
            await _dbContext.SaveChangesAsync();

            var testAccount = TestDataBuilder.CreateTestAccount(testProject.Id, "user123", "Test Account", 2000);
            _dbContext.Accounts.Add(testAccount);
            await _dbContext.SaveChangesAsync();

            var invalidTransferRequest = new TransferRequestDto
            {
                FromAccountId = testAccount.Id,
                ToAccountId = testAccount.Id, // Same account
                Amount = 300,
                Description = "Invalid transfer",
                Reference = "REF-INVALID"
            };

            // Act
            var response = await _client.PostAsJsonWithAuth("/api/transactions/transfer", invalidTransferRequest, _jwtToken);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}