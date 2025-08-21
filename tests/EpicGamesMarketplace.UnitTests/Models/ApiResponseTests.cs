using Microsoft.VisualStudio.TestTools.UnitTesting;
using EpicGamesMarketplace.Application.Common.Models;

namespace EpicGamesMarketplace.UnitTests.Models;

[TestClass]
public class ApiResponseTests
{
    [TestMethod]
    public void ApiResponse_DefaultConstructor_ShouldSetDefaults()
    {
        // Arrange & Act
        var response = new ApiResponse<string>();
        
        // Assert
        Assert.IsFalse(response.Success);
        Assert.IsNull(response.Data);
        Assert.IsNull(response.Message);
        Assert.AreEqual("v1", response.Version);
        Assert.IsTrue((DateTime.UtcNow - response.Timestamp).TotalSeconds < 1);
    }

    [TestMethod]
    public void ApiResponse_WithData_ShouldSetProperties()
    {
        // Arrange
        var testData = "Test Data";
        var testMessage = "Success";
        
        // Act
        var response = new ApiResponse<string>
        {
            Success = true,
            Data = testData,
            Message = testMessage
        };
        
        // Assert
        Assert.IsTrue(response.Success);
        Assert.AreEqual(testData, response.Data);
        Assert.AreEqual(testMessage, response.Message);
    }
}

[TestClass]
public class ApiErrorResponseTests
{
    [TestMethod]
    public void ApiErrorResponse_DefaultConstructor_ShouldSetDefaults()
    {
        // Arrange & Act
        var response = new ApiErrorResponse();
        
        // Assert
        Assert.IsFalse(response.Success);
        Assert.IsNotNull(response.Error);
        Assert.AreEqual("UNKNOWN_ERROR", response.Error.Code);
        Assert.AreEqual("An unexpected error occurred.", response.Error.Message);
        Assert.AreEqual("v1", response.Version);
    }

    [TestMethod]
    public void ApiError_WithDetails_ShouldContainDetails()
    {
        // Arrange
        var errorDetails = new List<ApiErrorDetail>
        {
            new() { Field = "Email", Message = "Email is required", Code = "REQUIRED" },
            new() { Field = "Password", Message = "Password too short", Code = "MIN_LENGTH" }
        };
        
        // Act
        var error = new ApiError
        {
            Code = "VALIDATION_ERROR",
            Message = "Validation failed",
            Details = errorDetails,
            TraceId = "trace-123"
        };
        
        // Assert
        Assert.AreEqual("VALIDATION_ERROR", error.Code);
        Assert.AreEqual("Validation failed", error.Message);
        Assert.AreEqual(2, error.Details.Count);
        Assert.AreEqual("trace-123", error.TraceId);
        Assert.AreEqual("Email", error.Details[0].Field);
        Assert.AreEqual("REQUIRED", error.Details[0].Code);
    }
}

[TestClass]
public class SearchResultDtoTests
{
    [TestMethod]
    public void SearchResultDto_DefaultConstructor_ShouldInitialize()
    {
        // Arrange & Act
        var searchResult = new SearchResultDto<string>();
        
        // Assert
        Assert.IsTrue(searchResult.Success);
        Assert.IsNotNull(searchResult.Data);
        Assert.IsNotNull(searchResult.Data.Items);
        Assert.AreEqual(0, searchResult.Data.Items.Count);
        Assert.IsNotNull(searchResult.Data.Metadata);
    }

    [TestMethod]
    public void SearchResultDto_WithItemsAndMetadata_ShouldInitialize()
    {
        // Arrange
        var items = new List<string> { "Item1", "Item2", "Item3" };
        var metadata = new SearchMetadataDto
        {
            Pagination = new PaginationInfoDto
            {
                TotalCount = 3,
                Page = 1,
                PageSize = 10
            }
        };
        
        // Act
        var searchResult = new SearchResultDto<string>(items, metadata);
        
        // Assert
        Assert.IsTrue(searchResult.Success);
        Assert.IsNotNull(searchResult.Data);
        Assert.AreEqual(3, searchResult.Data.Items.Count);
        Assert.AreEqual("Item1", searchResult.Data.Items[0]);
        Assert.AreEqual(metadata, searchResult.Data.Metadata);
    }
}

[TestClass]
public class PaginationInfoDtoTests
{
    [TestMethod]
    public void PaginationInfoDto_ComputedProperties_ShouldCalculateCorrectly()
    {
        // Arrange
        var pagination = new PaginationInfoDto
        {
            TotalCount = 100,
            Page = 3,
            PageSize = 20
        };
        
        // Assert
        Assert.AreEqual(5, pagination.TotalPages);
        Assert.IsTrue(pagination.HasNextPage);
        Assert.IsTrue(pagination.HasPreviousPage);
        Assert.AreEqual(41, pagination.ItemsFrom);
        Assert.AreEqual(60, pagination.ItemsTo);
    }

    [TestMethod]
    public void PaginationInfoDto_FirstPage_ShouldCalculateCorrectly()
    {
        // Arrange
        var pagination = new PaginationInfoDto
        {
            TotalCount = 25,
            Page = 1,
            PageSize = 10
        };
        
        // Assert
        Assert.AreEqual(3, pagination.TotalPages);
        Assert.IsTrue(pagination.HasNextPage);
        Assert.IsFalse(pagination.HasPreviousPage);
        Assert.AreEqual(1, pagination.ItemsFrom);
        Assert.AreEqual(10, pagination.ItemsTo);
    }

    [TestMethod]
    public void PaginationInfoDto_LastPage_ShouldCalculateCorrectly()
    {
        // Arrange
        var pagination = new PaginationInfoDto
        {
            TotalCount = 25,
            Page = 3,
            PageSize = 10
        };
        
        // Assert
        Assert.AreEqual(3, pagination.TotalPages);
        Assert.IsFalse(pagination.HasNextPage);
        Assert.IsTrue(pagination.HasPreviousPage);
        Assert.AreEqual(21, pagination.ItemsFrom);
        Assert.AreEqual(25, pagination.ItemsTo);
    }

    [TestMethod]
    public void PaginationInfoDto_EmptyResults_ShouldHandleCorrectly()
    {
        // Arrange
        var pagination = new PaginationInfoDto
        {
            TotalCount = 0,
            Page = 1,
            PageSize = 10
        };
        
        // Assert
        Assert.AreEqual(0, pagination.TotalPages);
        Assert.IsFalse(pagination.HasNextPage);
        Assert.IsFalse(pagination.HasPreviousPage);
        Assert.AreEqual(0, pagination.ItemsFrom);
        Assert.AreEqual(0, pagination.ItemsTo);
    }
}
