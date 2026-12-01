using FluentAssertions;

using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Models;

public sealed class RequestModelTests
{
    [Fact]
    public void Constructor_ValidArguments_SetsProperties()
    {
        // Arrange
        const string requestType = "global::Sample.CreateProductCommand";
        const string responseType = "int";

        // Act
        RequestModel model = new(requestType, responseType);

        // Assert
        _ = model.RequestType.Should().Be(requestType);
        _ = model.ResponseType.Should().Be(responseType);
    }

    [Fact]
    public void Equals_SameRequestAndResponseTypes_ReturnsTrue()
    {
        // Arrange
        RequestModel first = new("CreateProductCommand", "int");
        RequestModel second = new("CreateProductCommand", "int");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_DifferentRequestTypes_ReturnsFalse()
    {
        // Arrange
        RequestModel first = new("CreateProductCommand", "int");
        RequestModel second = new("UpdateProductCommand", "int");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_DifferentResponseTypes_ReturnsFalse()
    {
        // Arrange
        RequestModel first = new("CreateProductCommand", "int");
        RequestModel second = new("CreateProductCommand", "bool");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_DifferentRequestAndResponseTypes_ReturnsFalse()
    {
        // Arrange
        RequestModel first = new("CreateProductCommand", "int");
        RequestModel second = new("UpdateProductCommand", "bool");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_NullRequestModel_ReturnsFalse()
    {
        // Arrange
        RequestModel model = new("CreateProductCommand", "int");

        // Act
        bool result = model.Equals(null);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_SameInstance_ReturnsTrue()
    {
        // Arrange
        RequestModel model = new("CreateProductCommand", "int");

        // Act
        bool result = model.Equals(model);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_EquivalentObject_ReturnsTrue()
    {
        // Arrange
        RequestModel model = new("CreateProductCommand", "int");
        object other = new RequestModel("CreateProductCommand", "int");

        // Act
        bool result = model.Equals(other);

        // Assert
        _ = result.Should().BeTrue();
    }

    [Fact]
    public void Equals_DifferentObjectType_ReturnsFalse()
    {
        // Arrange
        RequestModel model = new("CreateProductCommand", "int");
        object other = "CreateProductCommand";

        // Act
        bool result = model.Equals(other);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_NullObject_ReturnsFalse()
    {
        // Arrange
        RequestModel model = new("CreateProductCommand", "int");

        // Act
        bool result = model.Equals(null);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_RequestTypesWithDifferentCasing_ReturnsFalse()
    {
        // Arrange
        RequestModel first = new("CreateProductCommand", "int");
        RequestModel second = new("createProductCommand", "int");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void Equals_ResponseTypesWithDifferentCasing_ReturnsFalse()
    {
        // Arrange
        RequestModel first = new("GetProductQuery", "ProductDto");
        RequestModel second = new("GetProductQuery", "productDto");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_EquivalentModels_ReturnsSameHashCode()
    {
        // Arrange
        RequestModel first = new("CreateProductCommand", "int");
        RequestModel second = new("CreateProductCommand", "int");

        // Act
        int firstHashCode = first.GetHashCode();
        int secondHashCode = second.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void GetHashCode_SameInstance_ReturnsConsistentHashCode()
    {
        // Arrange
        RequestModel model = new("CreateProductCommand", "int");

        // Act
        int firstHashCode = model.GetHashCode();
        int secondHashCode = model.GetHashCode();

        // Assert
        _ = firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void Equals_EquivalentModels_IsSymmetric()
    {
        // Arrange
        RequestModel first = new("CreateProductCommand", "int");
        RequestModel second = new("CreateProductCommand", "int");

        // Act
        bool firstResult = first.Equals(second);
        bool secondResult = second.Equals(first);

        // Assert
        _ = firstResult.Should().BeTrue();
        _ = secondResult.Should().BeTrue();
    }

    [Fact]
    public void Equals_EquivalentModels_IsTransitive()
    {
        // Arrange
        RequestModel first = new("CreateProductCommand", "int");
        RequestModel second = new("CreateProductCommand", "int");
        RequestModel third = new("CreateProductCommand", "int");

        // Act
        bool firstResult = first.Equals(second);
        bool secondResult = second.Equals(third);
        bool thirdResult = first.Equals(third);

        // Assert
        _ = firstResult.Should().BeTrue();
        _ = secondResult.Should().BeTrue();
        _ = thirdResult.Should().BeTrue();
    }

    [Fact]
    public void Distinct_DuplicateRequestModels_ReturnsUniqueModels()
    {
        // Arrange
        RequestModel[] models = new[]
        {
            new RequestModel("CreateProductCommand", "int"),
            new RequestModel("CreateProductCommand", "int"),
            new RequestModel("UpdateProductCommand", "bool")
        };

        // Act
        RequestModel[] result = models.Distinct().ToArray();

        // Assert
        _ = result.Should().HaveCount(2);

        _ = result.Should().Contain(
            new RequestModel("CreateProductCommand", "int"));

        _ = result.Should().Contain(
            new RequestModel("UpdateProductCommand", "bool"));
    }

    [Fact]
    public void Equals_DifferentNullableResponseTypes_ReturnsFalse()
    {
        // Arrange
        RequestModel first = new("GetProductQuery", "ProductDto");
        RequestModel second = new("GetProductQuery", "ProductDto?");

        // Act
        bool result = first.Equals(second);

        // Assert
        _ = result.Should().BeFalse();
    }
}
