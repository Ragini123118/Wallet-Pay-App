    using WalletApp.Domain.DataContracts;
using WalletApp.Domain.Entities;
using WalletApp.Domain.ServiceContracts.Dto;

namespace WalletApp.IntegrationTests.Fixtures;

public static class TestDataBuilder
{
    // Project Methods
    public static Project CreateTestProject(string userId = "user123", string name = "Test Project", decimal budget = 10000)
    {
        return new Project
        {
            Id = 0, // Will be set by database
            Name = name,
            Description = $"Test project description for {name}",
            Budget = budget,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddMonths(6),
            ProjectAdminId = userId,
            ProjectAdminName = $"User {userId}",
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };
    }

    public static ProjectCreateDto CreateProjectCreateDto(string name = "Test Project", decimal budget = 10000)
    {
        return new ProjectCreateDto
        {
            Name = name,
            Description = $"Test project description for {name}",
            Budget = budget,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddMonths(6)
        };
    }

    public static ProjectUpdateDto CreateProjectUpdateDto(string name = "Updated Project", decimal budget = 15000)
    {
        return new ProjectUpdateDto
        {
            Name = name,
            Description = $"Updated test project description for {name}",
            Budget = budget,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddMonths(8)
        };
    }

    // Account Methods
    public static Account CreateTestAccount(int projectId = 1, string userId = "user123", string accountName = "Test Account", decimal balance = 1000, bool isMasterAccount = false)
    {
        return new Account
        {
            Id = 0, // Will be set by database
            AccountName = accountName,
            AccountNumber = $"ACC-{Guid.NewGuid().ToString()[..8].ToUpper()}",
            ProjectId = projectId,
            AccountManagerId = userId,
            AccountManagerName = $"User {userId}",
            Balance = balance,
            IsMasterAccount = isMasterAccount,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };
    }

    public static AccountCreateDto CreateAccountCreateDto(int projectId = 1, string userId = "user123", string accountName = "Test Account")
    {
        return new AccountCreateDto
        {
            AccountName = accountName,
            ProjectId = projectId,
            AccountManagerId = userId,
            AccountManagerName = $"User {userId}",
            IsMasterAccount = false,
            InitialBalance = 1000
        };
    }

    public static AccountUpdateDto CreateAccountUpdateDto(string userId = "user123", string accountName = "Updated Account")
    {
        return new AccountUpdateDto
        {
            AccountName = accountName,
            AccountManagerId = userId,
            AccountManagerName = $"User {userId}"
        };
    }

    public static ChangeAccountOwnerDto CreateChangeAccountOwnerDto(string newUserId = "newuser456")
    {
        return new ChangeAccountOwnerDto
        {
            NewAccountManagerId = newUserId,
            NewAccountManagerName = $"User {newUserId}"
        };
    }

    // Transaction Methods
    public static Transaction CreateTestTransaction(int fromAccountId = 1, int? toAccountId = null, decimal amount = 500, TransactionType type = TransactionType.Withdrawal, string userId = "user123")
    {
        return new Transaction
        {
            Id = 0, // Will be set by database
            FromAccountId = fromAccountId,
            ToAccountId = toAccountId,
            Amount = amount,
            Type = type,
            Status = TransactionStatus.Completed,
            Description = $"Test {type.ToString().ToLower()} transaction",
            Reference = $"REF-{Guid.NewGuid().ToString()[..8].ToUpper()}",
            InitiatedByUserId = userId,
            InitiatedByUserName = $"User {userId}",
            CreatedDate = DateTime.UtcNow,
            CompletedDate = DateTime.UtcNow
        };
    }

    public static WithdrawRequestDto CreateWithdrawRequestDto(int accountId = 1, decimal amount = 500)
    {
        return new WithdrawRequestDto
        {
            AccountId = accountId,
            Amount = amount,
            Description = "Test withdrawal",
            Reference = $"REF-{Guid.NewGuid().ToString()[..8].ToUpper()}"
        };
    }

    public static TransferRequestDto CreateTransferRequestDto(int fromAccountId = 1, int toAccountId = 2, decimal amount = 300)
    {
        return new TransferRequestDto
        {
            FromAccountId = fromAccountId,
            ToAccountId = toAccountId,
            Amount = amount,
            Description = "Test transfer",
            Reference = $"REF-{Guid.NewGuid().ToString()[..8].ToUpper()}"
        };
    }

    // Payment Request Methods
    public static PaymentRequest CreateTestPaymentRequest(int fromAccountId = 1, int toAccountId = 2, decimal amount = 500, string userId = "user123", PaymentRequestStatus status = PaymentRequestStatus.Pending)
    {
        return new PaymentRequest
        {
            Id = 0, // Will be set by database
            ProjectId = 1,
            FromAccountId = fromAccountId,
            ToAccountId = toAccountId,
            Amount = amount,
            Description = "Test payment request",
            RequestedByUserId = userId,
            RequestedByUserName = $"User {userId}",
            Status = status,
            CreatedDate = DateTime.UtcNow,
            ExpiryDate = DateTime.UtcNow.AddDays(30)
        };
    }

    public static PaymentRequestCreateDto CreatePaymentRequestCreateDto(int fromAccountId = 1, int toAccountId = 2, decimal amount = 500)
    {
        return new PaymentRequestCreateDto
        {
            FromAccountId = fromAccountId,
            ToAccountId = toAccountId,
            Amount = amount,
            Description = "Test payment request",
            ExpiryDate = DateTime.UtcNow.AddDays(30)
        };
    }

    public static PaymentRequestActionDto CreatePaymentRequestActionDto(string notes = "Test approval notes")
    {
        return new PaymentRequestActionDto
        {
            Notes = notes
        };
    }

    // Helper methods for creating related test data
    public static List<Account> CreateTestAccountsForProject(int projectId, string userId = "user123", int count = 3)
    {
        var accounts = new List<Account>();
        
        // Create master account
        accounts.Add(CreateTestAccount(projectId, userId, "Master Account", 10000, true));
        
        // Create team accounts
        for (int i = 1; i < count; i++)
        {
            accounts.Add(CreateTestAccount(projectId, userId, $"Team Account {i}", 1000 + (i * 500), false));
        }
        
        return accounts;
    }

    public static List<Transaction> CreateTestTransactionsForAccount(int accountId, string userId = "user123", int count = 5)
    {
        var transactions = new List<Transaction>();
        var types = new[] { TransactionType.Deposit, TransactionType.Withdrawal };
        
        for (int i = 0; i < count; i++)
        {
            var type = types[i % types.Length];
            var amount = 100 + (i * 50);
            
            // Only create deposits and withdrawals for single account tests
            // Transfers would need a second account to be valid
            transactions.Add(CreateTestTransaction(accountId, null, amount, type, userId));
        }
        
        return transactions;
    }
}