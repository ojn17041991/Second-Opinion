using Infrastructure.Implementations.Agents;
using System.Text.Json;
using Sut = Infrastructure.Implementations.Agents.GeminiAiResponseParser;

namespace Infrastructure.UnitTests.Implementations.Agents.GeminiAiResponseParserTests;

public class ParseTests
{
    [Fact]
    public void Parse_NullResponse_ThrowsInvalidOperationException()
    {
        // Arrange
        var parser = new Sut();

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => parser.Parse(null));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"candidates":[]}""")]
    [InlineData("""{"candidates":[{}]}""")]
    [InlineData("""{"candidates":[{"content":{}}]}""")]
    [InlineData("""{"candidates":[{"content":{"parts":"not-an-array"}}]}""")]
    [InlineData("""{"candidates":[{"content":{"parts":[{"text":""}]}}]}""")]
    [InlineData("""{"candidates":[{"content":{"parts":[{"text":"   "}]}}]}""")]
    [InlineData("""{"candidates":[{"content":{"parts":[{"text":5}]}}]}""")]
    public void Parse_NoUsableText_ThrowsInvalidOperationException(string json)
    {
        // Arrange
        var parser = new Sut();
        using var document = JsonDocument.Parse(json);

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => parser.Parse(document));
    }

    [Fact]
    public void Parse_ValidText_ReturnsText()
    {
        // Arrange
        var parser = new Sut();
        using var document = JsonDocument.Parse("""{"candidates":[{"content":{"parts":[{"text":"Hello"}]}}]}""");

        // Act
        var result = parser.Parse(document);

        // Assert
        Assert.Equal("Hello", result);
    }

    [Fact]
    public void Parse_MultipleParts_ConcatenatesText()
    {
        // Arrange
        var parser = new Sut();
        using var document = JsonDocument.Parse("""{"candidates":[{"content":{"parts":[{"text":"Hello"},{"text":" world"}]}}]}""");

        // Act
        var result = parser.Parse(document);

        // Assert
        Assert.Equal("Hello world", result);
    }

    [Fact]
    public void Parse_ThoughtPart_IgnoresThoughtPart()
    {
        // Arrange
        var parser = new Sut();
        using var document = JsonDocument.Parse("""{"candidates":[{"content":{"parts":[{"text":"reasoning","thought":true},{"text":"answer"}]}}]}""");

        // Act
        var result = parser.Parse(document);

        // Assert
        Assert.Equal("answer", result);
    }

    [Fact]
    public void Parse_MultipleCandidates_UsesFirstCandidate()
    {
        // Arrange
        var parser = new Sut();
        using var document = JsonDocument.Parse("""{"candidates":[{"content":{"parts":[{"text":"first"}]}},{"content":{"parts":[{"text":"second"}]}}]}""");

        // Act
        var result = parser.Parse(document);

        // Assert
        Assert.Equal("first", result);
    }
}
