using Mediatron.SourceGenerators.Utilities;

namespace Mediatron.SourceGenerators.UnitTest.Utilities;

public sealed class HintNameGeneratorTests
{
    [Theory]
    [InlineData(
        "CreateProductCommand",
        "Mediator.Request.CreateProductCommand.g.cs")]
    [InlineData(
        "global::CreateProductCommand",
        "Mediator.Request.CreateProductCommand.g.cs")]
    [InlineData(
        "global::Application.CreateProductCommand",
        "Mediator.Request.CreateProductCommand.g.cs")]
    [InlineData(
        "Application.DeleteProductCommand",
        "Mediator.Request.DeleteProductCommand.g.cs")]
    [InlineData(
        "global::Application.Features.Products.GetProduct.Query",
        "Mediator.Request.Query.g.cs")]
    [InlineData(
        "global::Application.Request123",
        "Mediator.Request.Request123.g.cs")]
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
        "Mediator.Request.My_005F_Request.g.cs")]
    [InlineData(
        "global::Application.My__Request",
        "Mediator.Request.My_005F__005F_Request.g.cs")]
    [InlineData(
        "global::Application.@class",
        "Mediator.Request._0040_class.g.cs")]
    [InlineData(
        "global::Application.ÜrünQuery",
        "Mediator.Request._00DC_r_00FC_nQuery.g.cs")]
    [InlineData(
        "global::Application.Request<T>",
        "Mediator.Request.Request_003C_T_003E_.g.cs")]
    [InlineData(
        "global::Application.Outer+Nested",
        "Mediator.Request.Outer_002B_Nested.g.cs")]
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
        string firstHintName = HintNameGenerator
            .CreateRequestHintName(firstType);

        string secondHintName = HintNameGenerator
            .CreateRequestHintName(secondType);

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
        string firstHintName = HintNameGenerator
            .CreateRequestHintName(firstType);

        string secondHintName = HintNameGenerator
            .CreateRequestHintName(secondType);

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
        string firstHintName = HintNameGenerator
            .CreateRequestHintName(firstType);

        string secondHintName = HintNameGenerator
            .CreateRequestHintName(secondType);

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
        string firstHintName = HintNameGenerator
            .CreateRequestHintName(firstType);

        string secondHintName = HintNameGenerator
            .CreateRequestHintName(secondType);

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
        string firstHintName = HintNameGenerator
            .CreateRequestHintName(firstType);

        string secondHintName = HintNameGenerator
            .CreateRequestHintName(secondType);

        // Assert
        _ = firstHintName.Should().Be(secondHintName);
    }

    [Fact]
    public void CreateRequestHintName_WhenCalledMultipleTimes_ReturnsSameHintName()
    {
        // Arrange
        const string requestType = "global::Application.GetProduct.Query";

        // Act
        string firstHintName = HintNameGenerator
            .CreateRequestHintName(requestType);

        string secondHintName = HintNameGenerator
            .CreateRequestHintName(requestType);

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
        _ = result.Should().StartWith("Mediator.Request.");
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

    [Theory]
    [InlineData(
        "global::Application.ProductCreatedEvent",
        "Mediator.Notification.ProductCreatedEvent")]
    [InlineData(
        "Application.ProductCreatedEvent",
        "Mediator.Notification.ProductCreatedEvent")]
    [InlineData(
        "global::ProductCreatedEvent",
        "Mediator.Notification.ProductCreatedEvent")]
    [InlineData(
        "global::Application.ProductEvents.Created",
        "Mediator.Notification.Created")]
    public void CreateNotificationHintName_WhenTypeNameIsProvided_ReturnsExpectedFormat(
        string notificationType,
        string expectedPrefix)
    {
        // Act
        string result = HintNameGenerator.CreateNotificationHintName(notificationType);

        // Assert
        string escapedPrefix = System.Text.RegularExpressions.Regex.Escape(expectedPrefix);

        _ = result.Should().MatchRegex(
            $"^{escapedPrefix}\\.[a-f0-9]{{64}}\\.g\\.cs$");
    }

    [Theory]
    [InlineData(
        "global::Application.Product_CreatedEvent",
        "Mediator.Notification.Product_005F_CreatedEvent")]
    [InlineData(
        "global::Application.ÜrünEvent",
        "Mediator.Notification._00DC_r_00FC_nEvent")]
    [InlineData(
        "global::Application.@event",
        "Mediator.Notification._0040_event")]
    [InlineData(
        "global::Application.Outer+Created",
        "Mediator.Notification.Outer_002B_Created")]
    public void CreateNotificationHintName_WhenTypeContainsSpecialCharacters_EncodesCharacters(
        string notificationType,
        string expectedPrefix)
    {
        // Act
        string result = HintNameGenerator.CreateNotificationHintName(notificationType);

        // Assert
        string escapedPrefix = System.Text.RegularExpressions.Regex.Escape(expectedPrefix);

        _ = result.Should().MatchRegex(
            $"^{escapedPrefix}\\.[a-f0-9]{{64}}\\.g\\.cs$");
    }

    [Fact]
    public void CreateNotificationHintName_WhenCalledMultipleTimes_ReturnsIdenticalHintName()
    {
        // Arrange
        const string notificationType =
            "global::Application.ProductCreatedEvent";

        // Act
        string first = HintNameGenerator
            .CreateNotificationHintName(notificationType);

        string second = HintNameGenerator
            .CreateNotificationHintName(notificationType);

        // Assert
        _ = first.Should().Be(second);
    }

    [Fact]
    public void CreateNotificationHintName_WhenGlobalPrefixDiffers_ReturnsIdenticalHintName()
    {
        // Arrange
        const string firstType =
            "global::Application.ProductCreatedEvent";

        const string secondType =
            "Application.ProductCreatedEvent";

        // Act
        string first = HintNameGenerator
            .CreateNotificationHintName(firstType);

        string second = HintNameGenerator
            .CreateNotificationHintName(secondType);

        // Assert
        _ = first.Should().Be(second);
    }

    [Fact]
    public void CreateNotificationHintName_WhenNamespacesAreDifferent_ReturnsDistinctHintNames()
    {
        // Arrange
        const string firstType =
            "global::Products.CreatedEvent";

        const string secondType =
            "global::Customers.CreatedEvent";

        // Act
        string first = HintNameGenerator
            .CreateNotificationHintName(firstType);

        string second = HintNameGenerator
            .CreateNotificationHintName(secondType);

        // Assert
        bool result = string.Equals(
            first,
            second,
            StringComparison.OrdinalIgnoreCase);

        _ = result.Should().BeFalse();
    }

    [Fact]
    public void CreateNotificationHintName_WhenNestedContainersAreDifferent_ReturnsDistinctHintNames()
    {
        // Arrange
        const string firstType =
            "global::Application.ProductEvents.Created";

        const string secondType =
            "global::Application.CustomerEvents.Created";

        // Act
        string first = HintNameGenerator
            .CreateNotificationHintName(firstType);

        string second = HintNameGenerator
            .CreateNotificationHintName(secondType);

        // Assert
        bool result = string.Equals(
            first,
            second,
            StringComparison.OrdinalIgnoreCase);

        _ = result.Should().BeFalse();
    }

    [Fact]
    public void CreateNotificationHintName_WhenNamesDifferOnlyByCase_ReturnsDistinctHintNames()
    {
        // Arrange
        const string firstType =
            "global::Application.ProductEvent";

        const string secondType =
            "global::Application.productEvent";

        // Act
        string first = HintNameGenerator
            .CreateNotificationHintName(firstType);

        string second = HintNameGenerator
            .CreateNotificationHintName(secondType);

        // Assert
        bool result = string.Equals(
            first,
            second,
            StringComparison.OrdinalIgnoreCase);

        _ = result.Should().BeFalse();
    }

    [Fact]
    public void CreateNotificationHintName_WhenTypeIsAlsoRequest_ReturnsDifferentHintName()
    {
        // Arrange
        const string type =
            "global::Application.ProductEvent";

        // Act
        string requestHint = HintNameGenerator
            .CreateRequestHintName(type);

        string notificationHint =
            HintNameGenerator.CreateNotificationHintName(type);

        // Assert
        bool result = string.Equals(
            requestHint,
            notificationHint,
            StringComparison.OrdinalIgnoreCase);

        _ = result.Should().BeFalse();
    }

    [Fact]
    public void CreateNotificationHintName_WhenCalled_ReturnsNotificationPrefix()
    {
        // Arrange
        const string notificationType =
            "global::Application.ProductCreatedEvent";

        // Act
        string result = HintNameGenerator
            .CreateNotificationHintName(notificationType);

        // Assert
        _ = result.Should().StartWith("Mediator.Notification.");
    }

    [Fact]
    public void CreateNotificationHintName_WhenCalled_ReturnsGeneratedFileExtension()
    {
        // Arrange
        const string notificationType =
            "global::Application.ProductCreatedEvent";

        // Act
        string result = HintNameGenerator
            .CreateNotificationHintName(notificationType);

        // Assert
        _ = result.Should().EndWith(".g.cs");
    }

    [Fact]
    public void CreateNotificationHintName_WhenTypeContainsSpecialCharacters_ReturnsSupportedCharactersOnly()
    {
        // Arrange
        const string notificationType =
            "global::Application.Ürün_CreatedEvent";

        // Act
        string result = HintNameGenerator
            .CreateNotificationHintName(notificationType);

        // Assert
        _ = result.Should().MatchRegex("^[a-zA-Z0-9._]+$");
    }

    [Fact]
    public void CreateNotificationHintName_WhenTypeContainsEncodingLikeCharacters_ReturnsDistinctHintNames()
    {
        // Arrange
        const string firstType =
            "global::Application.Product_Event";

        const string secondType =
            "global::Application.Product_005F_Event";

        // Act
        string first = HintNameGenerator
            .CreateNotificationHintName(firstType);

        string second = HintNameGenerator
            .CreateNotificationHintName(secondType);

        // Assert
        _ = first.Should().NotBe(second);
    }

    [Fact]
    public void CreateNotificationHintName_WhenTypeMatchesRequest_UsesSameCanonicalHash()
    {
        // Arrange
        const string type =
            "global::Application.ProductEvent";

        // Act
        string requestHint = HintNameGenerator
            .CreateRequestHintName(type);

        string notificationHint =
            HintNameGenerator.CreateNotificationHintName(type);

        // Assert
        string expected = requestHint.Replace(
            "Mediator.Request.",
            "Mediator.Notification.",
            StringComparison.Ordinal);

        _ = notificationHint.Should().Be(expected);
    }

    [Fact]
    public void CreateNotificationHintName_WhenRequestContainsNotificationNamespace_ReturnsDistinctHintNames()
    {
        // Arrange
        const string requestType =
            "global::Notification.Application.ProductEvent";

        const string notificationType =
            "global::Application.ProductEvent";

        // Act
        string requestHint = HintNameGenerator
            .CreateRequestHintName(requestType);

        string notificationHint =
            HintNameGenerator.CreateNotificationHintName(notificationType);

        // Assert
        bool result = string.Equals(
            requestHint,
            notificationHint,
            StringComparison.OrdinalIgnoreCase);

        _ = result.Should().BeFalse();
    }

    [Fact]
    public void CreateRequestHintName_WhenNotificationSupportIsAdded_UsesRequestPrefix()
    {
        // Arrange
        const string requestType =
            "global::Application.ProductQuery";

        // Act
        string result = HintNameGenerator
            .CreateRequestHintName(requestType);

        // Assert
        _ = result.Should().StartWith("Mediator.Request.ProductQuery.");

        _ = result.Should().NotStartWith("Mediator.Notification.");

        _ = result.Should().EndWith(".g.cs");
    }

    [Theory]
    [InlineData(false, 135)]
    [InlineData(true, 140)]
    public void CreateHintName_WhenTypeNameExceedsLimit_TruncatesEncodedName(
        bool isNotification,
        int expectedLength)
    {
        // Arrange
        string simpleName = new('A', 100);

        string type = $"global::Application.{simpleName}";

        string prefix = isNotification ? "Mediator.Notification" : "Mediator.Request";

        string expectedPrefix = $"{prefix}.{simpleName[..48]}";

        // Act
        string result = isNotification
            ? HintNameGenerator.CreateNotificationHintName(type)
            : HintNameGenerator.CreateRequestHintName(type);

        // Assert
        _ = result.Length.Should().Be(expectedLength);

        _ = result.Should().MatchRegex(
            $"^{System.Text.RegularExpressions.Regex.Escape(expectedPrefix)}\\.[a-f0-9]{{64}}\\.g\\.cs$");
    }

    [Theory]
    [InlineData(42, true)]
    [InlineData(43, false)]
    public void CreateRequestHintName_WhenEncodedCharacterReachesLimit_DoesNotSplitEncoding(
        int asciiLength,
        bool includesEncodedCharacter)
    {
        // Arrange
        string simpleName = new('A', asciiLength);

        string type = $"global::Application.{simpleName}_Tail";

        string expectedName = includesEncodedCharacter ? $"{simpleName}_005F_" : simpleName;

        // Act
        string result = HintNameGenerator.CreateRequestHintName(type);

        // Assert
        _ = result.Should().MatchRegex(
            $"^Mediator\\.Request\\.{expectedName}\\.[a-f0-9]{{64}}\\.g\\.cs$");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CreateHintName_WhenTruncatedNamesAreIdentical_ReturnsDistinctHintNames(bool isNotification)
    {
        // Arrange
        string sharedName = new('A', 48);

        string firstType = $"global::Application.{sharedName}First";

        string secondType = $"global::Application.{sharedName}Second";

        // Act
        string first = isNotification
            ? HintNameGenerator.CreateNotificationHintName(firstType)
            : HintNameGenerator.CreateRequestHintName(firstType);

        string second = isNotification
            ? HintNameGenerator.CreateNotificationHintName(secondType)
            : HintNameGenerator.CreateRequestHintName(secondType);

        // Assert
        _ = string.Equals(
            first,
            second,
            StringComparison.OrdinalIgnoreCase).Should().BeFalse();
    }
}
