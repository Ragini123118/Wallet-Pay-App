using System.Threading.Tasks;
using WalletApp.Domain.DataContracts;
using WalletApp.Domain.Services;
using Xunit;
using Moq;
using WalletApp.Domain.Entities;
using WalletApp.Domain.ServiceContracts;
using WalletApp.Domain.ServiceContracts.Dto;
 
 
namespace WalletApp.Domain.Services.Tests;
 
public class UnitTest1
{
    // [Fact]
    // public void ServiceAddCheckCorrectResult()
    // {
    //     // Arrange
    //     var transactionService = new TransactionService(null!, null!);
 
    //     // Act
    //     var result = transactionService.Add(2, 3);
 
    //     // Assert
    //     Assert.Equal(5, result);
       
 
    // }
    // [Theory]
    // [InlineData(2, 3, 5)]
    // [InlineData(-1, 1, 0)]
    // [InlineData(0, 0, 0)]
    // public void ServiceAddCheckCorrectListResult(int a, int b, int expected)
    // {
 
    //     // Arrange
    //     var transactionService = new TransactionService(null!, null!);
 
    //     // Act
    //     var result = transactionService.Add(a, b);
 
    //     // Assert
    //     Assert.Equal(expected, result);
 
    // }
    // [Fact]
    // public async Task CheckAccountChangeSuccess()
    // {
    //     // Given
 
    //     var AccountId = 1;
    //     var mockUnitOfWork = new Moq.Mock<IAppUnitOfWork>();
    //     mockUnitOfWork.Setup(u => u.TransactionRepository.GetAccountBalanceAsync(AccountId))
    //         .ReturnsAsync(1000m);
    //     var transactionService = new TransactionService(mockUnitOfWork.Object, null!);
 
    //     // When
    //     var result = await transactionService.CheckAccountChange(AccountId);
 
 
    //     // Then
    //     Assert.Equal(1000m, result);
    // }
}