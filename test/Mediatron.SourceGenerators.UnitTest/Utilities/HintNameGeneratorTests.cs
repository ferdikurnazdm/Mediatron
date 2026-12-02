using FluentAssertions;

using Mediatron.SourceGenerators.Utilities;

namespace Mediatron.SourceGenerators.UnitTest.Utilities;

public sealed class HintNameGeneratorTests
{
    [Theory]
    [InlineData(
        "CreateProductCommand",
        "Mediator.CreateProductCommand.g.cs")]
    [InlineData(
        "global::CreateProductCommand",
        "Mediator.CreateProductCommand.g.cs")]
    [InlineData(
        "global::Application.CreateProductCommand",
        "Mediator.Application.CreateProductCommand.g.cs")]
    [InlineData(
        "Application.DeleteProductCommand",
        "Mediator.Application.DeleteProductCommand.g.cs")]
    [InlineData(
        "global::Application.Features.Products.GetProduct.Query",
        "Mediator.Application.Features.Products.GetProduct.Query.g.cs")]
    [InlineData(
        "global::Application.Request123",
        "Mediator.Application.Request123.g.cs")]
    public void CreateRequestHintName_WhenTypeNameContainsSupportedCharacters_ReturnsExpectedHintName(
        string requestType,
        string expectedHintName)
    {
        // Arrange & Act
        string result = HintNameGenerator.CreateRequestHintName(requestType);

        // Assert
        string expectedPrefix = expectedHintName[
..^".g.cs".Length];

        _ = result.Should().MatchRegex(
            $"^{System.Text.RegularExpressions.Regex.Escape(expectedPrefix)}\\.[a-f0-9]{{64}}\\.g\\.cs$");
    }

    [Theory]
    [InlineData(
        "global::Application.My_Request",
        "Mediator.Application.My_005F_Request.g.cs")]
    [InlineData(
        "global::Application.My__Request",
        "Mediator.Application.My_005F__005F_Request.g.cs")]
    [InlineData(
        "global::Application.@class",
        "Mediator.Application._0040_class.g.cs")]
    [InlineData(
        "global::Application.ÜrünQuery",
        "Mediator.Application._00DC_r_00FC_nQuery.g.cs")]
    [InlineData(
        "global::Application.Request<T>",
        "Mediator.Application.Request_003C_T_003E_.g.cs")]
    [InlineData(
        "global::Application.Outer+Nested",
        "Mediator.Application.Outer_002B_Nested.g.cs")]
    public void CreateRequestHintName_WhenTypeNameContainsUnsupportedCharacters_EncodesCharacters(
        string requestType,
        string expectedHintName)
    {
        // Arrange & Act
        string result = HintNameGenerator.CreateRequestHintName(requestType);

        // Assert
        string expectedPrefix = expectedHintName[
..^".g.cs".Length];

        _ = result.Should().MatchRegex(
            $"^{System.Text.RegularExpressions.Regex.Escape(expectedPrefix)}\\.[a-f0-9]{{64}}\\.g\\.cs$");
    }

    [Fact]
    public void CreateRequestHintName_WhenTypesHaveDifferentNamespaces_ReturnsDifferentHintNames()
    {
        // Arrange
        const string firstType = "global::Products.CreateCommand";
        const string secondType = "global::Customers.CreateCommand";

        // Act
        string firstHintName = HintNameGenerator.CreateRequestHintName(firstType);
        string secondHintName = HintNameGenerator.CreateRequestHintName(secondType);

        // Assert
        _ = firstHintName.Should().NotBe(secondHintName);
    }

    [Fact]
    public void CreateRequestHintName_WhenNestedTypesHaveDifferentContainers_ReturnsDifferentHintNames()
    {
        // Arrange
        const string firstType = "global::Application.GetProduct.Query";
        const string secondType = "global::Application.GetCustomer.Query";

        // Act
        string firstHintName = HintNameGenerator.CreateRequestHintName(firstType);
        string secondHintName = HintNameGenerator.CreateRequestHintName(secondType);

        // Assert
        _ = firstHintName.Should().NotBe(secondHintName);
    }

