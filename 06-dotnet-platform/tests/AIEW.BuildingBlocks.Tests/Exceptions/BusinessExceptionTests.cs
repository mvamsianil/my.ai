
using AIEW.BuildingBlocks.Exceptions;

namespace AIEW.BuildingBlocks.Tests.Exceptions;

public class BusinessExceptionTests
{
    [Fact]
    public void Constructor_WithValidInputs_ShouldSetProperties()
    {
        // Arrange
        const string message = "Insufficient account balance.";
        const string errorCode = "INSUFFICIENT_BALANCE";

        // Act
        var exception = new BusinessException(message, errorCode);

        // Assert
        Assert.Equal(message, exception.Message);
        Assert.Equal(errorCode, exception.ErrorCode);
        Assert.Equal(400, exception.StatusCode);
    }

    [Fact]
    public void Constructor_WithCustomStatusCode_ShouldSetStatusCode()
    {
        // Arrange & Act
        var exception = new BusinessException(
            "Order cannot be cancelled.",
            "ORDER_CANNOT_BE_CANCELLED",
            409);

        // Assert
        Assert.Equal(409, exception.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithInvalidMessage_ShouldThrowException(
        string message)
    {
        Assert.Throws<ArgumentException>(
            () => new BusinessException(message, "INVALID_REQUEST"));
    }

    [Fact]
    public void Constructor_WithNullMessage_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(
            () => new BusinessException(null!, "INVALID_REQUEST"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithInvalidErrorCode_ShouldThrowException(
        string errorCode)
    {
        Assert.Throws<ArgumentException>(
            () => new BusinessException("Invalid request.", errorCode));
    }

    [Fact]
    public void Constructor_WithNullErrorCode_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(
            () => new BusinessException("Invalid request.", null!));
    }

    [Theory]
    [InlineData(99)]
    [InlineData(600)]
    public void Constructor_WithInvalidStatusCode_ShouldThrowException(
        int statusCode)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new BusinessException(
                "Invalid request.",
                "INVALID_REQUEST",
                statusCode));
    }
}
