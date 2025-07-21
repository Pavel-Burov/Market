using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using EpicGamesMarketplace.Infrastructure.Services;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EpicGamesMarketplace.UnitTests.Services;

[TestClass]
public class BalanceServiceTests
{
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<ITransactionRepository> _transactionRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly BalanceService _balanceService;

    public BalanceServiceTests()
    {
        _contextMock = new Mock<IApplicationDbContext>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _transactionRepositoryMock = new Mock<ITransactionRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _balanceService = new BalanceService(
            _contextMock.Object,
            _userRepositoryMock.Object,
            _transactionRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    [TestMethod]
    public async Task DepositAsync_ValidRequest_ShouldIncreaseBalance()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Email = "test@example.com",
            Balance = 100m
        };

        var depositRequest = new DepositRequest
        {
            Amount = 50m,
            PaymentMethod = "Credit Card",
            Description = "Test deposit"
        };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(user);

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync())
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.CommitTransactionAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _balanceService.DepositAsync(userId, depositRequest);

        // Assert
        Assert.IsTrue(result.Success);
        Assert.AreEqual(150m, result.NewBalance);
        Assert.AreEqual(150m, user.Balance);
        
        _userRepositoryMock.Verify(r => r.UpdateAsync(user), Times.Once);
        _transactionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Transaction>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(), Times.Once);
    }

    [TestMethod]
    public async Task DepositAsync_InvalidAmount_ShouldReturnError()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var depositRequest = new DepositRequest
        {
            Amount = -10m,
            PaymentMethod = "Credit Card"
        };

        // Act
        var result = await _balanceService.DepositAsync(userId, depositRequest);

        // Assert
        Assert.IsFalse(result.Success);
        Assert.AreEqual("Deposit amount must be greater than zero", result.Error);
        
        _userRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [TestMethod]
    public async Task DeductForPurchaseAsync_SufficientBalance_ShouldDeductAmount()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var purchaseId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Email = "test@example.com",
            Balance = 100m
        };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(user);

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync())
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.CommitTransactionAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _balanceService.DeductForPurchaseAsync(userId, 30m, purchaseId, "Test purchase");

        // Assert
        Assert.IsTrue(result.Success);
        Assert.AreEqual(70m, result.NewBalance);
        Assert.AreEqual(70m, user.Balance);
        
        _userRepositoryMock.Verify(r => r.UpdateAsync(user), Times.Once);
        _transactionRepositoryMock.Verify(r => r.AddAsync(It.Is<Transaction>(t => 
            t.Amount == -30m && 
            t.Type == TransactionType.Purchase &&
            t.PurchaseId == purchaseId)), Times.Once);
    }

    [TestMethod]
    public async Task DeductForPurchaseAsync_InsufficientBalance_ShouldReturnError()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var purchaseId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Email = "test@example.com",
            Balance = 20m
        };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(user);

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _balanceService.DeductForPurchaseAsync(userId, 50m, purchaseId, "Test purchase");

        // Assert
        Assert.IsFalse(result.Success);
        Assert.AreEqual("Insufficient balance", result.Error);
        Assert.AreEqual(20m, user.Balance); // Balance should remain unchanged
        
        _userRepositoryMock.Verify(r => r.UpdateAsync(user), Times.Never);
        _transactionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Transaction>()), Times.Never);
        // No rollback needed since no changes were made to the database
    }

    [TestMethod]
    public async Task AddFromSaleAsync_ValidRequest_ShouldIncreaseBalance()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var purchaseId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Email = "seller@example.com",
            Balance = 50m
        };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(user);

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync())
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.CommitTransactionAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _balanceService.AddFromSaleAsync(userId, 75m, purchaseId, "Account sale");

        // Assert
        Assert.IsTrue(result.Success);
        Assert.AreEqual(125m, result.NewBalance);
        Assert.AreEqual(125m, user.Balance);
        
        _transactionRepositoryMock.Verify(r => r.AddAsync(It.Is<Transaction>(t => 
            t.Amount == 75m && 
            t.Type == TransactionType.Sale &&
            t.PurchaseId == purchaseId)), Times.Once);
    }

    [TestMethod]
    public async Task AddCommissionAsync_ValidRequest_ShouldIncreaseBalance()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var purchaseId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Email = "influencer@example.com",
            Balance = 25m,
            IsInfluencer = true
        };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(user);

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync())
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.CommitTransactionAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _balanceService.AddCommissionAsync(userId, 10m, purchaseId, "Referral commission");

        // Assert
        Assert.IsTrue(result.Success);
        Assert.AreEqual(35m, result.NewBalance);
        Assert.AreEqual(35m, user.Balance);
        
        _transactionRepositoryMock.Verify(r => r.AddAsync(It.Is<Transaction>(t => 
            t.Amount == 10m && 
            t.Type == TransactionType.Commission &&
            t.PurchaseId == purchaseId)), Times.Once);
    }

    [TestMethod]
    public async Task HasSufficientBalanceAsync_SufficientBalance_ShouldReturnTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Balance = 100m
        };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(user);

        // Act
        var result = await _balanceService.HasSufficientBalanceAsync(userId, 50m);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task HasSufficientBalanceAsync_InsufficientBalance_ShouldReturnFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Balance = 30m
        };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(user);

        // Act
        var result = await _balanceService.HasSufficientBalanceAsync(userId, 50m);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task GetBalanceAsync_ValidUser_ShouldReturnBalance()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Balance = 150.75m
        };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(user);

        // Act
        var result = await _balanceService.GetBalanceAsync(userId);

        // Assert
        Assert.AreEqual(150.75m, result);
    }

    [TestMethod]
    public async Task GetBalanceAsync_UserNotFound_ShouldReturnZero()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _balanceService.GetBalanceAsync(userId);

        // Assert
        Assert.AreEqual(0m, result);
    }

    [TestMethod]
    public async Task RefundAsync_ValidRequest_ShouldIncreaseBalance()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var purchaseId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Email = "buyer@example.com",
            Balance = 50m
        };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(user);

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync())
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.CommitTransactionAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _balanceService.RefundAsync(userId, 25m, purchaseId, "Purchase refund");

        // Assert
        Assert.IsTrue(result.Success);
        Assert.AreEqual(75m, result.NewBalance);
        Assert.AreEqual(75m, user.Balance);
        
        _transactionRepositoryMock.Verify(r => r.AddAsync(It.Is<Transaction>(t => 
            t.Amount == 25m && 
            t.Type == TransactionType.Refund &&
            t.PurchaseId == purchaseId)), Times.Once);
    }
}