    [Fact]
    public void CreateRequestHintName_WhenTypeNamesDifferOnlyByCase_ReturnsDifferentHintNames()
    {
        // Arrange
        const string firstType = "global::Application.ProductQuery";
        const string secondType = "global::Application.productQuery";

        // Act
        string firstHintName = HintNameGenerator.CreateRequestHintName(firstType);
        string secondHintName = HintNameGenerator.CreateRequestHintName(secondType);

        // Assert
        bool result = string.Equals(
            firstHintName,
            secondHintName,
            StringComparison.OrdinalIgnoreCase);

        _ = result.Should().BeFalse();
    }

    [Fact]
    public void CreateRequestHintName_WhenTypeNamesContainEncodingLikeCharacters_ReturnsDifferentHintNames()
    {
        // Arrange
        const string firstType = "global::Application.My_Request";
        const string secondType = "global::Application.My_005F_Request";

        // Act
        string firstHintName = HintNameGenerator.CreateRequestHintName(firstType);
        string secondHintName = HintNameGenerator.CreateRequestHintName(secondType);

        // Assert
        _ = firstHintName.Should().NotBe(secondHintName);
    }

    [Fact]
    public void CreateRequestHintName_WhenGlobalPrefixIsDifferent_ReturnsSameHintName()
    {
        // Arrange
        const string firstType = "global::Application.CreateProductCommand";
        const string secondType = "Application.CreateProductCommand";

        // Act
        string firstHintName = HintNameGenerator.CreateRequestHintName(firstType);
        string secondHintName = HintNameGenerator.CreateRequestHintName(secondType);

        // Assert
        _ = firstHintName.Should().Be(secondHintName);
    }

    [Fact]
    public void CreateRequestHintName_WhenCalledMultipleTimes_ReturnsSameHintName()
    {
        // Arrange
        const string requestType = "global::Application.GetProduct.Query";

        // Act
        string firstHintName = HintNameGenerator.CreateRequestHintName(requestType);
        string secondHintName = HintNameGenerator.CreateRequestHintName(requestType);

        // Assert
        _ = firstHintName.Should().Be(secondHintName);
    }

    [Fact]
    public void CreateRequestHintName_WhenCalled_ReturnsHintNameWithMediatorPrefix()
    {
        // Arrange
        const string requestType = "global::Application.CreateProductCommand";

        // Act
        string result = HintNameGenerator.CreateRequestHintName(requestType);

        // Assert
        _ = result.Should().StartWith("Mediator.");
    }

    [Fact]
    public void CreateRequestHintName_WhenCalled_ReturnsHintNameWithGeneratedFileExtension()
    {
        // Arrange
        const string requestType = "global::Application.CreateProductCommand";

        // Act
        string result = HintNameGenerator.CreateRequestHintName(requestType);

        // Assert
        _ = result.Should().EndWith(".g.cs");
    }

    [Fact]
    public void CreateRequestHintName_WhenGlobalPrefixExists_DoesNotIncludeGlobalPrefix()
    {
        // Arrange
        const string requestType = "global::Application.CreateProductCommand";

        // Act
        string result = HintNameGenerator.CreateRequestHintName(requestType);

        // Assert
        _ = result.Should().NotContain("global::");
    }

    [Fact]
    public void CreateRequestHintName_WhenTypeNameContainsSpecialCharacters_ReturnsSupportedCharactersOnly()
    {
        // Arrange
        const string requestType = "global::Application.Ürün_Query<T>";

        // Act
        string result = HintNameGenerator.CreateRequestHintName(requestType);

        // Assert
        _ = result.Should().MatchRegex("^[a-zA-Z0-9._]+$");
    }
}
