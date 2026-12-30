using Infrastructure.Implementations.Agents;
using Infrastructure.Models;
using Sut = Infrastructure.Implementations.Agents.ClaudeAiResponseParser;

namespace Infrastructure.UnitTests.Implementations.Agents.ClaudeAiResponseParserTests;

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

    [Fact]
    public void Parse_NullContent_ThrowsInvalidOperationException()
    {
        // Arrange
        var parser = new Sut();
        var response = new ClaudeMessageResponse { Content = null };

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => parser.Parse(response));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_BlankTextBlock_ThrowsInvalidOperationException(string? text)
    {
        // Arrange
        var parser = new Sut();
        var response = BuildResponse(BuildBlock("text", text));

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => parser.Parse(response));
    }

    [Fact]
    public void Parse_OnlyNonTextBlocks_ThrowsInvalidOperationException()
    {
        // Arrange
        var parser = new Sut();
        var response = BuildResponse(BuildBlock("tool_use", "ignored"));

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => parser.Parse(response));
    }

    [Fact]
    public void Parse_SingleTextBlock_ReturnsText()
    {
        // Arrange
        var parser = new Sut();
        var response = BuildResponse(BuildBlock("text", "Hello"));

        // Act
        var result = parser.Parse(response);

        // Assert
        Assert.Equal("Hello", result);
    }

    [Fact]
    public void Parse_MultipleTextBlocks_ConcatenatesText()
    {
        // Arrange
        var parser = new Sut();
        var response = BuildResponse(BuildBlock("text", "Hello"), BuildBlock("text", " world"));

        // Act
        var result = parser.Parse(response);

        // Assert
        Assert.Equal("Hello world", result);
    }

    [Fact]
    public void Parse_NonTextBlockAlongsideText_IgnoresNonTextBlock()
    {
        // Arrange
        var parser = new Sut();
        var response = BuildResponse(BuildBlock("tool_use", "ignored"), BuildBlock("text", "kept"));

        // Act
        var result = parser.Parse(response);

        // Assert
        Assert.Equal("kept", result);
    }

    private static ClaudeMessageResponse BuildResponse(params ClaudeContentBlock[] blocks) =>
        new() { Content = blocks };

    private static ClaudeContentBlock BuildBlock(string type, string? text) =>
        new() { Type = type, Text = text };
}
